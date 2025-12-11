namespace InventoryManagementSystem.Models
{
    public class SupplierApiResponse
    {
        public string OrderId { get; set; } = string.Empty;
        public int IntId { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
