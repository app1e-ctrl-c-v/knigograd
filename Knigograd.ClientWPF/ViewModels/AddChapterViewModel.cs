using Knigograd.ClientWPF.Helpers;
using Knigograd.ClientWPF.Models;
using Knigograd.ClientWPF.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Knigograd.ClientWPF.ViewModels
{
    public class AddChapterViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;
        private readonly AuthService _authService;
        private readonly int _bookId;
        private readonly int? _chapterId;
        private readonly string _bookTitle;

        private string _title;
        private string _content;
        private int _chapterNumber;
        private bool _isLoading;
        private string _errorMessage;
        private bool _isEditMode;
        public int? ChapterId => _chapterId;
        public bool IsEditMode => _isEditMode;
        public AddChapterViewModel(ApiService apiService, AuthService authService, int bookId, string bookTitle, int? chapterId = null)
        {
            _apiService = apiService;
            _authService = authService;
            _bookId = bookId;
            _bookTitle = bookTitle;
            _chapterId = chapterId;
            _isEditMode = chapterId.HasValue;

            SaveCommand = new RelayCommand(async _ => await Save(), _ => CanSave);
            CancelCommand = new RelayCommand(_ => Cancel());

            if (_isEditMode)
            {
                LoadChapter();
            }
            else
            {
                LoadNextChapterNumber();
            }
        }

        public string Title
        {
            get => _title;
            set { SetProperty(ref _title, value); OnPropertyChanged(nameof(CanSave)); }
        }

        public string Content
        {
            get => _content;
            set { SetProperty(ref _content, value); OnPropertyChanged(nameof(CanSave)); }
        }

        public int ChapterNumber
        {
            get => _chapterNumber;
            set { SetProperty(ref _chapterNumber, value); OnPropertyChanged(nameof(CanSave)); }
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
        public bool CanSave => !IsLoading &&
                               ChapterNumber > 0 &&
                               !string.IsNullOrWhiteSpace(Title) ||
                               !string.IsNullOrWhiteSpace(Content);

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        private async void LoadNextChapterNumber()
        {
            try
            {
                var chapters = await _apiService.GetChapters(_bookId);
                ChapterNumber = chapters.Count + 1;
            }
            catch
            {
                ChapterNumber = 1;
            }
        }

        private async void LoadChapter()
        {
            IsLoading = true;
            try
            {
                var chapter = await _apiService.GetChapter(_chapterId.Value);
                Title = chapter.Title;
                Content = chapter.Content;
                ChapterNumber = chapter.ChapterNumber;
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

        public int ContentLength => Content?.Length ?? 0;
        public async Task<ChapterModel> GetFullChapter(int chapterId)
        {
            return await _apiService.GetChapter(chapterId);
        }
        private async Task Save()
        {
            IsLoading = true;
            ErrorMessage = null;

            try
            {
                System.Diagnostics.Debug.WriteLine("=== НАЧАЛО СОХРАНЕНИЯ ГЛАВЫ ===");
                System.Diagnostics.Debug.WriteLine($"IsEditMode: {IsEditMode}");
                System.Diagnostics.Debug.WriteLine($"ChapterId: {_chapterId}");
                System.Diagnostics.Debug.WriteLine($"BookId: {_bookId}");
                System.Diagnostics.Debug.WriteLine($"ChapterNumber: {ChapterNumber}");
                System.Diagnostics.Debug.WriteLine($"Title: {Title}");
                System.Diagnostics.Debug.WriteLine($"Content length: {Content?.Length ?? 0}");
                System.Diagnostics.Debug.WriteLine($"Content preview: {Content?.Substring(0, Math.Min(200, Content?.Length ?? 0))}...");
                if (IsEditMode)
                {
                    var updateDto = new UpdateChapterDto
                    {
                        Title = Title,
                        Content = Content
                    };
                    System.Diagnostics.Debug.WriteLine("=== ОТПРАВКА UPDATE ЗАПРОСА ===");
                    System.Diagnostics.Debug.WriteLine($"Endpoint: /api/chapters/{_chapterId}");
                    System.Diagnostics.Debug.WriteLine($"Title: {updateDto.Title}");
                    System.Diagnostics.Debug.WriteLine($"Content length: {updateDto.Content?.Length ?? 0}");
                    await _apiService.UpdateChapter(_chapterId.Value, updateDto);
                    MessageBox.Show("Глава успешно обновлена!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    var createDto = new CreateChapterDto
                    {
                        BookId = _bookId,
                        ChapterNumber = ChapterNumber,
                        Title = Title,
                        Content = Content

                    };
                    System.Diagnostics.Debug.WriteLine("=== ОТПРАВКА CREATE ЗАПРОСА ===");
                    System.Diagnostics.Debug.WriteLine($"Endpoint: /api/chapters");
                    System.Diagnostics.Debug.WriteLine($"BookId: {createDto.BookId}");
                    System.Diagnostics.Debug.WriteLine($"ChapterNumber: {createDto.ChapterNumber}");
                    System.Diagnostics.Debug.WriteLine($"Title: {createDto.Title}");
                    System.Diagnostics.Debug.WriteLine($"Content length: {createDto.Content?.Length ?? 0}");
                    await _apiService.CreateChapter(createDto);
                    MessageBox.Show("Глава успешно добавлена!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }

                Cancel(true);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка сохранения: {ex.Message}";
                System.Diagnostics.Debug.WriteLine($"Exception Type: {ex.GetType().Name}");
                System.Diagnostics.Debug.WriteLine($"Message: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");

                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void Cancel(bool result = false)
        {
            foreach (var window in Application.Current.Windows)
            {
                if (window is Window win && win.DataContext == this)
                {
                    win.DialogResult = result;
                    win.Close();
                    break;
                }
            }
        }
    }
}