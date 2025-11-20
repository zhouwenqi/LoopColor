using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace LoopColor.utils
{
    internal class ColorUtil
    {
        public static int[] SHADE_CODES = { 50, 100, 200, 300, 400, 500, 600, 700, 800, 900 };
        /// <summary>
        /// 设置颜色指定的某个通道值
        /// </summary>
        /// <param name="color">颜色</param>
        /// <param name="alpha">通道(A,R,G,B)</param>
        /// <param name="value">值(0-255)</param>
        /// <returns>新的颜色值</returns>
        public static Color setColorForAlpha(Color color, string alpha, byte value)
        {
            switch (alpha)
            {
                case "A":
                    return Color.FromArgb(value, color.R, color.G, color.B);                    
                case "R":
                    return Color.FromArgb(color.A, value, color.G, color.B);
                case "G":
                    return Color.FromArgb(color.A, color.R, value, color.B);
                case "B":
                    return Color.FromArgb(color.A, color.R, color.G, value);
                default:
                    break;
            }
            return color;
        }

        /// <summary>
        /// 16进制转颜色对象
        /// </summary>
        /// <param name="hex">颜色16进制(#FF6600)</param>
        /// <returns>颜色对象</returns>
        public static Color HexToColor(string hex)
        {
            if (hex is string s && s.StartsWith("#") && (s.Length == 7 || s.Length == 9))
            {
                try
                {
                    byte r = byte.Parse(s.Substring(1, 2), NumberStyles.HexNumber);
                    byte g = byte.Parse(s.Substring(3, 2), NumberStyles.HexNumber);
                    byte b = byte.Parse(s.Substring(5, 2), NumberStyles.HexNumber);
                    if(s.Length == 9)
                    {
                        byte a = byte.Parse(s.Substring(7, 2), NumberStyles.HexNumber);
                        return Color.FromArgb(a, r, g, b);
                    }
                    return Color.FromRgb(r, g, b); // Alpha = 255
                }
                catch
                {
                    return Colors.Transparent;
                }
            }
            return Colors.Transparent;

        }

        public static ColorShade? GetColorForShadeCode(String key, ObservableCollection<ColorShade> values)
        {
            foreach (ColorShade value in values)
            {
                if (value == null) continue;
                if (value.Code == key)
                {
                    return value;
                }
            }
            return null;
        }

        public static List<ColorShade> initColorShades()
        {
            var list = new List<ColorShade>();
            foreach(int s in SHADE_CODES)
            {
                list.Add(new ColorShade
                {
                    BackgroundColor = Colors.Transparent,
                    FontColor = Colors.Transparent,
                    Code = s.ToString()
                });
            }
            return list;
        }

        public static String ColorToHex(Color color)
        {
            return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        }

        public static String ColorToRgb(Color color)
        {
            return $"rgb({color.R},{color.G},{color.B})";
        }
    }
}
