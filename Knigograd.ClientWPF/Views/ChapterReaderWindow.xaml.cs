using Knigograd.ClientWPF.Services;
using Knigograd.ClientWPF.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Knigograd.ClientWPF.Views
{
    /// <summary>
    /// Логика взаимодействия для ChapterReaderWindow.xaml
    /// </summary>
    public partial class ChapterReaderWindow : Window
    {
        private readonly ChapterReaderViewModel _viewModel;
        public ChapterReaderWindow(ApiService apiService, AuthService authService, int chapterId, int bookId)
        {
            InitializeComponent();
            _viewModel = new ChapterReaderViewModel(apiService, authService, chapterId, bookId);
            DataContext = _viewModel;
            Owner = Application.Current.MainWindow;
        }
    }
}
