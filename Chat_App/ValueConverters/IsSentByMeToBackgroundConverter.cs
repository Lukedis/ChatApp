using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace Chat_App
{
    [ValueConversion(typeof(Boolean), typeof(Color))]
    public class IsSentByMeToBackgroundConverter : BaseValueConverter<IsSentByMeToBackgroundConverter>
    {
        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value 
                ? Application.Current.FindResource("IconWindowButtonBrush") 
                : Application.Current.FindResource("BackgroundLightSteelBlue3Brush");
        }

        public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
