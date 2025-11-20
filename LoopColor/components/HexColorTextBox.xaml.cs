using LoopColor.utils;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LoopColor.components
{
    /// <summary>
    /// HexColorTextBox.xaml 的交互逻辑
    /// </summary>
    public partial class HexColorTextBox : UserControl
    {
        public static readonly DependencyProperty ColorProperty =
        DependencyProperty.Register(nameof(Color), typeof(Color), typeof(HexColorTextBox),
            new FrameworkPropertyMetadata(Colors.Transparent, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnColorChanged));

       
        public Color Color
        {
            get => (Color)GetValue(ColorProperty);
            set => SetValue(ColorProperty, value);
        }

        private static void OnColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is HexColorTextBox control)
            {
                control.lastValidText = ColorUtil.ColorToHex(control.Color);
                control.HexBox.Text = control.lastValidText;
            }
        }

        public HexColorTextBox()
        {
            InitializeComponent();
            IsReadonly = true;
            lastValidText = ColorUtil.ColorToHex(Color);
            HexBox.Text = lastValidText;
        }

        public bool IsReadonly
        {
            get => (bool)GetValue(IsReadonlyProperty);
            set => SetValue(IsReadonlyProperty, value);
        }

        public static readonly DependencyProperty IsReadonlyProperty =
            DependencyProperty.Register(nameof(IsReadonly), typeof(bool), typeof(HexColorTextBox),
                new PropertyMetadata(true));

        private string lastValidText;

        private void HexBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            IsReadonly = false;
            HexBox.Focus();
            HexBox.SelectAll();
            
        }

        private void HexBox_LostFocus(object sender, RoutedEventArgs e)
        {
            TryUpdateColor();
            IsReadonly = true;
        }

        private void HexBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                TryUpdateColor();
                IsReadonly = true;
                this.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                e.Handled = true;
            }
        }

        private void TryUpdateColor()
        {
            string input = HexBox.Text.Trim();

            if (Regex.IsMatch(input, @"^#(?:[0-9a-fA-F]{6}|[0-9a-fA-F]{8})$"))
            {
                try
                {
                    var converter = new ColorHexConverter();
                    var color = ColorUtil.HexToColor(input);
                    Color = color;
                    lastValidText = input;
                    BindingExpression binding = HexBox.GetBindingExpression(TextBox.TextProperty);
                    binding?.UpdateSource();
                    return;
                }
                catch { }
            }

            // revert if invalid
            HexBox.Text = lastValidText;
        }

    }

}
