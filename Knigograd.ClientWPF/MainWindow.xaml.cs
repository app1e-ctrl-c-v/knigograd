using Knigograd.ClientWPF.Models;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Knigograd.ClientWPF
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        
        private readonly MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();

            var apiService = new ApiService();
            var authService = new AuthService(apiService);

            _viewModel = new MainViewModel(apiService, authService);
            DataContext = _viewModel;
        }

        public MainWindow(ApiService apiService, AuthService authService) : this()
        {
            _viewModel = new MainViewModel(apiService, authService);
            DataContext = _viewModel;
        }

        private void BookCard_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var book = border?.Tag as Book;
            if (book != null)
            {
                _viewModel.SelectedBook = book;
                _viewModel.OpenBookDetailsCommand.Execute(null);
            }
        }
    }

}
