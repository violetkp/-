using System.Windows;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Views;

namespace InventoryManagementSystem.Views
{
    public partial class ProductDialog : Window
    {
        public Product Product { get; private set; }
        private readonly bool _isEditMode;

        public ProductDialog(Product? existingProduct = null)
        {
            InitializeComponent();
            
            _isEditMode = existingProduct != null;
            
            if (_isEditMode)
            {
                TitleText.Text = "Редактирование товара";
                Product = existingProduct!;
                LoadProductData();
            }
            else
            {
                TitleText.Text = "Новый товар";
                Product = new Product();
            }
        }

        private void LoadProductData()
        {
            SkuTextBox.Text = Product.SKU;
            NameTextBox.Text = Product.Name;
            PriceTextBox.Text = Product.Price.ToString();
            StockTextBox.Text = Product.StockQuantity.ToString();
            ThresholdTextBox.Text = Product.LowStockThreshold.ToString();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SkuTextBox.Text) || string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageDialog.ShowWarning("Ошибка", "SKU и Название обязательны для заполнения.", this);
                return;
            }

            if (!decimal.TryParse(PriceTextBox.Text, out var price) || price < 0)
            {
                MessageDialog.ShowWarning("Ошибка", "Введите корректную цену.", this);
                return;
            }

            if (!int.TryParse(StockTextBox.Text, out var stock) || stock < 0)
            {
                MessageDialog.ShowWarning("Ошибка", "Введите корректное количество.", this);
                return;
            }

            if (!int.TryParse(ThresholdTextBox.Text, out var threshold) || threshold < 0)
            {
                MessageDialog.ShowWarning("Ошибка", "Введите корректный минимальный остаток.", this);
                return;
            }

            Product.SKU = SkuTextBox.Text.Trim();
            Product.Name = NameTextBox.Text.Trim();
            Product.Price = price;
            Product.StockQuantity = stock;
            Product.LowStockThreshold = threshold;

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
