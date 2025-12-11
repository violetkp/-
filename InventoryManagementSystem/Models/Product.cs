using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using InventoryManagementSystem.Core;

namespace InventoryManagementSystem.Models
{
    public class Product : ObservableObject
    {
        private int _id;
        [Key]
        public int Id { get => _id; set => SetProperty(ref _id, value); }

        private string _name = string.Empty;
        [Required]
        public string Name { get => _name; set => SetProperty(ref _name, value); }

        private string _sku = string.Empty;
        public string SKU { get => _sku; set => SetProperty(ref _sku, value); }

        private decimal _price;
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get => _price; set => SetProperty(ref _price, value); }

        private int _stockQuantity;
        public int StockQuantity { get => _stockQuantity; set => SetProperty(ref _stockQuantity, value); }

        private int _lowStockThreshold = 10;
        public int LowStockThreshold { get => _lowStockThreshold; set => SetProperty(ref _lowStockThreshold, value); }

        private string _supplierApiUrl = string.Empty;
        public string SupplierApiUrl { get => _supplierApiUrl; set => SetProperty(ref _supplierApiUrl, value); }

        private int? _categoryId;
        public int? CategoryId { get => _categoryId; set => SetProperty(ref _categoryId, value); }

        private Category? _category;
        public Category? Category { get => _category; set => SetProperty(ref _category, value); }
    }
}
