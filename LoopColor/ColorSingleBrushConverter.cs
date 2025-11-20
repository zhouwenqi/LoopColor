using LoopColor.utils;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace LoopColor
{
    [ValueConversion(typeof(Object),typeof(LinearGradientBrush))]
    internal class ColorSingleBrushConverter: IMultiValueConverter
    {
        public Object Convert(object[] values,Type targetType,object parameter, System.Globalization.CultureInfo culture)
        {
            if(null == values || values.Length < 3)
            {
                return Binding.DoNothing;
            }
            var colorShades = (ObservableCollection <ColorShade>)values[0];
            var spets = (String)values[1];
            var isViewBoxRadius = (bool)values[2];
            String[] spetArr = spets.Split(',');
            if(spetArr.Length < 2 || colorShades.Count < 2)
            {
                return Binding.DoNothing;
            }

            BrushType brushType;
            if(!Enum.TryParse((String)parameter, out brushType)){
                brushType = BrushType.LinerVer;
            }
            Color c1 = ColorUtil.GetColorForShadeCode(spetArr[0], colorShades)!.BackgroundColor;
            Color c2 = ColorUtil.GetColorForShadeCode(spetArr[1], colorShades)!.BackgroundColor;



            var so = isViewBoxRadius ? 0.2 : 0;
            var eo = isViewBoxRadius ? 0.8 : 1;

            if (brushType == BrushType.Raidal)
            {
                RadialGradientBrush radialGradientBrush = new RadialGradientBrush();
                radialGradientBrush.GradientStops.Add(new GradientStop(c1, so));
                radialGradientBrush.GradientStops.Add(new GradientStop(c2, eo));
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
            Object[] obj = new Object[brush.GradientStops.Count];
            obj[0] = brush.GradientStops[0].Color;
            obj[1] = brush.GradientStops[1].Color;
            return obj;
        }
    }
}
