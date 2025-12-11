namespace InventoryManagementSystem.Services
{
    public interface INotificationService
    {
        void ShowOrderNotification(string productName, int quantity);
        void ShowSuccessNotification(string title, string message);
        void ShowErrorNotification(string title, string message);
    }
}
