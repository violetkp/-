using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using InventoryManagementSystem.ViewModels;
using InventoryManagementSystem.Views;
using MaterialDesignThemes.Wpf;

namespace InventoryManagementSystem
{
    public partial class MainWindow : Window
    {
        private readonly PaletteHelper _paletteHelper = new PaletteHelper();
        private MainViewModel ViewModel => (MainViewModel)DataContext;

        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            
            Loaded += async (s, e) => await viewModel.LoadDataAsync();
        }

        private void ThemeToggle_Click(object sender, RoutedEventArgs e)
        {
            var theme = _paletteHelper.GetTheme();
            
            if (sender is ToggleButton toggleButton && toggleButton.IsChecked == true)
            {
                theme.SetBaseTheme(Theme.Dark);
                toggleButton.Content = "☀";
            }
            else
            {
                theme.SetBaseTheme(Theme.Light);
                if (sender is ToggleButton tb)
                    tb.Content = "🌙";
            }
            
            _paletteHelper.SetTheme(theme);
        }

        private void PendingOrders_Click(object sender, MouseButtonEventArgs e)
        {
            var pendingOrders = ViewModel.Orders
                .Where(o => o.Status == "Pending" || o.Status == "Ожидает" || o.Status == "Предзаказ")
                .ToList();

            if (!pendingOrders.Any())
            {
                MessageDialog.ShowInfo("Заказы", "Нет заказов, ожидающих отправки.");
                return;
            }

            var dialog = new OrdersListDialog("Заказы, ожидающие отправки", pendingOrders);
            dialog.Owner = this;
            dialog.ShowDialog();
        }

        private void TodayOrders_Click(object sender, MouseButtonEventArgs e)
        {
            var todayOrders = ViewModel.Orders
                .Where(o => o.OrderDate.Date == System.DateTime.Today)
                .ToList();

            if (!todayOrders.Any())
            {
                MessageDialog.ShowInfo("Заказы", "Сегодня заказов не было.");
                return;
            }

            var dialog = new OrdersListDialog("Заказы за сегодня", todayOrders);
            dialog.Owner = this;
            dialog.ShowDialog();
        }
    }
}
