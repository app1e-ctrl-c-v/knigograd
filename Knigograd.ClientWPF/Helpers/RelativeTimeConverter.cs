using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Knigograd.ClientWPF.Helpers
{
    public class RelativeTimeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is DateTime date))
                return "";

            var diff = DateTime.Now - date;

            if (diff.TotalSeconds < 60)
                return "только что";
            else if (diff.TotalMinutes < 60)
                return $"{(int)diff.TotalMinutes} мин. назад";
            else if (diff.TotalHours < 24)
                return $"{(int)diff.TotalHours} ч. назад";
            else if (diff.TotalDays < 7)
                return $"{(int)diff.TotalDays} дн. назад";
            else if (diff.TotalDays < 30)
                return $"{(int)(diff.TotalDays / 7)} нед. назад";
            else if (diff.TotalDays < 365)
                return $"{(int)(diff.TotalDays / 30)} мес. назад";
            else
                return $"{(int)(diff.TotalDays / 365)} г. назад";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
