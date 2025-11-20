using LoopColor.utils;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace LoopColor
{
    internal class GradientBrushToStringConverter: IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            BrushType brushType;
            if (!Enum.TryParse((String)parameter, out brushType))
            {
                brushType = BrushType.LinerVer;
            }
            var gradients = GetCurrentGradientStop(brushType, values);
            var color1 = gradients[0].Color;
            var color2 = gradients[1].Color;

            bool isViewRgb = false;
            if(values.Length > 1)
            {
                isViewRgb = (bool)values[1];
            }

            var c1 = isViewRgb ? ColorUtil.ColorToRgb(color1) : ColorUtil.ColorToHex(color1);
            var c2 = isViewRgb ? ColorUtil.ColorToRgb(color2) : ColorUtil.ColorToHex(color2);

            return $"{c1},{c2}";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            var color = (String)value;
            var colors = color.Split(',');
            GradientStop g1 = new GradientStop();
            g1.Color = ColorUtil.HexToColor(colors[0]);
            g1.Offset = 0;
            GradientStop g2 = new GradientStop();
            g2.Color = ColorUtil.HexToColor(colors[1]);
            g2.Offset = 1;

            return new GradientStop[] { g1, g2 };
        }

        public GradientStopCollection  GetCurrentGradientStop(BrushType brushType, object[] values)
        {
            if(brushType == BrushType.Raidal)
            {
                RadialGradientBrush raidal = (RadialGradientBrush)values[0];                
                return raidal.GradientStops;
            }
            else
            {
                LinearGradientBrush linear = (LinearGradientBrush)values[0];
                return linear.GradientStops;
            }
        }
    }
}
