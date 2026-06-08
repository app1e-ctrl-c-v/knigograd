using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Knigograd.ClientWPF.Services
{
    public static class ImagePickerService
    {
        public static byte[] PickImage()
        {
            int maxSizeMB = 5;
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.gif;*.webp",
                Title = "Выберите изображение"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                var fileInfo = new FileInfo(openFileDialog.FileName);

                if (fileInfo.Length > maxSizeMB * 1024 * 1024)
                {
                    MessageBox.Show($"Файл слишком большой! Максимальный размер: {maxSizeMB} МБ",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return null;
                }

                try
                {
                    return File.ReadAllBytes(openFileDialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка чтения файла: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return null;
                }
            }

            return null;
        }
    }
}