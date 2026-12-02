
using System.Threading.Tasks;
using System.Windows;

namespace Chat_App
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// 自定义启动,配置IoC容器,先删除App.XAML中的默认启动路径
        /// </summary>
        /// <param name="e"></param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 应用程序启动项
            ApplicationSetUp();

            // 设置日志
            ServiceProvider.Logger.Log("应用程序启动中", LogLevel.Debug);


            // 2、显示主窗口
            Current.MainWindow = new MainWindow();
            Current.MainWindow.Show();
        }

        /// <summary>
        ///  配置应用程序启动项
        /// </summary>
        private void ApplicationSetUp()
        {
            // 1、在应用程序启动时设置IoC容器
            ServiceProvider.SetUp();

            // 绑定ui管理器
            //IoC.Kernel.Bind<IUiManger>().ToConstant(new UIManger());
        }
    }

}
