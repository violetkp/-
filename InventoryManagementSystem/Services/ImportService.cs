using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Data;

namespace InventoryManagementSystem.Services
{
    public class ImportService
    {
        private readonly InventoryContext _context;
        private readonly AuditService _auditService;

        public ImportService(InventoryContext context, AuditService auditService)
        {
            _context = context;
            _auditService = auditService;
        }

        public (int imported, int skipped, List<string> errors) ImportProductsFromExcel(string filePath)
        {
            var errors = new List<string>();
            int imported = 0;
            int skipped = 0;

            using var workbook = new XLWorkbook(filePath);
            var worksheet = workbook.Worksheet(1);

            var rows = worksheet.RowsUsed().Skip(1);

            foreach (var row in rows)
            {
                try
                {
                    var sku = row.Cell(1).GetString().Trim();
                    var name = row.Cell(2).GetString().Trim();
                    var priceStr = row.Cell(3).GetString().Trim();
                    var stockStr = row.Cell(4).GetString().Trim();
                    var thresholdStr = row.Cell(5).GetString().Trim();
                    var categoryName = row.Cell(6).GetString().Trim();

                    if (string.IsNullOrEmpty(sku) || string.IsNullOrEmpty(name))
                    {
                        skipped++;
                        continue;
                    }

                    var existingProduct = _context.Products.FirstOrDefault(p => p.SKU == sku);
                    if (existingProduct != null)
                    {
                        errors.Add($"SKU {sku} уже существует, пропущен");
                        skipped++;
                        continue;
                    }

                    decimal.TryParse(priceStr, out var price);
                    int.TryParse(stockStr, out var stock);
                    int.TryParse(thresholdStr, out var threshold);
                    if (threshold == 0) threshold = 10;

                    int? categoryId = null;
                    if (!string.IsNullOrEmpty(categoryName))
                    {
                        var category = _context.Categories.FirstOrDefault(c => c.Name == categoryName);
                        if (category == null)
                        {
                            category = new Category { Name = categoryName };
                            _context.Categories.Add(category);
                            _context.SaveChanges();
                        }
                        categoryId = category.Id;
                    }

                    var product = new Product
                    {
                        SKU = sku,
                        Name = name,
                        Price = price,
                        StockQuantity = stock,
                        LowStockThreshold = threshold,
                        CategoryId = categoryId
                    };

                    _context.Products.Add(product);
                    imported++;
                }
                catch (Exception ex)
                {
                    errors.Add($"Строка {row.RowNumber()}: {ex.Message}");
                    skipped++;
                }
            }

            _context.SaveChanges();
            _auditService.Log("Import", "Product", null, new { Imported = imported, Skipped = skipped });

            return (imported, skipped, errors);
        }
    }
}
