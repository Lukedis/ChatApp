using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Chat_App
{
    [ValueConversion(typeof(string), typeof(Thickness))]
    public class GridChildMarginProperty : BaseAttachedProperty<GridChildMarginProperty, string>
    {
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            // 获取网格
            var grid = (sender as Panel);

            if (grid == null) return;

            // 网格加载完成后
            grid.Loaded += (sender, ee) =>
            {
                foreach (var child in grid.Children)
                {
                    // 设置网格子项的边距
                    (child as FrameworkElement).Margin = (Thickness)new ThicknessConverter().ConvertFromString(e.NewValue as string);
                }
            };
        }
    }
}
