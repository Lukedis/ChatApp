
using System.Globalization;
using System.Windows.Data;

namespace Chat_App
{
    [ValueConversion(typeof(IconType), typeof(string))]
    public class IconTypeToFontAwesome : BaseValueConverter<IconTypeToFontAwesome>
    {
        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var iconString = (IconType)value;

            switch (iconString)
            {
                case IconType.File:
                    return "\ue185";

                case IconType.Picture:
                    return "\uf302";

                case IconType.Header:
                    return "\uf630";
                
                case IconType.Exit:
                    return "\uf08b";

                default:
                    return null;
            }
        }

        public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
