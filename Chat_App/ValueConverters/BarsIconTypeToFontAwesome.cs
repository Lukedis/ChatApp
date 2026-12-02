
using System.Globalization;
using System.Windows.Data;

namespace Chat_App
{
    [ValueConversion(typeof(IconBarsType), typeof(string))]
    public class BarsIconTypeToFontAwesome : BaseValueConverter<BarsIconTypeToFontAwesome>
    {
        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var iconString = (IconBarsType)value;

            switch (iconString)
            {
               case IconBarsType.Delete:
                   return "\uf2ed";

               case IconBarsType.Help:
                   return "\uf059";

                case IconBarsType.Exit:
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
