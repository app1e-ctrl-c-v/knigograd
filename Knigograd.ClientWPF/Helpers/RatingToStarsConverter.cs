using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Knigograd.ClientWPF.Helpers
{
    public class RatingToStarsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int rating = 0;
            if (value is int intValue)
                rating = intValue;
            else if (value is int nullableInt)
                rating = 0;

            int maxStars = 5;
            if (parameter != null)
                int.TryParse(parameter.ToString(), out maxStars);

            string stars = "";
            for (int i = 0; i < maxStars; i++)
            {
                stars += i < rating ? "★" : "☆";
            }
            return stars;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
