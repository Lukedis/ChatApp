
using System.Windows;
using System.Windows.Media.Animation;

namespace Chat_App.Animations
{
    /// <summary>
    /// 框架元素执行的动画
    /// </summary>
    public static class FrameWorkElementAnimations
    {

        #region Slide From Left
        /// <summary>
        /// 框架元素从左侧滑入动画和淡入的动画--定义扩展方法，让所有FrameWorkElememt对象都能调用此方法
        /// 好友侧边栏左侧滑入
        /// FrameWorkElememt类的扩展方法
        /// </summary>
        /// <param name="element"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public static async Task SlideAndFadeInFromLeftAsync(this FrameworkElement element, float second = 0.3f, bool KeepMargin = true)
        {
            // 创建故事板
            var storyboard = new Storyboard();

            // 调用故事板帮助类，添加侧边栏从左侧滑入的动画
            storyboard.AddSlideFromLeft(second, element.ActualWidth, KeepMargin: KeepMargin);

            // 调用故事板帮助类，添加淡入效果 - 透明度从0到1
            storyboard.AddFadeIn(second);

            // 在目标页面上开始运行动画
            storyboard.Begin(element);

            // 如果不是第一次加载则显示元素
            if (second != 0)
                element.Visibility = Visibility.Visible;

            // 等待动画完成（将秒转换为毫秒）
            await Task.Delay((int)second * 1000);
        }

        /// <summary>
        /// 框架元素向左侧退出动画和淡出的动画--FrameWorkElememt类的扩展方法
        /// 好友侧边栏从左侧划出
        /// FrameWorkElememt类的扩展方法
        /// </summary>
        /// <param name="element"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public static async Task SlideAndFadeOutToLeftAsync(this FrameworkElement element, float second = 0.3f, bool KeepMargin = true)
        {
            // 创建故事板
            var storyboard = new Storyboard();

            // 调用故事板帮助类，添加登录页面从左侧退出的动画
            storyboard.AddSlideToLeft(second, element.ActualWidth, KeepMargin: KeepMargin);

            // 调用故事板帮助类，添加淡出的动画
            storyboard.AddFadeOut(second);

            // 运行动画
            storyboard.Begin(element);

            // 运行完动画，设置页面为不可见
            if (second != 0)
                element.Visibility = Visibility.Visible;

            // 等待完成
            await Task.Delay((int)second * 1000);

            element.Visibility = Visibility.Hidden;
        }

        #endregion

        #region Slide From Right

        /// <summary>
        /// 滑块从右侧滑入的动画
        /// FrameWorkElement类的扩展方法
        /// </summary>
        /// <param name="element">框架元素</param>
        /// <param name="second">动画持续的时间</param>
        /// <param name="KeepMargin">是否保存边距</param>
        /// <returns></returns>
        public static async Task SlideAndFadeInFromRightAsync(this FrameworkElement element, float second = 0.3f, bool KeepMargin = true)
        {
            // 创建故事板
            var storyboard = new Storyboard();

            // 调用故事板帮助类，添加页面从右侧滑入的动画
            storyboard.AddSlideFromRight(second, element.ActualWidth, KeepMargin: KeepMargin);

            // 调用故事板帮助类，添加淡入效果 - 透明度从0到1
            storyboard.AddFadeIn(second);

            // 在目标页面上开始运行动画
            storyboard.Begin(element);

            // 确保页面可见（在动画开始前是隐藏的）
            if (second != 0)
                element.Visibility = Visibility.Visible;

            // 等待动画完成（将秒转换为毫秒）
            await Task.Delay((int)second * 1000);
        }

        /// <summary>
        /// 框架元素从右侧退出动画和淡出的动画--FrameWorkElememt类的扩展方法
        /// FrameWorkElememt类的扩展方法
        /// </summary>
        /// <param name="element"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public static async Task SlideAndFadeOutToRightAsync(this FrameworkElement element, float second = 0.3f, bool KeepMargin = true)
        {
            // 创建故事板
            var storyboard = new Storyboard();

            // 调用故事板帮助类，添加页面从左侧退出的动画
            storyboard.AddSlideToRight(second, element.ActualWidth, KeepMargin: KeepMargin);

            // 调用故事板帮助类，添加淡出的动画
            storyboard.AddFadeOut(second);

            // 运行动画
            storyboard.Begin(element);

            // 运行完动画，设置页面为可见
            if (second != 0)
                element.Visibility = Visibility.Visible;

            // 等待完成
            await Task.Delay((int)second * 1000);

            element.Visibility = Visibility.Hidden;
        }

        #endregion

        #region Slide In From Buttom
        /// <summary>
        /// 框架元素从底部滑入动画和淡入的动画--定义扩展方法，让所有FrameWorkElememt对象都能调用此方法
        /// 附件菜单从底部滑入
        /// FrameWorkElememt类的扩展方法
        /// </summary>
        /// <param name="element"></param>
        /// <param name="second"></param>
        /// <param name="KeepMargin">是否保持边距</param>
        /// <returns></returns>
        public static async Task SlideAndFadeInFromBottomAsync(this FrameworkElement element, float second = 0.3f, bool KeepMargin = true)
        {
            // 创建故事板
            var storyboard = new Storyboard();

            // 调用故事板帮助类，添加从底部滑入的动画
            storyboard.AddSlideFromBottom(second, element.ActualHeight, KeepMargin: KeepMargin);

            // 调用故事板帮助类，添加淡入效果 - 透明度从0到1
            storyboard.AddFadeIn(second);

            // 在目标页面上开始运行动画
            storyboard.Begin(element);

            // 确保页面可见（在动画开始前是隐藏的）
            if (second != 0)
                element.Visibility = Visibility.Visible;

            // 等待动画完成（将秒转换为毫秒）
            await Task.Delay((int)second * 1000);
        }

        /// <summary>
        /// 框架元素从顶部向底部退出动画和淡出的动画--FrameWorkElememt类的扩展方法
        /// 附件菜单向底部退出
        /// FrameWorkElememt类的扩展方法
        /// </summary>
        /// <param name="element"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public static async Task SlideAndFadeOutToBottomAsync(this FrameworkElement element, float second = 0.3f, bool KeepMargin = true)
        {

            // 创建故事板
            var storyboard = new Storyboard();

            // 调用故事板帮助类，添加登录页面从顶部向底部退出的动画
            storyboard.AddSlideToBottom(second, element.ActualHeight, KeepMargin: KeepMargin);

            // 调用故事板帮助类，添加淡出的动画
            storyboard.AddFadeOut(second);

            // 运行动画
            storyboard.Begin(element);

            // 运行完动画，设置页面为可见
            if (second == 0)
                element.Visibility = Visibility.Visible;

            // 等待完成
            await Task.Delay((int)second * 1000);

            element.Visibility = Visibility.Hidden;
        }

        /// <summary>
        /// 设置页面的退出动画
        /// </summary>
        /// <param name="element"></param>
        /// <param name="second"></param>
        /// <param name="KeepMargin"></param>
        /// <returns></returns>
        public static async Task BarAttachedSlideAndFadeOutToBottomAsync(this FrameworkElement element, float second = 0.3f, bool KeepMargin = true)
        {

            // 创建故事板
            var storyboard = new Storyboard();

            // 调用故事板帮助类，添加登录页面从顶部向底部退出的动画
            storyboard.AddSlideToBottom(second, element.ActualHeight, KeepMargin: KeepMargin);

            // 调用故事板帮助类，添加淡出的动画
            storyboard.AddFadeOut(second);

            // 运行动画
            storyboard.Begin(element);

            // 运行完动画，设置页面为可见
            if (second == 0)
                element.Visibility = Visibility.Visible;

            // 等待完成
            await Task.Delay((int)second * 1000);

            //element.Visibility = Visibility.Hidden;
        }

        #endregion

        #region Slide In From Top
        /// <summary>
        /// 框架元素从底部滑入动画和淡入的动画--定义扩展方法，让所有FrameWorkElememt对象都能调用此方法
        /// 附件菜单从底部滑入
        /// FrameWorkElememt类的扩展方法
        /// </summary>
        /// <param name="element"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public static async Task SlideAndFadeInFromTopAsync(this FrameworkElement element, float second = 0.3f, bool KeepMargin = true)
        {
            // 创建故事板
            var storyboard = new Storyboard();

            // 调用故事板帮助类，添加从底部滑入的动画
            storyboard.AddSlideFromTop(second, element.ActualHeight, KeepMargin: KeepMargin);

            // 调用故事板帮助类，添加淡入效果 - 透明度从0到1
            storyboard.AddFadeIn(second);

            // 在目标页面上开始运行动画
            storyboard.Begin(element);

            // 确保页面可见（在动画开始前是隐藏的）
            if (second != 0)
                element.Visibility = Visibility.Visible;

            // 等待动画完成（将秒转换为毫秒）
            await Task.Delay((int)second * 1000);
        }

        /// <summary>
        /// 框架元素从顶部向底部退出动画和淡出的动画--FrameWorkElememt类的扩展方法
        /// 附件菜单向底部退出
        /// FrameWorkElememt类的扩展方法
        /// </summary>
        /// <param name="element"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public static async Task SlideAndFadeOutToTopAsync(this FrameworkElement element, float second = 0.3f, bool KeepMargin = true)
        {
            // 创建故事板
            var storyboard = new Storyboard();

            // 调用故事板帮助类，添加登录页面从顶部向底部退出的动画
            storyboard.AddSlideToTop(second, element.ActualHeight, KeepMargin: KeepMargin);

            // 调用故事板帮助类，添加淡出的动画
            storyboard.AddFadeOut(second);

            // 运行动画
            storyboard.Begin(element);

            // 运行完动画，设置页面为不可见
            if (second != 0)
                element.Visibility = Visibility.Visible;

            // 等待完成
            await Task.Delay((int)second * 1000);

            element.Visibility = Visibility.Hidden;
        }

        #endregion

        #region Fade In / Out
        /// <summary>
        /// 淡入动画
        /// FrameWorkElememt类的扩展方法
        /// </summary>
        /// <param name="element"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public static async Task FadeInAsync(this FrameworkElement element, float second = 0.3f)
        {
            // 创建故事板
            var storyboard = new Storyboard();

            // 调用故事板帮助类，添加淡入效果 - 透明度从0到1
            storyboard.AddFadeIn(second);

            // 在目标页面上开始运行动画
            storyboard.Begin(element);

            // 确保页面可见（在动画开始前是隐藏的）
            if (second != 0)
                element.Visibility = Visibility.Visible;

            // 等待动画完成（将秒转换为毫秒）
            await Task.Delay((int)second * 1000);
        }

        /// <summary>
        /// 淡出动画
        /// FrameWorkElememt类的扩展方法
        /// </summary>
        /// <param name="element"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public static async Task FadeOutAsync(this FrameworkElement element, float second = 0.3f)
        {
            // 创建故事板
            var storyboard = new Storyboard();

            // 调用故事板帮助类，添加淡出的动画
            storyboard.AddFadeOut(second);

            // 运行动画
            storyboard.Begin(element);

            // 运行完动画，设置页面为可见
            if (second != 0)
                element.Visibility = Visibility.Visible;

            // 等待完成
            await Task.Delay((int)second * 1000);

            // 隐藏元素
            element.Visibility = Visibility.Collapsed;
        }

        #endregion
    }
}
