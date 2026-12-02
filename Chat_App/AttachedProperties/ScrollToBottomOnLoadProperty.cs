
using System.Windows;
using System.Windows.Controls;

namespace Chat_App
{
    public class ScrollToBottomOnLoadProperty : BaseAttachedProperty<ScrollToBottomOnLoadProperty, bool>
    {
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (!(sender is ScrollViewer scrollViewer))
                return;

            // 当聊天框的上下文切换时滚动到底部
            scrollViewer.DataContextChanged -= ScrollViewer_DataContextChanged;
            scrollViewer.DataContextChanged += ScrollViewer_DataContextChanged;
        }

        private void ScrollViewer_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            (sender as ScrollViewer).ScrollToBottom();
        }
    }
}
