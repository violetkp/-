using System.Collections.Generic;
using System.Linq;
using System.Windows;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Views
{
    public partial class OrdersListDialog : Window
    {
        public OrdersListDialog(string title, List<Order> orders)
        {
            InitializeComponent();

            TitleText.Text = title;
            OrdersGrid.ItemsSource = orders;

            var totalQuantity = orders.Sum(o => o.Quantity);
            SummaryText.Text = $"Всего: {orders.Count} заказов, {totalQuantity} шт.";
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
