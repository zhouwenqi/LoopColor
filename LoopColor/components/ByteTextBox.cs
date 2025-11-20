using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace LoopColor.components
{
    public class ByteTextBox : TextBox
    {
        private static readonly Regex _regex = new(@"^\d{0,3}$"); // 最多三位数字

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            nameof(Value),
            typeof(int),
            typeof(ByteTextBox),
            new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged)
        );

        public int Value
        {
            get => (int)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var box = (ByteTextBox)d;
            int val = (int)e.NewValue;
            val = Math.Clamp(val, 0, 255);
            if (int.TryParse(box.Text, out int current) && current == val)
                return;

            box.Text = val.ToString();
        }

        public ByteTextBox()
        {
            this.PreviewTextInput += OnPreviewTextInput;
            this.LostFocus += OnLostFocus;
            this.PreviewKeyDown += OnPreviewKeyDown;
            this.TextChanged += OnTextChanged;
            DataObject.AddPastingHandler(this, OnPaste);
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(this.Text, out int val) && val >= 0 && val <= 255)
            {
                this.Value = val; // 更新绑定源
            }
        }

        private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            string proposedText = GetProposedText(e.Text);
            e.Handled = !IsValid(proposedText);
        }

        private void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                this.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                e.Handled = true;
            }
        }

        private void OnPaste(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(DataFormats.Text))
            {
                var pastedText = (string)e.DataObject.GetData(DataFormats.Text);
                string proposedText = GetProposedText(pastedText);
                if (!IsValid(proposedText))
                {
                    e.CancelCommand();
                }
            }
            else
            {
                e.CancelCommand();
            }
        }

        private void OnLostFocus(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(this.Text, out int value) || value < 0 || value > 255)
            {
                this.Text = Value.ToString(); // 用当前绑定值回填
            }
            else
            {
                this.Value = value; // 修正并更新绑定值
                this.Text = value.ToString();
            }
        }

        private string GetProposedText(string input)
        {
            var selectionStart = this.SelectionStart;
            var selectionLength = this.SelectionLength;
            var currentText = this.Text ?? string.Empty;

            string newText = currentText.Remove(selectionStart, selectionLength);
            newText = newText.Insert(selectionStart, input);
            return newText;
        }

        private bool IsValid(string text)
        {
            if (!_regex.IsMatch(text)) return false;
            return int.TryParse(text, out int val) && val >= 0 && val <= 255;
        }
    }

}
