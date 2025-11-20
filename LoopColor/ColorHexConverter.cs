using LoopColor.utils;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace LoopColor
{
    internal class ColorHexConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {         
            if (value is Color color)
            {
                return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
            }
            return Binding.DoNothing;
        }

        // #RRGGBB → Color（默认 Alpha 为 255）
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return ColorUtil.HexToColor((String)value);
        }
    }
}
