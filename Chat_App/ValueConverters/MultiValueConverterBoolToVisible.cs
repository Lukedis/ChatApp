using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace Chat_App
{
    /// <summary>
    ///  多绑定值转换器
    /// </summary>
    public class MultiValueConverterBoolToVisible : MarkupExtension, IMultiValueConverter
    {
        private static MultiValueConverterBoolToVisible _converter;

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return _converter ??= new MultiValueConverterBoolToVisible();
        }

        /// <summary>
        /// 值转换器
        /// </summary>
        /// <param name="values"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            foreach (object value in values)
            {
                if (value is bool boolValue && boolValue)
                {
                    // 有parameter时：true → Visible, false → Hidden/Collapsed
                    // 无parameter时：true → Hidden, false → Visible
                    return parameter == null ? Visibility.Hidden : Visibility.Visible;
                }

            }
            // 所有值都为false时的处理
            return parameter == null ? Visibility.Visible : Visibility.Collapsed;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}