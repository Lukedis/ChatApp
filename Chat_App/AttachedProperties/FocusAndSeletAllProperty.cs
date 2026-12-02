
using System.Windows;
using System.Windows.Controls.Primitives;

namespace Chat_App
{
    // 获取焦点并选择全部文本
    public class FocusAndSeletAllProperty : BaseAttachedProperty<FocusAndSeletAllProperty, bool>
    {
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is not TextBoxBase textbox) return;

            if ((bool)e.NewValue)
            {
                textbox.Focus();

                textbox.SelectAll();
            }
        }
    }
}
