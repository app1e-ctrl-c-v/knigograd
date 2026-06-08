using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Knigograd.ClientWPF.Helpers
{

    public class BookStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int status = value as int? ?? 1;

            switch (status)
            {
                case 1:
                    return "📝 Черновик";
                case 2:
                    return "📖 Опубликовано";
                case 3:
                    return "✅ Завершено";
                default:
                    return "❓ Неизвестно";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}