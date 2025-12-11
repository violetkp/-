namespace InventoryManagementSystem.Models
{
    public class AppSettings
    {
        public string SupplierApiBaseUrl { get; set; } = "https://localhost:7001";
        public int DefaultLowStockThreshold { get; set; } = 10;
        public int DefaultReorderQuantity { get; set; } = 50;
        public int BackgroundCheckIntervalSeconds { get; set; } = 10;
    }
}
