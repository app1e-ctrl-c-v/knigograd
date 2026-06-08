using Knigograd.ClientWPF.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace Knigograd.ClientWPF.Models
{
    public class Book : INotifyPropertyChanged
    {
        private BitmapImage _coverImage;

        [JsonProperty("bookId")]
        public int BookId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("authorName")]
        public string AuthorName { get; set; }

        [JsonProperty("authorId")]
        public int AuthorId { get; set; }

        [JsonProperty("summary")]
        public string Summary { get; set; }

        [JsonProperty("rating")]
        public int? Rating { get; set; }

        [JsonProperty("viewsCount")]
        public long? ViewsCount { get; set; }

        [JsonProperty("genres")]
        public List<string> Genres { get; set; }

        [JsonProperty("tags")]
        public List<string> Tags { get; set; }

        [JsonProperty("fandoms")]
        public List<string> Fandoms { get; set; }

        [JsonProperty("publicationDate")]
        public DateTime? PublicationDate { get; set; }

        [JsonProperty("chaptersCount")]
        public int ChaptersCount { get; set; }

        [JsonProperty("size")] 
        public int? Size { get; set; }

        [JsonProperty("status")] 
        public int? Status { get; set; }

        [JsonProperty("likesCount")]
        public int LikesCount { get; set; }

        [JsonProperty("favoritesCount")]
        public int FavoritesCount { get; set; }

        [JsonProperty("coverImageUrl")]
        public string CoverImageUrl { get; set; } 

        [JsonProperty("coverImageId")]
        public int? CoverImageId { get; set; }  

        [JsonProperty("isLikedByCurrentUser")]
        public bool IsLikedByCurrentUser { get; set; }

        [JsonProperty("isFavoritedByCurrentUser")]
        public bool IsFavoritedByCurrentUser { get; set; }
        public BitmapImage CoverImage
        {
            get => _coverImage;
            set
            {
                _coverImage = value;
                OnPropertyChanged();
            }
        }

        public string DisplayRating => Rating?.ToString() ?? "Нет оценки";
        public string DisplayViews => ViewsCount?.ToString("N0") ?? "0";
        public string DisplayDate => PublicationDate?.ToString("dd.MM.yyyy") ?? "Дата неизвестна";

        // Полный URL для обложки
        public string CoverImageFullUrl => !string.IsNullOrEmpty(CoverImageUrl)
            ? $"http://31.129.97.60{CoverImageUrl}"
            : null;

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}