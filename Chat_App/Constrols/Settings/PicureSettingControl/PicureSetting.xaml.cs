
using System.Windows.Controls;

namespace Chat_App
{
    /// <summary>
    /// PicureSetting.xaml 的交互逻辑
    /// </summary>
    public partial class PicureSetting : UserControl
    {
        public PicureSetting()
        {
            InitializeComponent();
            DataContext = ServiceProvider.PicureSetting;
        }
    }
}
