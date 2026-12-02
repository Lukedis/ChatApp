

using Ninject;

namespace Chat_App
{
    /// <summary>
    /// Ninject IoC 容器的静态包装类
    /// </summary>
    public static class ServiceProvider
    {
        #region Public Property

        /// <summary>
        /// 配置Ninject容器的内核
        /// </summary>
        public static IKernel Kernel { get; private set; } = new StandardKernel();

        /// <summary>
        /// IUiManger的快捷方式
        /// </summary>
        public static IUiManger UIManger => ServiceProvider.GetService<IUiManger>();

        /// <summary>
        /// ILogFactory的快捷方式
        /// </summary>
        public static ILogFactory Logger => ServiceProvider.GetService<ILogFactory>();

        /// <summary>
        /// IFileManger
        /// </summary>
        public static IFileManger File => ServiceProvider.GetService<IFileManger>();

        /// <summary>
        /// ApplicationViewModel的快捷方式
        /// </summary>
        public static ApplicationViewModel Application => ServiceProvider.GetService<ApplicationViewModel>();

        /// <summary>
        /// SettingViewModel的快捷方式
        /// </summary>
        public static SettingViewModel Setting => ServiceProvider.GetService<SettingViewModel>();

        /// <summary>
        /// ChatSettingViewModel的快捷方式
        /// </summary>
        public static ChatSettingViewModel ChatSetting => ServiceProvider.GetService<ChatSettingViewModel>();

        /// <summary>
        /// ChatSettingViewModel的快捷方式
        /// </summary>
        public static UserSettingViewModel UserSetting => ServiceProvider.GetService<UserSettingViewModel>();

        /// <summary>
        /// ChatSettingViewModel的快捷方式
        /// </summary>
        public static PicureSettingViewModel PicureSetting => ServiceProvider.GetService<PicureSettingViewModel>();


        #endregion

        #region Construction

        /// <summary>
        /// 设置容器
        /// 在应用程序启动时,就应该初始化容器
        /// </summary>
        public static void SetUp()
        {
            // 绑定所需的视图模型
            BindViewModels();
        }

        /// <summary>
        /// 绑定单例视图模型
        /// </summary>
        private static void BindViewModels()
        {
            // 绑定所需的实例
            Kernel.Bind<ApplicationViewModel>().ToConstant(new ApplicationViewModel());

            // 绑定ui管理器
            Kernel.Bind<IUiManger>().ToConstant(new UIManger());

            // 绑定日志工厂
            Kernel.Bind<ILogFactory>().ToConstant(new BaseFactory(new[]
            {
                new FileLogger("Log.txt")
            }));

            // 绑定日志文件
            Kernel.Bind<IFileManger>().ToConstant(new FileManger());

            // 绑定SettingViewModel
            Kernel.Bind<SettingViewModel>().ToConstant(new SettingViewModel());

            // 绑定SettingViewModel
            Kernel.Bind<ChatSettingViewModel>().ToConstant(new ChatSettingViewModel());

            // 绑定PicureSettingViewModel
            Kernel.Bind<PicureSettingViewModel>().ToConstant(new PicureSettingViewModel());
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// 获取指定的实例
        /// </summary>
        /// <typeparam name="T">返回传进来的实例</typeparam>
        /// <returns></returns>
        public static T GetService<T>()
        {
            // 从容器中获取相应的实例
            return Kernel.Get<T>();
        } 

        #endregion
    }
}
