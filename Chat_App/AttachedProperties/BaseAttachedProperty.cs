using Chat_App.Animations;
using System;
using System.Windows;

namespace Chat_App
{
    /// <summary>
    /// 【附加属性的基类】
    /// 用于简化附加属性（Attached Property）的声明和实现。
    /// 通过继承这个类，可以快速创建自定义的附加属性，
    /// 而无需每次都重复 RegisterAttached、PropertyMetadata 等模板代码。
    /// </summary>
    /// <typeparam name="Parent">继承类的类型（自己）</typeparam>
    /// <typeparam name="Property">附加属性的数据类型</typeparam>
    public abstract class BaseAttachedProperty<Parent, Property>
        where Parent :  new()
    {
        #region Public Events

        /// <summary>
        /// 当附加属性的值发生变化时触发的事件
        /// 参数：
        /// - DependencyObject：触发事件的对象（控件）
        /// - DependencyPropertyChangedEventArgs：事件信息（旧值、新值等）
        /// </summary>
        public event Action<DependencyObject, DependencyPropertyChangedEventArgs> ValueChanged = (sender, e) => { };


        /// <summary>
        /// 当附加属性的值发生变化时触发的事件
        /// 参数：
        /// - DependencyObject：触发事件的对象（控件）
        /// - DependencyPropertyChangedEventArgs：事件信息（旧值、新值等）
        /// </summary>
        public event Action<DependencyObject, object> ValueUptated = (sender, basevalue) => { };

        #endregion

        #region Public Properties

        /// <summary>
        /// 静态实例（单例模式）
        /// 每个继承此类的子类都会有自己独立的 Instance。
        /// 用于在静态方法中访问非静态的成员（如 OnValueChanged）。
        /// </summary>
        public static Parent Instance { get; private set; } = new Parent();

        #endregion

        #region Attached Properties Definitions

        /// <summary>
        /// 实际注册的附加属性对象。
        /// 参数说明：
        /// - "Value"：属性名（所有附加属性类统一命名为 Value）
        /// - typeof(Property)：属性的数据类型
        /// - typeof(BaseAttachedProperty<Parent, Property>)：属性的宿主类
        /// - new PropertyMetadata(...): 附加属性的元数据，包括默认值和回调函数
        /// </summary>
        public static readonly DependencyProperty ValueProperty = DependencyProperty.RegisterAttached(
            "Value",                                      // 属性名
            typeof(Property),                             // 属性类型
            typeof(BaseAttachedProperty<Parent, Property>),// 宿主类型
           
            new PropertyMetadata(
                default(Property),
                new PropertyChangedCallback(OnValuePropertyChanged),
                // 强制回调函数
                new CoerceValueCallback(OnValuePropertyUpdated)
                )); // 属性变化回调



        /// <summary>
        /// 获取附加属性的当前值。
        /// </summary>
        /// <param name="d">要获取值的控件对象</param>
        /// <returns>返回属性的当前值</returns>
        public static Property GetValue(DependencyObject d) => (Property)d.GetValue(ValueProperty);

        /// <summary>
        /// 设置附加属性的值。
        /// 实际上是调用 WPF 的 SetValue 方法。
        /// </summary>
        /// <param name="d">目标控件</param>
        /// <param name="value">要设置的新值</param>
        public static void SetValue(DependencyObject d, Property value) => d.SetValue(ValueProperty, value);



        /// <summary>
        /// 当附加属性的值发生变化时会被 WPF 框架自动调用。
        /// </summary>
        /// <param name="d">DependencyObject —— 触发事件的控件（例如 PasswordBox）</param>
        /// <param name="e">DependencyPropertyChangedEventArgs —— 包含新旧值的信息</param>
        private static void OnValuePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            // 调用子类的虚方法（让子类自定义属性变化逻辑）
            (Instance as BaseAttachedProperty<Parent, Property>)?.OnValueChanged(d, e);

            // 触发外部绑定的事件监听（如果外部订阅了 ValueChanged）
            (Instance as BaseAttachedProperty<Parent, Property>)?.ValueChanged(d, e);
        }

        /// <summary>
        /// 当附加属性的值发生变化时,即使值没有发生改变也会被 WPF 框架自动调用。
        /// </summary>
        /// <param name="d">DependencyObject —— 触发事件的控件（例如 PasswordBox）</param>
        /// <param name="e">DependencyPropertyChangedEventArgs —— 包含新旧值的信息</param>
        private static object OnValuePropertyUpdated(DependencyObject d, object basevalue)
        {
            // 调用子类的虚方法（让子类自定义属性变化逻辑）
            (Instance as BaseAttachedProperty<Parent, Property>)?.OnValueUpdated(d, basevalue);

            // 触发外部绑定的事件监听（如果外部订阅了 ValueChanged）
            (Instance as BaseAttachedProperty<Parent, Property>)?.ValueUptated(d, basevalue);

            return basevalue;
        }


        #endregion

        #region Event Methods

        /// <summary>
        /// 当属性值发生改变时调用。
        /// 默认不执行任何操作，通常由子类重写以实现自定义逻辑。
        /// 例如：
        /// - 监听 PasswordBox.PasswordChanged
        /// - 更新 UI 状态（如显示/隐藏占位符）
        /// </summary>
        /// <param name="sender">触发事件的控件</param>
        /// <param name="e">包含新旧值信息的事件参数</param>
        public virtual void OnValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e) { }

        /// <summary>
        /// 当属性值发生改变时调用。
        /// 默认不执行任何操作，通常由子类重写以实现自定义逻辑。
        /// 例如：
        /// - 监听 PasswordBox.PasswordChanged
        /// - 更新 UI 状态（如显示/隐藏占位符）
        /// </summary>
        /// <param name="sender">触发事件的控件</param>
        /// <param name="e">包含新旧值信息的事件参数</param>
        public virtual void OnValueUpdated(DependencyObject sender, object value) { }
     

        #endregion
    }
}
