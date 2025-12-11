using System.IO;
using System.Windows;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace InventoryManagementSystem.Views
{
    public partial class SettingsWindow : Window
    {
        private readonly string _settingsPath;

        public SettingsWindow()
        {
            InitializeComponent();
            _settingsPath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            LoadSettings();
        }

        private void LoadSettings()
        {
            if (File.Exists(_settingsPath))
            {
                var json = File.ReadAllText(_settingsPath);
                var settings = JObject.Parse(json);

                ApiUrlTextBox.Text = settings["SupplierApi"]?["BaseUrl"]?.ToString() ?? "https://localhost:7001";
                LowStockTextBox.Text = settings["InventorySettings"]?["LowStockThreshold"]?.ToString() ?? "10";
                ReorderQtyTextBox.Text = settings["InventorySettings"]?["ReorderQuantity"]?.ToString() ?? "50";
                IntervalTextBox.Text = settings["InventorySettings"]?["CheckIntervalSeconds"]?.ToString() ?? "10";
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var settings = new JObject
                {
                    ["ConnectionStrings"] = new JObject
                    {
                        ["DefaultConnection"] = "Data Source=inventory.db"
                    },
                    ["SupplierApi"] = new JObject
                    {
                        ["BaseUrl"] = ApiUrlTextBox.Text
                    },
                    ["InventorySettings"] = new JObject
                    {
                        ["LowStockThreshold"] = int.TryParse(LowStockTextBox.Text, out var lst) ? lst : 10,
                        ["ReorderQuantity"] = int.TryParse(ReorderQtyTextBox.Text, out var rq) ? rq : 50,
                        ["CheckIntervalSeconds"] = int.TryParse(IntervalTextBox.Text, out var ci) ? ci : 10
                    }
                };

                File.WriteAllText(_settingsPath, settings.ToString(Formatting.Indented));
                MessageDialog.ShowSuccess("Успех", "Настройки сохранены. Перезапустите приложение для применения изменений.", this);
                DialogResult = true;
                Close();
            }
            catch (System.Exception ex)
            {
                MessageDialog.ShowError("Ошибка", $"Ошибка сохранения: {ex.Message}", this);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
