using ColorMine.ColorSpaces;
using System.Globalization;
using System.Windows.Media;


namespace LoopColor.utils
{    
    internal class TalwindUtil
    {
        // 计算对比度 (WCAG Contrast Ratio)
        private static double CalculateContrastRatio(Rgb color1, Rgb color2)
        {
            double l1 = CalculateRelativeLuminance(color1);
            double l2 = CalculateRelativeLuminance(color2);
            return (Math.Max(l1, l2) + 0.05) / (Math.Min(l1, l2) + 0.05);
        }

        // 计算相对亮度 (WCAG Relative Luminance)
        private static double CalculateRelativeLuminance(Rgb color)
        {
            double r = color.R / 255.0;
            double g = color.G / 255.0;
            double b = color.B / 255.0;

            r = r <= 0.03928 ? r / 12.92 : Math.Pow((r + 0.055) / 1.055, 2.4);
            g = g <= 0.03928 ? g / 12.92 : Math.Pow((g + 0.055) / 1.055, 2.4);
            b = b <= 0.03928 ? b / 12.92 : Math.Pow((b + 0.055) / 1.055, 2.4);

            return 0.2126 * r + 0.7152 * g + 0.0722 * b;
        }
        // 生成前景色
        private static string GenerateForegroundColor(Hsl backgroundHsl)
        {
            // 前景色使用相同的色相
            double hue = backgroundHsl.H;
            double baseSaturation = backgroundHsl.S;
            double baseLightness = backgroundHsl.L;

            // 根据背景明度选择前景明度
            double foregroundLightness = baseLightness > 0.6 ? 0.20 : baseLightness < 0.4 ? 0.90 : 0.30;
            double foregroundSaturation = Math.Min(baseSaturation * 1.2, 1.0); // 略提高饱和度

            var foregroundHsl = new Hsl { H = hue, S = foregroundSaturation, L = foregroundLightness };
            string foregroundHex = foregroundHsl.To<Hex>().ToString();

            // 验证对比度
            double contrastRatio = CalculateContrastRatio(backgroundHsl.To<Rgb>(), foregroundHsl.To<Rgb>());
            if (contrastRatio < 4.5)
            {
                // 调整前景明度
                foregroundLightness = baseLightness > 0.6 ? 0.10 : 0.95; // 更深或更浅
                foregroundHsl.L = foregroundLightness;
                foregroundHex = foregroundHsl.To<Hex>().ToString();
                contrastRatio = CalculateContrastRatio(backgroundHsl.To<Rgb>(), foregroundHsl.To<Rgb>());
            }

            // 如果对比度仍不足，回退到白色或黑色
            if (contrastRatio < 4.5)
            {
                var white = new Hex("#FFFFFF").To<Rgb>();
                var black = new Hex("#000000").To<Rgb>();
                double contrastWithWhite = CalculateContrastRatio(backgroundHsl.To<Rgb>(), white);
                double contrastWithBlack = CalculateContrastRatio(backgroundHsl.To<Rgb>(), black);
                return contrastWithWhite >= contrastWithBlack ? "#FFFFFF" : "#000000";
            }

            return foregroundHex;
        }

        

        // 生成 Tailwind 风格颜色梯度
        public static List<ColorShade> GenerateTailwindColors(Color color)
        {
            var baseColorHex = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
            // 将基色转换为 HSL
            var baseColor = new Hex(baseColorHex).To<Hsl>();
            var colors = new List<ColorShade>();
            int[] shadeNames = ColorUtil.SHADE_CODES;

            // 背景色明度范围（50 最浅，900 最深）
            double[] lightnessStops = { 0.95, 0.89, 0.80, 0.70, 0.60, 0.50, 0.40, 0.30, 0.23, 0.15 };

            // 背景色饱和度调整
            double[] saturationStops = {
                baseColor.S * 0.3,
                baseColor.S * 0.4,
                baseColor.S * 0.5,
                baseColor.S * 0.6,
                baseColor.S * 0.7,
                baseColor.S * 0.8,
                baseColor.S * 0.9,
                baseColor.S * 1.0,
                baseColor.S * 1.0,
                baseColor.S * 0.9
            };

            for (int i = 0; i < shadeNames.Length; i++)
            {

                // 生成背景色
                var backgroundHsl = new Hsl { H = baseColor.H, S = saturationStops[i], L = lightnessStops[i] };
                string backgroundHex = backgroundHsl.To<Hex>().ToString();

                // 生成前景色
                string foregroundHex = GenerateForegroundColor(backgroundHsl);

                var colorShade = new ColorShade
                {
                    Code = shadeNames[i].ToString(),
                    BackgroundColor = ColorUtil.HexToColor(backgroundHex),
                    FontColor = ColorUtil.HexToColor(foregroundHex),
                };
                colors.Add(colorShade);
                Console.WriteLine("ForeColor:" + foregroundHex);
            }

            return colors;
        }

    }
}
