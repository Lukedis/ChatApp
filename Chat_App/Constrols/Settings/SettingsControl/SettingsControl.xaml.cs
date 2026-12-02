
using System.Windows.Controls;


namespace Chat_App
{
    /// <summary>
    /// SettingsControl.xaml 的交互逻辑
    /// </summary>
    public partial class SettingsControl : UserControl
    {
        public SettingsControl()
        {
            InitializeComponent();
            DataContext = ServiceProvider.Setting;
        }
    }
}
