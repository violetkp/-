using System;
using System.Threading.Tasks;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using Newtonsoft.Json;

namespace InventoryManagementSystem.Services
{
    public class AuditService
    {
        private readonly InventoryContext _context;
        private readonly AuthService _authService;

        public AuditService(InventoryContext context, AuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        public async Task LogAsync(string action, string entityType, int? entityId = null, object? details = null)
        {
            var log = new AuditLog
            {
                Timestamp = DateTime.Now,
                Username = _authService.CurrentUser?.Username ?? "System",
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                Details = details != null ? JsonConvert.SerializeObject(details) : string.Empty
            };

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public void Log(string action, string entityType, int? entityId = null, object? details = null)
        {
            var log = new AuditLog
            {
                Timestamp = DateTime.Now,
                Username = _authService.CurrentUser?.Username ?? "System",
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                Details = details != null ? JsonConvert.SerializeObject(details) : string.Empty
            };

            _context.AuditLogs.Add(log);
            _context.SaveChanges();
        }
    }
}
