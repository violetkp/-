using Xunit;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Services;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using Moq;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace InventoryManagementSystem.Tests
{
    public class StockMovementServiceTests
    {
        private InventoryContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<InventoryContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new InventoryContext(options);
        }

        private string ComputeMd5Hash(string input)
        {
            using var md5 = MD5.Create();
            var inputBytes = Encoding.UTF8.GetBytes(input);
            var hashBytes = md5.ComputeHash(inputBytes);
            return Convert.ToHexString(hashBytes).ToLower();
        }

        [Fact]
        public void AddIncome_ShouldIncreaseStock()
        {
            // Arrange
            var context = CreateContext("IncomeTestDb");
            var product = new Product 
            { 
                Id = 1, 
                Name = "Тестовый товар", 
                SKU = "TEST-001", 
                StockQuantity = 10, 
                Price = 100 
            };
            context.Products.Add(product);
            
            // Add user for real AuthService
            var user = new User { Id = 1, Username = "test", PasswordHash = ComputeMd5Hash("test"), IsActive = true, Role = UserRole.Manager };
            context.Users.Add(user);
            context.SaveChanges();

            var authService = new AuthService(context);
            authService.Login("test", "test");
            
            var auditService = new AuditService(context, authService);

            var service = new StockMovementService(context, authService, auditService);

            // Act
            service.AddIncome(1, 15, "Тестовый приход");

            // Assert
            var updatedProduct = context.Products.Find(1);
            Assert.Equal(25, updatedProduct.StockQuantity);

            var movement = context.StockMovements.FirstOrDefault(m => m.ProductId == 1);
            Assert.NotNull(movement);
            Assert.Equal(MovementType.Income, movement.Type);
            Assert.Equal(15, movement.Quantity);
            Assert.Equal(10, movement.BalanceBefore);
            Assert.Equal(25, movement.BalanceAfter);
        }

        [Fact]
        public void AddExpense_ShouldDecreaseStock()
        {
            // Arrange
            var context = CreateContext("ExpenseTestDb");
            var product = new Product 
            { 
                Id = 1, 
                Name = "Тестовый товар", 
                SKU = "TEST-002", 
                StockQuantity = 20, 
                Price = 100 
            };
            context.Products.Add(product);

            var user = new User { Id = 1, Username = "test", PasswordHash = ComputeMd5Hash("test"), IsActive = true, Role = UserRole.Manager };
            context.Users.Add(user);
            context.SaveChanges();

            var authService = new AuthService(context);
            authService.Login("test", "test");
            
            var auditService = new AuditService(context, authService);

            var service = new StockMovementService(context, authService, auditService);

            // Act
            service.AddExpense(1, 8, "Тестовый расход");

            // Assert
            var updatedProduct = context.Products.Find(1);
            Assert.Equal(12, updatedProduct.StockQuantity);

            var movement = context.StockMovements.FirstOrDefault(m => m.ProductId == 1);
            Assert.NotNull(movement);
            Assert.Equal(MovementType.Expense, movement.Type);
            Assert.Equal(8, movement.Quantity);
            Assert.Equal(20, movement.BalanceBefore);
            Assert.Equal(12, movement.BalanceAfter);
        }

        [Fact]
        public void AddExpense_ShouldThrow_WhenInsufficientStock()
        {
            // Arrange
            var context = CreateContext("InsufficientStockDb");
            var product = new Product 
            { 
                Id = 1, 
                Name = "Тестовый товар", 
                SKU = "TEST-003", 
                StockQuantity = 5, 
                Price = 100 
            };
            context.Products.Add(product);
            context.SaveChanges();

            var authService = new AuthService(context); // No login needed for this check really, but good practice
            var auditService = new AuditService(context, authService);

            var service = new StockMovementService(context, authService, auditService);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => service.AddExpense(1, 10, "Превышение остатка"));
        }

        [Fact]
        public void AddAdjustment_ShouldSetExactStock()
        {
            // Arrange
            var context = CreateContext("AdjustmentTestDb");
            var product = new Product 
            { 
                Id = 1, 
                Name = "Тестовый товар", 
                SKU = "TEST-004", 
                StockQuantity = 15, 
                Price = 100 
            };
            context.Products.Add(product);
            
            var user = new User { Id = 1, Username = "admin", PasswordHash = ComputeMd5Hash("admin"), IsActive = true, Role = UserRole.Administrator };
            context.Users.Add(user);
            context.SaveChanges();

            var authService = new AuthService(context);
            authService.Login("admin", "admin");
            
            var auditService = new AuditService(context, authService);

            var service = new StockMovementService(context, authService, auditService);

            // Act
            service.AddAdjustment(1, 10, "Инвентаризация");

            // Assert
            var updatedProduct = context.Products.Find(1);
            Assert.Equal(10, updatedProduct.StockQuantity);

            var movement = context.StockMovements.FirstOrDefault(m => m.ProductId == 1);
            Assert.NotNull(movement);
            Assert.Equal(MovementType.Adjustment, movement.Type);
            Assert.Equal(-5, movement.Quantity);
        }
    }
}
