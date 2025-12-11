using System.Windows;
using InventoryManagementSystem.Core;

namespace InventoryManagementSystem.Views
{
    public partial class PasswordDialog : Window
    {
        public string NewPassword => NewPasswordBox.Password;

        public PasswordDialog()
        {
            InitializeComponent();
            NewPasswordBox.Focus();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewPasswordBox.Password))
            {
                MessageDialog.ShowWarning("Ошибка", "Введите новый пароль", this);
                return;
            }

            if (NewPasswordBox.Password != ConfirmPasswordBox.Password)
            {
                MessageDialog.ShowWarning("Ошибка", "Пароли не совпадают", this);
                return;
            }

            var validation = PasswordValidator.Validate(NewPasswordBox.Password);
            if (!validation.IsValid)
            {
                MessageDialog.ShowWarning("Некорректный пароль", validation.ErrorMessage, this);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
