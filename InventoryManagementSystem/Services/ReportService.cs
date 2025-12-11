using System;
using System.Collections.Generic;
using System.Linq;
using ClosedXML.Excel;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryManagementSystem.Services
{
    public class ReportData
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int TotalProducts { get; set; }
        public decimal TotalStockValue { get; set; }
        public int TotalIncome { get; set; }
        public int TotalExpense { get; set; }
        public int OrdersCreated { get; set; }
        public int OrdersSent { get; set; }
        public List<ProductReportItem> TopMovingProducts { get; set; } = new();
        public List<ProductReportItem> LowStockProducts { get; set; } = new();
    }

    public class ProductReportItem
    {
        public string Name { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Value { get; set; }
    }

    public class ReportService
    {
        private readonly InventoryContext _context;

        public ReportService(InventoryContext context)
        {
            _context = context;
        }

        public ReportData GenerateReport(DateTime from, DateTime to)
        {
            var toEnd = to.AddDays(1);
            var products = _context.Products.ToList();
            var movements = _context.StockMovements
                .Where(m => m.CreatedAt >= from && m.CreatedAt < toEnd)
                .Include(m => m.Product)
                .ToList();
            var orders = _context.Orders
                .Where(o => o.OrderDate >= from && o.OrderDate < toEnd)
                .ToList();

            var report = new ReportData
            {
                FromDate = from,
                ToDate = to,
                TotalProducts = products.Count,
                TotalStockValue = products.Sum(p => p.Price * p.StockQuantity),
                TotalIncome = movements.Where(m => m.Type == MovementType.Income).Sum(m => m.Quantity),
                TotalExpense = movements.Where(m => m.Type == MovementType.Expense).Sum(m => m.Quantity),
                OrdersCreated = orders.Count,
                OrdersSent = orders.Count(o => o.Status == "Sent" || o.Status == "Отправлен"),
                TopMovingProducts = movements
                    .GroupBy(m => m.Product)
                    .Select(g => new ProductReportItem
                    {
                        Name = g.Key.Name,
                        SKU = g.Key.SKU,
                        Quantity = g.Sum(m => Math.Abs(m.Quantity))
                    })
                    .OrderByDescending(p => p.Quantity)
                    .Take(5)
                    .ToList(),
                LowStockProducts = products
                    .Where(p => p.StockQuantity <= p.LowStockThreshold)
                    .Select(p => new ProductReportItem
                    {
                        Name = p.Name,
                        SKU = p.SKU,
                        Quantity = p.StockQuantity,
                        Value = p.Price * p.StockQuantity
                    })
                    .OrderBy(p => p.Quantity)
                    .ToList()
            };

            return report;
        }

        public void ExportReportToExcel(ReportData report, string filePath)
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.AddWorksheet("Отчёт");

            ws.Cell(1, 1).Value = "ОТЧЁТ ПО СКЛАДУ";
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 16;
            ws.Range(1, 1, 1, 4).Merge();

            ws.Cell(2, 1).Value = $"Период: {report.FromDate:dd.MM.yyyy} - {report.ToDate:dd.MM.yyyy}";
            ws.Range(2, 1, 2, 4).Merge();

            int row = 4;
            ws.Cell(row, 1).Value = "СВОДКА";
            ws.Cell(row, 1).Style.Font.Bold = true;
            row++;

            ws.Cell(row, 1).Value = "Всего товаров:";
            ws.Cell(row, 2).Value = report.TotalProducts;
            row++;

            ws.Cell(row, 1).Value = "Стоимость склада:";
            ws.Cell(row, 2).Value = report.TotalStockValue;
            ws.Cell(row, 2).Style.NumberFormat.Format = "#,##0.00 ₽";
            row++;

            ws.Cell(row, 1).Value = "Приход за период:";
            ws.Cell(row, 2).Value = report.TotalIncome;
            row++;

            ws.Cell(row, 1).Value = "Расход за период:";
            ws.Cell(row, 2).Value = report.TotalExpense;
            row++;

            ws.Cell(row, 1).Value = "Заказов создано:";
            ws.Cell(row, 2).Value = report.OrdersCreated;
            row++;

            ws.Cell(row, 1).Value = "Заказов отправлено:";
            ws.Cell(row, 2).Value = report.OrdersSent;
            row += 2;

            ws.Cell(row, 1).Value = "ТОП-5 ТОВАРОВ ПО ДВИЖЕНИЮ";
            ws.Cell(row, 1).Style.Font.Bold = true;
            row++;

            ws.Cell(row, 1).Value = "SKU";
            ws.Cell(row, 2).Value = "Название";
            ws.Cell(row, 3).Value = "Движение (шт)";
            ws.Range(row, 1, row, 3).Style.Font.Bold = true;
            row++;

            foreach (var item in report.TopMovingProducts)
            {
                ws.Cell(row, 1).Value = item.SKU;
                ws.Cell(row, 2).Value = item.Name;
                ws.Cell(row, 3).Value = item.Quantity;
                row++;
            }
            row++;

            ws.Cell(row, 1).Value = "ТОВАРЫ С НИЗКИМ ОСТАТКОМ";
            ws.Cell(row, 1).Style.Font.Bold = true;
            row++;

            ws.Cell(row, 1).Value = "SKU";
            ws.Cell(row, 2).Value = "Название";
            ws.Cell(row, 3).Value = "Остаток";
            ws.Cell(row, 4).Value = "Стоимость";
            ws.Range(row, 1, row, 4).Style.Font.Bold = true;
            row++;

            foreach (var item in report.LowStockProducts)
            {
                ws.Cell(row, 1).Value = item.SKU;
                ws.Cell(row, 2).Value = item.Name;
                ws.Cell(row, 3).Value = item.Quantity;
                ws.Cell(row, 4).Value = item.Value;
                ws.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00 ₽";
                row++;
            }

            ws.Columns().AdjustToContents();
            workbook.SaveAs(filePath);
        }
    }
}
