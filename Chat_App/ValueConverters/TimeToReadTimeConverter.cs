

using System.Globalization;
using System.Windows.Data;

namespace Chat_App
{
    [ValueConversion(typeof(DateTimeOffset), typeof(string))]
    public class TimeToReadTimeConverter : BaseValueConverter<TimeToReadTimeConverter>
    {
        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var time = (DateTimeOffset)value;

            if (time == DateTimeOffset.MinValue) return string.Empty;

            if (time.Date == DateTimeOffset.UtcNow.Date)
                return $"已读: {time.ToLocalTime().ToString("HH:mm")}";

            return $"已读: {time.ToLocalTime().ToString("HH:mm, MMM dd")}";
        }

        public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
