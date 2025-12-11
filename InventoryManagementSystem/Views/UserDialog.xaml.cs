using System;
using System.Text.RegularExpressions;
using System.Windows;
using InventoryManagementSystem.Core;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Views
{
    public partial class UserDialog : Window
    {
        private readonly bool _isEditMode;

        public string Username => UsernameTextBox.Text.Trim();
        public string Password => PasswordBox.Password;
        public string FullName => FullNameTextBox.Text.Trim();
        public UserRole Role => (UserRole)RoleComboBox.SelectedIndex;
        public new bool IsActive => IsActiveCheckBox.IsChecked == true;

        public UserDialog(User? existingUser = null)
        {
            InitializeComponent();

            RoleComboBox.Items.Add("Оператор");
            RoleComboBox.Items.Add("Менеджер");
            RoleComboBox.Items.Add("Администратор");
            RoleComboBox.SelectedIndex = 0;

            _isEditMode = existingUser != null;

            if (_isEditMode)
            {
                TitleText.Text = "Редактирование пользователя";
                UsernameTextBox.Text = existingUser!.Username;
                UsernameTextBox.IsEnabled = false;
                PasswordBox.Visibility = Visibility.Collapsed;
                PasswordHint.Visibility = Visibility.Collapsed;
                FullNameTextBox.Text = existingUser.FullName;
                RoleComboBox.SelectedIndex = (int)existingUser.Role;
                IsActiveCheckBox.IsChecked = existingUser.IsActive;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Username))
            {
                MessageDialog.ShowWarning("Ошибка", "Введите логин", this);
                return;
            }

            if (!Regex.IsMatch(Username, @"^[a-zA-Z][a-zA-Z0-9_]{2,19}$"))
            {
                MessageDialog.ShowWarning("Ошибка", 
                    "Логин должен:\n• Начинаться с латинской буквы\n• Содержать только латинские буквы, цифры и _\n• Быть от 3 до 20 символов", this);
                return;
            }

            if (!_isEditMode)
            {
                var passwordValidation = PasswordValidator.Validate(Password);
                if (!passwordValidation.IsValid)
                {
                    MessageDialog.ShowWarning("Некорректный пароль", passwordValidation.ErrorMessage, this);
                    return;
                }
            }

            if (string.IsNullOrWhiteSpace(FullName))
            {
                MessageDialog.ShowWarning("Ошибка", "Введите полное имя", this);
                return;
            }

            if (FullName.Length < 2 || FullName.Length > 100)
            {
                MessageDialog.ShowWarning("Ошибка", "Имя должно быть от 2 до 100 символов", this);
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
