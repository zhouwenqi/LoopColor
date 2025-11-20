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
    internal class ColorConverter : IMultiValueConverter
    {
        public object Convert(object[] value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isViewRgb = false;
            if (null == value || value.Length<1)
            {
                return Binding.DoNothing;
            }
            if (value.Length > 1)
            {
                isViewRgb = (bool)value[1];
            }
            if (value[0] is Color color)
            {
                return isViewRgb ? ColorUtil.ColorToRgb(color) : ColorUtil.ColorToHex(color);
            }
            return Binding.DoNothing;
        }

        // #RRGGBB → Color（默认 Alpha 为 255）
        public object[] ConvertBack(object value, Type[] targetType, object parameter, CultureInfo culture)
        {
            object[] array = new object[2];
            array[0] = ColorUtil.HexToColor((String)value);
            array[1] = false;
            return array;
        }
    }
}
