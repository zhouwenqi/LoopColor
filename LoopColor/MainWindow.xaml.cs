using ColorMine.ColorSpaces;
using LoopColor.utils;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LoopColor
{

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ColorBean colorBean;
        
        public MainWindow()
        {
            InitializeComponent();
            colorBean = (ColorBean)(Resources["colorBean"]);            
            colorBean.PropertyChanged += ColorBean_PropertyChanged;
            colorBean.PrimaryColor = ColorUtil.HexToColor("#0C6CC9");
        }

        // ColorBean 属性更改事件
        private void ColorBean_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ColorBean.ColorItems) || e.PropertyName == nameof(ColorBean.IsViewRgb))
            {
                // 刷新Tab组件信息
                cssBox.Inlines.Clear();
                tailwindBox.Inlines.Clear();
                for (int i = 0; i < colorBean.ColorItems.Count; i++)
                {
                    var item = colorBean.ColorItems[i];
                    String color = getColorString(item.BackgroundColor);
                    var cssItem = "primary-" + item.Code.ToString() + ": ";
                    cssBox.Inlines.Add(cssItem);
                    cssBox.Inlines.Add(new Span(new Run(color)));

                    tailwindBox.Inlines.Add("'" + item.Code.ToString() + "': ");
                    tailwindBox.Inlines.Add("'" + color + "'");

                    if (i < colorBean.ColorItems.Count - 1)
                    {
                        cssBox.Inlines.Add(new LineBreak());
                        tailwindBox.Inlines.Add(new LineBreak());
                    }
                }

                refreshTabForCssGradient();
                


            }
        }

        private void refreshTabForCssGradient()
        {
            gradientBox.Inlines.Clear();

            Color color1 = ColorUtil.setColorForAlpha(colorBean.PrimaryColor, "R", 0);
            Color color2 = ColorUtil.setColorForAlpha(colorBean.PrimaryColor, "R", 255);
            Color color3 = ColorUtil.setColorForAlpha(colorBean.PrimaryColor, "G", 0);
            Color color4 = ColorUtil.setColorForAlpha(colorBean.PrimaryColor, "G", 255);
            Color color5 = ColorUtil.setColorForAlpha(colorBean.PrimaryColor, "B", 0);
            Color color6 = ColorUtil.setColorForAlpha(colorBean.PrimaryColor, "B", 255);

    

            var s1 = getColorString(colorBean.ColorItems[3].BackgroundColor);
            var s2 = getColorString(colorBean.ColorItems[5].BackgroundColor);
            var s3 = getColorString(colorBean.ColorItems[6].BackgroundColor);
            var s4 = getColorString(colorBean.ColorItems[7].BackgroundColor);
            var s5 = getColorString(colorBean.ColorItems[8].BackgroundColor);
            var s6 = getColorString(colorBean.ColorItems[9].BackgroundColor);

            var c1 = getColorString(color1);
            var c2 = getColorString(color2);
            var c3 = getColorString(color3);
            var c4 = getColorString(color4);
            var c5 = getColorString(color5);
            var c6 = getColorString(color6);


            var lg1 = $"background: linear-gradient( 90deg,{c1},{c2});";
            var lg2 = $"background: linear-gradient( 90deg,{c3},{c4});";
            var lg3 = $"background: linear-gradient( 90deg,{c5},{c6});";
            var lg4 = $"background: linear-gradient( 315deg,{c1},{c2});";
            var lg5 = $"background: linear-gradient( 315eg,{c3},{c4});";
            var lg6 = $"background: linear-gradient( 315eg,{c5},{c6});";
            var lg7 = $"background: linear-gradient( 90deg,{s1},{s2});";
            var lg8 = $"background: linear-gradient( 90deg,{s4},{s6});";

            var rg1 = $"background: radial-gradient(ellipse at 10% 10%,{c1},{c2});";
            var rg2 = $"background: radial-gradient(ellipse at 10% 10%,{c3},{c4});";
            var rg3 = $"background: radial-gradient(ellipse at 10% 10%,{s1},{c3});";
            var rg4 = $"background: radial-gradient(ellipse at 10% 10%,{s2},{s5});";

            gradientBox.Inlines.Add(new Run(lg7));
            gradientBox.Inlines.Add(new LineBreak());
            gradientBox.Inlines.Add(new Run(lg8));
            gradientBox.Inlines.Add(new LineBreak());
            gradientBox.Inlines.Add(new Run(lg1));
            gradientBox.Inlines.Add(new LineBreak());
            gradientBox.Inlines.Add(new Run(lg2));
            gradientBox.Inlines.Add(new LineBreak());
            gradientBox.Inlines.Add(new Run(lg3));
            gradientBox.Inlines.Add(new LineBreak());
            gradientBox.Inlines.Add(new Run(lg4));
            gradientBox.Inlines.Add(new LineBreak());
            gradientBox.Inlines.Add(new Run(lg5));
            gradientBox.Inlines.Add(new LineBreak());
            gradientBox.Inlines.Add(new Run(lg6));
            gradientBox.Inlines.Add(new LineBreak());

            gradientBox.Inlines.Add(new Run(rg1));
            gradientBox.Inlines.Add(new LineBreak());
            gradientBox.Inlines.Add(new Run(rg2));
            gradientBox.Inlines.Add(new LineBreak());
            gradientBox.Inlines.Add(new Run(rg3));
            gradientBox.Inlines.Add(new LineBreak());
            gradientBox.Inlines.Add(new Run(rg4));
        }

        private String getColorString(Color color)
        {
            return colorBean.IsViewRgb ? ColorUtil.ColorToRgb(color) : ColorUtil.ColorToHex(color);
        }

        private void Copy_Click(object sender, RoutedEventArgs e)
        {
            String text = "";
            switch (tabControl.SelectedIndex)
            {
                case 0:
                default:
                    text = getParagraphText(cssBox);
                    break;
                case 1:
                    text = getParagraphText(tailwindBox);
                    break;
                case 2:
                    text = getParagraphText(gradientBox);
                    break;

            }
            if (!String.IsNullOrEmpty(text))
            {
                Clipboard.SetText(text);
                MessageUtil.Success("The style has been copied to the clipboard");
            }
        }

        private String getParagraphText(Paragraph paragraph) {
            String text = new TextRange(paragraph.ContentStart, paragraph.ContentEnd).Text;
            return text;
        }
    }
}