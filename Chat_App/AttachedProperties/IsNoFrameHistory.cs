
using System.Windows;
using System.Windows.Controls;

namespace Chat_App
{
    /// <summary>
    /// 是否无框架历史记录
    /// 目的:按Alt+->时不会返回上一个页面
    /// </summary>
    public class IsNoFrameHistory : BaseAttachedProperty<IsNoFrameHistory, bool>
    {
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            // 获取框架
            var frame = (sender as Frame);

            if (frame != null)
            {
                // 消除导航的可见性
                frame.NavigationUIVisibility = System.Windows.Navigation.NavigationUIVisibility.Hidden;

                // 清理历史导航
                frame.Navigated += (ss, ee) => ((Frame)ss).NavigationService.RemoveBackEntry();
            }
        }
    }
}
