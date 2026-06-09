using Knigograd.ClientWPF.Helpers;
using Knigograd.ClientWPF.Models;
using Knigograd.ClientWPF.Services;
using Knigograd.ClientWPF.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace Knigograd.ClientWPF.ViewModels
{
    public class ProfileViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;
        private readonly AuthService _authService;
        private User _currentUser;
        private ObservableCollection<Book> _draftBooks;
        private ObservableCollection<Book> _publishedBooks;
        private ObservableCollection<Book> _completedBooks;
        private ObservableCollection<Book> _favoriteBooks;
        private ObservableCollection<ReadingHistoryDto> _readingHistory;
        private bool _isLoading;
        private string _errorMessage;
        private int _selectedTabIndex;
        private bool _isEditing;
        private string _editUsername;
        private string _editBio;
        private Book _selectedDraftBook;
        private Book _selectedPublishedBook;
        private Book _selectedCompletedBook;
        private Book _selectedFavoriteBook;

        public ProfileViewModel(ApiService apiService, AuthService authService)
        {
            _apiService = apiService;
            _authService = authService;
            _currentUser = authService.CurrentUser;
            DraftBooks = new ObservableCollection<Book>();
            PublishedBooks = new ObservableCollection<Book>();
            CompletedBooks = new ObservableCollection<Book>();
            FavoriteBooks = new ObservableCollection<Book>();
            ReadingHistory = new ObservableCollection<ReadingHistoryDto>();
            EditBookCommand = new RelayCommand(async param => await EditBook(param), param => CanEditBook(param));
            PublishBookCommand = new RelayCommand(async param => await PublishBook(param), param => CanEditBook(param));
            DeleteBookCommand = new RelayCommand(async param => await DeleteBook(param), param => CanEditBook(param));
            OpenBookCommand = new RelayCommand(async param => await OpenBook(param), param => param != null);
            RefreshCommand = new RelayCommand(async _ => await LoadAllData());
            EditProfileCommand = new RelayCommand(_ => StartEditing());
            SaveProfileCommand = new RelayCommand(async _ => await SaveProfile(), _ => CanSaveProfile);
            CancelEditCommand = new RelayCommand(_ => CancelEditing());
            UploadAvatarCommand = new RelayCommand(async _ => await UploadAvatar());
            LoadAllData();

            System.Diagnostics.Debug.WriteLine($"ProfileViewModel: CurrentUser ID = {_currentUser?.UserId}, Name = {_currentUser?.Username}");
        }

        public ICommand EditBookCommand { get; }
        public ICommand PublishBookCommand { get; }
        public ICommand DeleteBookCommand { get; }
        public ICommand OpenBookCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand EditProfileCommand { get; }
        public ICommand SaveProfileCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand UploadAvatarCommand { get; }
        public Book SelectedDraftBook
        {
            get => _selectedDraftBook;
            set => SetProperty(ref _selectedDraftBook, value);
        }

        public Book SelectedPublishedBook
        {
            get => _selectedPublishedBook;
            set => SetProperty(ref _selectedPublishedBook, value);
        }

        public Book SelectedCompletedBook
        {
            get => _selectedCompletedBook;
            set => SetProperty(ref _selectedCompletedBook, value);
        }

        public Book SelectedFavoriteBook
        {
            get => _selectedFavoriteBook;
            set => SetProperty(ref _selectedFavoriteBook, value);
        }

        public ObservableCollection<Book> DraftBooks
        {
            get => _draftBooks;
            set => SetProperty(ref _draftBooks, value);
        }

        public ObservableCollection<Book> PublishedBooks
        {
            get => _publishedBooks;
            set => SetProperty(ref _publishedBooks, value);
        }

        public ObservableCollection<Book> CompletedBooks
        {
            get => _completedBooks;
            set => SetProperty(ref _completedBooks, value);
        }

        public ObservableCollection<Book> FavoriteBooks
        {
            get => _favoriteBooks;
            set => SetProperty(ref _favoriteBooks, value);
        }

        public ObservableCollection<ReadingHistoryDto> ReadingHistory
        {
            get => _readingHistory;
            set => SetProperty(ref _readingHistory, value);
        }

        public User CurrentUser
        {
            get => _currentUser;
            set => SetProperty(ref _currentUser, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public int SelectedTabIndex
        {
            get => _selectedTabIndex;
            set => SetProperty(ref _selectedTabIndex, value);
        }

        public bool IsEditing
        {
            get => _isEditing;
            set => SetProperty(ref _isEditing, value);
        }

        public string EditUsername
        {
            get => _editUsername;
            set
            {
                SetProperty(ref _editUsername, value);
                OnPropertyChanged(nameof(CanSaveProfile));
            }
        }

        public string EditBio
        {
            get => _editBio;
            set => SetProperty(ref _editBio, value);
        }

        public bool CanSaveProfile => !IsLoading && !string.IsNullOrWhiteSpace(EditUsername) && EditUsername.Length >= 3;
        public int DraftCount => DraftBooks?.Count ?? 0;
        public int PublishedCount => PublishedBooks?.Count ?? 0;
        public int CompletedCount => CompletedBooks?.Count ?? 0;
        public int FavoritesCount => FavoriteBooks?.Count ?? 0;
        public int ReadingHistoryCount => ReadingHistory?.Count ?? 0;
        private bool CanEditBook(object parameter)
        {
            var book = parameter as Book;
            return book != null && !IsLoading && (_authService.IsAdmin || book.AuthorId == _authService.CurrentUser?.UserId);
        }
        private async Task EditBook(object parameter)
        {
            var book = parameter as Book;
            if (book == null) return;

            var editWindow = new AddEditBookWindow(_apiService, _authService, book.BookId);
            editWindow.Owner = Application.Current.MainWindow;
            editWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            var result = editWindow.ShowDialog();
            if (result == true)
            {
                await LoadUserBooks();
            }
        }

        private async Task PublishBook(object parameter)
        {
            var book = parameter as Book;
            if (book == null) return;

            if (MessageBox.Show($"Опубликовать книгу \"{book.Title}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
            System.Diagnostics.Debug.WriteLine("=== НАЧАЛО ПУБЛИКАЦИИ КНИГИ ===");
            System.Diagnostics.Debug.WriteLine($"bookId: {book.BookId}");
            IsLoading = true;
            try
            {
                System.Diagnostics.Debug.WriteLine("=== ОТПРАВКА CREATE ЗАПРОСА ===");
                System.Diagnostics.Debug.WriteLine($"Endpoint: /api/books/id/status");
                System.Diagnostics.Debug.WriteLine($"BookId: {book.BookId}");
                System.Diagnostics.Debug.WriteLine($"status: 2");
                await _apiService.UpdateBookStatus(book.BookId, 2);
                await LoadUserBooks();
                MessageBox.Show("Книга опубликована!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task DeleteBook(object parameter)
        {
            var book = parameter as Book;
            if (book == null) return;

            if (MessageBox.Show($"Удалить книгу \"{book.Title}\"?\nЭто действие нельзя отменить.", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;

            IsLoading = true;
            try
            {
                await _apiService.DeleteBook(book.BookId);
                await LoadUserBooks();
                MessageBox.Show("Книга удалена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task OpenBook(object parameter)
        {
            var book = parameter as Book;
            if (book == null) return;

            var detailWindow = new BookDetailWindow(book.BookId, _apiService, _authService);
            detailWindow.Owner = Application.Current.MainWindow;
            detailWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            detailWindow.ShowDialog();
        }
        private async Task LoadAllData()
        {
            IsLoading = true;
            ErrorMessage = null;

            try
            {
                await LoadUserInfo();
                await LoadUserAvatar();
                await Task.WhenAll(
                    LoadUserBooks(),
                    LoadFavorites(),
                    LoadReadingHistory()
                );

                OnPropertyChanged(nameof(DraftBooks));
                OnPropertyChanged(nameof(PublishedBooks));
                OnPropertyChanged(nameof(CompletedBooks));
                OnPropertyChanged(nameof(DraftCount));
                OnPropertyChanged(nameof(PublishedCount));
                OnPropertyChanged(nameof(CompletedCount));
                OnPropertyChanged(nameof(FavoritesCount));
                OnPropertyChanged(nameof(ReadingHistoryCount));
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task LoadUserInfo()
        {
            try
            {
                var userInfo = await _apiService.GetUser(_currentUser.UserId);
                if (userInfo != null)
                {
                    _currentUser.Username = userInfo.Username;
                    _currentUser.Bio = userInfo.Bio ?? "";
                    _currentUser.RoleName = userInfo.RoleName ?? "user";
                    OnPropertyChanged(nameof(CurrentUser));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки информации: {ex.Message}");
            }
        }

        private async Task LoadUserAvatar()
        {
            try
            {
                var imageData = await _apiService.GetUserAvatarImage(_currentUser.UserId);
                if (imageData != null)
                {
                    var bitmap = ImageHelper.ByteArrayToBitmapImage(imageData);
                    _currentUser.AvatarBitmap = bitmap;
                    OnPropertyChanged(nameof(CurrentUser));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки аватара: {ex.Message}");
            }
        }

        private async Task LoadUserBooks()
        {
            try
            {
                DraftBooks.Clear();
                PublishedBooks.Clear();
                CompletedBooks.Clear();
                var drafts = await _apiService.GetBooksByAuthor(_currentUser.UserId, 4);
                System.Diagnostics.Debug.WriteLine($"AuthorId: {_currentUser.UserId}");
                foreach (var book in drafts ?? new List<Book>())
                {
                    System.Diagnostics.Debug.WriteLine($"Book clicked: {book.Title}, AuthorId: {book.AuthorId}");
                    DraftBooks.Add(book);
                }
                var published = await _apiService.GetBooksByAuthor(_currentUser.UserId, 2);
                foreach (var book in published ?? new List<Book>())
                {
                    PublishedBooks.Add(book);
                }
                var completed = await _apiService.GetBooksByAuthor(_currentUser.UserId, 3);
                foreach (var book in completed ?? new List<Book>())
                {
                    CompletedBooks.Add(book);
                }
                OnPropertyChanged(nameof(DraftBooks));
                OnPropertyChanged(nameof(PublishedBooks));
                OnPropertyChanged(nameof(CompletedBooks));
                OnPropertyChanged(nameof(DraftCount));
                OnPropertyChanged(nameof(PublishedCount));
                OnPropertyChanged(nameof(CompletedCount));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки книг: {ex.Message}");
            }
        }

        private async Task LoadFavorites()
        {
            try
            {
                var favorites = await _apiService.GetUserFavorites(_currentUser.UserId);
                FavoriteBooks.Clear();
                foreach (var fav in favorites ?? new List<FavoriteDto>())
                {
                    if (fav.Book != null)
                        FavoriteBooks.Add(fav.Book);
                }
                OnPropertyChanged(nameof(FavoritesCount));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки избранного: {ex.Message}");
            }
        }

        private async Task LoadReadingHistory()
        {
            try
            {
                var history = await _apiService.GetReadingHistory(_currentUser.UserId);
                ReadingHistory.Clear();
                foreach (var item in history ?? new List<ReadingHistoryDto>())
                    ReadingHistory.Add(item);
                OnPropertyChanged(nameof(ReadingHistoryCount));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки истории: {ex.Message}");
            }
        }

        private void StartEditing()
        {
            EditUsername = CurrentUser?.Username;
            EditBio = CurrentUser?.Bio;
            IsEditing = true;
        }

        private async Task SaveProfile()
        {
            IsLoading = true;
            try
            {
                var updateDto = new UpdateUserDto
                {
                    Username = EditUsername,
                    Bio = EditBio
                };
                await _apiService.UpdateUserProfile(_currentUser.UserId, updateDto);

                _currentUser.Username = EditUsername;
                _currentUser.Bio = EditBio;
                OnPropertyChanged(nameof(CurrentUser));

                IsEditing = false;
                MessageBox.Show("Профиль обновлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void CancelEditing()
        {
            IsEditing = false;
            ErrorMessage = null;
        }

        private async Task UploadAvatar()
        {
            var imageData = ImagePickerService.PickImage();
            if (imageData == null) return;

            IsLoading = true;
            try
            {
                var fileName = $"avatar_{CurrentUser.UserId}_{DateTime.Now.Ticks}.jpg";
                var imageUrl = await _apiService.UploadUserAvatar(CurrentUser.UserId, imageData, fileName);
                CurrentUser.AvatarUrl = imageUrl;
                await LoadUserAvatar();
                OnPropertyChanged(nameof(CurrentUser));
                MessageBox.Show("Аватар обновлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}