using LoopColor.utils;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;


namespace LoopColor
{
    // 渐变笔刷类型
    public enum BrushType
    {
        LinerVer,
        LinerHor,
        LinerAng,
        Raidal,
    }
 
    internal class ColorBean:INotifyPropertyChanged
    {
        private Color _primaryColor;
        private int _shadeCount = 0;
        private bool _isViewBoxRadius = false;
        private bool _isViewRgb = false;
        private ObservableCollection<ColorShade> _colorItems = new ObservableCollection<ColorShade>();
        public event PropertyChangedEventHandler PropertyChanged;

        public ICommand ButtonClickCommand { get; }
        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public ColorBean() {
            _primaryColor = Colors.Green;
            List<ColorShade> list = ColorUtil.initColorShades();
            foreach (var item in list)
            {
                _colorItems.Add(item);
            }
            ButtonClickCommand = new CopyColorCommand(Copy_Click);
        }
        
        public Color PrimaryColor { 
            get { return _primaryColor; }
            set
            {
                _primaryColor = value;
                OnPropertyChanged(nameof(PrimaryColor));                
                OnPropertyChanged(nameof(R));
                OnPropertyChanged(nameof(G));
                OnPropertyChanged(nameof(B));
                totalShades();
            }
        }
        public byte R
        {
            get { return _primaryColor.R; }
            set
            {
                _primaryColor.R = value;
                PrimaryColor = Color.FromArgb(_primaryColor.A, value, _primaryColor.G, _primaryColor.B);
            }
        }
        public byte G
        {
            get
            {
                return _primaryColor.G;
            }
            set
            {
                _primaryColor.G = value;
                PrimaryColor = Color.FromArgb(_primaryColor.A,_primaryColor.R, value, _primaryColor.B);
            }
        }
        public byte B
        {
            get { return _primaryColor.B; }
            set
            {
                _primaryColor.B = value;
                PrimaryColor = Color.FromArgb(_primaryColor.A, _primaryColor.R, _primaryColor.G, value);
            }
        }

        public Boolean IsViewBoxRadius
        {
            get { return _isViewBoxRadius; }
            set
            {
                _isViewBoxRadius = value;
                OnPropertyChanged(nameof(IsViewBoxRadius));
            }
        }

        public Boolean IsViewRgb
        {
            get { return _isViewRgb; }
            set
            {
                _isViewRgb = value;
                OnPropertyChanged(nameof(IsViewRgb));
            }
        }

        public int ShadeCount
        {
            get
            {
                return _colorItems.Count;
            }
        }
        
        public ObservableCollection<ColorShade> ColorItems
        {
            get
            {
                return _colorItems;
            }
        }

        public void addShadeCount()
        {
            _shadeCount++;

        }

        public void totalShades()
        {
            List<ColorShade> colors = TalwindUtil.GenerateTailwindColors(_primaryColor);
            //_colorItems.Clear();
            //foreach (ColorShade color in colors)
            //{
            //    _colorItems.Add(color);
            //}
            for (int i = 0; i < colors.Count; i++)
            {
                _colorItems[i] = colors[i];
            }
            OnPropertyChanged(nameof(ColorItems));

        }


        public void Copy_Click(object? sender)
        {
            if(null == sender) return;
            Button button = (Button)sender; 
            if(null == button) return;
            String text = button.ToolTip?.ToString();
            if (String.IsNullOrEmpty(text))
            {
                Border border = ElementUtil.FindVisualChild<Border>(button);
                if(border != null)
                {
                    text = border.ToolTip?.ToString();
                }
            }
            if (!String.IsNullOrEmpty(text))
            {
                Clipboard.Clear();
                Clipboard.SetText(text);
            }
            MessageUtil.Success(text);
        }
    }

    public class ColorShade
    {
        private String _code = "";
        private Color _bgColor;
        private Color _fontColor;
        public String Code
        {
            set
            {
                _code = value;
            }
            get
            {
                return _code;
            }
        }
        public ColorShade() { }
        public ColorShade(String _code,Color _bgColor, Color _fontColor)
        {
            this._code = _code;
            this._bgColor = _bgColor;
            this._fontColor = _fontColor;
        }
       

        public Color BackgroundColor
        {
            get { return _bgColor; }
            set { _bgColor = value; }
        }
        public Color FontColor
        {
            get { return _fontColor; }
            set { _fontColor = value; }
        }

       
    }


    internal class ColorHSL
    {
        public double Hue { get; set; } // 0-360
        public double Saturation { get; set; } // 0-1
        public double Lightness { get; set; } // 0-1
    }
}
