
using System.Windows;
using System.Windows.Controls;

namespace Chat_App
{
    /// <summary>
    /// 文本输入框失去焦点自动保存的附加属性
    /// </summary>
    public class TextEnterOutoffocus : BaseAttachedProperty<TextEnterOutoffocus, bool>
    {
        /// <summary>
        /// 当属性值改变时触发
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            //  获取控件
            var control = (sender as Control);

            if (control == null) return;

            // 订阅新的事件
            // 如果新值为true，为控件添加失去焦点事件处理
            if ((bool)e.NewValue)
            {
                // 创建事件处理程序
                RoutedEventHandler handler = null;

                // 处理程序
                handler = (ss, ee) =>
                {
                    control.LostFocus -= handler;

                    // 失去焦点时
                    OnLostFocus(control);
                };

                // 将事件处理器添加到控件的LostFocus事件
                control.LostFocus += handler;
            }
        }

        /// <summary>
        /// 控件失去焦点时的事件处理方法
        /// </summary>
        /// <param name="control">失去焦点的控件</param>
        private static void OnLostFocus(Control control)
        {
            // 获取控件的数据上下文，转换为TextEntryViewModel类型
            var ViewModel = control.DataContext as TextEntryViewModel;

            // 如果ViewModel不为空，执行保存操作
            if (ViewModel != null)
            {
                var result = ShoudSave(control);

                if (result)
                    ViewModel.Save();
                else
                    ViewModel.Cancel();
            }
        }

        /// <summary>
        /// 是否保存
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        private static bool ShoudSave(Control control)
        {
            if (control is TextBox textBox)
            {
                return !string.IsNullOrWhiteSpace(textBox.Text);
            }

            return true;
        }
    }
}
