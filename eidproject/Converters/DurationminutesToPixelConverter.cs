using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace eidproject.Converters
{
    public class DurationminutesToPixelConverter : IValueConverter
    {
        private const double PixelPerHour = 35;

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            
            if(value is int duration)
            {
                var pixels= (duration/60.0) * PixelPerHour;
                return pixels;
            }
            return 0; ;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}

