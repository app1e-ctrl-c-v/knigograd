using Knigograd.ClientWPF.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace Knigograd.ClientWPF.Helpers
{
    public class RatingToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            const int maxStars = 5;
            const int likesPerStar = 100;

            int likesCount = 0;
            if (value is int intValue)
                likesCount = intValue;
            else if (value is Book book && book.LikesCount != 0)
                likesCount = book.LikesCount;

            var starsCount = (int)Math.Floor((double)likesCount / likesPerStar);

            if (starsCount >= 5)
                return "#27AE60"; // Зеленый - 500+ лайков
            else if (starsCount >= 4)
                return "#2ECC71"; // Светло-зеленый - 400+ лайков
            else if (starsCount >= 3)
                return "#F39C12"; // Оранжевый - 300+ лайков
            else if (starsCount >= 2)
                return "#E67E22"; // Темно-оранжевый - 200+ лайков
            else if (starsCount >= 1)
                return "#E74C3C"; // Красный - 100+ лайков
            else
                return "#95A5A6"; // Серый - менее 100 лайков
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
