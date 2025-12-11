using Microsoft.EntityFrameworkCore;
using SupplierApi.Data;

namespace SupplierApi.Services
{
    public class SupplierBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<SupplierBackgroundService> _logger;
        private readonly Random _random = new();

        public SupplierBackgroundService(IServiceProvider serviceProvider, ILogger<SupplierBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Supplier Background Service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<SupplierContext>();

                    // 1. Обновление статусов заказов (Confirmed -> Shipped)
                    await ProcessOrderStatusesAsync(context);

                    // 2. Периодическое пополнение склада
                    await RestockWarehouseAsync(context);

                    // 3. Обработка предзаказов
                    await ProcessBackordersAsync(context);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in supplier background service.");
                }

                // Проверка каждые 30 секунд
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }

        private async Task ProcessOrderStatusesAsync(SupplierContext context)
        {
            // Находим подтверждённые заказы старше 1 минуты и отмечаем как отправленные
            var confirmedOrders = await context.Orders
                .Where(o => o.Status == "Confirmed" && o.OrderDate < DateTime.Now.AddMinutes(-1))
                .ToListAsync();

            foreach (var order in confirmedOrders)
            {
                order.Status = "Shipped";
                _logger.LogInformation($"Order {order.OrderGuid} shipped (SKU: {order.Sku})");
            }

            if (confirmedOrders.Any())
            {
                await context.SaveChangesAsync();
            }
        }

        private async Task RestockWarehouseAsync(SupplierContext context)
        {
            // Автопополнение отключено
            await Task.CompletedTask;
        }

        private async Task ProcessBackordersAsync(SupplierContext context)
        {
            // Обрабатываем предзаказы - если товар появился, меняем статус на Confirmed
            var backorders = await context.Orders
                .Where(o => o.Status == "Backordered")
                .ToListAsync();

            foreach (var order in backorders)
            {
                var product = await context.Products.FirstOrDefaultAsync(p => p.Sku == order.Sku);
                
                if (product != null && product.StockQuantity >= order.Quantity)
                {
                    product.StockQuantity -= order.Quantity;
                    order.Status = "Confirmed";
                    _logger.LogInformation($"Backorder {order.OrderGuid} confirmed (SKU: {order.Sku})");
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
