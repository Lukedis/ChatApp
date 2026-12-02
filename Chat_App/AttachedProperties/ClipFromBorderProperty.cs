
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Chat_App
{
    public class ClipFromBorderProperty : BaseAttachedProperty<ClipFromBorderProperty, bool>
    {

        #region Private Members

        // 注册事件
        private RoutedEventHandler _Border_Loaded;
        private SizeChangedEventHandler _Border_SizeChanged; 

        #endregion

        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            var self = (sender as FrameworkElement);

            if (self.Parent is not Border border)
                return;


            // 设置事件
            _Border_Loaded = (s1, e1) => Border_OnChange(s1, e1, self);
            _Border_SizeChanged = (s1, e1) => Border_OnChange(s1, e1, self);

            if ((bool)e.NewValue)
            {
                border.Loaded += _Border_Loaded; ;
                border.SizeChanged += _Border_SizeChanged;
            }
            else
            {
                border.Loaded -= _Border_Loaded;
                border.SizeChanged -= _Border_SizeChanged;
            }
        }

        private void Border_OnChange(object sender, RoutedEventArgs e, FrameworkElement child)
        {
            var border = (Border)sender;

            if (border.ActualWidth == 0 && border.ActualHeight == 0)
                return;

            var rectangle = new RectangleGeometry();

            rectangle.RadiusX = rectangle.RadiusY 
                = Math.Max(0, 
                border.CornerRadius.TopLeft 
                - (border.BorderThickness.Left * 0.5));

            rectangle.Rect = new Rect(child.RenderSize);

            child.Clip = rectangle;
        }
    }
}
