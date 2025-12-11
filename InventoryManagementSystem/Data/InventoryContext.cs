using System;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Data
{
    public class InventoryContext : DbContext
    {
        public InventoryContext()
        {
        }

        public InventoryContext(DbContextOptions<InventoryContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=inventory.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Электроника", Description = "Компьютеры, телефоны, аксессуары" },
                new Category { Id = 2, Name = "Офисные товары", Description = "Канцелярия, мебель" },
                new Category { Id = 3, Name = "Бытовая техника", Description = "Холодильники, стиральные машины" },
                new Category { Id = 4, Name = "Расходные материалы", Description = "Картриджи, бумага, батарейки" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Ноутбук ASUS VivoBook", SKU = "LPT-001", Price = 54990.00m, StockQuantity = 12, LowStockThreshold = 5, CategoryId = 1 },
                new Product { Id = 2, Name = "Ноутбук HP Pavilion", SKU = "LPT-002", Price = 62500.00m, StockQuantity = 8, LowStockThreshold = 5, CategoryId = 1 },
                new Product { Id = 3, Name = "Мышь Logitech M185", SKU = "MSE-001", Price = 890.00m, StockQuantity = 45, LowStockThreshold = 20, CategoryId = 1 },
                new Product { Id = 4, Name = "Мышь Razer DeathAdder", SKU = "MSE-002", Price = 4500.00m, StockQuantity = 18, LowStockThreshold = 10, CategoryId = 1 },
                new Product { Id = 5, Name = "Клавиатура Logitech K120", SKU = "KBD-001", Price = 1200.00m, StockQuantity = 32, LowStockThreshold = 15, CategoryId = 1 },
                new Product { Id = 6, Name = "Монитор Samsung 24\"", SKU = "MON-001", Price = 15990.00m, StockQuantity = 7, LowStockThreshold = 5, CategoryId = 1 },
                new Product { Id = 7, Name = "Монитор LG 27\" 4K", SKU = "MON-002", Price = 32000.00m, StockQuantity = 3, LowStockThreshold = 3, CategoryId = 1 },
                new Product { Id = 8, Name = "Веб-камера Logitech C920", SKU = "CAM-001", Price = 7800.00m, StockQuantity = 14, LowStockThreshold = 8, CategoryId = 1 },
                new Product { Id = 9, Name = "Офисное кресло Chairman", SKU = "CHR-001", Price = 12500.00m, StockQuantity = 6, LowStockThreshold = 4, CategoryId = 2 },
                new Product { Id = 10, Name = "Стол письменный 120x60", SKU = "DSK-001", Price = 8900.00m, StockQuantity = 4, LowStockThreshold = 3, CategoryId = 2 },
                new Product { Id = 11, Name = "Шкаф офисный", SKU = "CAB-001", Price = 15600.00m, StockQuantity = 2, LowStockThreshold = 2, CategoryId = 2 },
                new Product { Id = 12, Name = "Тумба подкатная", SKU = "PED-001", Price = 4200.00m, StockQuantity = 9, LowStockThreshold = 5, CategoryId = 2 },
                new Product { Id = 13, Name = "Кулер для воды", SKU = "WTR-001", Price = 8500.00m, StockQuantity = 5, LowStockThreshold = 3, CategoryId = 3 },
                new Product { Id = 14, Name = "Микроволновая печь", SKU = "MCW-001", Price = 6200.00m, StockQuantity = 4, LowStockThreshold = 2, CategoryId = 3 },
                new Product { Id = 15, Name = "Кофемашина DeLonghi", SKU = "COF-001", Price = 45000.00m, StockQuantity = 2, LowStockThreshold = 1, CategoryId = 3 },
                new Product { Id = 16, Name = "Картридж HP 123 черный", SKU = "CRT-001", Price = 2100.00m, StockQuantity = 28, LowStockThreshold = 15, CategoryId = 4 },
                new Product { Id = 17, Name = "Картридж HP 123 цветной", SKU = "CRT-002", Price = 2800.00m, StockQuantity = 12, LowStockThreshold = 10, CategoryId = 4 },
                new Product { Id = 18, Name = "Бумага А4 (500 листов)", SKU = "PAP-001", Price = 450.00m, StockQuantity = 85, LowStockThreshold = 30, CategoryId = 4 },
                new Product { Id = 19, Name = "Батарейки AA (4 шт)", SKU = "BAT-001", Price = 180.00m, StockQuantity = 120, LowStockThreshold = 50, CategoryId = 4 },
                new Product { Id = 20, Name = "USB-кабель Type-C 1м", SKU = "CBL-001", Price = 350.00m, StockQuantity = 67, LowStockThreshold = 25, CategoryId = 4 }
            );

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "admin", PasswordHash = "0192023a7bbd73250516f069df18b500", FullName = "Сидоров Алексей", Role = UserRole.Administrator, CreatedAt = new DateTime(2024, 1, 15) },
                new User { Id = 2, Username = "manager", PasswordHash = "1f07564390e7d0463250c47c1c126666", FullName = "Иванов Иван", Role = UserRole.Manager, CreatedAt = new DateTime(2024, 2, 1) },
                new User { Id = 3, Username = "operator", PasswordHash = "e71520a5193b3c2c3144429d2973267e", FullName = "Петров Пётр", Role = UserRole.Operator, CreatedAt = new DateTime(2024, 3, 10) },
                new User { Id = 4, Username = "smirnova", PasswordHash = "1f07564390e7d0463250c47c1c126666", FullName = "Смирнова Анна", Role = UserRole.Manager, CreatedAt = new DateTime(2024, 6, 20) }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order { Id = 1, ProductId = 1, Quantity = 10, Status = "Получен", OrderDate = new DateTime(2024, 11, 1, 9, 15, 0) },
                new Order { Id = 2, ProductId = 3, Quantity = 30, Status = "Получен", OrderDate = new DateTime(2024, 11, 5, 14, 30, 0) },
                new Order { Id = 3, ProductId = 7, Quantity = 5, Status = "Получен", OrderDate = new DateTime(2024, 11, 10, 11, 0, 0) },
                new Order { Id = 4, ProductId = 16, Quantity = 20, Status = "Получен", OrderDate = new DateTime(2024, 11, 15, 16, 45, 0) },
                new Order { Id = 5, ProductId = 18, Quantity = 50, Status = "Получен", OrderDate = new DateTime(2024, 11, 20, 10, 20, 0) }
            );

            modelBuilder.Entity<StockMovement>().HasData(
                new StockMovement { Id = 1, ProductId = 1, Type = MovementType.Income, Quantity = 15, BalanceBefore = 7, BalanceAfter = 22, Reason = "Поставка от ООО Техносила", Username = "manager", CreatedAt = new DateTime(2024, 10, 5, 10, 0, 0) },
                new StockMovement { Id = 2, ProductId = 3, Type = MovementType.Income, Quantity = 50, BalanceBefore = 25, BalanceAfter = 75, Reason = "Плановая закупка", Username = "manager", CreatedAt = new DateTime(2024, 10, 10, 11, 30, 0) },
                new StockMovement { Id = 3, ProductId = 18, Type = MovementType.Income, Quantity = 100, BalanceBefore = 35, BalanceAfter = 135, Reason = "Поставка бумаги", Username = "operator", CreatedAt = new DateTime(2024, 10, 15, 9, 0, 0) },
                new StockMovement { Id = 4, ProductId = 19, Type = MovementType.Income, Quantity = 80, BalanceBefore = 90, BalanceAfter = 170, Reason = "Закупка батареек", Username = "operator", CreatedAt = new DateTime(2024, 10, 20, 14, 15, 0) },
                new StockMovement { Id = 5, ProductId = 1, Type = MovementType.Expense, Quantity = 5, BalanceBefore = 22, BalanceAfter = 17, Reason = "Продажа клиенту ИП Козлов", Username = "manager", CreatedAt = new DateTime(2024, 10, 25, 15, 0, 0) },
                new StockMovement { Id = 6, ProductId = 3, Type = MovementType.Expense, Quantity = 20, BalanceBefore = 75, BalanceAfter = 55, Reason = "Отгрузка в филиал", Username = "operator", CreatedAt = new DateTime(2024, 11, 1, 10, 30, 0) },
                new StockMovement { Id = 7, ProductId = 18, Type = MovementType.Expense, Quantity = 30, BalanceBefore = 135, BalanceAfter = 105, Reason = "Офисные нужды", Username = "operator", CreatedAt = new DateTime(2024, 11, 5, 16, 0, 0) },
                new StockMovement { Id = 8, ProductId = 1, Type = MovementType.Expense, Quantity = 5, BalanceBefore = 17, BalanceAfter = 12, Reason = "Продажа ООО Альфа", Username = "manager", CreatedAt = new DateTime(2024, 11, 15, 11, 0, 0) },
                new StockMovement { Id = 9, ProductId = 6, Type = MovementType.Expense, Quantity = 3, BalanceBefore = 10, BalanceAfter = 7, Reason = "Оснащение переговорной", Username = "manager", CreatedAt = new DateTime(2024, 11, 20, 14, 30, 0) },
                new StockMovement { Id = 10, ProductId = 19, Type = MovementType.Expense, Quantity = 50, BalanceBefore = 170, BalanceAfter = 120, Reason = "Выдача сотрудникам", Username = "operator", CreatedAt = new DateTime(2024, 11, 25, 9, 45, 0) },
                new StockMovement { Id = 11, ProductId = 18, Type = MovementType.Expense, Quantity = 20, BalanceBefore = 105, BalanceAfter = 85, Reason = "Бухгалтерия", Username = "operator", CreatedAt = new DateTime(2024, 11, 27, 10, 0, 0) },
                new StockMovement { Id = 12, ProductId = 3, Type = MovementType.Adjustment, Quantity = -10, BalanceBefore = 55, BalanceAfter = 45, Reason = "Инвентаризация - недостача", Username = "admin", CreatedAt = new DateTime(2024, 11, 28, 17, 0, 0) }
            );

            modelBuilder.Entity<AuditLog>().HasData(
                new AuditLog { Id = 1, Timestamp = new DateTime(2024, 10, 1, 9, 0, 0), Username = "admin", Action = "Create", EntityType = "User", EntityId = 3, Details = "{\"username\":\"operator\"}" },
                new AuditLog { Id = 2, Timestamp = new DateTime(2024, 10, 5, 10, 5, 0), Username = "manager", Action = "Income", EntityType = "StockMovement", EntityId = 1, Details = "{\"productId\":1,\"quantity\":15}" },
                new AuditLog { Id = 3, Timestamp = new DateTime(2024, 10, 10, 11, 35, 0), Username = "manager", Action = "Income", EntityType = "StockMovement", EntityId = 2, Details = "{\"productId\":3,\"quantity\":50}" },
                new AuditLog { Id = 4, Timestamp = new DateTime(2024, 10, 25, 15, 5, 0), Username = "manager", Action = "Expense", EntityType = "StockMovement", EntityId = 5, Details = "{\"productId\":1,\"quantity\":5}" },
                new AuditLog { Id = 5, Timestamp = new DateTime(2024, 11, 1, 9, 20, 0), Username = "System", Action = "Create", EntityType = "Order", EntityId = 1, Details = "{\"productId\":1,\"quantity\":10}" },
                new AuditLog { Id = 6, Timestamp = new DateTime(2024, 11, 15, 14, 0, 0), Username = "admin", Action = "Update", EntityType = "Product", EntityId = 7, Details = "{\"field\":\"Price\",\"oldValue\":30000,\"newValue\":32000}" },
                new AuditLog { Id = 7, Timestamp = new DateTime(2024, 11, 20, 10, 25, 0), Username = "System", Action = "Create", EntityType = "Order", EntityId = 5, Details = "{\"productId\":18,\"quantity\":50}" },
                new AuditLog { Id = 8, Timestamp = new DateTime(2024, 11, 28, 17, 5, 0), Username = "admin", Action = "Adjustment", EntityType = "StockMovement", EntityId = 12, Details = "{\"productId\":3,\"reason\":\"Инвентаризация\"}" }
            );
        }
    }
}
