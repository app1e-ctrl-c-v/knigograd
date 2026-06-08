using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace Knigograd.ClientWPF.Helpers
{
    public static class ImageHelper
    {
        public static BitmapImage ByteArrayToBitmapImage(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0)
                return null;

            try
            {
                var bitmap = new BitmapImage();
                using (var stream = new MemoryStream(imageData))
                {
                    bitmap.BeginInit();
                    bitmap.StreamSource = stream;
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                }
                return bitmap;
            }
            catch
            {
                return null;
            }
        }

        public static BitmapImage LoadPlaceholder(string placeholderName)
        {
            try
            {
                var uri = new Uri($"pack://application:,,,/Styles/{placeholderName}");
                var bitmap = new BitmapImage(uri);
                return bitmap;
            }
            catch
            {
                return null;
            }
        }
    }
}
