using System;
using System.IO;
using ClosedXML.Excel;
using InventoryManagementSystem.Models;
using System.Collections.Generic;

namespace InventoryManagementSystem.Services
{
    public class ExportService
    {
        public string ExportProductsToExcel(IEnumerable<Product> products, string filePath)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Товары");

            worksheet.Cell(1, 1).Value = "ID";
            worksheet.Cell(1, 2).Value = "SKU";
            worksheet.Cell(1, 3).Value = "Название";
            worksheet.Cell(1, 4).Value = "Цена";
            worksheet.Cell(1, 5).Value = "Остаток";
            worksheet.Cell(1, 6).Value = "Мин. остаток";

            var headerRow = worksheet.Range("A1:F1");
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

            int row = 2;
            foreach (var p in products)
            {
                worksheet.Cell(row, 1).Value = p.Id;
                worksheet.Cell(row, 2).Value = p.SKU;
                worksheet.Cell(row, 3).Value = p.Name;
                worksheet.Cell(row, 4).Value = p.Price;
                worksheet.Cell(row, 5).Value = p.StockQuantity;
                worksheet.Cell(row, 6).Value = p.LowStockThreshold;
                row++;
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(filePath);
            return filePath;
        }

        public string ExportOrdersToExcel(IEnumerable<Order> orders, string filePath)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Заказы");

            worksheet.Cell(1, 1).Value = "ID";
            worksheet.Cell(1, 2).Value = "Товар";
            worksheet.Cell(1, 3).Value = "Количество";
            worksheet.Cell(1, 4).Value = "Дата";
            worksheet.Cell(1, 5).Value = "Статус";

            var headerRow = worksheet.Range("A1:E1");
            headerRow.Style.Font.Bold = true;
            headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

            int row = 2;
            foreach (var o in orders)
            {
                worksheet.Cell(row, 1).Value = o.Id;
                worksheet.Cell(row, 2).Value = o.Product?.Name ?? "N/A";
                worksheet.Cell(row, 3).Value = o.Quantity;
                worksheet.Cell(row, 4).Value = o.OrderDate.ToString("dd.MM.yyyy HH:mm");
                worksheet.Cell(row, 5).Value = o.Status;
                row++;
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(filePath);
            return filePath;
        }
    }
}
