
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

    public class User : INotifyPropertyChanged
    {
        [JsonProperty("userId")]
        public int UserId { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }
        [JsonProperty("avatarUrl")]
        public string AvatarUrl { get; set; }

        [JsonProperty("avatarImageId")]
        public int? AvatarImageId { get; set; }

        [JsonProperty("bio")]
        public string Bio { get; set; }

        [JsonProperty("roleId")]
        public int? RoleId { get; set; }

        [JsonProperty("roleName")]
        public string RoleName { get; set; }

        [JsonProperty("registrationDate")]
        public DateTime? RegistrationDate { get; set; }  

        [JsonProperty("booksCount")]
        public int BooksCount { get; set; }

        [JsonProperty("subscribersCount")]
        public int SubscribersCount { get; set; }

        [JsonProperty("subscriptionsCount")]
        public int SubscriptionsCount { get; set; }

        [JsonProperty("commentsCount")]
        public int CommentsCount { get; set; }

        [JsonProperty("likesReceived")]
        public int LikesReceived { get; set; }

        public bool IsAdmin => RoleName?.ToLower() == "admin";
        public bool IsAuthor => RoleName?.ToLower() == "author";

        private BitmapImage _avatarBitmap;
        public BitmapImage AvatarBitmap
        {
            get => _avatarBitmap;
            set
            {
                _avatarBitmap = value;
                OnPropertyChanged();
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        public string AvatarFullUrl => !string.IsNullOrEmpty(AvatarUrl)
   ? $"http://31.129.97.60{AvatarUrl}"
   : null;
        public string DisplayBio => string.IsNullOrEmpty(Bio) ? "Не указано" : Bio;
    }
}
