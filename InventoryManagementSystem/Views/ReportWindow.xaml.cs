using System;
using System.Windows;
using Microsoft.Win32;
using InventoryManagementSystem.Services;

namespace InventoryManagementSystem.Views
{
    public partial class ReportWindow : Window
    {
        private readonly ReportService _reportService;
        private ReportData? _currentReport;

        public ReportWindow(ReportService reportService)
        {
            InitializeComponent();
            _reportService = reportService;

            FromDatePicker.SelectedDate = DateTime.Today.AddDays(-30);
            ToDatePicker.SelectedDate = DateTime.Today;
        }

        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            if (FromDatePicker.SelectedDate == null || ToDatePicker.SelectedDate == null)
            {
                MessageDialog.ShowWarning("Ошибка", "Выберите период", this);
                return;
            }

            var from = FromDatePicker.SelectedDate.Value;
            var to = ToDatePicker.SelectedDate.Value;

            if (from > to)
            {
                MessageDialog.ShowWarning("Ошибка", "Дата начала не может быть больше даты окончания", this);
                return;
            }

            try
            {
                _currentReport = _reportService.GenerateReport(from, to);
                DisplayReport(_currentReport);
                ReportPanel.Visibility = Visibility.Visible;
                ExportButton.IsEnabled = true;
            }
            catch (Exception ex)
            {
                MessageDialog.ShowError("Ошибка", $"Ошибка формирования отчёта: {ex.Message}", this);
            }
        }

        private void DisplayReport(ReportData report)
        {
            TotalProductsText.Text = report.TotalProducts.ToString();
            TotalValueText.Text = $"{report.TotalStockValue:N0} ₽";
            TotalIncomeText.Text = $"+{report.TotalIncome}";
            TotalExpenseText.Text = $"-{report.TotalExpense}";
            OrdersCreatedText.Text = report.OrdersCreated.ToString();
            OrdersSentText.Text = report.OrdersSent.ToString();

            TopMovingGrid.ItemsSource = report.TopMovingProducts;
            LowStockGrid.ItemsSource = report.LowStockProducts;
        }

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            if (_currentReport == null) return;

            var dialog = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                FileName = $"Report_{_currentReport.FromDate:yyyyMMdd}_{_currentReport.ToDate:yyyyMMdd}.xlsx"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _reportService.ExportReportToExcel(_currentReport, dialog.FileName);
                    MessageDialog.ShowSuccess("Успех", $"Отчёт сохранён!\n{dialog.FileName}", this);
                }
                catch (Exception ex)
                {
                    MessageDialog.ShowError("Ошибка", $"Ошибка экспорта: {ex.Message}", this);
                }
            }
        }
    }
}
