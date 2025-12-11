using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace InventoryManagementSystem.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly InventoryContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<InventoryService> _logger;
        private readonly INotificationService _notificationService;
        
        private static readonly SemaphoreSlim _processLock = new SemaphoreSlim(1, 1);

        public InventoryService(InventoryContext context, IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<InventoryService> logger, INotificationService notificationService)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _logger = logger;
            _notificationService = notificationService;
        }

        private bool _lastApiStatus = false;

        public bool LastApiStatus => _lastApiStatus;

        public async Task CheckAndReorderStockAsync()
        {
            _logger.LogInformation("Starting stock check...");
            var products = await _context.Products.ToListAsync();
            
            _lastApiStatus = await IsSupplierApiAvailableAsync();
            
            foreach (var product in products)
            {
                if (product.StockQuantity <= product.LowStockThreshold)
                {
                    bool pendingOrderExists = await _context.Orders.AnyAsync(o => o.ProductId == product.Id && 
                        (o.Status == "Pending" || o.Status == "Ожидает" || o.Status == "Отправлен" || o.Status == "Предзаказ"));
                    
                    if (!pendingOrderExists)
                    {
                        _logger.LogInformation($"Product {product.Name} (SKU: {product.SKU}) is low on stock. Current: {product.StockQuantity}, Threshold: {product.LowStockThreshold}");
                        await CreateOrderAsync(product, 50);
                    }
                }
            }
            _logger.LogInformation("Stock check completed.");
        }
        
        public async Task RefreshDataAsync()
        {
            await Task.CompletedTask;
        }

        public async Task ProcessReceivedOrdersAsync()
        {
            if (!await _processLock.WaitAsync(0))
            {
                _logger.LogDebug("ProcessReceivedOrdersAsync: Already running, skipping.");
                return;
            }
            
            try
            {
                foreach (var entry in _context.ChangeTracker.Entries<Order>().ToList())
                {
                    entry.State = EntityState.Detached;
                }

                var shippedOrders = await _context.Orders
                    .Where(o => o.Status == "Отправлен" && o.ShippedDate != null && o.ShippedDate < DateTime.Now.AddMinutes(-2))
                    .ToListAsync();
                
                _logger.LogInformation($"ProcessReceivedOrdersAsync: Found {shippedOrders.Count} shipped orders ready to receive. IDs: [{string.Join(", ", shippedOrders.Select(o => o.Id))}]");

                var oldShippedOrders = await _context.Orders
                    .Where(o => o.Status == "Отправлен" && o.ShippedDate == null)
                    .ToListAsync();
                
                foreach (var order in oldShippedOrders)
                {
                    order.ShippedDate = DateTime.Now;
                }
                if (oldShippedOrders.Any())
                {
                    await _context.SaveChangesAsync();
                }

                var receivedProducts = new List<string>();

                foreach (var order in shippedOrders)
                {
                    var product = await _context.Products.FindAsync(order.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity += order.Quantity;
                        order.Status = "Получен";
                        
                        await _context.SaveChangesAsync();
                        
                        _logger.LogInformation($"Order {order.Id} received and saved. Product {product.Name} restocked: +{order.Quantity}, new stock: {product.StockQuantity}");
                        
                        await NotifySupplierOrderReceivedAsync(order);

                        receivedProducts.Add($"{product.Name}: +{order.Quantity} шт.");
                    }
                }

                if (receivedProducts.Count == 1)
                {
                    _notificationService.ShowSuccessNotification("Товар получен", receivedProducts[0]);
                }
                else if (receivedProducts.Count > 1)
                {
                    _notificationService.ShowSuccessNotification(
                        $"Получено товаров: {receivedProducts.Count}", 
                        string.Join("; ", receivedProducts));
                }

                await RetryPendingOrdersAsync();
            }
            finally
            {
                _processLock.Release();
            }
        }

        private async Task RetryPendingOrdersAsync()
        {
            var allOrders = await _context.Orders.ToListAsync();
            
            var pendingOrders = allOrders
                .Where(o => o.Status == "Ожидает" || o.Status == "Pending" || o.Status == "Предзаказ")
                .ToList();

            _logger.LogInformation($"All orders count: {allOrders.Count}. Statuses: {string.Join(", ", allOrders.Select(o => $"[{o.Id}:{o.Status}]"))}");

            if (!pendingOrders.Any())
            {
                return;
            }

            _logger.LogInformation($"Found {pendingOrders.Count} pending/backordered orders to retry.");

            if (!await IsSupplierApiAvailableAsync())
            {
                _logger.LogWarning("Supplier API unavailable. Cannot retry pending orders.");
                return;
            }

            foreach (var order in pendingOrders)
            {
                var product = await _context.Products.FindAsync(order.ProductId);
                if (product == null) continue;

                try
                {
                    var status = await SendOrderToSupplierAsync(product, order.Quantity, order);

                    if (status == "Confirmed")
                    {
                        order.Status = "Отправлен";
                        order.ShippedDate = DateTime.Now;
                        _logger.LogInformation($"Pending order {order.Id} successfully sent. Status: Отправлен");
                    }
                    else if (status == "Backordered")
                    {
                        order.Status = "Предзаказ";
                        _logger.LogInformation($"Pending order {order.Id} is backordered.");
                    }
                    else
                    {
                        _logger.LogWarning($"Pending order {order.Id} retry failed with status: {status}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error retrying order {order.Id}");
                }
            }

            if (pendingOrders.Any())
            {
                await _context.SaveChangesAsync();
            }
        }

        private async Task CreateOrderAsync(Product product, int quantity)
        {
            if (quantity <= 0)
            {
                _logger.LogError($"Invalid order quantity: {quantity} for product {product.SKU}");
                return;
            }

            var order = new Order
            {
                ProductId = product.Id,
                Quantity = quantity,
                OrderDate = DateTime.Now,
                Status = "Ожидает"
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            _logger.LogInformation($"Created pending order {order.Id} for {product.Name}.");

            try
            {
                if (await IsSupplierApiAvailableAsync())
                {
                    var status = await SendOrderToSupplierAsync(product, quantity, order);
                    
                    if (status == "Confirmed")
                    {
                        order.Status = "Отправлен";
                        order.ShippedDate = DateTime.Now;
                    }
                    else if (status == "Backordered")
                    {
                        order.Status = "Предзаказ";
                        _logger.LogWarning($"Order {order.Id} is backordered by supplier.");
                    }
                    else if (status == "Rejected")
                    {
                        order.Status = "Отменен";
                        _logger.LogError($"Order {order.Id} was rejected by supplier.");
                    }
                    else
                    {
                        order.Status = "Ошибка";
                        _logger.LogError($"Unknown status returned for order {order.Id}: {status}");
                    }

                    await _context.SaveChangesAsync();
                    _logger.LogInformation($"Order {order.Id} processed. Status: {order.Status}");
                    
                    if (status == "Confirmed")
                    {
                        _notificationService.ShowOrderNotification(product.Name, quantity);
                    }
                }
                else
                {
                    _logger.LogWarning($"Supplier API is not available. Order {order.Id} remains pending.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send order {order.Id} to supplier after retries.");
            }
        }

        private async Task<bool> IsSupplierApiAvailableAsync()
        {
            try
            {
                var baseUrl = _configuration["SupplierApi:BaseUrl"];
                if (string.IsNullOrEmpty(baseUrl))
                    return false;

                var client = _httpClientFactory.CreateClient("SupplierClient");
                client.Timeout = TimeSpan.FromSeconds(5);
                
                var response = await client.GetAsync($"{baseUrl}/api/orders");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        private async Task<string> SendOrderToSupplierAsync(Product product, int quantity, Order? existingOrder = null)
        {
            var baseUrl = _configuration["SupplierApi:BaseUrl"];
            var client = _httpClientFactory.CreateClient("SupplierClient");
            
            var orderPayload = new
            {
                Sku = product.SKU,
                Quantity = quantity,
                Date = DateTime.Now
            };

            var json = JsonConvert.SerializeObject(orderPayload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"{baseUrl}/api/orders", content);
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                _logger.LogWarning($"Product {product.SKU} not found in supplier catalog. Registering...");
                var registered = await RegisterProductInSupplierCatalog(product);
                
                if (registered)
                {
                    response = await client.PostAsync($"{baseUrl}/api/orders", content);
                }
                else
                {
                    return "Ошибка регистрации товара";
                }
            }
            
            if (!response.IsSuccessStatusCode)
            {
                return "Ошибка отправки";
            }

            var responseJson = await response.Content.ReadAsStringAsync();
            var apiResponse = JsonConvert.DeserializeObject<SupplierApiResponse>(responseJson);

            if (apiResponse != null && existingOrder != null)
            {
                existingOrder.ExternalId = apiResponse.IntId;
            }

            return apiResponse?.Status ?? "Unknown";
        }

        private async Task NotifySupplierOrderReceivedAsync(Order order)
        {
            try
            {
                var baseUrl = _configuration["SupplierApi:BaseUrl"];
                var client = _httpClientFactory.CreateClient("SupplierClient");
                
                if (order.ExternalId.HasValue)
                {
                    var response = await client.PutAsync($"{baseUrl}/api/orders/{order.ExternalId.Value}/receive", null);
                    if (response.IsSuccessStatusCode)
                    {
                        _logger.LogInformation($"Successfully notified supplier about order {order.ExternalId} receipt.");
                    }
                    else
                    {
                        _logger.LogWarning($"Failed to notify supplier. Status: {response.StatusCode}");
                    }
                }
                else
                {
                    _logger.LogWarning($"Cannot notify supplier: ExternalId is missing for order {order.Id}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to notify supplier about order {order.Id} receipt.");
            }
        }

        private async Task<bool> RegisterProductInSupplierCatalog(Product product)
        {
            try
            {
                var baseUrl = _configuration["SupplierApi:BaseUrl"];
                var client = _httpClientFactory.CreateClient("SupplierClient");

                var newProduct = new
                {
                    Sku = product.SKU,
                    Name = product.Name,
                    Price = product.Price,
                    InitialStock = 100
                };

                var json = JsonConvert.SerializeObject(newProduct);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync($"{baseUrl}/api/orders/products", content);
                
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation($"Product {product.SKU} registered in supplier catalog.");
                    return true;
                }
                
                _logger.LogError($"Failed to register product {product.SKU} in supplier catalog.");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error registering product {product.SKU}");
                return false;
            }
        }
    }
}
