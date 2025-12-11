using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using InventoryManagementSystem.Core;
using InventoryManagementSystem.Data;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Services;
using InventoryManagementSystem.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using LiveCharts;
using LiveCharts.Wpf;

namespace InventoryManagementSystem.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private readonly IInventoryService _inventoryService;
        private readonly InventoryContext _context;
        private readonly ExportService _exportService;
        private readonly AuthService _authService;
        private readonly AuditService _auditService;
        private readonly ImportService _importService;
        private readonly UserService _userService;
        private readonly StockMovementService _stockMovementService;
        private readonly ReportService _reportService;
        private readonly System.Windows.Threading.DispatcherTimer _timer;

        public SeriesCollection StockSeries { get; set; }
        public SeriesCollection StockBarSeries { get; set; }
        public string[] StockLabels { get; set; } = Array.Empty<string>();
        public Func<double, string> IntFormatter { get; set; } = value => value.ToString("N0");

        private decimal _totalStockValue;
        public decimal TotalStockValue
        {
            get => _totalStockValue;
            set => SetProperty(ref _totalStockValue, value);
        }

        private int _lowStockCount;
        public int LowStockCount
        {
            get => _lowStockCount;
            set => SetProperty(ref _lowStockCount, value);
        }

        private int _todayOrdersCount;
        public int TodayOrdersCount
        {
            get => _todayOrdersCount;
            set => SetProperty(ref _todayOrdersCount, value);
        }

        public string CurrentUserName => _authService.CurrentUser?.FullName ?? "";
        public string CurrentUserRole => _authService.CurrentUser?.Role.ToString() ?? "";

        public bool CanAdd => _authService.CanAddProduct;
        public bool CanEdit => _authService.CanEditProduct;
        public bool CanDelete => _authService.CanDeleteProduct;
        public bool CanSettings => _authService.CanAccessSettings;
        public bool CanImportExport => _authService.CanImport;

        private ObservableCollection<Product> _products;
        public ObservableCollection<Product> Products
        {
            get => _products;
            set => SetProperty(ref _products, value);
        }

        private ObservableCollection<Order> _orders;
        public ObservableCollection<Order> Orders
        {
            get => _orders;
            set => SetProperty(ref _orders, value);
        }

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    FilterProducts();
                }
            }
        }

        private ObservableCollection<Product> _allProducts = new();

        private string _lastCheckTime = "Никогда";
        public string LastCheckTime
        {
            get => _lastCheckTime;
            set => SetProperty(ref _lastCheckTime, value);
        }

        private int _totalProducts;
        public int TotalProducts
        {
            get => _totalProducts;
            set => SetProperty(ref _totalProducts, value);
        }

        private int _pendingOrders;
        public int PendingOrders
        {
            get => _pendingOrders;
            set => SetProperty(ref _pendingOrders, value);
        }

        private Product? _selectedProduct;
        public Product? SelectedProduct
        {
            get => _selectedProduct;
            set => SetProperty(ref _selectedProduct, value);
        }

        private Order? _selectedOrder;
        public Order? SelectedOrder
        {
            get => _selectedOrder;
            set => SetProperty(ref _selectedOrder, value);
        }

        public ICommand CheckStockCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand ExportProductsCommand { get; }
        public ICommand ExportOrdersCommand { get; }
        public ICommand OpenSettingsCommand { get; }
        public ICommand AddProductCommand { get; }
        public ICommand EditProductCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand ImportProductsCommand { get; }
        public ICommand OpenAuditLogCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand OpenUsersCommand { get; }
        public ICommand OpenMovementsCommand { get; }
        public ICommand OpenReportsCommand { get; }
        public ICommand DeleteOrderCommand { get; }

        public MainViewModel(IInventoryService inventoryService, InventoryContext context, ExportService exportService, AuthService authService, AuditService auditService, ImportService importService, UserService userService, StockMovementService stockMovementService, ReportService reportService)
        {
            _inventoryService = inventoryService;
            _context = context;
            _exportService = exportService;
            _authService = authService;
            _auditService = auditService;
            _importService = importService;
            _userService = userService;
            _stockMovementService = stockMovementService;
            _reportService = reportService;
            _products = new ObservableCollection<Product>();
            _orders = new ObservableCollection<Order>();

            _timer = new System.Windows.Threading.DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(5);
            _timer.Tick += async (s, e) => await LoadDataAsync(true);
            _timer.Start();

            StockSeries = new SeriesCollection();
            StockBarSeries = new SeriesCollection();

            CheckStockCommand = new RelayCommand(async _ => await CheckStockAsync(), _ => _authService.CanManualOrder);
            RefreshCommand = new RelayCommand(async _ => await LoadDataAsync());
            ExportProductsCommand = new RelayCommand(_ => ExportProducts(), _ => _authService.CanExport);
            ExportOrdersCommand = new RelayCommand(_ => ExportOrders(), _ => _authService.CanExport);
            OpenSettingsCommand = new RelayCommand(_ => OpenSettings(), _ => _authService.CanAccessSettings);
            AddProductCommand = new RelayCommand(_ => AddProduct(), _ => _authService.CanAddProduct);
            EditProductCommand = new RelayCommand(_ => EditProduct(), _ => SelectedProduct != null && _authService.CanEditProduct);
            DeleteProductCommand = new RelayCommand(async _ => await DeleteProductAsync(), _ => SelectedProduct != null && _authService.CanDeleteProduct);
            ImportProductsCommand = new RelayCommand(_ => ImportProducts(), _ => _authService.CanImport);
            OpenAuditLogCommand = new RelayCommand(_ => OpenAuditLog(), _ => _authService.CanAccessSettings);
            LogoutCommand = new RelayCommand(_ => Logout());
            OpenUsersCommand = new RelayCommand(_ => OpenUsers(), _ => _authService.CanManageUsers);
            OpenMovementsCommand = new RelayCommand(_ => OpenMovements(), _ => _authService.CanChangeStock);
            OpenReportsCommand = new RelayCommand(_ => OpenReports(), _ => _authService.CanExport);
            DeleteOrderCommand = new RelayCommand(async _ => await DeleteOrderAsync(), _ => SelectedOrder != null && _authService.CanDeleteProduct);
        }

        public async Task LoadDataAsync(bool isSilent = false)
        {
            if (IsBusy && !isSilent) return;
            if (!isSilent) IsBusy = true;
            try
            {
                var productsList = await _context.Products.AsNoTracking().Include(p => p.Category).ToListAsync();
                
                if (isSilent && Products != null && Products.Count == productsList.Count)
                {
                    foreach (var p in productsList)
                    {
                        var existing = Products.FirstOrDefault(x => x.Id == p.Id);
                        if (existing != null && existing.StockQuantity != p.StockQuantity)
                        {
                            existing.StockQuantity = p.StockQuantity;
                        }
                    }
                }
                else
                {
                    _allProducts = new ObservableCollection<Product>(productsList);
                    
                    var selectedId = SelectedProduct?.Id;
                    Products = new ObservableCollection<Product>(productsList);
                    if (selectedId.HasValue)
                    {
                        SelectedProduct = Products.FirstOrDefault(p => p.Id == selectedId.Value);
                    }
                    TotalProducts = productsList.Count;
                }

                TotalStockValue = productsList.Sum(p => p.Price * p.StockQuantity);
                LowStockCount = productsList.Count(p => p.StockQuantity <= p.LowStockThreshold);

                if (!isSilent)
                {
                    var top5 = productsList.OrderByDescending(p => p.StockQuantity).Take(5).ToList();
                    StockLabels = top5.Select(p => p.Name.Length > 15 ? p.Name.Substring(0, 12) + "..." : p.Name).ToArray();
                    OnPropertyChanged(nameof(StockLabels));
                    
                    StockBarSeries.Clear();
                    StockBarSeries.Add(new RowSeries
                    {
                        Title = "Количество",
                        Values = new ChartValues<int>(top5.Select(p => p.StockQuantity)),
                        DataLabels = true,
                        LabelPoint = point => point.X.ToString("N0")
                    });
                }

                var ordersList = await _context.Orders.AsNoTracking()
                    .Include(o => o.Product)
                    .OrderByDescending(o => o.OrderDate)
                    .ToListAsync();

                if (isSilent && Orders != null && Orders.Count == ordersList.Count)
                {
                    foreach (var o in ordersList)
                    {
                        var existing = Orders.FirstOrDefault(x => x.Id == o.Id);
                        if (existing != null)
                        {
                            if (existing.Status != o.Status) existing.Status = o.Status;
                            if (existing.ShippedDate != o.ShippedDate) existing.ShippedDate = o.ShippedDate;
                        }
                    }
                }
                else
                {
                    Orders = new ObservableCollection<Order>(ordersList);
                }
                
                PendingOrders = ordersList.Count(o => o.Status == "Pending" || o.Status == "Ожидает" || o.Status == "Предзаказ");
                TodayOrdersCount = ordersList.Count(o => o.OrderDate.Date == DateTime.Today);
            }
            catch (Exception ex)
            {
                if (!isSilent)
                    MessageDialog.ShowError("Ошибка", $"Ошибка загрузки данных: {ex.Message}");
            }
            finally
            {
                if (!isSilent) IsBusy = false;
            }
        }

        private async Task CheckStockAsync()
        {
            IsBusy = true;
            try
            {
                await _inventoryService.CheckAndReorderStockAsync();
                LastCheckTime = DateTime.Now.ToString("HH:mm:ss");
                await LoadDataAsync(); // Refresh UI after ordering
                
                var pendingCount = Orders.Count(o => o.Status == "Pending" || o.Status == "Ожидает");
                var sentCount = Orders.Count(o => o.Status == "Sent" || o.Status == "Отправлен");
                
                var dialog = new Views.OrderCheckResultDialog(pendingCount, sentCount, _inventoryService.LastApiStatus);
                dialog.Owner = Application.Current.MainWindow;
                dialog.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageDialog.ShowError("Ошибка", $"Ошибка проверки: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ExportProducts()
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                FileName = $"Products_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _exportService.ExportProductsToExcel(Products, dialog.FileName);
                    MessageDialog.ShowSuccess("Успех", $"Экспорт завершен!\n{dialog.FileName}");
                }
                catch (Exception ex)
                {
                    MessageDialog.ShowError("Ошибка", $"Ошибка экспорта: {ex.Message}");
                }
            }
        }

        private void ExportOrders()
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                FileName = $"Orders_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _exportService.ExportOrdersToExcel(Orders, dialog.FileName);
                    MessageDialog.ShowSuccess("Успех", $"Экспорт завершен!\n{dialog.FileName}");
                }
                catch (Exception ex)
                {
                    MessageDialog.ShowError("Ошибка", $"Ошибка экспорта: {ex.Message}");
                }
            }
        }

        private void OpenSettings()
        {
            var settingsWindow = new SettingsWindow();
            settingsWindow.Owner = Application.Current.MainWindow;
            settingsWindow.ShowDialog();
        }

        private void FilterProducts()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                Products = new ObservableCollection<Product>(_allProducts);
            }
            else
            {
                var filtered = _allProducts.Where(p =>
                    p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    p.SKU.Contains(SearchText, StringComparison.OrdinalIgnoreCase)).ToList();
                Products = new ObservableCollection<Product>(filtered);
            }
        }

        private async void AddProduct()
        {
            _timer.Stop();
            try
            {
                var dialog = new ProductDialog();
                dialog.Owner = Application.Current.MainWindow;
                
                if (dialog.ShowDialog() == true)
                {
                    _context.Products.Add(dialog.Product);
                    await _context.SaveChangesAsync();
                    _auditService.Log("Create", "Product", dialog.Product.Id, new { dialog.Product.Name, dialog.Product.SKU });
                    await LoadDataAsync();
                }
            }
            finally
            {
                _timer.Start();
            }
        }

        private async void EditProduct()
        {
            if (SelectedProduct == null) return;

            _timer.Stop();
            try
            {
                var productToEdit = await _context.Products.FindAsync(SelectedProduct.Id);
                if (productToEdit == null)
                {
                    MessageDialog.ShowError("Ошибка", "Товар не найден в базе данных");
                    return;
                }

                var dialog = new ProductDialog(productToEdit);
                dialog.Owner = Application.Current.MainWindow;
                
                if (dialog.ShowDialog() == true)
                {
                    await _context.SaveChangesAsync();
                    _auditService.Log("Update", "Product", productToEdit.Id, new { productToEdit.Name, productToEdit.SKU });
                    await LoadDataAsync();
                }
                else
                {
                    await _context.Entry(productToEdit).ReloadAsync();
                    await LoadDataAsync(true);
                }
            }
            finally
            {
                _timer.Start();
            }
        }

        private async Task DeleteProductAsync()
        {
            if (SelectedProduct == null) return;

            var hasOrders = await _context.Orders.AnyAsync(o => o.ProductId == SelectedProduct.Id);
            if (hasOrders)
            {
                MessageDialog.ShowWarning("Невозможно удалить", 
                    $"Товар «{SelectedProduct.Name}» нельзя удалить, так как для него есть заказы.\n\nСначала удалите связанные заказы.");
                return;
            }

            var hasMovements = await _context.StockMovements.AnyAsync(m => m.ProductId == SelectedProduct.Id);
            if (hasMovements)
            {
                MessageDialog.ShowWarning("Невозможно удалить", 
                    $"Товар «{SelectedProduct.Name}» нельзя удалить, так как для него есть история движений.");
                return;
            }

            var confirmed = MessageDialog.ShowQuestion("Подтверждение", $"Удалить товар «{SelectedProduct.Name}»?");

            if (confirmed)
            {
                _timer.Stop();
                try
                {
                    var deletedName = SelectedProduct.Name;
                    var deletedId = SelectedProduct.Id;
                    
                    var productToDelete = await _context.Products.FindAsync(deletedId);
                    if (productToDelete != null)
                    {
                        _context.Products.Remove(productToDelete);
                        await _context.SaveChangesAsync();
                        _auditService.Log("Delete", "Product", deletedId, new { Name = deletedName });
                        MessageDialog.ShowSuccess("Успех", $"Товар «{deletedName}» удалён.");
                    }
                    
                    SelectedProduct = null;
                    await LoadDataAsync();
                }
                catch (DbUpdateException ex)
                {
                    MessageDialog.ShowError("Ошибка удаления", $"Не удалось удалить товар: {ex.InnerException?.Message ?? ex.Message}");
                }
                finally
                {
                    _timer.Start();
                }
            }
        }

        private async Task DeleteOrderAsync()
        {
            if (SelectedOrder == null) return;

            var orderInfo = $"Заказ №{SelectedOrder.Id}";
            if (SelectedOrder.Product != null)
            {
                orderInfo += $" ({SelectedOrder.Product.Name}, {SelectedOrder.Quantity} шт.)";
            }

            var confirmed = MessageDialog.ShowQuestion("Удаление заказа", $"Удалить {orderInfo}?");

            if (confirmed)
            {
                _timer.Stop();
                try
                {
                    var orderId = SelectedOrder.Id;
                    
                    var orderToDelete = await _context.Orders.FindAsync(orderId);
                    if (orderToDelete != null)
                    {
                        _context.Orders.Remove(orderToDelete);
                        await _context.SaveChangesAsync();
                        _auditService.Log("Delete", "Order", orderId, new { ProductId = orderToDelete.ProductId, Quantity = orderToDelete.Quantity });
                        MessageDialog.ShowSuccess("Успех", $"{orderInfo} удалён.");
                    }
                    
                    SelectedOrder = null;
                    await LoadDataAsync();
                }
                catch (DbUpdateException ex)
                {
                    MessageDialog.ShowError("Ошибка удаления", $"Не удалось удалить заказ: {ex.InnerException?.Message ?? ex.Message}");
                }
                finally
                {
                    _timer.Start();
                }
            }
        }

        private async void ImportProducts()
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                Title = "Выберите файл для импорта"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    var (imported, skipped, errors) = _importService.ImportProductsFromExcel(dialog.FileName);
                    
                    var message = $"Импорт завершен!\n\nИмпортировано: {imported}\nПропущено: {skipped}";
                    if (errors.Any())
                    {
                        message += $"\n\nОшибки:\n" + string.Join("\n", errors.Take(5));
                        if (errors.Count > 5)
                            message += $"\n... и ещё {errors.Count - 5} ошибок";
                    }
                    
                    MessageDialog.ShowInfo("Импорт", message);
                    await LoadDataAsync();
                }
                catch (Exception ex)
                {
                    MessageDialog.ShowError("Ошибка", $"Ошибка импорта: {ex.Message}");
                }
            }
        }

        private void OpenAuditLog()
        {
            var auditWindow = new AuditLogWindow(_context);
            auditWindow.Owner = Application.Current.MainWindow;
            auditWindow.ShowDialog();
        }

        private void Logout()
        {
            _authService.Logout();
            Application.Current.Shutdown();
        }

        private void OpenUsers()
        {
            var usersWindow = new UsersWindow(_userService);
            usersWindow.Owner = Application.Current.MainWindow;
            usersWindow.ShowDialog();
        }

        private async void OpenMovements()
        {
            var movementsWindow = new StockMovementWindow(_context, _stockMovementService);
            movementsWindow.Owner = Application.Current.MainWindow;
            if (movementsWindow.ShowDialog() == true || true)
            {
                await LoadDataAsync();
            }
        }

        private void OpenReports()
        {
            var reportsWindow = new ReportWindow(_reportService);
            reportsWindow.Owner = Application.Current.MainWindow;
            reportsWindow.ShowDialog();
        }
    }
}
