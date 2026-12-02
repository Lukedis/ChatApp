using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;


namespace Chat_App
{
    /// <summary>
    /// SettingTextEnTryControl.xaml 的交互逻辑
    /// </summary>
    public partial class SettingTextEnTryControl : UserControl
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
                typeof(SettingTextEnTryControl), 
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

                var settingTextEntryControl = (d as SettingTextEnTryControl);

                if (settingTextEntryControl != null)
                {
                    settingTextEntryControl.LabelColumnDefinition.Width = (GridLength)e.NewValue;
                }
            }
            catch
            {
                Debugger.Break();

                if (d is SettingTextEnTryControl control)
                {
                    control.LabelColumnDefinition.Width = GridLength.Auto;
                }

                //(d as SettingTextEnTryControl).LabelColumnDefinition.Width = GridLength.Auto;
            }
        }



        #endregion

        #region Constructor

        public SettingTextEnTryControl()
        {
            InitializeComponent();
        } 

        #endregion 
    }
}
