
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace Chat_App
{
    /// <summary>
    /// 用于任何页面的动画
    /// </summary>
    public static class FrameWorkElementAnimations
    {
        /// <summary>
        /// 页面从右侧滑入动画和淡入的动画--定义扩展方法，让所有Page对象都能调用此方法
        /// </summary>
        /// <param name="page"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public static async Task SlideAndFadeInFromRightAsync(this Page page, float second)
        {
            // 创建故事板
            var storyboard = new Storyboard();

            // 调用故事板扩展方法，添加页面从右侧滑入的动画
            storyboard.AddSlideFromRight(second, page.WindowWidth);

            // 调用故事板扩展方法，添加淡入效果 - 透明度从0到1
            storyboard.AddFadeIn(second);

            // 在目标页面上开始运行动画
            storyboard.Begin(page);

            // 确保页面可见（在动画开始前是隐藏的）
            page.Visibility = Visibility.Visible;

            // 等待动画完成（将秒转换为毫秒）
            await Task.Delay((int)second * 1000);
        }

        /// <summary>
        /// 页面从左侧退出动画和淡出的动画--Page类的扩展方法
        /// </summary>
        /// <param name="page"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        public static async Task SlideAndFadeOutToLeftAsync(this Page page, float second)
        {
            // 创建故事板
            var storyboard = new Storyboard();

            // 调用故事板扩展方法，添加页面从左侧退出的动画
            storyboard.AddSlideToLeft(second, page.WindowWidth);

            // 调用故事板扩展方法，添加淡出的动画
            storyboard.AddFadeOut(second);

            // 运行动画
            storyboard.Begin(page);

            // 运行完动画，设置页面为不可见
            page.Visibility = Visibility.Visible;

            // 等待完成
            await Task.Delay((int)second * 1000); 
        }
    }
}
