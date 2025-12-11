using System.Windows;
using System.Windows.Controls;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Services;

namespace InventoryManagementSystem.Views
{
    public partial class UsersWindow : Window
    {
        private readonly UserService _userService;
        private User? _selectedUser;

        public UsersWindow(UserService userService)
        {
            InitializeComponent();
            _userService = userService;
            LoadUsers();
        }

        private void LoadUsers()
        {
            UsersGrid.ItemsSource = _userService.GetAllUsers();
        }

        private void UsersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedUser = UsersGrid.SelectedItem as User;
            EditButton.IsEnabled = _selectedUser != null;
            PasswordButton.IsEnabled = _selectedUser != null;
            DeleteButton.IsEnabled = _selectedUser != null;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new UserDialog();
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _userService.CreateUser(dialog.Username, dialog.Password, dialog.FullName, dialog.Role);
                    LoadUsers();
                    MessageDialog.ShowSuccess("Успех", "Пользователь создан!", this);
                }
                catch (System.Exception ex)
                {
                    MessageDialog.ShowError("Ошибка", ex.Message, this);
                }
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null) return;

            var dialog = new UserDialog(_selectedUser);
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _userService.UpdateUser(_selectedUser.Id, dialog.FullName, dialog.Role, dialog.IsActive);
                    LoadUsers();
                    MessageDialog.ShowSuccess("Успех", "Пользователь обновлён!", this);
                }
                catch (System.Exception ex)
                {
                    MessageDialog.ShowError("Ошибка", ex.Message, this);
                }
            }
        }

        private void Password_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null) return;

            var dialog = new PasswordDialog();
            dialog.Owner = this;
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _userService.ChangePassword(_selectedUser.Id, dialog.NewPassword);
                    MessageDialog.ShowSuccess("Успех", "Пароль изменён!", this);
                }
                catch (System.Exception ex)
                {
                    MessageDialog.ShowError("Ошибка", ex.Message, this);
                }
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null) return;

            var confirmed = MessageDialog.ShowQuestion("Подтверждение", $"Удалить пользователя «{_selectedUser.Username}»?", this);

            if (confirmed)
            {
                try
                {
                    _userService.DeleteUser(_selectedUser.Id);
                    LoadUsers();
                    MessageDialog.ShowSuccess("Успех", "Пользователь удалён!", this);
                }
                catch (System.Exception ex)
                {
                    MessageDialog.ShowError("Ошибка", ex.Message, this);
                }
            }
        }
    }
}
