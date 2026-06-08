using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Knigograd.ClientWPF.Helpers
{
    public class UserRoleConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string role = value as string;

            if (string.IsNullOrEmpty(role))
                return "👤 Пользователь";

            switch (role.ToLower())
            {
                case "admin":
                    return "👑 Администратор";
                case "author":
                    return "✍️ Автор";
                case "user":
                    return "👤 Читатель";
                default:
                    return "👤 Пользователь";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
