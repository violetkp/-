using System;
using System.Collections.Generic;
using System.Linq;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementSystem.Services
{
    public class StockMovementService
    {
        private readonly InventoryContext _context;
        private readonly AuthService _authService;
        private readonly AuditService _auditService;

        public StockMovementService(InventoryContext context, AuthService authService, AuditService auditService)
        {
            _context = context;
            _authService = authService;
            _auditService = auditService;
        }

        public void AddIncome(int productId, int quantity, string reason = "")
        {
            var product = _context.Products.Find(productId);
            if (product == null) throw new ArgumentException("Товар не найден");

            var movement = new StockMovement
            {
                ProductId = productId,
                Type = MovementType.Income,
                Quantity = quantity,
                BalanceBefore = product.StockQuantity,
                BalanceAfter = product.StockQuantity + quantity,
                Reason = reason,
                Username = _authService.CurrentUser?.Username ?? "System"
            };

            product.StockQuantity += quantity;
            _context.StockMovements.Add(movement);
            _context.SaveChanges();

            _auditService.Log("Income", "StockMovement", movement.Id, new { productId, quantity, reason });
        }

        public void AddExpense(int productId, int quantity, string reason = "")
        {
            var product = _context.Products.Find(productId);
            if (product == null) throw new ArgumentException("Товар не найден");
            if (product.StockQuantity < quantity) throw new InvalidOperationException("Недостаточно товара на складе");

            var movement = new StockMovement
            {
                ProductId = productId,
                Type = MovementType.Expense,
                Quantity = quantity,
                BalanceBefore = product.StockQuantity,
                BalanceAfter = product.StockQuantity - quantity,
                Reason = reason,
                Username = _authService.CurrentUser?.Username ?? "System"
            };

            product.StockQuantity -= quantity;
            _context.StockMovements.Add(movement);
            _context.SaveChanges();

            _auditService.Log("Expense", "StockMovement", movement.Id, new { productId, quantity, reason });
        }

        public void AddAdjustment(int productId, int newQuantity, string reason = "Инвентаризация")
        {
            var product = _context.Products.Find(productId);
            if (product == null) throw new ArgumentException("Товар не найден");

            var movement = new StockMovement
            {
                ProductId = productId,
                Type = MovementType.Adjustment,
                Quantity = newQuantity - product.StockQuantity,
                BalanceBefore = product.StockQuantity,
                BalanceAfter = newQuantity,
                Reason = reason,
                Username = _authService.CurrentUser?.Username ?? "System"
            };

            product.StockQuantity = newQuantity;
            _context.StockMovements.Add(movement);
            _context.SaveChanges();

            _auditService.Log("Adjustment", "StockMovement", movement.Id, new { productId, newQuantity, reason });
        }

        public List<StockMovement> GetMovements(DateTime? from = null, DateTime? to = null, int? productId = null)
        {
            var query = _context.StockMovements.Include(m => m.Product).AsQueryable();

            if (from.HasValue)
                query = query.Where(m => m.CreatedAt >= from.Value);
            if (to.HasValue)
                query = query.Where(m => m.CreatedAt <= to.Value.AddDays(1));
            if (productId.HasValue)
                query = query.Where(m => m.ProductId == productId.Value);

            return query.OrderByDescending(m => m.CreatedAt).ToList();
        }
    }
}
