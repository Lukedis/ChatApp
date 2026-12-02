using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Markup;

namespace Chat_App
{
    /// <summary>
    /// 值转换器的基类
    /// </summary>
    /// <typeparam name="T">传入的类型</typeparam>
    public abstract class BaseValueConverter<T> : MarkupExtension, IValueConverter
        where T : class, new()
    {
        #region Private Members

        /// <summary>
        /// 传入类型的静态单例
        /// </summary>
        private static T? _Converter = null;

        #endregion

        #region Markup Extension Methdos

        /// <summary>
        /// 标记扩展{local:ApplicationPageValueConverter}中的类型
        /// </summary>
        /// <param name="serviceProvider"></param>
        /// <returns></returns>
        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            //返回传入类型的实例
            return _Converter ??= new T();
        }

        #endregion

        #region ValueConverter Methods

        /// <summary>
        /// 转换方法
        /// </summary>
        /// <param name="value">绑定源（Source）的值，即你要转换的原始数据</param>
        /// <param name="targetType">绑定目标（Target）的属性类型</param>
        /// <param name="parameter">在 XAML 中通过 ConverterParameter 传入的附加参数（可选）</param>
        /// <param name="culture">当前区域信息，用于数字/日期格式化等文化相关转换</param>
        /// <returns></returns>
        public abstract object Convert(object value, Type targetType, object parameter, CultureInfo culture);


        public abstract object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture);

       
  


        #endregion
    }
}
