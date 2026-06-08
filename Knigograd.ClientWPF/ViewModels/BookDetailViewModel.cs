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

namespace Knigograd.ClientWPF.ViewModels
{
    public class BookDetailViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;
        private readonly AuthService _authService;

        private Book _book;
        private bool _isLoading;
        private bool _isFavorite;
        private bool _isLiked;
        private ObservableCollection<ChapterModel> _chapters;
        private ObservableCollection<Comment> _comments;
        public string LikesDisplay => $"{Book?.LikesCount ?? 0} лайков";

        public BookDetailViewModel(ApiService apiService, AuthService authService)
        {
            _apiService = apiService;
            _authService = authService;

            Chapters = new ObservableCollection<ChapterModel>();
            Comments = new ObservableCollection<Comment>();

            AddChapterCommand = new RelayCommand(async _ => await AddChapter(), _ => CanAddChapter);
            EditChapterCommand = new RelayCommand(async param => await EditChapter(param), _ => CanEditChapter);
            DeleteChapterCommand = new RelayCommand(async param => await DeleteChapter(param), _ => CanEditChapter);
        }

        public Book Book
        {
            get => _book;
            set
            {
                SetProperty(ref _book, value);
                OnPropertyChanged(nameof(GenresList));
                OnPropertyChanged(nameof(TagsList));
                OnPropertyChanged(nameof(FandomsList));
                OnPropertyChanged(nameof(HasGenres));
                OnPropertyChanged(nameof(HasTags));
                OnPropertyChanged(nameof(HasFandoms));

                // Проверяем, может ли пользователь редактировать
                OnPropertyChanged(nameof(CanEditBook));
                OnPropertyChanged(nameof(CanAddChapter));

                // Загружаем главы при установке книги
                if (value != null)
                {
                    _ = LoadChapters();
                }
            }
        }

        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                SetProperty(ref _isLoading, value);
                OnPropertyChanged(nameof(CanAddChapter));
                OnPropertyChanged(nameof(CanEditBook));
            }
        }

        public bool IsFavorite
        {
            get => _isFavorite;
            set => SetProperty(ref _isFavorite, value);
        }

        public bool IsLiked
        {
            get => _isLiked;
            set => SetProperty(ref _isLiked, value);
        }

        public ObservableCollection<ChapterModel> Chapters
        {
            get => _chapters;
            set => SetProperty(ref _chapters, value);
        }

        public ObservableCollection<Comment> Comments
        {
            get => _comments;
            set => SetProperty(ref _comments, value);
        }

        // Права доступа
        public bool CanInteract => _authService.IsAuthenticated;
        public bool IsAdmin => _authService.IsAdmin;

        public bool CanEditBook => Book != null && (_authService.IsAdmin || Book.AuthorId == _authService.CurrentUser?.UserId);
        public bool CanAddChapter
        {
            get
            {
                var result = !IsLoading && Book != null && (_authService.IsAdmin || Book.AuthorId == _authService.CurrentUser?.UserId);
                System.Diagnostics.Debug.WriteLine($"CanAddChapter: IsLoading={IsLoading}, Book={Book != null}, AuthorId={Book?.AuthorId}, CurrentUserId={_authService.CurrentUser?.UserId}, IsAdmin={_authService.IsAdmin}, Result={result}");
                return result;
            }
        }
        public bool CanEditChapter => CanAddChapter; 
        public bool HasChapters => Chapters != null && Chapters.Count > 0;
        public string RatingStars
        {
            get
            {
                if (Book == null)
                    return "☆☆☆☆☆";

                const int maxStars = 5;
                const int likesPerStar = 100;
                var starsCount = (int)Math.Floor((double)Book.LikesCount / likesPerStar);
                starsCount = Math.Min(starsCount, maxStars);
                var stars = new string('★', starsCount) + new string('☆', maxStars - starsCount);

                return stars;
            }
        }
        public List<string> GenresList => Book?.Genres ?? new List<string>();
        public List<string> TagsList => Book?.Tags ?? new List<string>();
        public List<string> FandomsList => Book?.Fandoms ?? new List<string>();

        public bool HasGenres => GenresList.Count > 0;
        public bool HasTags => TagsList.Count > 0;
        public bool HasFandoms => FandomsList.Count > 0;

        // Команды
        public ICommand AddChapterCommand { get; }
        public ICommand EditChapterCommand { get; }
        public ICommand DeleteChapterCommand { get; }

        public async Task LoadChapters()
        {
            try
            {
                if (Book != null)
                {
                    var chapters = await _apiService.GetChapters(Book.BookId);
                    Chapters.Clear();
                    foreach (var chapter in chapters)
                    {
                        Chapters.Add(chapter);
                    }
                    OnPropertyChanged(nameof(Chapters));
                    OnPropertyChanged(nameof(HasChapters));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки глав: {ex.Message}");
            }
        }

        private async Task AddChapter()
        {
            if (!CanAddChapter) return;

            var addChapterWindow = new AddChapterWindow(_apiService, _authService, Book.BookId, Book.Title);
            addChapterWindow.Owner = Application.Current.MainWindow;
            var result = addChapterWindow.ShowDialog();
            if (result == true)
            {
                await LoadChapters();
            }
        }

        private async Task EditChapter(object parameter)
        {
            if (!CanEditChapter) return;

            var chapter = parameter as ChapterModel;
            if (chapter == null) return;

            var editWindow = new AddChapterWindow(_apiService, _authService, Book.BookId, Book.Title, chapter.ChapterId);
            editWindow.Owner = Application.Current.MainWindow;
            var result = editWindow.ShowDialog();
            if (result == true)
            {
                await LoadChapters();
            }
        }

        private async Task DeleteChapter(object parameter)
        {
            if (!CanEditChapter) return;

            var chapter = parameter as ChapterModel;
            if (chapter == null) return;

            var result = MessageBox.Show(
                $"Удалить главу \"{chapter.Title}\"?\nЭто действие нельзя отменить.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            IsLoading = true;
            try
            {
                await _apiService.DeleteChapter(chapter.ChapterId);
                await LoadChapters();
                MessageBox.Show("Глава удалена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IsLoading = false;
            }
        }
    }


    public class Comment
    {
        public int CommentId { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Content { get; set; }
        public DateTime DatePosted { get; set; }
        public List<Comment> Replies { get; set; }
    }
}