


namespace Chat_App
{
    /// <summary>
    /// 应用程序的视图模型
    /// </summary>
    public class ApplicationViewModel : BaseViewModel
    {
        /// <summary>
        /// 应用程序当前的页面
        /// </summary>
        public ApplicationPage CurrentPage { get; private set; } = ApplicationPage.Login;

        /// <summary>
        /// 当前的视图模型
        /// </summary>
        public BaseViewModel? CurrentViewModel { get; set; }

        /// <summary>
        /// / 应用程序好友侧边栏是否可见
        /// </summary>
        public bool IsSideMenuVisible { get; set; } = false;

        /// <summary>
        /// / 应用程序设置页面是否可见
        /// </summary>
        public bool SettingsMenuVisible { get; set; }

        /// <summary>
        ///应用程序聊天页面是否可见
        /// </summary>
        public bool ChatSettingMenuVisible { get; set; }

        /// <summary>
        /// 应用程序用户页面是否可见
        /// </summary>
        public bool UserSettingMenuVisible { get; set; }

        /// <summary>
        /// 应用程序图片页面是否可见
        /// </summary>
        public bool PicureSettingMenuVisible { get; set; }

        /// <summary>
        /// 快速定位页面
        /// </summary>
        /// <param name="page"></param>
        public void GoToPage(ApplicationPage page, BaseViewModel viewModel = null)
        {
            // 设置当前的视图模型
            CurrentViewModel = viewModel;

            // 设置当前的页面
            CurrentPage = page;

            OnPropertyChanged(nameof(CurrentPage));
            
            // 当页面是Chat页面时,显示侧边栏
            IsSideMenuVisible = page == ApplicationPage.Chat;
        }
    }
}
