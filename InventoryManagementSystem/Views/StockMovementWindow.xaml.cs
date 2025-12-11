using System;
using System.Linq;
using System.Windows;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Services;

namespace InventoryManagementSystem.Views
{
    public partial class StockMovementWindow : Window
    {
        private readonly InventoryContext _context;
        private readonly StockMovementService _movementService;

        public StockMovementWindow(InventoryContext context, StockMovementService movementService)
        {
            InitializeComponent();
            _context = context;
            _movementService = movementService;

            LoadProducts();
            LoadMovements();

            FromDatePicker.SelectedDate = DateTime.Today.AddDays(-7);
            ToDatePicker.SelectedDate = DateTime.Today;
        }

        private void LoadProducts()
        {
            ProductComboBox.ItemsSource = _context.Products.OrderBy(p => p.Name).ToList();
        }

        private void LoadMovements()
        {
            var from = FromDatePicker.SelectedDate;
            var to = ToDatePicker.SelectedDate;
            var productId = (ProductComboBox.SelectedItem as Product)?.Id;

            MovementsGrid.ItemsSource = _movementService.GetMovements(from, to, null);
        }

        private void Income_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                var product = (Product)ProductComboBox.SelectedItem;
                var quantity = int.Parse(QuantityTextBox.Text);
                var reason = ReasonTextBox.Text.Trim();

                _movementService.AddIncome(product.Id, quantity, reason);
                MessageDialog.ShowSuccess("Успех", $"Приход +{quantity} шт. оформлен!", this);
                
                ClearInputs();
                LoadProducts();
                LoadMovements();
            }
            catch (Exception ex)
            {
                MessageDialog.ShowError("Ошибка", ex.Message, this);
            }
        }

        private void Expense_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                var product = (Product)ProductComboBox.SelectedItem;
                var quantity = int.Parse(QuantityTextBox.Text);
                var reason = ReasonTextBox.Text.Trim();

                _movementService.AddExpense(product.Id, quantity, reason);
                MessageDialog.ShowSuccess("Успех", $"Расход -{quantity} шт. оформлен!", this);
                
                ClearInputs();
                LoadProducts();
                LoadMovements();
            }
            catch (Exception ex)
            {
                MessageDialog.ShowError("Ошибка", ex.Message, this);
            }
        }

        private void Filter_Click(object sender, RoutedEventArgs e)
        {
            LoadMovements();
        }

        private bool ValidateInput()
        {
            if (ProductComboBox.SelectedItem == null)
            {
                MessageDialog.ShowWarning("Ошибка", "Выберите товар", this);
                return false;
            }

            if (!int.TryParse(QuantityTextBox.Text, out var qty) || qty <= 0)
            {
                MessageDialog.ShowWarning("Ошибка", "Введите корректное количество (>0)", this);
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            ProductComboBox.SelectedItem = null;
            QuantityTextBox.Text = "";
            ReasonTextBox.Text = "";
        }
    }
}
