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
using System.Windows.Shapes;

namespace Knigograd.ClientWPF.Views
{
    /// <summary>
    /// Логика взаимодействия для AddEditBookWindow.xaml
    /// </summary>
    public partial class AddEditBookWindow : Window
    {
        BookEditorViewModel _viewModel;
        public AddEditBookWindow(ApiService apiService, AuthService authService, int? bookId = null)
        {
            InitializeComponent(); 
            _viewModel = new BookEditorViewModel(apiService, authService, bookId);
            DataContext = _viewModel;
            Owner = Application.Current.MainWindow;
            if (!string.IsNullOrEmpty(titleBox.Text))
            {
                _viewModel.Title = titleBox.Text;
            }
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_viewModel != null)
            {
                _viewModel.Title = titleBox.Text;
            }
        }
    }
}
