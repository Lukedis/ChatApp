
using System.Windows.Controls;
using System.Windows;



namespace Chat_App
{
    /// <summary>
    /// 获取页面的基本功能的BasePage
    /// </summary>
    public class BasePage : Page
    {
        #region Private Members

        /// <summary>
        /// 传入的视图模型
        /// </summary>
        private object _ViewModel;

        #endregion

        #region Public Properties

        /// <summary>
        /// 页面加载时的动画
        /// </summary>
        public PageAnimation PageLoadAnimation { get; set; } = PageAnimation.SlideAndFadeFromRight;

        /// <summary>
        /// 页面退出时的动画
        /// </summary>
        public PageAnimation PageUnloadAnimation { get; set; } = PageAnimation.SlideAndFadeOutToLeft;

        /// <summary>
        /// 页面动画的时间
        /// </summary>
        public float SlideSeconds { get; set; } = 0.8f;

        /// <summary>
        /// 是否应该显示退出动画
        /// </summary>
        public bool ShouldAnimationOut { get; set; }


        /// <summary>
        /// 页面相关的视图模型
        /// </summary>
        public object ViewModelObject
        {
            get => _ViewModel;
            set
            {
                // 判断值是否改变
                if (_ViewModel == value) return;

                // 设置新值
                _ViewModel = value;

                OnViewModelChanged();

                // 数据上下文 = 传入的类型
                DataContext = _ViewModel;
            }
        }

        #endregion

        #region Constructor

        public BasePage()
        {
            // 如果有页面加载动画,页面先不可见
            if (PageLoadAnimation != PageAnimation.None)
                Visibility = Visibility.Collapsed;

            // Page Loading
            Loaded += BasePage_Loaded;
        } 

        #endregion

        #region Animation Load / Unload

        /// <summary>
        /// 当Page加载时触发
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void BasePage_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            if (ShouldAnimationOut)
                await AnimationOutAsync();
            else
                // 执行页面进入时的动画
                await AnimatedInAsync();
        }

        /// <summary>
        /// 页面进入时的动画
        /// </summary>
        /// <returns></returns>
        public async Task AnimatedInAsync()
        {
            // if we have Not PageAnimation return
            if (PageLoadAnimation == PageAnimation.None) 
                return;

            switch (PageLoadAnimation)
            {
                case PageAnimation.SlideAndFadeFromRight:
                    //执行动画
                    await this.SlideAndFadeInFromRightAsync(SlideSeconds);

                    break;
            }
        }

        /// <summary>
        /// 页面退出时的动画
        /// </summary>
        /// <returns></returns>
        public async Task AnimationOutAsync()
        {

            if (PageUnloadAnimation == PageAnimation.None) return;

            switch (PageUnloadAnimation)
            {
                case PageAnimation.SlideAndFadeOutToLeft:
                    // 执行动画
                    await this.SlideAndFadeOutToLeftAsync(SlideSeconds);

                    break;
            }
        }

        /// <summary>
        /// 当视图模型改变时触发此事件
        /// </summary>
        protected virtual void OnViewModelChanged()
        {

        }

        #endregion
    }


    /// <summary>
    ///  添加了视图模型支持的BasePage
    /// </summary>
    public class BasePage<T> : BasePage 
        where T : BaseViewModel, new()
    {
        #region Public Properties

        public T ViewModel
        {
            get => (T)ViewModelObject;
            set => ViewModelObject = value;
        }

        #endregion

        #region Constructor

        public BasePage(T specificViewModel = null) : base()
        {
            if (specificViewModel != null)
                ViewModel = specificViewModel;
            else
                // 设置视图模型
                ViewModel = ServiceProvider.GetService<T>();
        }

        public BasePage() : base()
        {
            // 设置视图模型
            ViewModel = ServiceProvider.GetService<T>();
        }

        #endregion
    }
}
