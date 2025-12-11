using System.Windows;
using MaterialDesignThemes.Wpf;

namespace InventoryManagementSystem.Views
{
    public partial class OrderCheckResultDialog : Window
    {
        public OrderCheckResultDialog(int pendingCount, int sentCount, bool apiAvailable)
        {
            InitializeComponent();

            PendingCountText.Text = pendingCount.ToString();
            SentCountText.Text = sentCount.ToString();

            if (apiAvailable)
            {
                ApiStatusIcon.Kind = PackIconKind.ServerNetwork;
                ApiStatusIcon.Foreground = System.Windows.Media.Brushes.Green;
                ApiStatusText.Text = "Подключен";
                InfoText.Text = "Все заказы успешно отправлены поставщику.";
            }
            else
            {
                ApiStatusIcon.Kind = PackIconKind.ServerOff;
                ApiStatusIcon.Foreground = System.Windows.Media.Brushes.OrangeRed;
                ApiStatusText.Text = "Недоступен";
                InfoText.Text = "API поставщика недоступен. Заказы созданы и ожидают отправки. Они будут отправлены автоматически при следующей проверке, когда API станет доступен.";
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
