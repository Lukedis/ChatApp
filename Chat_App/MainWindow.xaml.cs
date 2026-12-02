
using System.Windows;


namespace Chat_App
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // 数据上下文
            DataContext = new WindowViewModel(this);
        }

        /// <summary>
        /// 应用窗口停用时
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AppWindow_Deactivated(object sender, EventArgs e)
        {
            // 应用窗口_已停用 显示遮盖层
            (DataContext as WindowViewModel).DimmableOverlayVisible = true;
        }

        /// <summary>
        /// 应用窗口激活时
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void AppWindow_Activated(object sender, EventArgs e)
        {
            // 应用窗口激活 隐藏遮盖层
            (DataContext as WindowViewModel).DimmableOverlayVisible = false;
        }
    }
}