
using System.Windows;
using System.Windows.Controls;

namespace Chat_App
{
    /// <summary>
    /// 在加载时是否获取元素的焦点
    /// </summary>
    public class WhetherGetFocuse : BaseAttachedProperty<WhetherGetFocuse, bool>
    {
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (!(sender is Control control)) return;

            // 在元素加载时，获取焦点
            control.Loaded += (send, e) => control.Focus();
        }
    }
}
