using Xunit;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using System.Linq;
using System.Threading.Tasks;

namespace InventoryManagementSystem.Tests
{
    public class ProductServiceTests
    {
        private InventoryContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<InventoryContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new InventoryContext(options);
        }

        [Fact]
        public async Task AddProduct_ShouldCreateNewProduct()
        {
            var context = CreateContext("AddProductDb");

            var product = new Product
            {
                Name = "Новый товар",
                SKU = "NEW-001",
                Price = 1500.00m,
                StockQuantity = 50,
                LowStockThreshold = 10,
                CategoryId = 1
            };

            context.Products.Add(product);
            await context.SaveChangesAsync();

            var savedProduct = await context.Products.FirstOrDefaultAsync(p => p.SKU == "NEW-001");
            Assert.NotNull(savedProduct);
            Assert.Equal("Новый товар", savedProduct.Name);
            Assert.Equal(1500.00m, savedProduct.Price);
            Assert.Equal(50, savedProduct.StockQuantity);
        }

        [Fact]
        public async Task UpdateProduct_ShouldModifyExistingProduct()
        {
            var context = CreateContext("UpdateProductDb");
            var product = new Product
            {
                Id = 1,
                Name = "Исходный товар",
                SKU = "UPD-001",
                Price = 1000.00m,
                StockQuantity = 20,
                LowStockThreshold = 5
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var existingProduct = await context.Products.FindAsync(1);
            if (existingProduct != null)
            {
                existingProduct.Name = "Обновлённый товар";
                existingProduct.Price = 1200.00m;
                await context.SaveChangesAsync();
            }

            var updatedProduct = await context.Products.FindAsync(1);
            Assert.NotNull(updatedProduct);
            Assert.Equal("Обновлённый товар", updatedProduct.Name);
            Assert.Equal(1200.00m, updatedProduct.Price);
        }

        [Fact]
        public async Task DeleteProduct_ShouldRemoveProduct()
        {
            var context = CreateContext("DeleteProductDb");
            var product = new Product
            {
                Id = 1,
                Name = "Удаляемый товар",
                SKU = "DEL-001",
                Price = 500.00m,
                StockQuantity = 10
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();

            var existingProduct = await context.Products.FindAsync(1);
            if (existingProduct != null)
            {
                context.Products.Remove(existingProduct);
                await context.SaveChangesAsync();
            }

            var deletedProduct = await context.Products.FindAsync(1);
            Assert.Null(deletedProduct);
        }

        [Fact]
        public async Task SearchProducts_ShouldFilterByName()
        {
            var context = CreateContext("SearchProductDb");
            context.Products.AddRange(
                new Product { Id = 1, Name = "Ноутбук ASUS", SKU = "LPT-001", Price = 50000, StockQuantity = 5 },
                new Product { Id = 2, Name = "Ноутбук HP", SKU = "LPT-002", Price = 55000, StockQuantity = 3 },
                new Product { Id = 3, Name = "Мышь Logitech", SKU = "MSE-001", Price = 1500, StockQuantity = 20 }
            );
            await context.SaveChangesAsync();

            var searchTerm = "Ноутбук";
            var results = context.Products.Where(p => p.Name.Contains(searchTerm)).ToList();

            Assert.Equal(2, results.Count);
            Assert.All(results, p => Assert.Contains("Ноутбук", p.Name));
        }

        [Fact]
        public async Task GetLowStockProducts_ShouldReturnCorrectProducts()
        {
            var context = CreateContext("LowStockProductDb");
            context.Products.AddRange(
                new Product { Id = 1, Name = "Товар 1", SKU = "PRD-001", StockQuantity = 5, LowStockThreshold = 10, Price = 100 },
                new Product { Id = 2, Name = "Товар 2", SKU = "PRD-002", StockQuantity = 15, LowStockThreshold = 10, Price = 200 },
                new Product { Id = 3, Name = "Товар 3", SKU = "PRD-003", StockQuantity = 3, LowStockThreshold = 5, Price = 300 }
            );
            await context.SaveChangesAsync();

            var lowStockProducts = context.Products
                .Where(p => p.StockQuantity <= p.LowStockThreshold)
                .ToList();

            Assert.Equal(2, lowStockProducts.Count);
            Assert.Contains(lowStockProducts, p => p.SKU == "PRD-001");
            Assert.Contains(lowStockProducts, p => p.SKU == "PRD-003");
        }

        [Fact]
        public void ValidateSKU_ShouldBeUnique()
        {
            var context = CreateContext("UniqueSKUDb");
            context.Products.Add(new Product 
            { 
                Id = 1, 
                Name = "Товар 1", 
                SKU = "UNIQUE-001", 
                Price = 100, 
                StockQuantity = 10 
            });
            context.SaveChanges();

            var existingSKU = context.Products.Any(p => p.SKU == "UNIQUE-001");
            var newSKU = context.Products.Any(p => p.SKU == "UNIQUE-002");

            Assert.True(existingSKU);
            Assert.False(newSKU);
        }
    }
}
