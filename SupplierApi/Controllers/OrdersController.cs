using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupplierApi.Data;
using SupplierApi.Models;

namespace SupplierApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly SupplierContext _context;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(SupplierContext context, ILogger<OrdersController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetStatus()
        {
            return Ok(new
            {
                Status = "Online",
                Message = "Supplier API v3.0 (Full Features)",
                Timestamp = DateTime.Now,
                Endpoints = new[]
                {
                    "GET  /api/orders - статус API",
                    "GET  /api/orders/products - каталог товаров",
                    "GET  /api/orders/history - история заказов",
                    "GET  /api/orders/stats - статистика",
                    "GET  /api/orders/{id} - заказ по ID",
                    "POST /api/orders - создать заказ",
                    "POST /api/orders/restock - пополнить склад",
                    "PUT  /api/orders/{id}/ship - отметить отправленным"
                }
            });
        }

        // GET api/orders/products - для просмотра доступных товаров
        [HttpGet("products")]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }

        // GET api/orders/history - история всех заказов
        [HttpGet("history")]
        public async Task<IActionResult> GetOrderHistory()
        {
            var orders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
            return Ok(orders);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] SupplierOrder order)
        {
            _logger.LogInformation($"Received order for SKU: {order.Sku}, Quantity: {order.Quantity}");

            if (order.Quantity <= 0)
            {
                return BadRequest(new OrderResponse
                {
                    Status = "Rejected",
                    Message = "Quantity must be greater than zero."
                });
            }

            // Ищем товар в базе поставщика
            var product = await _context.Products.FirstOrDefaultAsync(p => p.Sku == order.Sku);

            if (product == null)
            {
                _logger.LogWarning($"Product with SKU {order.Sku} not found.");
                return NotFound(new OrderResponse
                {
                    Status = "Rejected",
                    Message = $"Product {order.Sku} does not exist in supplier catalog."
                });
            }

            // Проверяем остатки
            if (product.StockQuantity < order.Quantity)
            {
                _logger.LogWarning($"Insufficient stock for {order.Sku}. Requested: {order.Quantity}, Available: {product.StockQuantity}");
                
                // Создаем заказ со статусом Backordered (Предзаказ)
                var backOrder = new OrderRecord
                {
                    OrderGuid = Guid.NewGuid().ToString(),
                    Sku = order.Sku,
                    Quantity = order.Quantity,
                    OrderDate = DateTime.Now,
                    Status = "Backordered"
                };
                
                _context.Orders.Add(backOrder);
                await _context.SaveChangesAsync();

                return Ok(new OrderResponse
                {
                    OrderId = backOrder.OrderGuid,
                    IntId = backOrder.Id,
                    Status = "Backordered",
                    Message = $"Insufficient stock. Order placed on backorder. Available: {product.StockQuantity}"
                });
            }

            // Списываем товар и подтверждаем заказ
            product.StockQuantity -= order.Quantity;
            
            var confirmedOrder = new OrderRecord
            {
                OrderGuid = Guid.NewGuid().ToString(),
                Sku = order.Sku,
                Quantity = order.Quantity,
                OrderDate = DateTime.Now,
                Status = "Confirmed"
            };

            _context.Orders.Add(confirmedOrder);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Order confirmed. New stock for {product.Sku}: {product.StockQuantity}");

            return Ok(new OrderResponse
            {
                OrderId = confirmedOrder.OrderGuid,
                IntId = confirmedOrder.Id,
                Status = "Confirmed",
                Message = $"Order confirmed. Shipment pending. Remaining stock: {product.StockQuantity}"
            });
        }

        // GET api/orders/stats - статистика заказов
        [HttpGet("stats")]
        public async Task<IActionResult> GetStatistics()
        {
            var orders = await _context.Orders.ToListAsync();
            var products = await _context.Products.ToListAsync();

            var totalOrders = orders.Count;
            var confirmedOrders = orders.Count(o => o.Status == "Confirmed");
            var shippedOrders = orders.Count(o => o.Status == "Shipped");
            var backorderedOrders = orders.Count(o => o.Status == "Backordered");
            var receivedOrders = orders.Count(o => o.Status == "Received");

            // Топ-5 заказываемых товаров
            var topProducts = orders
                .GroupBy(o => o.Sku)
                .Select(g => new { Sku = g.Key, Count = g.Sum(x => x.Quantity) })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();

            // Общая стоимость склада
            var totalStockValue = products.Sum(p => p.StockQuantity * p.Price);

            return Ok(new
            {
                TotalOrders = totalOrders,
                ConfirmedOrders = confirmedOrders,
                ShippedOrders = shippedOrders,
                BackorderedOrders = backorderedOrders,
                ReceivedOrders = receivedOrders,
                TotalProducts = products.Count,
                TotalStockValue = totalStockValue,
                TopOrderedProducts = topProducts
            });
        }

        // POST api/orders/restock - пополнение склада
        [HttpPost("restock")]
        public async Task<IActionResult> RestockProduct([FromBody] RestockRequest request)
        {
            if (request.Quantity <= 0)
            {
                return BadRequest(new { Message = "Количество должно быть больше нуля." });
            }

            var product = await _context.Products.FirstOrDefaultAsync(p => p.Sku == request.Sku);

            if (product == null)
            {
                return NotFound(new { Message = $"Товар с SKU {request.Sku} не найден." });
            }

            var oldQuantity = product.StockQuantity;
            product.StockQuantity += request.Quantity;
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Restocked {request.Sku}: {oldQuantity} -> {product.StockQuantity}");

            return Ok(new
            {
                Sku = product.Sku,
                Name = product.Name,
                OldQuantity = oldQuantity,
                AddedQuantity = request.Quantity,
                NewQuantity = product.StockQuantity
            });
        }

        // PUT api/orders/{id}/receive - отметить заказ как полученный клиентом
        [HttpPut("{id:int}/receive")]
        public async Task<IActionResult> ReceiveOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound(new { Message = $"Заказ с ID {id} не найден." });
            }

            if (order.Status == "Received")
            {
                return BadRequest(new { Message = "Заказ уже получен." });
            }

            order.Status = "Received";
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Order {order.OrderGuid} marked as received by client.");

            return Ok(new
            {
                OrderId = order.Id,
                OrderGuid = order.OrderGuid,
                Status = order.Status,
                Message = "Заказ отмечен как полученный клиентом."
            });
        }

        // PUT api/orders/{id}/ship - отметить заказ как отправленный
        [HttpPut("{id:int}/ship")]
        public async Task<IActionResult> ShipOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound(new { Message = $"Заказ с ID {id} не найден." });
            }

            if (order.Status == "Shipped")
            {
                return BadRequest(new { Message = "Заказ уже отправлен." });
            }

            order.Status = "Shipped";
            await _context.SaveChangesAsync();

            _logger.LogInformation($"Order {order.OrderGuid} marked as shipped.");

            return Ok(new
            {
                OrderId = order.Id,
                OrderGuid = order.OrderGuid,
                Status = order.Status,
                Message = "Заказ отмечен как отправленный."
            });
        }

        // GET api/orders/{id} - получить заказ по ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound(new { Message = $"Заказ с ID {id} не найден." });
            }

            return Ok(order);
        }

        // POST api/orders/products - добавить новый товар в каталог поставщика
        [HttpPost("products")]
        public async Task<IActionResult> AddProduct([FromBody] NewProductRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Sku) || string.IsNullOrWhiteSpace(request.Name))
            {
                return BadRequest(new { Message = "SKU и Name обязательны." });
            }

            // Проверяем, существует ли товар
            var existing = await _context.Products.FirstOrDefaultAsync(p => p.Sku == request.Sku);
            if (existing != null)
            {
                return Conflict(new { Message = $"Товар с SKU {request.Sku} уже существует.", Product = existing });
            }

            var product = new SupplierProduct
            {
                Sku = request.Sku,
                Name = request.Name,
                Price = request.Price,
                StockQuantity = request.InitialStock > 0 ? request.InitialStock : 100
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation($"New product added to supplier catalog: {product.Sku} - {product.Name}");

            return Ok(new
            {
                Message = "Товар добавлен в каталог поставщика.",
                Product = product
            });
        }
    }
}
