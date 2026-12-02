
using System.Windows;
using System.Windows.Controls;

namespace Chat_App
{
    /// <summary>
    ///  是否监视密码附加属性
    /// </summary>
    public class IsMonitorPasswordProperty : BaseAttachedProperty<IsMonitorPasswordProperty, bool>
    {
        /// <summary>
        /// 属性值发生改变
        /// </summary>
        /// <param name="sender">触发属性变更的对象</param>
        /// <param name="e">属性变更的详细信息</param>
        public override void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            // 通过强制转换来获取具体的控件类型
            var passwordBox = sender as PasswordBox;

            // 如果不是 PasswordBox，就直接返回
            if (passwordBox == null) return;

            // 为防止重复订阅，先移除之前的 PasswordChanged 事件监听
            passwordBox.PasswordChanged -= PasswordBox_PasswordChanged;

            // 如果新值为 True，启用监视
            if ((bool)e.NewValue)
            {
                // 检测当前 PasswordBox 是否有内容（设置 HasTextProperty）
                IsHasTextProperty.SetValue(passwordBox);

                // 订阅 PasswordChanged 事件，当用户输入密码时触发
                passwordBox.PasswordChanged += PasswordBox_PasswordChanged;
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            // 调用 HasTextProperty 的静态方法，更新是否有文本的状态
            IsHasTextProperty.SetValue((PasswordBox)sender);
        }
    }

    /// <summary>
    /// 密码框是否带有文本附加属性
    /// 目的：用于是否显示PasswordBox的占位符
    /// 如果 PasswordBox 中有内容，属性值为 True
    /// 如果 PasswordBox 为空，属性值为 False
    /// </summary>
    public class IsHasTextProperty : BaseAttachedProperty<IsHasTextProperty, bool>
    {
        /// <summary>
        /// 更新附加属性的值,相当于构造函数
        /// </summary>
        /// <param name="sender">目标控件</param>
        public static void SetValue(DependencyObject sender)
        {
            // 判断 PasswordBox 中是否有内容（通过 SecurePassword.Length）
            SetValue(sender, ((PasswordBox)sender).SecurePassword.Length > 0);
        }
    }
    
}
