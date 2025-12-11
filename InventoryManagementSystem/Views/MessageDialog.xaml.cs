using System.Windows;
using System.Windows.Media;
using MaterialDesignThemes.Wpf;

namespace InventoryManagementSystem.Views
{
    public enum MessageType
    {
        Information,
        Success,
        Warning,
        Error,
        Question
    }

    public partial class MessageDialog : Window
    {
        public bool Result { get; private set; } = false;

        public MessageDialog(string title, string message, MessageType type = MessageType.Information, bool showCancel = false)
        {
            InitializeComponent();

            TitleText.Text = title;
            MessageText.Text = message;

            switch (type)
            {
                case MessageType.Success:
                    MessageIcon.Kind = PackIconKind.CheckCircle;
                    MessageIcon.Foreground = Brushes.Green;
                    break;
                case MessageType.Warning:
                    MessageIcon.Kind = PackIconKind.Alert;
                    MessageIcon.Foreground = Brushes.Orange;
                    break;
                case MessageType.Error:
                    MessageIcon.Kind = PackIconKind.CloseCircle;
                    MessageIcon.Foreground = Brushes.Red;
                    break;
                case MessageType.Question:
                    MessageIcon.Kind = PackIconKind.HelpCircle;
                    MessageIcon.Foreground = Brushes.DodgerBlue;
                    showCancel = true;
                    OkButton.Content = "ДА";
                    CancelButton.Content = "НЕТ";
                    break;
                default:
                    MessageIcon.Kind = PackIconKind.Information;
                    MessageIcon.Foreground = Brushes.DodgerBlue;
                    break;
            }

            if (showCancel)
            {
                CancelButton.Visibility = Visibility.Visible;
            }

            MouseLeftButtonDown += (s, e) => { if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed) DragMove(); };
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            Result = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Result = false;
            Close();
        }

        public static void ShowInfo(string title, string message, Window? owner = null)
        {
            var dialog = new MessageDialog(title, message, MessageType.Information);
            dialog.Owner = owner ?? Application.Current.MainWindow;
            dialog.ShowDialog();
        }

        public static void ShowSuccess(string title, string message, Window? owner = null)
        {
            var dialog = new MessageDialog(title, message, MessageType.Success);
            dialog.Owner = owner ?? Application.Current.MainWindow;
            dialog.ShowDialog();
        }

        public static void ShowWarning(string title, string message, Window? owner = null)
        {
            var dialog = new MessageDialog(title, message, MessageType.Warning);
            dialog.Owner = owner ?? Application.Current.MainWindow;
            dialog.ShowDialog();
        }

        public static void ShowError(string title, string message, Window? owner = null)
        {
            var dialog = new MessageDialog(title, message, MessageType.Error);
            dialog.Owner = owner ?? Application.Current.MainWindow;
            dialog.ShowDialog();
        }

        public static bool ShowQuestion(string title, string message, Window? owner = null)
        {
            var dialog = new MessageDialog(title, message, MessageType.Question);
            dialog.Owner = owner ?? Application.Current.MainWindow;
            dialog.ShowDialog();
            return dialog.Result;
        }
    }
}
