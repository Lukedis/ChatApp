using System.Diagnostics;
using System.Security;
using System.Windows;
using System.Windows.Controls;


namespace Chat_App
{
    /// <summary>
    /// SettingTextEnTryControl.xaml 的交互逻辑
    /// </summary>
    public partial class SettingPasswordEnTryControl : UserControl
    {

        #region Dependcy Properties


        /// <summary>
        /// 标签的宽度
        /// </summary>
        public string LableWidth
        {
            get { return (string)GetValue(LableWidthProperty); }
            set { SetValue(LableWidthProperty, value); }
        }

        // Using a DependencyProperty as the backing store for LableWidth.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty LableWidthProperty =
            DependencyProperty.Register(nameof(LableWidth), 
                typeof(GridLength), 
                typeof(SettingPasswordEnTryControl), 
                new PropertyMetadata(GridLength.Auto, LableWidthChangedCallBack));

        /// <summary>
        /// 设置属性时的回调函数
        /// </summary>
        /// <param name="d"></param>
        /// <param name="e"></param>
        private static void LableWidthChangedCallBack(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            try
            {
                // 设置Label的宽度
                //(d as SettingTextEnTryControl).LabelColumnDefinition.Width = (GridLength)e.NewValue;
                var settingTextEntryControl = (d as SettingPasswordEnTryControl);
                if (settingTextEntryControl != null)
                {
                    settingTextEntryControl.LabelColumnDefinition.Width = (GridLength)e.NewValue;
                }
            }
            catch
            {
                Debugger.Break();

                if (d is SettingPasswordEnTryControl control)
                {
                    control.LabelColumnDefinition.Width = GridLength.Auto;
                }

                //(d as SettingTextEnTryControl).LabelColumnDefinition.Width = GridLength.Auto;
            }
        }



        #endregion

        #region Constructor

        public SettingPasswordEnTryControl()
        {
            InitializeComponent();
        }

        #endregion

        /// <summary>
        /// 更新试图中的密码
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CurrentPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is PasswordEntryViewModel viewModel)
            {
                viewModel.CurrentPassword = CurrentPassword.SecurePassword;
            }
        }

        /// <summary>
        /// 更新视图模型中的新密码
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void NewPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is PasswordEntryViewModel viewModel)
            {
                viewModel.NewPassword = NewPassword.SecurePassword;
            }
        }

        /// <summary>
        /// 更新视图模型中的确认密码
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ConfirmPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is PasswordEntryViewModel viewModel)
            {
                viewModel.ConfirmPassword = ConfirmPassword.SecurePassword;
            }
        }
    }
}
