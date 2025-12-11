using System.Windows;
using System.Windows.Input;
using InventoryManagementSystem.Services;

namespace InventoryManagementSystem.Views
{
    public partial class LoginWindow : Window
    {
        private readonly AuthService _authService;

        public LoginWindow(AuthService authService)
        {
            InitializeComponent();
            _authService = authService;
            
            UsernameTextBox.Focus();
            
            MouseLeftButtonDown += (s, e) => DragMove();
            
            PasswordBox.KeyDown += (s, e) => { if (e.Key == Key.Enter) Login_Click(s, e); };
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Visibility = Visibility.Hidden;

            var username = UsernameTextBox.Text.Trim();
            var password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Введите логин и пароль");
                return;
            }

            if (_authService.Login(username, password))
            {
                DialogResult = true;
                Close();
            }
            else
            {
                ShowError("Неверный логин или пароль");
                PasswordBox.Clear();
                PasswordBox.Focus();
            }
        }

        private void ShowError(string message)
        {
            ErrorText.Text = message;
            ErrorText.Visibility = Visibility.Visible;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
