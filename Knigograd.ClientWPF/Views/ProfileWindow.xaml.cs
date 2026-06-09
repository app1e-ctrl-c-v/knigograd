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
    /// Логика взаимодействия для ProfileWindow.xaml
    /// </summary>
    public partial class ProfileWindow : Window
    {
        private readonly ProfileViewModel _viewModel;

        public ProfileWindow(ApiService apiService, AuthService authService)
        {
            InitializeComponent();
            _viewModel = new ProfileViewModel(apiService, authService);
            DataContext = _viewModel;
            Owner = Application.Current.MainWindow;
        }

        private void Book_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var book = border?.Tag as Book;
            if (book != null)
            {
                System.Diagnostics.Debug.WriteLine($"Book clicked: {book.Title}, AuthorId: {book.AuthorId}");
                var parentTab = FindParentTabItem(border);
                if (parentTab != null)
                {
                    var header = parentTab.Header.ToString();
                    if (header.Contains("Черновики"))
                    {
                        _viewModel.SelectedDraftBook = book;
                        _viewModel.SelectedPublishedBook = null;
                        _viewModel.SelectedCompletedBook = null;
                        _viewModel.SelectedFavoriteBook = null;
                    }
                    else if (header.Contains("Опубликованные"))
                    {
                        _viewModel.SelectedDraftBook = null;
                        _viewModel.SelectedPublishedBook = book;
                        _viewModel.SelectedCompletedBook = null;
                        _viewModel.SelectedFavoriteBook = null;
                    }
                    else if (header.Contains("Завершенные"))
                    {
                        _viewModel.SelectedDraftBook = null;
                        _viewModel.SelectedPublishedBook = null;
                        _viewModel.SelectedCompletedBook = book;
                        _viewModel.SelectedFavoriteBook = null;
                    }
                    else if (header.Contains("Избранное"))
                    {
                        _viewModel.SelectedDraftBook = null;
                        _viewModel.SelectedPublishedBook = null;
                        _viewModel.SelectedCompletedBook = null;
                        _viewModel.SelectedFavoriteBook = book;
                    }
                }

                _viewModel.OpenBookCommand.Execute(null);
            }
        }
        private TabItem FindParentTabItem(DependencyObject child)
        {
            var parent = VisualTreeHelper.GetParent(child);
            while (parent != null && !(parent is TabItem))
            {
                parent = VisualTreeHelper.GetParent(parent);
            }
            return parent as TabItem;
        }
        private void HistoryItem_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var historyItem = border?.Tag as ReadingHistoryDto;
            if (historyItem != null && historyItem.Chapter != null)
            {
            }
        }
    }
}