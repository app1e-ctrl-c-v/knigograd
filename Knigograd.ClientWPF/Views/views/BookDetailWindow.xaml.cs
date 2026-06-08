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

        /// <summary>
        /// Конструктор окна деталей книги
        /// </summary>
        /// <param name="bookId">ID книги для загрузки</param>
        /// <param name="apiService">Сервис API</param>
        /// <param name="authService">Сервис аутентификации</param>
        public BookDetailWindow(int bookId, ApiService apiService, AuthService authService)
        {
            InitializeComponent();

            _bookId = bookId;
            _apiService = apiService;
            _authService = authService;

            // Создаем ViewModel и устанавливаем DataContext
            _viewModel = new BookDetailViewModel(apiService, authService);
            DataContext = _viewModel;

            // Загружаем данные книги
            Loaded += async (s, e) => await LoadBookDetails();
        }

        /// <summary>
        /// Загрузка деталей книги из API
        /// </summary>
        private async Task LoadBookDetails()
        {
            try
            {
                _viewModel.IsLoading = true;

                var book = await _apiService.GetBook(_bookId);
                _viewModel.Book = book;

                // Загружаем главы книги (опционально)
                await LoadChapters();

                // Загружаем комментарии (опционально)
                await LoadComments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки книги: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);

                // Закрываем окно при ошибке загрузки
                DialogResult = false;
                Close();
            }
            finally
            {
                _viewModel.IsLoading = false;
            }
        }

        /// <summary>
        /// Загрузка глав книги
        /// </summary>
        private async Task LoadChapters()
        {
            try
            {
                // Здесь должен быть вызов API для получения глав
                // var chapters = await _apiService.GetChapters(_bookId);
                // _viewModel.Chapters = new ObservableCollection<Chapter>(chapters);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки глав: {ex.Message}");
            }
        }

        /// <summary>
        /// Загрузка комментариев к книге
        /// </summary>
        private async Task LoadComments()
        {
            try
            {
                // Здесь должен быть вызов API для получения комментариев
                // var comments = await _apiService.GetComments(_bookId);
                // _viewModel.Comments = new ObservableCollection<Comment>(comments);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки комментариев: {ex.Message}");
            }
        }

        /// <summary>
        /// Обработчик кнопки "Добавить в избранное"
        /// </summary>
        private async void AddToFavorites_Click(object sender, RoutedEventArgs e)
        {
            if (!_authService.IsAuthenticated)
            {
                MessageBox.Show("Войдите в аккаунт, чтобы добавлять книги в избранное",
                    "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                _viewModel.IsLoading = true;

                await _apiService.AddFavorite(_authService.CurrentUser.UserId, _bookId);
                _viewModel.IsFavorite = true;

                MessageBox.Show("Книга добавлена в избранное!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                _viewModel.IsLoading = false;
            }
        }

        /// <summary>
        /// Обработчик кнопки "Удалить из избранного"
        /// </summary>
        private async void RemoveFromFavorites_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _viewModel.IsLoading = true;

                await _apiService.RemoveFavorite(_authService.CurrentUser.UserId, _bookId);
                _viewModel.IsFavorite = false;

                MessageBox.Show("Книга удалена из избранного", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                _viewModel.IsLoading = false;
            }
        }

        /// <summary>
        /// Обработчик кнопки "Поставить лайк"
        /// </summary>
        private async void LikeBook_Click(object sender, RoutedEventArgs e)
        {
            if (!_authService.IsAuthenticated)
            {
                MessageBox.Show("Войдите в аккаунт, чтобы ставить лайки",
                    "Требуется авторизация", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                _viewModel.IsLoading = true;

                await _apiService.AddLike(_authService.CurrentUser.UserId, _bookId);
                _viewModel.IsLiked = true;
                _viewModel.Book.LikesCount++;

                // Обновляем отображение
                _viewModel.OnPropertyChanged(nameof(_viewModel.Book));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                _viewModel.IsLoading = false;
            }
        }

        /// <summary>
        /// Обработчик кнопки "Убрать лайк"
        /// </summary>
        private async void UnlikeBook_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _viewModel.IsLoading = true;

                await _apiService.RemoveLike(_authService.CurrentUser.UserId, _bookId);
                _viewModel.IsLiked = false;
                _viewModel.Book.LikesCount--;

                // Обновляем отображение
                _viewModel.OnPropertyChanged(nameof(_viewModel.Book));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                _viewModel.IsLoading = false;
            }
        }

        /// <summary>
        /// Обработчик закрытия окна
        /// </summary>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        /// <summary>
        /// Обработчик нажатия клавиш в окне
        /// </summary>
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            // Закрытие окна по клавише Escape
            if (e.Key == Key.Escape)
            {
                CloseButton_Click(sender, null);
            }
        }
    }
}
