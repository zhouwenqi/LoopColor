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
    internal class ColorShadeToString : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            return $"{values[0]}, {values[1]}, {values[2]}";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            String str = (String)value;
            String[] values = str.Split(',');
            String code = values[0];
            Color bgColor = ColorUtil.HexToColor(values[1]);
            Color fontColor = ColorUtil.HexToColor(values[2]);
            return new object[] {code, bgColor, fontColor};
        }
    }
}
