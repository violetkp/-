using Microsoft.EntityFrameworkCore;
using SupplierApi.Models;

namespace SupplierApi.Data
{
    public class SupplierContext : DbContext
    {
        public SupplierContext(DbContextOptions<SupplierContext> options) : base(options)
        {
        }

        public DbSet<SupplierProduct> Products { get; set; }
        public DbSet<OrderRecord> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Инициализация начальными данными (Seeding)
            // SKU должны совпадать с SKU в клиентском приложении InventoryManagementSystem
            modelBuilder.Entity<SupplierProduct>().HasData(
                // Электроника
                new SupplierProduct { Id = 1, Sku = "LPT-001", Name = "Ноутбук ASUS VivoBook", StockQuantity = 100, Price = 54990.00m },
                new SupplierProduct { Id = 2, Sku = "LPT-002", Name = "Ноутбук HP Pavilion", StockQuantity = 80, Price = 62500.00m },
                new SupplierProduct { Id = 3, Sku = "MSE-001", Name = "Мышь Logitech M185", StockQuantity = 500, Price = 890.00m },
                new SupplierProduct { Id = 4, Sku = "MSE-002", Name = "Мышь Razer DeathAdder", StockQuantity = 200, Price = 4500.00m },
                new SupplierProduct { Id = 5, Sku = "KBD-001", Name = "Клавиатура Logitech K120", StockQuantity = 300, Price = 1200.00m },
                new SupplierProduct { Id = 6, Sku = "MON-001", Name = "Монитор Samsung 24\"", StockQuantity = 50, Price = 15990.00m },
                new SupplierProduct { Id = 7, Sku = "MON-002", Name = "Монитор LG 27\" 4K", StockQuantity = 30, Price = 32000.00m },
                new SupplierProduct { Id = 8, Sku = "CAM-001", Name = "Веб-камера Logitech C920", StockQuantity = 150, Price = 7800.00m },
                // Офисные товары
                new SupplierProduct { Id = 9, Sku = "CHR-001", Name = "Офисное кресло Chairman", StockQuantity = 40, Price = 12500.00m },
                new SupplierProduct { Id = 10, Sku = "DSK-001", Name = "Стол письменный 120x60", StockQuantity = 25, Price = 8900.00m },
                new SupplierProduct { Id = 11, Sku = "CAB-001", Name = "Шкаф офисный", StockQuantity = 15, Price = 15600.00m },
                new SupplierProduct { Id = 12, Sku = "PED-001", Name = "Тумба подкатная", StockQuantity = 60, Price = 4200.00m },
                // Бытовая техника
                new SupplierProduct { Id = 13, Sku = "WTR-001", Name = "Кулер для воды", StockQuantity = 35, Price = 8500.00m },
                new SupplierProduct { Id = 14, Sku = "MCW-001", Name = "Микроволновая печь", StockQuantity = 45, Price = 6200.00m },
                new SupplierProduct { Id = 15, Sku = "COF-001", Name = "Кофемашина DeLonghi", StockQuantity = 20, Price = 45000.00m },
                // Расходные материалы
                new SupplierProduct { Id = 16, Sku = "CRT-001", Name = "Картридж HP 123 черный", StockQuantity = 200, Price = 2100.00m },
                new SupplierProduct { Id = 17, Sku = "CRT-002", Name = "Картридж HP 123 цветной", StockQuantity = 150, Price = 2800.00m },
                new SupplierProduct { Id = 18, Sku = "PAP-001", Name = "Бумага А4 (500 листов)", StockQuantity = 500, Price = 450.00m },
                new SupplierProduct { Id = 19, Sku = "BAT-001", Name = "Батарейки AA (4 шт)", StockQuantity = 1000, Price = 180.00m },
                new SupplierProduct { Id = 20, Sku = "CBL-001", Name = "USB-кабель Type-C 1м", StockQuantity = 400, Price = 350.00m }
            );
        }
    }
}
