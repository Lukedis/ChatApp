
using System.Windows.Controls;

namespace Chat_App
{
    /// <summary>
    /// UserSettingControl.xaml 的交互逻辑
    /// </summary>
    public partial class UserSettingControl : UserControl
    {
        public UserSettingControl()
        {
            InitializeComponent();
            DataContext = ServiceProvider.UserSetting;
        }
    }
}
