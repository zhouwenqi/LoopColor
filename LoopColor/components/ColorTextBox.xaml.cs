using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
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
    /// ColorTextBox.xaml 的交互逻辑
    /// </summary>
    public partial class ColorTextBox : UserControl, INotifyPropertyChanged
    {
        public static readonly DependencyProperty PrimaryColorProperty = DependencyProperty.Register("PrimaryColor", typeof(Color), typeof(ColorTextBox), new FrameworkPropertyMetadata(Colors.Black, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnColorChanged));
        public ColorTextBox()
        {
            InitializeComponent();            
        }
        public Color PrimaryColor
        {
            get
            {
                return (Color)GetValue(PrimaryColorProperty);
            }
            set { SetValue(PrimaryColorProperty, value); }
        }
        public byte R
        {
            get => PrimaryColor.R;
            set
            {
                if (PrimaryColor.R != value)
                {
                    PrimaryColor = Color.FromRgb(value, G, B);
                    OnPropertyChanged(nameof(R));
                }
            }
        }

        public byte G
        {
            get => PrimaryColor.G;
            set
            {
                if (PrimaryColor.G != value)
                {
                    PrimaryColor = Color.FromRgb(R, value, B);
                    OnPropertyChanged(nameof(G));
                }
            }
        }

        public byte B
        {
            get => PrimaryColor.B;
            set
            {
                if (PrimaryColor.B != value)
                {
                    PrimaryColor = Color.FromRgb(R, G, value);
                    OnPropertyChanged(nameof(B));
                }
            }
        }

        private static void OnColorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var ctrl = (ColorTextBox)d;
            ctrl.OnPropertyChanged(nameof(R));
            ctrl.OnPropertyChanged(nameof(G));
            ctrl.OnPropertyChanged(nameof(B));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
