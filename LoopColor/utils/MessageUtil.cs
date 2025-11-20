using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace LoopColor.utils
{
    internal class MessageUtil
    {
        public static void Success(string message, int durationMs = 2000)
        {
            if (Application.Current.MainWindow is not Window mainWindow) return;

            if (mainWindow.FindName("ToastLayer") is not Canvas toastCanvas)
                return;

            // 清空旧内容
            toastCanvas.Children.Clear();
            toastCanvas.Visibility = Visibility.Visible;

            // 创建控件
            var toast = new ContentControl
            {
                Template = (ControlTemplate)Application.Current.Resources["ToastTemplate"],
                Tag = message,
                Opacity = 0
            };

            toastCanvas.Children.Add(toast);

            // 动画
            DoubleAnimation fadeIn = new()
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(200)
            };

            DoubleAnimation fadeOut = new()
            {
                From = 1,
                To = 0,
                BeginTime = TimeSpan.FromMilliseconds(durationMs),
                Duration = TimeSpan.FromMilliseconds(400)
            };

            Storyboard sb = new();
            sb.Children.Add(fadeIn);
            sb.Children.Add(fadeOut);
            Storyboard.SetTarget(fadeIn, toast);
            Storyboard.SetTargetProperty(fadeIn, new PropertyPath("Opacity"));
            Storyboard.SetTarget(fadeOut, toast);
            Storyboard.SetTargetProperty(fadeOut, new PropertyPath("Opacity"));

            sb.Completed += (_, _) =>
            {
                toastCanvas.Children.Clear();
                toastCanvas.Visibility = Visibility.Collapsed;
            };

            sb.Begin();
        }
    }
}
