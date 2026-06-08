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
    /// Логика взаимодействия для AddChapterWindow.xaml
    /// </summary>
    public partial class AddChapterWindow : Window
    {
        private readonly AddChapterViewModel _viewModel;
        private bool _isContentLoaded = false;
        public AddChapterWindow(ApiService apiService, AuthService authService, int bookId, string bookTitle, int? chapterId = null)
        {
            InitializeComponent();
            _viewModel = new AddChapterViewModel(apiService, authService, bookId, bookTitle, chapterId);
            DataContext = _viewModel;
            Owner = Application.Current.MainWindow;
            Loaded += async (s, e) => await LoadChapterContent();
        }

        private async Task LoadChapterContent()
        {
            if (_viewModel.IsEditMode && _viewModel.ChapterId.HasValue)
            {
                try
                {
                    var chapter = await _viewModel.GetFullChapter(_viewModel.ChapterId.Value);
                    if (chapter != null && !string.IsNullOrEmpty(chapter.Content))
                    {
                        LoadContentToEditor(chapter.Content);
                        _viewModel.Content = chapter.Content;
                        _isContentLoaded = true;
                    }
                }
                catch (System.Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Error loading chapter content: {ex.Message}");
                }
            }
            else if (!_isContentLoaded && !string.IsNullOrEmpty(_viewModel.Content))
            {
                LoadContentToEditor(_viewModel.Content);
                _isContentLoaded = true;
            }
        }
        private void ContentEditor_Loaded(object sender, RoutedEventArgs e)
        {
            if (!_isContentLoaded && !string.IsNullOrEmpty(_viewModel.Content))
            {
                LoadContentToEditor(_viewModel.Content);
                _isContentLoaded = true;
            }
        }
        private void LoadContentToEditor(string content)
        {

            if (string.IsNullOrEmpty(content) || ContentEditor == null) return;

            try
            {
                ContentEditor.Document.Blocks.Clear();
                var paragraph = new Paragraph();

                var lines = content.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                for (int i = 0; i < lines.Length; i++)
                {
                    if (i > 0)
                        paragraph.Inlines.Add(new LineBreak());
                    paragraph.Inlines.Add(new Run(lines[i]));
                }

                ContentEditor.Document.Blocks.Add(paragraph);
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadContentToEditor error: {ex.Message}");
            }
        }
        private string GetContentFromEditor()
        {
            if (ContentEditor == null) return string.Empty;
            return new TextRange(ContentEditor.Document.ContentStart, ContentEditor.Document.ContentEnd).Text;
        }

        private void InsertTestContent_Click(object sender, RoutedEventArgs e)
        {
            var testContent = @"Глава 1: Начало пути

В далеком королевстве, где горы касались облаков, а реки были полны волшебства, жил молодой писатель по имени Александр.

Он мечтал создать книгу, которая изменит мир. Каждый день он садился за стол и писал, слово за словом, страницу за страницей.

«Твоя книга изменит судьбы многих людей», — сказал ему старый мудрец.

И Александр продолжил писать, вкладывая душу в каждую строчку.

Спустя годы его книга стала бестселлером, а имя Александра узнал весь мир.

Но самое главное — он вдохновил тысячи других авторов следовать своей мечте.

Конец первой главы.";
            LoadContentToEditor(testContent);
            _viewModel.Content = testContent;
        }

        private void Bold_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(ContentEditor.Selection.Text))
                ContentEditor.Selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Bold);
        }

        private void Italic_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(ContentEditor.Selection.Text))
                ContentEditor.Selection.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Italic);
        }

        private void Underline_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(ContentEditor.Selection.Text))
                ContentEditor.Selection.ApplyPropertyValue(Inline.TextDecorationsProperty, TextDecorations.Underline);
        }

        private void Normal_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(ContentEditor.Selection.Text))
            {
                ContentEditor.Selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Normal);
                ContentEditor.Selection.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Normal);
                ContentEditor.Selection.ApplyPropertyValue(Inline.TextDecorationsProperty, null);
            }
        }

        private void BulletList_Click(object sender, RoutedEventArgs e)
        {
            var list = new List();
            list.MarkerStyle = TextMarkerStyle.Disc;
            ContentEditor.Document.Blocks.Add(list);
        }

        private void NumberedList_Click(object sender, RoutedEventArgs e)
        {
            var list = new List();
            list.MarkerStyle = TextMarkerStyle.Decimal;
            ContentEditor.Document.Blocks.Add(list);
        }

        private void Heading1_Click(object sender, RoutedEventArgs e)
        {
            var paragraph = new Paragraph();
            paragraph.FontSize = 24;
            paragraph.FontWeight = FontWeights.Bold;
            paragraph.Inlines.Add(new Run("Заголовок"));
            ContentEditor.Document.Blocks.Add(paragraph);
        }

        private void Heading2_Click(object sender, RoutedEventArgs e)
        {
            var paragraph = new Paragraph();
            paragraph.FontSize = 18;
            paragraph.FontWeight = FontWeights.SemiBold;
            paragraph.Inlines.Add(new Run("Подзаголовок"));
            ContentEditor.Document.Blocks.Add(paragraph);
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            _viewModel.Content = GetContentFromEditor();
            base.OnClosing(e);
        }
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.B && Keyboard.Modifiers == ModifierKeys.Control)
            {
                Bold_Click(sender, null);
                e.Handled = true;
            }
            else if (e.Key == Key.I && Keyboard.Modifiers == ModifierKeys.Control)
            {
                Italic_Click(sender, null);
                e.Handled = true;
            }
            else if (e.Key == Key.U && Keyboard.Modifiers == ModifierKeys.Control)
            {
                Underline_Click(sender, null);
                e.Handled = true;
            }
        }

    }
}