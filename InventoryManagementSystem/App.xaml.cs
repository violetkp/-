using System;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Services;
using InventoryManagementSystem.ViewModels;
using InventoryManagementSystem.Views;
using Serilog;
using Polly;
using Polly.Extensions.Http;

namespace InventoryManagementSystem
{
    public partial class App : Application
    {
        public static IHost? AppHost { get; private set; }

        public App()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            AppHost = Host.CreateDefaultBuilder()
                .UseSerilog()
                .ConfigureAppConfiguration((context, config) =>
                {
                    config.SetBasePath(Directory.GetCurrentDirectory());
                    config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                })
                .ConfigureServices((context, services) =>
                {
                    services.AddDbContext<InventoryContext>();

                    services.AddHttpClient("SupplierClient")
                        .AddTransientHttpErrorPolicy(policyBuilder =>
                            policyBuilder.WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))));

                    services.AddTransient<IInventoryService, InventoryService>();
                    
                    services.AddSingleton<ExportService>();
                    services.AddSingleton<INotificationService, NotificationService>();
                    services.AddSingleton<AuthService>();
                    services.AddScoped<AuditService>();
                    services.AddScoped<ImportService>();
                    services.AddScoped<UserService>();
                    services.AddScoped<StockMovementService>();
                    services.AddScoped<ReportService>();
                    
                    services.AddHostedService<InventoryBackgroundService>();

                    services.AddTransient<MainViewModel>();

                    services.AddTransient<MainWindow>();
                    services.AddTransient<LoginWindow>();
                })
                .Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await AppHost!.StartAsync();

            try
            {
                using (var scope = AppHost.Services.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<InventoryContext>();
                    context.Database.EnsureCreated();
                    
                    GenerateTestData(context);
                }

                var loginWindow = AppHost.Services.GetRequiredService<LoginWindow>();
                if (loginWindow.ShowDialog() == true)
                {
                    var mainScope = AppHost.Services.CreateScope();
                    var mainWindow = mainScope.ServiceProvider.GetRequiredService<MainWindow>();
                    
                    mainWindow.Closed += (s, args) => 
                    {
                        mainScope.Dispose();
                        Shutdown();
                    };

                    mainWindow.Show();
                }
                else
                {
                    Shutdown();
                }
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application startup failed");
                MessageBox.Show($"Critical error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            await AppHost!.StopAsync();
            Log.CloseAndFlush();
            base.OnExit(e);
        }

        private static void GenerateTestData(InventoryContext context)
        {
            var threeMonthsAgo = DateTime.Now.AddMonths(-3);
            if (context.StockMovements.Any(m => m.CreatedAt >= threeMonthsAgo))
            {
                return;
            }

            var products = context.Products.ToList();
            if (!products.Any()) return;

            var random = new Random(42);
            var movements = new System.Collections.Generic.List<StockMovement>();
            var orders = new System.Collections.Generic.List<Order>();

            var currentStock = products.ToDictionary(p => p.Id, p => p.StockQuantity);

            for (int daysAgo = 90; daysAgo >= 0; daysAgo--)
            {
                var date = DateTime.Now.AddDays(-daysAgo);
                
                int operationsPerDay = random.Next(2, 6);
                
                for (int i = 0; i < operationsPerDay; i++)
                {
                    var product = products[random.Next(products.Count)];
                    var isIncome = random.Next(100) < 40;
                    var quantity = random.Next(5, 30);

                    var balanceBefore = currentStock[product.Id];
                    int balanceAfter;

                    if (isIncome)
                    {
                        balanceAfter = balanceBefore + quantity;
                    }
                    else
                    {
                        quantity = Math.Min(quantity, balanceBefore);
                        if (quantity <= 0) continue;
                        balanceAfter = balanceBefore - quantity;
                    }

                    currentStock[product.Id] = balanceAfter;

                    var movement = new StockMovement
                    {
                        ProductId = product.Id,
                        Type = isIncome ? MovementType.Income : MovementType.Expense,
                        Quantity = quantity,
                        BalanceBefore = balanceBefore,
                        BalanceAfter = balanceAfter,
                        Reason = isIncome ? "Поставка от поставщика" : "Продажа клиенту",
                        Username = "admin",
                        CreatedAt = date.AddHours(random.Next(8, 18)).AddMinutes(random.Next(0, 60))
                    };

                    movements.Add(movement);
                }

                if (daysAgo % random.Next(3, 6) == 0)
                {
                    var product = products[random.Next(products.Count)];
                    var order = new Order
                    {
                        ProductId = product.Id,
                        Quantity = random.Next(20, 100),
                        OrderDate = date.AddHours(random.Next(9, 17)),
                        Status = random.Next(100) < 70 ? "Отправлен" : "Ожидает"
                    };
                    orders.Add(order);
                }
            }

            foreach (var product in products)
            {
                product.StockQuantity = currentStock[product.Id];
            }

            context.StockMovements.AddRange(movements);
            context.Orders.AddRange(orders);
            context.SaveChanges();

            Log.Information($"Сгенерировано {movements.Count} движений и {orders.Count} заказов за последние 3 месяца. Остатки товаров обновлены.");
        }
    }
}
