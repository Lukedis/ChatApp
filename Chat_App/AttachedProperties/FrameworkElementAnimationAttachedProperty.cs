
using Chat_App.Animations;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;


namespace Chat_App
{
    /// <summary>
    /// 运行任何动画的基类--附加属性基类
    /// 目的：如果首次加载，等待元素加载完毕，执行某些逻辑
    /// 默认是Boolean类型
    /// </summary>
    /// <typeparam name="Parent"></typeparam>
    public abstract class AnimationBaseProperty<Parent> : BaseAttachedProperty<Parent, bool>
        where Parent : BaseAttachedProperty<Parent,bool>, new()
    {
        #region Public Properties

        /// <summary>
        /// 元素是否是第一次加载，默认true
        /// </summary>
        public bool IsFirstLoad { get; set; } = true;

        #endregion

        #region Public Methods

        /// <summary>
        /// 值更新时
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="value"></param>
        public override void OnValueUpdated(DependencyObject sender, object value)
        {
            // 安全检查：确保sender是FrameworkElement
            if (!(sender is FrameworkElement element)) return;

            // 如果值没有真正变化且不是第一次加载，就不处理
            if (sender.GetValue(ValueProperty) == value && !IsFirstLoad) return;

            // 第一次加载时的特殊处理
            if (IsFirstLoad)
            {
                // 先默认元素不可见
                element.Visibility = Visibility.Hidden;

                // 注册 Loaded 事件
                RoutedEventHandler OnLoad = null;

                OnLoad = (ss, ee) =>
                {
                    // 移除事件处理器，避免内存泄漏
                    element.Loaded -= OnLoad;

                    // 执行逻辑
                    DoAnimation(element, (bool)value);

                    // 改变加载
                    IsFirstLoad = false;
                };

                // 注册Loaded
                element.Loaded += OnLoad;
            }
            else
            {
                DoAnimation(element, (bool)value);
            }
        }
        /// <summary>
        /// 执行动画的方法
        /// </summary>
        /// <param name="element">执行动画的元素</param>
        /// <param name="value">默认bool类型</param>
        protected virtual void DoAnimation(FrameworkElement element, bool value) 
        {

        } 

        #endregion
    }

    #region Public AttachedProperty

    /// <summary>
    /// 动画是否从左侧滑入属性(适用于所有的FrameWorkElement框架元素)
    /// False:不滑入(侧边栏向左侧滑出,已隐藏侧边栏)
    /// True:滑入(侧边栏从右侧滑入)
    /// 目的:是否隐藏菜单栏
    /// </summary>
    public class IsAnimationSlideInFromLeftProperty : AnimationBaseProperty<IsAnimationSlideInFromLeftProperty>
    {
        protected override async void DoAnimation(FrameworkElement element, bool value)
        {
            if (value)
            {
                await element.SlideAndFadeInFromLeftAsync(IsFirstLoad ? 0 : 0.3f, KeepMargin: false);
            }
            else
                await element.SlideAndFadeOutToLeftAsync(IsFirstLoad ? 0 : 0.3f, KeepMargin: false);
        }
    }

    /// <summary>
    /// 从右侧滑入的动画
    /// </summary>
    public class IsAnimationSlideInFromRightProperty : AnimationBaseProperty<IsAnimationSlideInFromRightProperty>
    {
        protected override async void DoAnimation(FrameworkElement element, bool value)
        {
            if (value)
            {
                await element.SlideAndFadeInFromRightAsync(IsFirstLoad ? 0 : 0.3f, KeepMargin: false);
            }
            else
                await element.SlideAndFadeOutToRightAsync(IsFirstLoad ? 0 : 0.3f, KeepMargin: false);
        }
    }

    /// <summary>
    /// 动画从右侧出来保存外边距
    /// </summary>
    public class IsAnimationSlideInFromRightMatginProperty : AnimationBaseProperty<IsAnimationSlideInFromRightMatginProperty>
    {
        protected override async void DoAnimation(FrameworkElement element, bool value)
        {
            if (value)
            {
                await element.SlideAndFadeInFromRightAsync(IsFirstLoad ? 0 : 0.3f, KeepMargin: true);
            }
            else
                await element.SlideAndFadeOutToRightAsync(IsFirstLoad ? 0 : 0.3f, KeepMargin: true);
        }
    }


    /// <summary>
    /// 动画是否从底部滑入属性(适用于所有的FrameWorkElement框架元素)
    /// False:不滑入(侧边栏向底部滑出,已隐藏侧边栏)
    /// True:滑入(侧边栏从底部滑入)
    /// 目的:是否隐藏附件菜单
    /// </summary>
    public class IsAnimationSlideInFromButtomProperty : AnimationBaseProperty<IsAnimationSlideInFromButtomProperty>
    {
        protected override async void DoAnimation(FrameworkElement element, bool value)
        {
            if (value)
            {
                // 动画执行
                await element.SlideAndFadeInFromBottomAsync(IsFirstLoad ? 0 : 0.3f, KeepMargin: false);
            }
            else
                // 动画退出
                await element.SlideAndFadeOutToBottomAsync(IsFirstLoad ? 0 : 0.3f, KeepMargin: false);
        }
    }

    /// <summary>
    /// 聊天框动画
    /// </summary>
    public class IsAnimationSlideInFromButtomOnLoadProperty : AnimationBaseProperty<IsAnimationSlideInFromButtomOnLoadProperty>
    {
        protected override async void DoAnimation(FrameworkElement element, bool value)
        {
            // 动画执行
            await element.SlideAndFadeInFromBottomAsync(!value ? 0 : 0.5f, KeepMargin: false);
        }
    }

    
    /// <summary>
    /// 淡入淡出
    /// </summary>
    public class IsAnimationFadeInProperty : AnimationBaseProperty<IsAnimationSlideInFromButtomOnLoadProperty>
    {
        protected override async void DoAnimation(FrameworkElement element, bool value)
        {
            // 动画执行
            await element.SlideAndFadeInFromBottomAsync(!value ? 0 : 0.5f, KeepMargin: false);
        }
    }

    /// <summary>
    /// 设置页面动画是否从底部滑入属性(适用于所有的FrameWorkElement框架元素)
    /// False:不滑入(侧边栏向底部滑出,已隐藏侧边栏)
    /// True:滑入(侧边栏从底部滑入)
    /// 目的:是否隐藏附件菜单
    /// </summary>
    public class IsAnimationSettingSlideInFromButtomProperty : AnimationBaseProperty<IsAnimationSettingSlideInFromButtomProperty>
    {
        protected override async void DoAnimation(FrameworkElement element, bool value)
        {
            if (value)
            {
                // 动画执行
                await element.SlideAndFadeInFromBottomAsync(IsFirstLoad ? 0 : 0.3f, KeepMargin: true);
            }
            else
                // 动画退出
                await element.BarAttachedSlideAndFadeOutToBottomAsync(IsFirstLoad ? 0 : 0.3f, KeepMargin: true);
        }
    }


    /// <summary>
    /// 动画是否从顶部滑入属性(适用于所有的FrameWorkElement框架元素)
    /// False:不滑入(侧边栏向底部滑出,已隐藏侧边栏)
    /// True:滑入(侧边栏从底部滑入)
    /// 目的:是否隐藏附件菜单
    /// </summary>
    public class IsAnimationSlideInFromTopProperty : AnimationBaseProperty<IsAnimationSlideInFromTopProperty>
    {
        protected override async void DoAnimation(FrameworkElement element, bool value)
        {
            if (value)
            {
                // 动画执行
                await element.SlideAndFadeInFromTopAsync(IsFirstLoad ? 0 : 0.3f, KeepMargin: false);
            }
            else
                // 动画退出
                await element.SlideAndFadeOutToTopAsync(IsFirstLoad ? 0 : 0.3f, KeepMargin: false);
        }
    }

    /// <summary>
    /// 图片淡入的动画
    /// </summary>
    public class FadeInImageOnLoadProperty : AnimationBaseProperty<FadeInImageOnLoadProperty>
    {
        public override void OnValueUpdated(DependencyObject sender, object value)
        {
            if (sender is not Image image)
                return;

            if ((bool)value)
            {
                image.TargetUpdated += Image_TargetUpdated;
            }
            else
            {
                image.TargetUpdated -= Image_TargetUpdated;
            }
        }

        private async void Image_TargetUpdated(object? sender, System.Windows.Data.DataTransferEventArgs e)
        {
            await (sender as Image).FadeInAsync();
        }
    }

    #endregion
}
