using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace Chat_App
{
    /// <summary>
    ///  带阴影效果的圆形图片控件
    ///  可设置图片、边框颜色、边框厚度以及阴影效果。
    /// </summary>
    public class CircularImage : Control
    {
        #region Constructor
        static CircularImage()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(CircularImage),
                new FrameworkPropertyMetadata(typeof(CircularImage)));
        } 
        #endregion

        #region Source 图片来源
        public ImageSource Source
        {
            get => (ImageSource)GetValue(SourceProperty);
            set => SetValue(SourceProperty, value);
        }

        public static readonly DependencyProperty SourceProperty =
            DependencyProperty.Register(nameof(Source),
                typeof(ImageSource),
                typeof(CircularImage),
                new PropertyMetadata(null));
        #endregion

        #region Stroke 边框颜色
        public Brush Stroke
        {
            get => (Brush)GetValue(StrokeProperty);
            set => SetValue(StrokeProperty, value);
        }

        public static readonly DependencyProperty StrokeProperty =
            DependencyProperty.Register(nameof(Stroke),
                typeof(Brush),
                typeof(CircularImage),
                new PropertyMetadata(Brushes.White));
        #endregion

        #region StrokeThickness 边框厚度
        public double StrokeThickness
        {
            get => (double)GetValue(StrokeThicknessProperty);
            set => SetValue(StrokeThicknessProperty, value);
        }

        public static readonly DependencyProperty StrokeThicknessProperty =
            DependencyProperty.Register(nameof(StrokeThickness),
                typeof(double),
                typeof(CircularImage),
                new PropertyMetadata(2.0));
        #endregion

        #region ShadowColor 阴影颜色
        public Color ShadowColor
        {
            get => (Color)GetValue(ShadowColorProperty);
            set => SetValue(ShadowColorProperty, value);
        }

        public static readonly DependencyProperty ShadowColorProperty =
            DependencyProperty.Register(nameof(ShadowColor),
                typeof(Color),
                typeof(CircularImage),
                new PropertyMetadata(Colors.Black));
        #endregion

        #region ShadowOpacity 阴影透明度
        public double ShadowOpacity
        {
            get => (double)GetValue(ShadowOpacityProperty);
            set => SetValue(ShadowOpacityProperty, value);
        }

        public static readonly DependencyProperty ShadowOpacityProperty =
            DependencyProperty.Register(nameof(ShadowOpacity),
                typeof(double),
                typeof(CircularImage),
                new PropertyMetadata(0.3));
        #endregion

        #region ShadowDepth 阴影模糊度
        public double ShadowDepth
        {
            get => (double)GetValue(ShadowDepthProperty);
            set => SetValue(ShadowDepthProperty, value);
        }

        public static readonly DependencyProperty ShadowDepthProperty =
            DependencyProperty.Register(nameof(ShadowDepth),
                typeof(double),
                typeof(CircularImage),
                new PropertyMetadata(10.0));

        #endregion
    }
}
