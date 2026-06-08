using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Knigograd.ClientWPF.Helpers
{
    public class BoolToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool boolValue = value is true;
            string trueText = "Да";
            string falseText = "Нет";

            if (parameter != null)
            {
                string[] parts = parameter.ToString().Split('|');
                if (parts.Length > 0) trueText = parts[0];
                if (parts.Length > 1) falseText = parts[1];
            }

            return boolValue ? trueText : falseText;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
