using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Services
{
    public class AuthService
    {
        private readonly InventoryContext _context;
        private User? _currentUser;

        public User? CurrentUser => _currentUser;
        public bool IsAuthenticated => _currentUser != null;

        public AuthService(InventoryContext context)
        {
            _context = context;
        }

        public bool Login(string username, string password)
        {
            var passwordHash = ComputeMd5Hash(password);
            var user = _context.Users.FirstOrDefault(u => 
                u.Username == username && 
                u.PasswordHash == passwordHash && 
                u.IsActive);

            if (user != null)
            {
                _currentUser = user;
                return true;
            }
            return false;
        }

        public void Logout()
        {
            _currentUser = null;
        }

        public bool CanAddProduct => _currentUser?.Role >= UserRole.Manager;
        public bool CanEditProduct => _currentUser?.Role >= UserRole.Manager;
        public bool CanDeleteProduct => _currentUser?.Role >= UserRole.Administrator;
        public bool CanChangeStock => _currentUser?.Role >= UserRole.Operator;
        public bool CanManualOrder => _currentUser?.Role >= UserRole.Manager;
        public bool CanAccessSettings => _currentUser?.Role >= UserRole.Administrator;
        public bool CanManageUsers => _currentUser?.Role >= UserRole.Administrator;
        public bool CanExport => _currentUser?.Role >= UserRole.Manager;
        public bool CanImport => _currentUser?.Role >= UserRole.Manager;

        private static string ComputeMd5Hash(string input)
        {
            using var md5 = MD5.Create();
            var inputBytes = Encoding.UTF8.GetBytes(input);
            var hashBytes = md5.ComputeHash(inputBytes);
            return Convert.ToHexString(hashBytes).ToLower();
        }
    }
}
