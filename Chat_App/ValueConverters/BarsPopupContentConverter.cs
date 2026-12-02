
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Chat_App
{
    [ValueConversion(typeof(ChatAttachmentPopupMenuViewModel), typeof(BarsVerticalMenu))]
    public class BarsPopupContentConverter : BaseValueConverter<BarsPopupContentConverter>
    {
        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ChatAttachmentPopupBarsViewModel basePopup)
                return new BarsVerticalMenu { DataContext = basePopup.Content };

            return null;
        }

        public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
