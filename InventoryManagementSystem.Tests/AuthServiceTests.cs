using Xunit;
using Microsoft.EntityFrameworkCore;
using InventoryManagementSystem.Services;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using System.Security.Cryptography;
using System.Text;

namespace InventoryManagementSystem.Tests
{
    public class AuthServiceTests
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
        public void Login_ShouldSucceed_WithCorrectCredentials()
        {
            // Arrange
            var context = CreateContext("LoginSuccessDb");
            var passwordHash = ComputeMd5Hash("admin123");
            
            context.Users.Add(new User
            {
                Id = 1,
                Username = "admin",
                PasswordHash = passwordHash,
                FullName = "Администратор",
                Role = UserRole.Administrator,
                IsActive = true
            });
            context.SaveChanges();

            var authService = new AuthService(context);

            // Act
            var result = authService.Login("admin", "admin123");

            // Assert
            Assert.True(result);
            Assert.NotNull(authService.CurrentUser);
            Assert.Equal("admin", authService.CurrentUser.Username);
        }

        [Fact]
        public void Login_ShouldFail_WithWrongPassword()
        {
            // Arrange
            var context = CreateContext("LoginFailDb");
            var passwordHash = ComputeMd5Hash("correctpassword");
            
            context.Users.Add(new User
            {
                Id = 1,
                Username = "user",
                PasswordHash = passwordHash,
                FullName = "Пользователь",
                Role = UserRole.Operator,
                IsActive = true
            });
            context.SaveChanges();

            var authService = new AuthService(context);

            // Act
            var result = authService.Login("user", "wrongpassword");

            // Assert
            Assert.False(result);
            Assert.Null(authService.CurrentUser);
        }

        [Fact]
        public void Login_ShouldFail_WithInactiveUser()
        {
            // Arrange
            var context = CreateContext("InactiveUserDb");
            var passwordHash = ComputeMd5Hash("password");
            
            context.Users.Add(new User
            {
                Id = 1,
                Username = "inactive",
                PasswordHash = passwordHash,
                FullName = "Неактивный",
                Role = UserRole.Operator,
                IsActive = false
            });
            context.SaveChanges();

            var authService = new AuthService(context);

            // Act
            var result = authService.Login("inactive", "password");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void CanAddProduct_ShouldBeTrue_ForManager()
        {
            // Arrange
            var context = CreateContext("ManagerPermissionsDb");
            var passwordHash = ComputeMd5Hash("manager");
            
            context.Users.Add(new User
            {
                Id = 1,
                Username = "manager",
                PasswordHash = passwordHash,
                FullName = "Менеджер",
                Role = UserRole.Manager,
                IsActive = true
            });
            context.SaveChanges();

            var authService = new AuthService(context);
            authService.Login("manager", "manager");

            // Act & Assert
            Assert.True(authService.CanAddProduct);
            Assert.True(authService.CanEditProduct);
            Assert.False(authService.CanDeleteProduct);
            Assert.False(authService.CanManageUsers);
        }

        [Fact]
        public void CanAddProduct_ShouldBeFalse_ForOperator()
        {
            // Arrange
            var context = CreateContext("OperatorPermissionsDb");
            var passwordHash = ComputeMd5Hash("operator");
            
            context.Users.Add(new User
            {
                Id = 1,
                Username = "operator",
                PasswordHash = passwordHash,
                FullName = "Оператор",
                Role = UserRole.Operator,
                IsActive = true
            });
            context.SaveChanges();

            var authService = new AuthService(context);
            authService.Login("operator", "operator");

            // Act & Assert
            Assert.False(authService.CanAddProduct);
            Assert.False(authService.CanEditProduct);
            Assert.False(authService.CanDeleteProduct);
            Assert.False(authService.CanManageUsers);
        }

        [Fact]
        public void Administrator_ShouldHaveAllPermissions()
        {
            // Arrange
            var context = CreateContext("AdminPermissionsDb");
            var passwordHash = ComputeMd5Hash("admin");
            
            context.Users.Add(new User
            {
                Id = 1,
                Username = "admin",
                PasswordHash = passwordHash,
                FullName = "Администратор",
                Role = UserRole.Administrator,
                IsActive = true
            });
            context.SaveChanges();

            var authService = new AuthService(context);
            authService.Login("admin", "admin");

            // Act & Assert
            Assert.True(authService.CanAddProduct);
            Assert.True(authService.CanEditProduct);
            Assert.True(authService.CanDeleteProduct);
            Assert.True(authService.CanManageUsers);
            Assert.True(authService.CanAccessSettings);
        }

        [Fact]
        public void Logout_ShouldClearCurrentUser()
        {
            // Arrange
            var context = CreateContext("LogoutDb");
            var passwordHash = ComputeMd5Hash("test");
            
            context.Users.Add(new User
            {
                Id = 1,
                Username = "test",
                PasswordHash = passwordHash,
                FullName = "Тест",
                Role = UserRole.Operator,
                IsActive = true
            });
            context.SaveChanges();

            var authService = new AuthService(context);
            authService.Login("test", "test");

            // Act
            authService.Logout();

            // Assert
            Assert.Null(authService.CurrentUser);
        }
    }
}
