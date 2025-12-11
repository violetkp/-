namespace SupplierApi.Models
{
    public class SupplierOrder
    {
        public string Sku { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public DateTime OrderDate { get; set; }
    }

    public class OrderResponse
    {
        public string OrderId { get; set; } = string.Empty; // GUID
        public int IntId { get; set; } // DB ID
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class RestockRequest
    {
        public string Sku { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    public class NewProductRequest
    {
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int InitialStock { get; set; } = 100;
    }
}
