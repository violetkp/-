using System;
using System.Globalization;
using System.Windows.Data;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Core
{
    [ValueConversion(typeof(string), typeof(string))]
    public class RoleToRussianConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string role)
            {
                return role switch
                {
                    "Operator" => "Оператор",
                    "Manager" => "Менеджер",
                    "Administrator" => "Администратор",
                    _ => role
                };
            }
            if (value is UserRole userRole)
            {
                return userRole switch
                {
                    UserRole.Operator => "Оператор",
                    UserRole.Manager => "Менеджер",
                    UserRole.Administrator => "Администратор",
                    _ => userRole.ToString()
                };
            }
            return value?.ToString() ?? "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    [ValueConversion(typeof(MovementType), typeof(string))]
    public class MovementTypeToRussianConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is MovementType type)
            {
                return type switch
                {
                    MovementType.Income => "Приход",
                    MovementType.Expense => "Расход",
                    MovementType.Adjustment => "Корректировка",
                    _ => type.ToString()
                };
            }
            return value?.ToString() ?? "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    [ValueConversion(typeof(string), typeof(string))]
    public class OrderStatusToRussianConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status switch
                {
                    "Pending" => "Ожидает",
                    "Sent" => "Отправлен",
                    "Delivered" => "Доставлен",
                    "Failed" => "Ошибка",
                    "Ожидает" => "Ожидает",
                    "Отправлен" => "Отправлен",
                    "Доставлен" => "Доставлен",
                    _ => status
                };
            }
            return value?.ToString() ?? "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
