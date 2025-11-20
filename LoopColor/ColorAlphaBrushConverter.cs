using LoopColor.utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace LoopColor
{   
    internal class ColorAlphaBrushConverter: IMultiValueConverter
    {
        public Object Convert(object[] values,Type targetType,object parameter, System.Globalization.CultureInfo culture)
        {
            Color color = (Color)values[0];
            String alpha = (String)values[1];
            var isViewBoxRadius = (bool)values[2];

            BrushType brushType;
            if(!Enum.TryParse((String)parameter, out brushType)){
                brushType = BrushType.LinerVer;
            }
            Color c1 = ColorUtil.setColorForAlpha(color, alpha, 0);
            Color c2 = ColorUtil.setColorForAlpha(color, alpha, 255);
            var so = 0.0;
            var eo = 1.0;
            if (isViewBoxRadius)
            {
                switch (alpha)
                {
                    case "R":
                        so = 0.2;
                        break;
                    case "G":
                        so = 0.1;
                        break;
                    case "B":
                        so = 0.4;
                        break;
                    default:
                        so = 0.0;
                        break;

                }
            }

            if (brushType == BrushType.Raidal)
            {
                RadialGradientBrush radialGradientBrush = new RadialGradientBrush();
                radialGradientBrush.GradientStops.Add(new GradientStop(c2, so));
                radialGradientBrush.GradientStops.Add(new GradientStop(c1, eo));
                radialGradientBrush.GradientOrigin = new System.Windows.Point(0, 0);
                return radialGradientBrush;
            }
            else
            {
                LinearGradientBrush brush = new LinearGradientBrush();
                brush.StartPoint = new System.Windows.Point(0, 0);
                switch (brushType)
                {
                    case BrushType.LinerHor:
                        brush.EndPoint = new System.Windows.Point(0, 1);
                        break;
                    case BrushType.LinerAng:
                        brush.EndPoint = new System.Windows.Point(1, 1);
                        break;
                    case BrushType.LinerVer:
                    default:
                        brush.EndPoint = new System.Windows.Point(1, 0);
                        break;
                }
                brush.GradientStops.Add(new GradientStop(c1, so));
                brush.GradientStops.Add(new GradientStop(c2, eo));
                return brush;
            }
        }

        public Object[] ConvertBack(object value,Type[] targetType,object parameter, System.Globalization.CultureInfo culture)
        {
            String alpha = (String)parameter;
            LinearGradientBrush brush = (LinearGradientBrush)value;
            Color color = brush.GradientStops[0].Color;
            Object[] obj = new Object[brush.GradientStops.Count];
            obj[0] = ColorUtil.setColorForAlpha(color, alpha, 0);
            obj[1] = ColorUtil.setColorForAlpha(color, alpha, 255);
            return obj;
        }
    }
}
