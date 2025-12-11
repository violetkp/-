using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Services
{
    public class UserService
    {
        private readonly InventoryContext _context;
        private readonly AuditService _auditService;

        public UserService(InventoryContext context, AuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        public List<User> GetAllUsers()
        {
            return _context.Users.OrderBy(u => u.Username).ToList();
        }

        public User? GetById(int id)
        {
            return _context.Users.Find(id);
        }

        public void CreateUser(string username, string password, string fullName, UserRole role)
        {
            if (_context.Users.Any(u => u.Username == username))
                throw new InvalidOperationException("Пользователь с таким логином уже существует");

            var user = new User
            {
                Username = username,
                PasswordHash = ComputeMd5Hash(password),
                FullName = fullName,
                Role = role,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            _auditService.Log("Create", "User", user.Id, new { username, fullName, role });
        }

        public void UpdateUser(int id, string fullName, UserRole role, bool isActive)
        {
            var user = _context.Users.Find(id);
            if (user == null) throw new ArgumentException("Пользователь не найден");

            user.FullName = fullName;
            user.Role = role;
            user.IsActive = isActive;
            _context.SaveChanges();

            _auditService.Log("Update", "User", id, new { fullName, role, isActive });
        }

        public void ChangePassword(int id, string newPassword)
        {
            var user = _context.Users.Find(id);
            if (user == null) throw new ArgumentException("Пользователь не найден");

            user.PasswordHash = ComputeMd5Hash(newPassword);
            _context.SaveChanges();

            _auditService.Log("ChangePassword", "User", id, null);
        }

        public void DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) throw new ArgumentException("Пользователь не найден");

            var username = user.Username;
            _context.Users.Remove(user);
            _context.SaveChanges();

            _auditService.Log("Delete", "User", id, new { username });
        }

        private static string ComputeMd5Hash(string input)
        {
            using var md5 = MD5.Create();
            var inputBytes = Encoding.UTF8.GetBytes(input);
            var hashBytes = md5.ComputeHash(inputBytes);
            return Convert.ToHexString(hashBytes).ToLower();
        }
    }
}
