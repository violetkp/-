using System;
using System.Drawing;
using System.Windows;
using Hardcodet.Wpf.TaskbarNotification;
using Serilog;

namespace InventoryManagementSystem.Services
{
    public class NotificationService : INotificationService
    {
        private TaskbarIcon? _trayIcon;

        public NotificationService()
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                _trayIcon = new TaskbarIcon
                {
                    Icon = SystemIcons.Application,
                    ToolTipText = "Система управления складом"
                };
            });
        }

        public void ShowOrderNotification(string productName, int quantity)
        {
            ShowBalloon("📦 Заказ создан", $"Заказано {quantity} шт. «{productName}»", BalloonIcon.Info);
            Log.Information($"[Notification] Заказ создан: {quantity} шт. «{productName}»");
        }

        public void ShowSuccessNotification(string title, string message)
        {
            ShowBalloon($"✓ {title}", message, BalloonIcon.Info);
            Log.Information($"[Notification] {title}: {message}");
        }

        public void ShowErrorNotification(string title, string message)
        {
            ShowBalloon($"⚠ {title}", message, BalloonIcon.Warning);
            Log.Warning($"[Notification] {title}: {message}");
        }

        private void ShowBalloon(string title, string message, BalloonIcon icon)
        {
            try
            {
                Application.Current.Dispatcher.Invoke(() =>
                {
                    _trayIcon?.ShowBalloonTip(title, message, icon);
                });
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to show notification");
            }
        }
    }
}
