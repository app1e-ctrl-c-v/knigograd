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
    /// Логика взаимодействия для BookDetailWindow.xaml
    /// </summary>
    public partial class BookDetailWindow : Window
    {
        private readonly int _bookId;
        private readonly ApiService _apiService;
        private readonly AuthService _authService;
        private BookDetailViewModel _viewModel;

        public BookDetailWindow(int bookId, ApiService apiService, AuthService authService)
        {
            InitializeComponent();
            _bookId = bookId;
            _apiService = apiService;
            _authService = authService;
            _viewModel = new BookDetailViewModel(apiService, authService);
            DataContext = _viewModel;
            Loaded += async (s, e) => await LoadBookDetails();
        }
        private void Chapter_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var chapter = border?.Tag as ChapterModel;
            if (chapter != null)
            {
                var readerWindow = new ChapterReaderWindow(_apiService, _authService, chapter.ChapterId, _bookId);
                readerWindow.Owner = this;
                readerWindow.ShowDialog();
            }
        }
        private async Task LoadBookDetails()
        {
            try
            {
                _viewModel.IsLoading = true;
                var book = await _apiService.GetBook(_bookId);
                _viewModel.Book = book;

                await _viewModel.LoadChapters();

                if (_authService.IsAuthenticated)
                {
                    _viewModel.IsFavorite = await CheckIsFavorite();
                    _viewModel.IsLiked = await CheckIsLiked();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки книги: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
            finally
            {
                _viewModel.IsLoading = false;
            }
        }

        private async Task<bool> CheckIsFavorite()
        {
            try
            {
                return await _apiService.CheckFavorite(_authService.CurrentUser.UserId, _bookId);
            }
            catch { return false; }
        }

        private async Task<bool> CheckIsLiked()
        {
            try
            {
                return await _apiService.CheckLike(_authService.CurrentUser.UserId, _bookId);
            }
            catch { return false; }
        }

        private async void AddToFavorites_Click(object sender, RoutedEventArgs e)
        {
            if (!_authService.IsAuthenticated)
            {
                MessageBox.Show("Войдите в аккаунт", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                await _apiService.AddFavorite(_authService.CurrentUser.UserId, _bookId);
                _viewModel.IsFavorite = true;
                MessageBox.Show("Добавлено в избранное", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void RemoveFromFavorites_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await _apiService.RemoveFavorite(_authService.CurrentUser.UserId, _bookId);
                _viewModel.IsFavorite = false;
                MessageBox.Show("Удалено из избранного", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void LikeBook_Click(object sender, RoutedEventArgs e)
        {
            if (!_authService.IsAuthenticated)
            {
                MessageBox.Show("Войдите в аккаунт", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                await _apiService.AddLike(_authService.CurrentUser.UserId, _bookId);
                _viewModel.IsLiked = true;
                _viewModel.Book.LikesCount++;
                _viewModel.OnPropertyChanged(nameof(_viewModel.Book));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void UnlikeBook_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await _apiService.RemoveLike(_authService.CurrentUser.UserId, _bookId);
                _viewModel.IsLiked = false;
                _viewModel.Book.LikesCount--;
                _viewModel.OnPropertyChanged(nameof(_viewModel.Book));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }


        private async void EditChapter_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var chapter = button?.Tag as ChapterModel;
            if (chapter != null)
            {
                var editWindow = new AddChapterWindow(_apiService, _authService, _bookId, _viewModel.Book.Title, chapter.ChapterId);
                editWindow.Owner = this;
                var result = editWindow.ShowDialog();
                if (result == true)
                {
                    await _viewModel.LoadChapters();
                }
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}