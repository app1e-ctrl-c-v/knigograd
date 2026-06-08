using Knigograd.ClientWPF.Helpers;
using Knigograd.ClientWPF.Models;
using Knigograd.ClientWPF.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Knigograd.ClientWPF.ViewModels
{

    public class ChapterReaderViewModel : BaseViewModel
    {
        private readonly ApiService _apiService;
        private readonly AuthService _authService;
        private readonly int _chapterId;
        private readonly int _bookId;

        private ChapterReadModel _chapter;
        private bool _isLoading;
        private string _errorMessage;
        private int _currentChapterId;
        private int _currentBookId;

        public ChapterReaderViewModel(ApiService apiService, AuthService authService, int chapterId, int bookId)
        {
            _apiService = apiService;
            _authService = authService;
            _chapterId = chapterId;
            _bookId = bookId;
            _currentChapterId = chapterId;
            _currentBookId = bookId;

            NextChapterCommand = new RelayCommand(async _ => await LoadNextChapter(), _ => CanGoNext);
            PrevChapterCommand = new RelayCommand(async _ => await LoadPrevChapter(), _ => CanGoPrev);
            CloseCommand = new RelayCommand(_ => Close());

            LoadChapter();
        }

        public ChapterReadModel Chapter
        {
            get => _chapter;
            set => SetProperty(ref _chapter, value);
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

        public bool CanGoNext => Chapter?.NextChapterId.HasValue == true && !IsLoading;
        public bool CanGoPrev => Chapter?.PrevChapterId.HasValue == true && !IsLoading;

        public string WindowTitle => Chapter != null
            ? $"{Chapter.BookTitle} - Глава {Chapter.ChapterNumber}: {Chapter.Title}"
            : "Чтение главы";

        public ICommand NextChapterCommand { get; }
        public ICommand PrevChapterCommand { get; }
        public ICommand CloseCommand { get; }

        private async Task LoadChapter()
        {
            await LoadChapterById(_currentChapterId);
        }

        private async Task LoadChapterById(int chapterId)
        {
            IsLoading = true;
            ErrorMessage = null;

            try
            {
                var chapter = await _apiService.GetChapterForRead(chapterId);
                Chapter = chapter;
                _currentChapterId = chapter.ChapterId;

                OnPropertyChanged(nameof(WindowTitle));
                OnPropertyChanged(nameof(CanGoNext));
                OnPropertyChanged(nameof(CanGoPrev));
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки главы: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task LoadNextChapter()
        {
            if (Chapter?.NextChapterId != null)
            {
                await LoadChapterById(Chapter.NextChapterId.Value);
            }
        }

        private async Task LoadPrevChapter()
        {
            if (Chapter?.PrevChapterId != null)
            {
                await LoadChapterById(Chapter.PrevChapterId.Value);
            }
        }

        private void Close()
        {
            foreach (var window in System.Windows.Application.Current.Windows)
            {
                if (window is System.Windows.Window win && win.DataContext == this)
                {
                    win.Close();
                    break;
                }
            }
        }
    }
}