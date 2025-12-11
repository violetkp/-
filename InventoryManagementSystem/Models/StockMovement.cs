using System;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagementSystem.Models
{
    public enum MovementType
    {
        Income = 0,
        Expense = 1,
        Adjustment = 2
    }

    public class StockMovement
    {
        [Key]
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;

        public MovementType Type { get; set; }

        public int Quantity { get; set; }

        public int BalanceBefore { get; set; }
        public int BalanceAfter { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string Username { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
