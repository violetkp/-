using System.Threading.Tasks;

namespace InventoryManagementSystem.Services
{
    public interface IInventoryService
    {
        Task CheckAndReorderStockAsync();
        Task ProcessReceivedOrdersAsync();
        Task RefreshDataAsync();
        bool LastApiStatus { get; }
    }
}
