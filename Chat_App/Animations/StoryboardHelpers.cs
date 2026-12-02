

using System.Windows.Media.Animation;
using System.Windows;

namespace Chat_App
{
    /// <summary>
    /// 用于制作动画的故事板静态类
    /// </summary>
    public static class StoryboardHelpers
    {

        #region Slide To/From Left

        /// <summary>
        /// 添加左侧划入的动画--Storyboard类的扩展方法
        /// </summary>
        /// <param name="storyboard">添加一个故事板</param>
        /// <param name="seconds">动画的持续时间</param>
        /// <param name="offset">滑动的距离（整个窗口宽度）</param>
        /// <param name="decelerationRation">减速比</param>
        public static void AddSlideFromLeft(this Storyboard storyboard, float seconds, double offset, float decelerationRation = 0.9f, bool KeepMargin = true)
        {
            // 创建动画
            var animation = new ThicknessAnimation
            {
                Duration = new Duration(TimeSpan.FromSeconds(seconds)),
                From = new Thickness(-offset, 0, KeepMargin ? offset : 0, 0),
                To = new Thickness(0),
                DecelerationRatio = decelerationRation
            };
            // 设置目标属性
            Storyboard.SetTargetProperty(animation, new PropertyPath("Margin"));
            // 添加动画到故事板
            storyboard.Children.Add(animation);
        }

        /// <summary>
        /// 添加从左侧退出的动画--Storyboard类的扩展方法
        /// </summary>
        /// <param name="storyboard"></param>
        /// <param name="seconds"></param>
        /// <param name="offset"></param>
        /// <param name="decelerationRation"></param>
        public static void AddSlideToLeft(this Storyboard storyboard, float seconds, double offset, float decelerationRation = 0.9f, bool KeepMargin = true)
        {
            // 创建的动画
            var animation = new ThicknessAnimation
            {
                Duration = new Duration(TimeSpan.FromSeconds(seconds)),
                From = new Thickness(0),
                To = new Thickness(-offset, 0, KeepMargin ? offset : 0, 0),
                DecelerationRatio = decelerationRation,
            };
            // 设置目标属性
            Storyboard.SetTargetProperty(animation, new PropertyPath("Margin"));
            // 添加动画到故事板
            storyboard.Children.Add(animation);
        }
        #endregion

        #region Slide To/From Right

        /// <summary>
        /// 添加从右侧划入的动画--Storyboard类的扩展方法
        /// </summary>
        /// <param name="storyboard">添加一个故事板</param>
        /// <param name="seconds">动画的持续时间</param>
        /// <param name="offset">滑动的距离（整个窗口宽度）</param>
        /// <param name="decelerationRation">减速比</param>
        public static void AddSlideFromRight(this Storyboard storyboard, float seconds, double offset, float decelerationRation = 0.9f, bool KeepMargin = true)
        {
            // 创建动画
            var animation = new ThicknessAnimation
            {
                Duration = new Duration(TimeSpan.FromSeconds(seconds)),
                From = new Thickness(KeepMargin ? offset : 0, 0, -offset, 0),
                To = new Thickness(0),
                DecelerationRatio = decelerationRation
            };
            // 设置目标属性
            Storyboard.SetTargetProperty(animation, new PropertyPath("Margin"));
            // 添加动画到故事板
            storyboard.Children.Add(animation);
        }

        /// <summary>
        /// 添加从右侧退出的动画--Storyboard类的扩展方法
        /// </summary>
        /// <param name="storyboard"></param>
        /// <param name="seconds"></param>
        /// <param name="offset"></param>
        /// <param name="decelerationRation"></param>
        public static void AddSlideToRight(this Storyboard storyboard, float seconds, double offset, float decelerationRation = 0.9f, bool KeepMargin = true)
        {
            // 创建的动画
            var animation = new ThicknessAnimation
            {
                Duration = new Duration(TimeSpan.FromSeconds(seconds)),
                From = new Thickness(0),
                To = new Thickness(KeepMargin ? offset : 0, 0, -offset, 0),
                DecelerationRatio = decelerationRation,
            };
            // 设置目标属性
            Storyboard.SetTargetProperty(animation, new PropertyPath("Margin"));
            // 添加动画到故事板
            storyboard.Children.Add(animation);
        }

        #endregion

        #region Fade In/Out


        /// <summary>
        /// 添加淡入的动画--Storyboard类的扩展方法
        /// </summary>
        /// <param name="storyboard"></param>
        /// <param name="seconds"></param>
        public static void AddFadeIn(this Storyboard storyboard, float seconds)
        {
            // 创建动画
            var animation = new DoubleAnimation
            {
                Duration = new Duration(TimeSpan.FromSeconds(seconds)),
                From = 0,
                To = 1,
            };
            // 设置目标属性，指定动画要控制的属性
            Storyboard.SetTargetProperty(animation, new PropertyPath("Opacity"));

            // 将创建好的动画对象添加到故事板中
            storyboard.Children.Add(animation);
        }

        /// <summary>
        /// 添加淡出的动画--Storyboard类的扩展方法
        /// </summary>
        /// <param name="storyboard"></param>
        /// <param name="seconds"></param>
        public static void AddFadeOut(this Storyboard storyboard, float seconds)
        {
            // 创建动画
            var animation = new DoubleAnimation
            {
                Duration = new Duration(TimeSpan.FromSeconds(seconds)),
                From = 1,
                To = 0,
            };
            // 设置目标属性，指定动画要控制的属性
            Storyboard.SetTargetProperty(animation, new PropertyPath("Opacity"));
            // 将创建好的动画对象添加到故事板中
            storyboard.Children.Add(animation);
        }

        #endregion

        #region Slide To/From Bottom

        /// <summary>
        /// 添加从底部滑入的动画--Storyboard类的扩展方法
        /// </summary>
        /// <param name="storyboard">添加一个故事板</param>
        /// <param name="seconds">动画的持续时间</param>
        /// <param name="offset">滑动的距离（整个窗口宽度）</param>
        /// <param name="decelerationRation">减速比</param>
        public static void AddSlideFromBottom(this Storyboard storyboard, float seconds, double offset, float decelerationRation = 0.9f, bool KeepMargin = true)
        {
            // 创建动画
            var animation = new ThicknessAnimation
            {
                Duration = new Duration(TimeSpan.FromSeconds(seconds)),
                From = new Thickness(0, KeepMargin ? offset : 0, 0, -offset),
                To = new Thickness(0),
                DecelerationRatio = decelerationRation
            };
            // 设置目标属性
            Storyboard.SetTargetProperty(animation, new PropertyPath("Margin"));
            // 添加动画到故事板
            storyboard.Children.Add(animation);
        }

        /// <summary>
        /// 添加从顶部向底部的动画--Storyboard类的扩展方法
        /// </summary>
        /// <param name="storyboard"></param>
        /// <param name="seconds"></param>
        /// <param name="offset"></param>
        /// <param name="decelerationRation"></param>
        public static void AddSlideToBottom(this Storyboard storyboard, float seconds, double offset, float decelerationRation = 0.9f, bool KeepMargin = true)
        {
            // 创建的画
            var animation = new ThicknessAnimation
            {
                Duration = new Duration(TimeSpan.FromSeconds(seconds)),
                From = new Thickness(0),
                To = new Thickness(0, KeepMargin ? offset : 0, 0, -offset),
                DecelerationRatio = decelerationRation,
            };
            // 设置目标属性
            Storyboard.SetTargetProperty(animation, new PropertyPath("Margin"));
            // 添加动画到故事板
            storyboard.Children.Add(animation);
        }
        #endregion

        #region Slide To/From Top

        /// <summary>
        /// 添加从底部滑入的动画--Storyboard类的扩展方法
        /// </summary>
        /// <param name="storyboard">添加一个故事板</param>
        /// <param name="seconds">动画的持续时间</param>
        /// <param name="offset">滑动的距离（整个窗口宽度）</param>
        /// <param name="decelerationRation">减速比</param>
        public static void AddSlideFromTop(this Storyboard storyboard, float seconds, double offset, float decelerationRation = 0.9f, bool KeepMargin = true)
        {
            // 创建动画
            var animation = new ThicknessAnimation
            {
                Duration = new Duration(TimeSpan.FromSeconds(seconds)),
                From = new Thickness(0, -offset, 0, KeepMargin ? offset : 0),
                To = new Thickness(0),
                DecelerationRatio = decelerationRation
            };
            // 设置目标属性
            Storyboard.SetTargetProperty(animation, new PropertyPath("Margin"));
            // 添加动画到故事板
            storyboard.Children.Add(animation);
        }

        /// <summary>
        /// 添加从顶部向底部的动画--Storyboard类的扩展方法
        /// </summary>
        /// <param name="storyboard"></param>
        /// <param name="seconds"></param>
        /// <param name="offset"></param>
        /// <param name="decelerationRation"></param>
        public static void AddSlideToTop(this Storyboard storyboard, float seconds, double offset, float decelerationRation = 0.9f, bool KeepMargin = true)
        {
            // 创建的画
            var animation = new ThicknessAnimation
            {
                Duration = new Duration(TimeSpan.FromSeconds(seconds)),
                From = new Thickness(0),
                To = new Thickness(0, -offset, 0, KeepMargin ? offset : 0),
                DecelerationRatio = decelerationRation,
            };
            // 设置目标属性
            Storyboard.SetTargetProperty(animation, new PropertyPath("Margin"));
            // 添加动画到故事板
            storyboard.Children.Add(animation);
        }
        #endregion
    }
}
