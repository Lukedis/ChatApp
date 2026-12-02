
using System.Windows;
using System.Windows.Controls;

namespace Chat_App
{
    /// <summary>
    /// 滚动到底部
    /// </summary>
    public class AutoScrollToBottomProperty : BaseAttachedProperty<AutoScrollToBottomProperty, bool>
    {
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is not ScrollViewer scrollViewer)
                return;

            scrollViewer.ScrollChanged -= ScrollViewer_ScrollChanged;
            scrollViewer.ScrollChanged += ScrollViewer_ScrollChanged;
        }

        private void ScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            // 获取滚动视图
            var scrollViewer = sender as ScrollViewer;

            // 检查是否接近底部
            if (scrollViewer.ScrollableHeight - scrollViewer.ContentVerticalOffset < 20)
            {
                scrollViewer.ScrollToEnd();
            }
        }
    }
}
