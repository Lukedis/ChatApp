
using System.Windows;
using System.Windows.Controls;


namespace Chat_App
{
    /// <summary>
    /// PageHost.xaml 的交互逻辑
    /// </summary>
    public partial class PageHost : UserControl
    {
        #region Constructorr

        public PageHost()
        {
            InitializeComponent();
        }

        #endregion

        #region DependcyProperty

        /// <summary>
        /// 当前页面的依赖属性
        /// </summary>
        public ApplicationPage CurrentPage
        {
            get => (ApplicationPage)GetValue(CurrentPageProperty);
            set => SetValue(CurrentPageProperty, value);
        }

        // Using a DependencyProperty as the backing store for CurrentPage.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CurrentPageProperty =
            DependencyProperty.Register(nameof(CurrentPage),
                                        typeof(ApplicationPage),
                                        typeof(PageHost),
                                        new UIPropertyMetadata(default(ApplicationPage), null, CurrentPagePropertyChanged));


        /// <summary>
        /// 当前页面的视图模型
        /// </summary>
        public BaseViewModel CurrentPageViewModel
        {
            get => (BaseViewModel)GetValue(CurrentPageViewModelProperty);
            set => SetValue(CurrentPageViewModelProperty, value);
        }

        // Using a DependencyProperty as the backing store for CurrentPage.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CurrentPageViewModelProperty =
            DependencyProperty.Register(nameof(CurrentPageViewModel),
                                        typeof(BaseViewModel),
                                        typeof(PageHost),
                                        new UIPropertyMetadata());

        #endregion

        #region Property Changed Event

        private static object CurrentPagePropertyChanged(DependencyObject d, object value)
        {
            var currentPage = (ApplicationPage)d.GetValue(CurrentPageProperty);
            var currentPageViewModel = d.GetValue(CurrentPageViewModelProperty);


            var newPageFrame = (d as PageHost)?.NewPage;
            var oldPageFrame = (d as PageHost)?.OldPage;


            if (newPageFrame.Content is BasePage page && page.ToApplicationPage() == currentPage)
            {
                page.ViewModelObject = currentPageViewModel;

                return value;
            }

            // A在客厅
            var oldPageContent = newPageFrame?.Content;

            // 请A离开，客厅为空
            newPageFrame.Content = null;

            // A在卧室
            oldPageFrame.Content = oldPageContent;

            // A从卧室出去，执行动画
            if (oldPageContent is BasePage oldPage)
            {
                oldPage.ShouldAnimationOut = true;

                // 未修复Enter触发Login命令的Bug
                Task.Delay((int)(oldPage.SlideSeconds * 1000)).ContinueWith((s) =>
                {
                    // 设置卧室为空
                    Application.Current.Dispatcher.Invoke(() => oldPageFrame.Content = null);
                });
            }

            // 客厅为B
            newPageFrame.Content = currentPage.ToBasePage(currentPageViewModel);

            return value;
        }

        #endregion
    }
}
