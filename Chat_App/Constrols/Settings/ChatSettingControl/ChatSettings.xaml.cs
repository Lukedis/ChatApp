
using System.Windows.Controls;

namespace Chat_App
{
    /// <summary>
    /// ChatSettings.xaml 的交互逻辑
    /// </summary>
    public partial class ChatSettings : UserControl
    {
        public ChatSettings()
        {
            InitializeComponent();
            DataContext = ServiceProvider.ChatSetting;
        }
    }
}
