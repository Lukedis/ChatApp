
namespace Chat_App
{
    /// <summary>
    /// 视图模型定位器
    /// </summary>
    public class ViewModelLocator
    {
        #region Public Properties

        /// <summary>
        /// 自己身的静态实例
        /// </summary>
        public static ViewModelLocator Instance { get; private set; } = new ViewModelLocator();

        /// <summary>
        /// 从IoC中获取Application的实例
        /// </summary>
        public static ApplicationViewModel ApplicationViewModel => ServiceProvider.GetService<ApplicationViewModel>();

        /// <summary>
        /// 从IoC中获取SettingViewModel的实例
        /// </summary>
        public static SettingViewModel SettingViewModel => ServiceProvider.GetService<SettingViewModel>();

        /// <summary>
        /// 从IoC中获取ChatSettingViewModel的实例
        /// </summary>
        public static ChatSettingViewModel ChatSettingViewModel => ServiceProvider.GetService<ChatSettingViewModel>();

        /// <summary>
        /// 从IoC中获取UserSettingViewModel的实例
        /// </summary>
        public static UserSettingViewModel UserSettingViewModel => ServiceProvider.GetService<UserSettingViewModel>();

        /// <summary>
        /// 从IoC中获取PicureSettingViewModel的实例
        /// </summary>
        public static PicureSettingViewModel PicureSettingViewModel => ServiceProvider.GetService<PicureSettingViewModel>();

        #endregion
    }
}
