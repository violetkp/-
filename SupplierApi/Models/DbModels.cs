using System.ComponentModel.DataAnnotations;

namespace SupplierApi.Models
{
    public class SupplierProduct
    {
        [Key]
        public int Id { get; set; }
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int StockQuantity { get; set; }
        public decimal Price { get; set; }
    }

    public class OrderRecord
    {
        [Key]
        public int Id { get; set; }
        public string OrderGuid { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
