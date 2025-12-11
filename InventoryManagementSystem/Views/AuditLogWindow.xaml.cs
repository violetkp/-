using System.Linq;
using System.Windows;
using InventoryManagementSystem.Data;

namespace InventoryManagementSystem.Views
{
    public partial class AuditLogWindow : Window
    {
        public AuditLogWindow(InventoryContext context)
        {
            InitializeComponent();
            
            var logs = context.AuditLogs
                .OrderByDescending(l => l.Timestamp)
                .Take(500)
                .ToList();
            
            AuditGrid.ItemsSource = logs;
        }
    }
}
