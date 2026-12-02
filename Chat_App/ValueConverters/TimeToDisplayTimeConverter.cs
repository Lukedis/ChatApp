

using System.Globalization;
using System.Windows.Data;

namespace Chat_App
{
    [ValueConversion(typeof(DateTimeOffset), typeof(string))]
    public class TimeToDisplayTimeConverter : BaseValueConverter<TimeToDisplayTimeConverter>
    {
        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not DateTimeOffset time) return string.Empty;

            // 本地时间
            var localTime = time.ToLocalTime();
            // 现在
            var now = DateTimeOffset.Now;

            // 如果是今天则显示时间
            if (localTime.Date == now.Date) return localTime.ToString("HH:mm", culture);
            // 如果是今年,显示月日和时间
            if (localTime.Year == now.Year) return localTime.ToString("HH:mm, MMM dd", culture);
            // 其他情况显示完整日期
            return localTime.ToString("HH:mm, yyyy-MMM-dd", culture);
        }

        public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
