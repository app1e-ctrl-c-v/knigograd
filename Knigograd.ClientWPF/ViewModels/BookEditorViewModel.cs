using Knigograd.ClientWPF.Helpers;
using Knigograd.ClientWPF.Models;
using Knigograd.ClientWPF.Services;
using Knigograd.ClientWPF.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using static Knigograd.ClientWPF.Models.Book;

namespace Knigograd.ClientWPF.ViewModels
{
    public class BookEditorViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;
        private readonly AuthService _authService;
        private readonly int? _editingBookId;
        private string _title;
        private string _summary;
        private ReferenceItem _selectedRating;
        private ReferenceItem _selectedSize;
        private ReferenceItem _selectedStatus;
        private byte[] _coverImageData;
        private string _coverImageName;
        private BitmapImage _coverImagePreview;
        private string _currentCoverUrl;
        private ObservableCollection<ReferenceItem> _genres;
        private ObservableCollection<ReferenceItem> _tags;
        private ObservableCollection<ReferenceItem> _fandoms;
        private ObservableCollection<ReferenceItem> _sizes;
        private ObservableCollection<ReferenceItem> _statuses;
        private ObservableCollection<ReferenceItem> _ratings;
        private ObservableCollection<ChapterModel> _chapters;
        private ChapterModel _selectedChapter;

        private bool _isLoading;
        private string _errorMessage;

        public BookEditorViewModel(ApiService apiService, AuthService authService, int? bookId = null)
        {
            _apiService = apiService;
            _authService = authService;
            _editingBookId = bookId;
            Genres = new ObservableCollection<ReferenceItem>();
            Tags = new ObservableCollection<ReferenceItem>();
            Fandoms = new ObservableCollection<ReferenceItem>();
            Sizes = new ObservableCollection<ReferenceItem>();
            Statuses = new ObservableCollection<ReferenceItem>();
            Ratings = new ObservableCollection<ReferenceItem>();
            Chapters = new ObservableCollection<ChapterModel>();
            SaveCommand = new RelayCommand(async _ => await Save(), _ => CanSave);
            CancelCommand = new RelayCommand(_ => Cancel());
            SelectCoverCommand = new RelayCommand(async _ => await SelectCover());
            RemoveCoverCommand = new RelayCommand(async _ => await RemoveCover(), _ => HasCover);
            AddChapterCommand = new RelayCommand(async _ => await AddChapter(), _ => _editingBookId.HasValue);
            EditChapterCommand = new RelayCommand(async param => await EditChapter(param));
            DeleteChapterCommand = new RelayCommand(async param => await DeleteChapter(param));
            LoadData();
        }

        public string Title
        {
            get => _title;
            set { SetProperty(ref _title, value); OnPropertyChanged(nameof(CanSave)); }
        }

        public string Summary
        {
            get => _summary;
            set => SetProperty(ref _summary, value);
        }

        public ReferenceItem SelectedRating
        {
            get => _selectedRating;
            set => SetProperty(ref _selectedRating, value);
        }

        public ReferenceItem SelectedSize
        {
            get => _selectedSize;
            set => SetProperty(ref _selectedSize, value);
        }

        public ReferenceItem SelectedStatus
        {
            get => _selectedStatus;
            set => SetProperty(ref _selectedStatus, value);
        }

        public BitmapImage CoverImagePreview
        {
            get => _coverImagePreview;
            set => SetProperty(ref _coverImagePreview, value);
        }

        public string CoverImageName
        {
            get => _coverImageName;
            set => SetProperty(ref _coverImageName, value);
        }

        public bool HasCover => CoverImagePreview != null;

        public ObservableCollection<ReferenceItem> Genres
        {
            get => _genres;
            set => SetProperty(ref _genres, value);
        }

        public ObservableCollection<ReferenceItem> Tags
        {
            get => _tags;
            set => SetProperty(ref _tags, value);
        }

        public ObservableCollection<ReferenceItem> Fandoms
        {
            get => _fandoms;
            set => SetProperty(ref _fandoms, value);
        }

        public ObservableCollection<ReferenceItem> Sizes
        {
            get => _sizes;
            set => SetProperty(ref _sizes, value);
        }

        public ObservableCollection<ReferenceItem> Statuses
        {
            get => _statuses;
            set => SetProperty(ref _statuses, value);
        }

        public ObservableCollection<ReferenceItem> Ratings
        {
            get => _ratings;
            set => SetProperty(ref _ratings, value);
        }

        public ObservableCollection<ChapterModel> Chapters
        {
            get => _chapters;
            set => SetProperty(ref _chapters, value);
        }

        public ChapterModel SelectedChapter
        {
            get => _selectedChapter;
            set => SetProperty(ref _selectedChapter, value);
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

        public string WindowTitle => _editingBookId.HasValue ? "Редактирование книги" : "Добавление книги";
        public bool CanSave => !IsLoading && !string.IsNullOrWhiteSpace(Title);
        public bool HasChapters => Chapters != null && Chapters.Count > 0;

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }
        public ICommand SelectCoverCommand { get; }
        public ICommand RemoveCoverCommand { get; }
        public ICommand AddChapterCommand { get; }
        public ICommand EditChapterCommand { get; }
        public ICommand DeleteChapterCommand { get; }

        private async Task LoadData()
        {
            IsLoading = true;
            try
            {
                var references = await _apiService.GetBookReferences();

                Genres.Clear();
                foreach (var genre in references.Genres)
                    Genres.Add(new ReferenceItem { Id = genre.GenreId, Name = genre.GenreName });

                Tags.Clear();
                foreach (var tag in references.Tags)
                    Tags.Add(new ReferenceItem { Id = tag.TagId, Name = tag.TagName });

                Fandoms.Clear();
                foreach (var fandom in references.Fandoms)
                    Fandoms.Add(new ReferenceItem { Id = fandom.FandomId, Name = fandom.Fandom });

                Sizes.Clear();
                Sizes.Add(new ReferenceItem { Id = 0, Name = "Не выбран" });
                foreach (var size in references.Sizes)
                    Sizes.Add(new ReferenceItem { Id = size.SizeId, Name = size.SizeName });

                Statuses.Clear();
                foreach (var status in references.Statuses)
                    Statuses.Add(new ReferenceItem { Id = status.StatusId, Name = status.StatusName });

                Ratings.Clear();
                Ratings.Add(new ReferenceItem { Id = 0, Name = "Не выбран" });
                foreach (var rating in references.Ratings)
                    Ratings.Add(new ReferenceItem { Id = rating.RatingId, Name = rating.RatingName });

                if (_editingBookId.HasValue)
                {
                    await LoadBookData();
                    await LoadChapters();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки данных: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task LoadBookData()
        {
            try
            {
                var book = await _apiService.GetBook(_editingBookId.Value);
                if (book == null)
                {
                    ErrorMessage = "Книга не найдена";
                    return;
                }

                Title = book.Title;
                Summary = book.Summary;
                SelectedSize = Sizes.FirstOrDefault(s => s.Id == (book.Size ?? 0));
                SelectedStatus = Statuses.FirstOrDefault(s => s.Id == (book.Status ?? 0));
                SelectedRating = Ratings.FirstOrDefault(r => r.Id == (book.Rating ?? 0));

                var bookGenres = await _apiService.GetBookGenres(_editingBookId.Value);
                foreach (var genre in Genres)
                    genre.IsSelected = bookGenres.Any(g => g.GenreId == genre.Id);

                var bookTags = await _apiService.GetBookTags(_editingBookId.Value);
                foreach (var tag in Tags)
                    tag.IsSelected = bookTags.Any(t => t.TagId == tag.Id);

                var bookFandoms = await _apiService.GetBookFandoms(_editingBookId.Value);
                foreach (var fandom in Fandoms)
                    fandom.IsSelected = bookFandoms.Any(f => f.FandomId == fandom.Id);

                if (!string.IsNullOrEmpty(book.CoverImageUrl))
                {
                    _currentCoverUrl = book.CoverImageUrl;
                    var fullUrl = $"http://31.129.97.60{book.CoverImageUrl}";
                    CoverImagePreview = new BitmapImage(new Uri(fullUrl, UriKind.Absolute));
                    CoverImageName = "Обложка загружена";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки книги: {ex.Message}";
            }
        }

        private async Task LoadChapters()
        {
            try
            {
                var chapters = await _apiService.GetChapters(_editingBookId.Value);
                Chapters.Clear();
                foreach (var chapter in chapters)
                    Chapters.Add(chapter);
                OnPropertyChanged(nameof(HasChapters));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки глав: {ex.Message}");
            }
        }

        private async Task SelectCover()
        {
            var imageData = ImagePickerService.PickImage();
            if (imageData != null)
            {
                _coverImageData = imageData;
                CoverImageName = "Новое изображение выбрано";
                using (var stream = new System.IO.MemoryStream(imageData))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.StreamSource = stream;
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    CoverImagePreview = bitmap;
                }
            }
        }

        private async Task RemoveCover()
        {
            _coverImageData = null;
            CoverImagePreview = null;
            CoverImageName = null;
            _currentCoverUrl = null;
            if (_editingBookId.HasValue)
                await _apiService.DeleteBookCover(_editingBookId.Value);
        }

        private async Task AddChapter()
        {
            if (!_editingBookId.HasValue)
            {
                MessageBox.Show("Сначала сохраните книгу, затем добавляйте главы", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var window = new AddChapterWindow(_apiService, _authService, _editingBookId.Value, Title);
            window.Owner = Application.Current.MainWindow;
            if (window.ShowDialog() == true)
                await LoadChapters();
        }

        private async Task EditChapter(object parameter)
        {
            var chapter = parameter as ChapterModel;
            if (chapter == null) return;
            var window = new AddChapterWindow(_apiService, _authService, _editingBookId.Value, Title, chapter.ChapterId);
            window.Owner = Application.Current.MainWindow;
            if (window.ShowDialog() == true)
                await LoadChapters();
        }

        private async Task DeleteChapter(object parameter)
        {
            var chapter = parameter as ChapterModel;
            if (chapter == null) return;
            if (MessageBox.Show($"Удалить главу \"{chapter.Title}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
            IsLoading = true;
            try
            {
                await _apiService.DeleteChapter(chapter.ChapterId);
                await LoadChapters();
                MessageBox.Show("Глава удалена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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

        private async Task Save()
        {

            IsLoading = true;
            ErrorMessage = null;
            try
            {
                int bookId;
                if (_editingBookId.HasValue)
                {
                    var updateDto = new UpdateBookDto
                    {
                        Title = Title,
                        Summary = Summary,
                        Rating = (SelectedRating != null && SelectedRating.Id > 0) ? (int?)SelectedRating.Id : null,
                        Size = (SelectedSize != null && SelectedSize.Id > 0) ? (int?)SelectedSize.Id : null,
                        Status = SelectedStatus?.Id,
                        GenreIds = Genres.Where(g => g.IsSelected).Select(g => g.Id).ToList(),
                        TagIds = Tags.Where(t => t.IsSelected).Select(t => t.Id).ToList(),
                        FandomIds = Fandoms.Where(f => f.IsSelected).Select(f => f.Id).ToList()
                    };
                    System.Diagnostics.Debug.WriteLine($"Sending update: GenreIds={string.Join(",", updateDto.GenreIds)}");
                    System.Diagnostics.Debug.WriteLine($"Sending update: TagIds={string.Join(",", updateDto.TagIds)}");
                    System.Diagnostics.Debug.WriteLine($"Sending update: FandomIds={string.Join(",", updateDto.FandomIds)}");

                    await _apiService.UpdateBook(_editingBookId.Value, updateDto);
                    bookId = _editingBookId.Value;
                    MessageBox.Show("Книга успешно обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    var createDto = new CreateBookDto
                    {
                        Title = Title,
                        AuthorId = _authService.CurrentUser.UserId,
                        Summary = Summary,
                        Rating = (SelectedRating != null && SelectedRating.Id > 0) ? (int?)SelectedRating.Id : null,
                        Size = (SelectedSize != null && SelectedSize.Id > 0) ? (int?)SelectedSize.Id : null,
                        Status = SelectedStatus?.Id ?? 1,
                        GenreIds = Genres.Where(g => g.IsSelected).Select(g => g.Id).ToList(),
                        TagIds = Tags.Where(t => t.IsSelected).Select(t => t.Id).ToList(),
                        FandomIds = Fandoms.Where(f => f.IsSelected).Select(f => f.Id).ToList()
                    };
                    System.Diagnostics.Debug.WriteLine($"Sending create: GenreIds={string.Join(",", createDto.GenreIds)}");
                    System.Diagnostics.Debug.WriteLine($"Sending create: TagIds={string.Join(",", createDto.TagIds)}");
                    System.Diagnostics.Debug.WriteLine($"Sending create: FandomIds={string.Join(",", createDto.FandomIds)}");

                    var newBook = await _apiService.CreateBook(createDto);
                    bookId = newBook.BookId;
                    MessageBox.Show("Книга успешно добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                if (_coverImageData != null)
                    await _apiService.UploadBookCover(bookId, _coverImageData, $"cover_{bookId}.jpg");

                Cancel(true);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка сохранения: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Save error: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void Cancel(bool result = false)
        {
            foreach (var window in Application.Current.Windows)
                if (window is Window win && win.DataContext == this)
                {
                    win.DialogResult = result;
                    win.Close();
                    break;
                }
        }
    }
}