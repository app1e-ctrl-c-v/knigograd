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

    public class MainViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;
        private readonly AuthService _authService;

        private ObservableCollection<Book> _books;
        private Book _selectedBook;
        private string _searchQuery;
        private bool _isLoading;
        private int _currentPage = 1;
        private int _totalPages;
        private int _totalBooks;
        private bool _showAdminPanel;
        public ICommand OpenAddBookCommand { get; }
        public bool CanAddBook => _authService.IsAuthenticated && (_authService.IsAuthor || _authService.IsAdmin);
        public ICommand EditBookCommand { get; set; }
        public ICommand OpenProfileCommand { get; }
        public bool CanEditSelectedBook => SelectedBook != null &&
    (_authService.IsAdmin || SelectedBook.AuthorId == _authService.CurrentUser?.UserId);
        public MainViewModel(ApiService apiService, AuthService authService)
        {
            _apiService = apiService;
            _authService = authService;

            Books = new ObservableCollection<Book>();

            // Команды
            LoadBooksCommand = new RelayCommand(async _ => await LoadBooks(), _ => !IsLoading);
            SearchCommand = new RelayCommand(async _ => await Search(), _ => !IsLoading);
            NextPageCommand = new RelayCommand(async _ => await NextPage(), _ => CanGoNext);
            PrevPageCommand = new RelayCommand(async _ => await PrevPage(), _ => CanGoPrev);
            LogoutCommand = new RelayCommand(_ => Logout());
            RefreshCommand = new RelayCommand(async _ => await LoadBooks());
            OpenBookDetailsCommand = new RelayCommand(async (parameter) => await OpenBookDetails(parameter));
            OpenAddBookCommand = new RelayCommand(async _ => await OpenAddBook());
            EditBookCommand = new RelayCommand(async _ => await EditBook(), _ => SelectedBook != null && (_authService.IsAuthor || _authService.IsAdmin));
            EditBookCommand = new RelayCommand(async _ => await EditBook(), _ => CanEditSelectedBook);
            OpenProfileCommand = new RelayCommand(_ => OpenProfile());
            // Загрузка книг при запуске
            LoadBooks();
        }
        private void OpenProfile()
        {
            var profileWindow = new ProfileWindow(_apiService, _authService);
            profileWindow.ShowDialog();
        }
        private async Task EditBook()
        {
            if (SelectedBook != null)
            {
                var editWindow = new AddEditBookWindow(_apiService, _authService, SelectedBook.BookId);
                editWindow.Owner = Application.Current.MainWindow;
                editWindow.ShowDialog();
                await LoadBooks();
            }
        }
        private async Task OpenAddBook()
        {
            var addBookWindow = new AddEditBookWindow(_apiService, _authService, null);
            addBookWindow.Owner = Application.Current.MainWindow;
            addBookWindow.ShowDialog();
            await LoadBooks(); 
        }


        public ObservableCollection<Book> Books
        {
            get => _books;
            set => SetProperty(ref _books, value);
        }

        public Book SelectedBook
        {
            get => _selectedBook;
            set => SetProperty(ref _selectedBook, value);
        }

        public string SearchQuery
        {
            get => _searchQuery;
            set => SetProperty(ref _searchQuery, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public int CurrentPage
        {
            get => _currentPage;
            set => SetProperty(ref _currentPage, value);
        }

        public int TotalPages
        {
            get => _totalPages;
            set => SetProperty(ref _totalPages, value);
        }

        public int TotalBooks
        {
            get => _totalBooks;
            set => SetProperty(ref _totalBooks, value);
        }

        public bool ShowAdminPanel
        {
            get => _showAdminPanel && _authService.IsAdmin;
            set => SetProperty(ref _showAdminPanel, value);
        }

        public string WelcomeText => $"Добро пожаловать, {_authService.CurrentUser?.Username}!";
        public string UserRole => _authService.CurrentUser?.RoleName ?? "Читатель";
        public bool IsAdmin => _authService.IsAdmin;

        public bool CanGoNext => !IsLoading && CurrentPage < TotalPages;
        public bool CanGoPrev => !IsLoading && CurrentPage > 1;

        // Команды
        public ICommand LoadBooksCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand NextPageCommand { get; }
        public ICommand PrevPageCommand { get; }
        public ICommand OpenBookDetailsCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand OpenAdminPanelCommand { get; }
        public ICommand RefreshCommand { get; }
        private async Task LoadBooks()
        {
            await LoadBooksInternal(SearchQuery);
        }

        private async Task Search()
        {
            CurrentPage = 1;
            await LoadBooksInternal(SearchQuery);
        }

        private async Task LoadBookCovers()
        {

            foreach (var book in Books)
            {
                if (!string.IsNullOrEmpty(book.CoverImageUrl))
                {
                    try
                    {
                        var fullUrl = $"http://31.129.97.60{book.CoverImageUrl}";
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(fullUrl, UriKind.Absolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        book.CoverImage = bitmap;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Ошибка загрузки обложки: {ex.Message}");
                    }
                }
            }
        }
        private async Task LoadBooksInternal(string search = null)
        {
            IsLoading = true;
            try
            {
                var result = await _apiService.GetBooks(CurrentPage, 20, search);
                Books.Clear();
                foreach (var book in result.Items)
                {
                    Books.Add(book);
                }

                await LoadBookCovers();

                TotalBooks = result.TotalCount;
                TotalPages = result.TotalPages;

                OnPropertyChanged(nameof(CanGoNext));
                OnPropertyChanged(nameof(CanGoPrev));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки книг: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }
      

        private async Task NextPage()
        {
            if (CanGoNext)
            {
                CurrentPage++;
                await LoadBooksInternal(SearchQuery);
            }
        }

        private async Task PrevPage()
        {
            if (CanGoPrev)
            {
                CurrentPage--;
                await LoadBooksInternal(SearchQuery);
            }
        }

        private async Task OpenBookDetails(object parameter)
        {
            var book = parameter as Book;
            if (book != null)
            {
                var detailWindow = new BookDetailWindow(book.BookId, _apiService, _authService);
                detailWindow.ShowDialog();
                await LoadBooksInternal(SearchQuery);
            }
        }

        private void Logout()
        {
            _authService.Logout();

            var loginWindow = new LoginWindow();
            loginWindow.Show();

            Application.Current.Windows.OfType<Window>()
                .FirstOrDefault(w => w is MainWindow)?.Close();
        }

      
    }
}