using Knigograd.ClientWPF.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Knigograd.ClientWPF.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private string _authToken;

        private const string BaseUrl = "http://31.129.97.60/";

        public ApiService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(BaseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public void SetAuthToken(string token)
        {
            _authToken = token;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public void ClearAuthToken()
        {
            _authToken = null;
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        private async Task<T> SendRequestAsync<T>(HttpMethod method, string endpoint, object data = null)
        {
            var request = new HttpRequestMessage(method, endpoint);

            if (data != null)
            {
                var json = JsonConvert.SerializeObject(data);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync(); 
            System.Diagnostics.Debug.WriteLine($"=== API RESPONSE ===");
            System.Diagnostics.Debug.WriteLine($"Endpoint: {endpoint}");
            System.Diagnostics.Debug.WriteLine($"Response: {content}");
            System.Diagnostics.Debug.WriteLine($"=================");
            if (!response.IsSuccessStatusCode)
            {
                try
                {
                    var error = JsonConvert.DeserializeObject<ApiError>(content);
                    throw new Exception(error?.Message ?? $"Ошибка: {response.StatusCode}");
                }
                catch (JsonException)
                {
                    throw new Exception($"Ошибка сервера: {response.StatusCode}\n{content}");
                }
            }

            return JsonConvert.DeserializeObject<T>(content);
        }

        public Task<LoginResponse> Register(RegisterDto registerDto) =>
            SendRequestAsync<LoginResponse>(HttpMethod.Post, "/api/auth/register", registerDto);

        public Task<LoginResponse> Login(LoginDto loginDto) =>
            SendRequestAsync<LoginResponse>(HttpMethod.Post, "/api/auth/login", loginDto);
        public Task<PagedResult<Book>> GetBooks(int page = 1, int pageSize = 20, string search = null) =>
            SendRequestAsync<PagedResult<Book>>(HttpMethod.Get,
                $"/api/books?page={page}&pageSize={pageSize}" + (string.IsNullOrEmpty(search) ? "" : $"&search={search}"));

        public Task<Book> GetBook(int bookId) =>
    SendRequestAsync<Book>(HttpMethod.Get, $"/api/books/{bookId}?includeDetails=true");
        public async Task<Book> CreateBook(CreateBookDto bookDto)
        {
            try
            {
                var response = await SendRequestAsync<dynamic>(HttpMethod.Post, "/api/books", bookDto);
                return new Book
                {
                    BookId = response.bookId,
                    Title = response.title,
                    AuthorId = response.authorId,
                    AuthorName = response.authorName ?? "",
                    Summary = response.summary ?? "",
                    Rating = response.rating != null ? (int?)response.rating : null,
                    Size = response.size != null ? (int?)response.size : null,
                    Status = response.status != null ? (int?)response.status : null,
                    ViewsCount = response.viewsCount != null ? (long?)response.viewsCount : 0,
                    PublicationDate = response.publicationDate != null ? DateTime.Parse(response.publicationDate.ToString()) : (DateTime?)null,
                    Genres = response.genres != null ? ((Newtonsoft.Json.Linq.JArray)response.genres).ToObject<List<string>>() : new List<string>(),
                    Tags = response.tags != null ? ((Newtonsoft.Json.Linq.JArray)response.tags).ToObject<List<string>>() : new List<string>(),
                    Fandoms = response.fandoms != null ? ((Newtonsoft.Json.Linq.JArray)response.fandoms).ToObject<List<string>>() : new List<string>(),
                    ChaptersCount = response.chaptersCount != null ? (int)response.chaptersCount : 0,
                    LikesCount = response.likesCount != null ? (int)response.likesCount : 0,
                    FavoritesCount = response.favoritesCount != null ? (int)response.favoritesCount : 0,
                    CoverImageUrl = response.coverImageUrl?.ToString(),
                    CoverImageId = response.coverImageId != null ? (int?)response.coverImageId : null,
                    IsLikedByCurrentUser = response.isLikedByCurrentUser != null && (bool)response.isLikedByCurrentUser,
                    IsFavoritedByCurrentUser = response.isFavoritedByCurrentUser != null && (bool)response.isFavoritedByCurrentUser
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка создания книги: {ex.Message}");
            }
        }
        public Task UpdateBook(int bookId, UpdateBookDto bookDto) =>
            SendRequestAsync<object>(HttpMethod.Put, $"/api/books/{bookId}", bookDto);

        public Task DeleteBook(int bookId) =>
            SendRequestAsync<object>(HttpMethod.Delete, $"/api/books/{bookId}");
        public Task<List<GenreDto>> GetBookGenres(int bookId) =>
    SendRequestAsync<List<GenreDto>>(HttpMethod.Get, $"/api/books/{bookId}/genres");

        public Task<List<TagDto>> GetBookTags(int bookId) =>
            SendRequestAsync<List<TagDto>>(HttpMethod.Get, $"/api/books/{bookId}/tags");

        public Task<List<FandomDto>> GetBookFandoms(int bookId) =>
            SendRequestAsync<List<FandomDto>>(HttpMethod.Get, $"/api/books/{bookId}/fandoms");

        public Task<List<GenreDto>> GetGenres() =>
            SendRequestAsync<List<GenreDto>>(HttpMethod.Get, "/api/genres");
        public Task<List<TagDto>> GetTags() =>
            SendRequestAsync<List<TagDto>>(HttpMethod.Get, "/api/tags");
        public Task<List<FandomDto>> GetFandoms() =>
            SendRequestAsync<List<FandomDto>>(HttpMethod.Get, "/api/fandoms");
        public Task AddFavorite(int userId, int bookId) =>
            SendRequestAsync<object>(HttpMethod.Post, "/api/favorites", new { userId, bookId });

        public Task RemoveFavorite(int userId, int bookId) =>
            SendRequestAsync<object>(HttpMethod.Delete, $"/api/favorites?userId={userId}&bookId={bookId}");
        public Task AddLike(int userId, int bookId) =>
            SendRequestAsync<object>(HttpMethod.Post, "/api/likes", new { userId, bookId });

        public Task RemoveLike(int userId, int bookId) =>
            SendRequestAsync<object>(HttpMethod.Delete, $"/api/likes?userId={userId}&bookId={bookId}");
        public Task<PlatformStatisticsDto> GetPlatformStatistics() =>
            SendRequestAsync<PlatformStatisticsDto>(HttpMethod.Get, "/api/statistics/platform");
        public Task<List<LikeDto>> GetBookLikes(int bookId) =>
    SendRequestAsync<List<LikeDto>>(HttpMethod.Get, $"/api/likes/book/{bookId}");
        public Task<List<LikeDto>> GetBookFavorite(int bookId) =>
   SendRequestAsync<List<LikeDto>>(HttpMethod.Get, $"/api/favorate/book/{bookId}");
        public Task<PagedResult<Book>> GetUserBooks(int userId, int status) =>
            SendRequestAsync<PagedResult<Book>>(HttpMethod.Get, $"/api/books/author/{userId}?status={status}");
        public async Task<List<Book>> GetBooksByAuthor(int authorId, int? status = null)
        {
            var url = $"/api/books/author/{authorId}";
            if (status.HasValue)
            {
                url += $"?status={status.Value}";
            }
            return await SendRequestAsync<List<Book>>(HttpMethod.Get, url);
        }
        public Task UpdateBookStatus(int bookId, int status) =>
            SendRequestAsync<object>(HttpMethod.Post, $"/api/books/{bookId}/status", status);
        public Task UpdateUserProfile(int userId, UpdateUserDto updateDto) =>
            SendRequestAsync<object>(HttpMethod.Put, $"/api/users/{userId}", updateDto);
        public Task<List<ReadingHistoryDto>> GetReadingHistory(int userId) =>
            SendRequestAsync<List<ReadingHistoryDto>>(HttpMethod.Get, $"/api/readinghistory/user/{userId}");
        public Task<List<FavoriteDto>> GetUserFavorites(int userId) =>
            SendRequestAsync<List<FavoriteDto>>(HttpMethod.Get, $"/api/favorites/user/{userId}");
        public Task<User> GetUser(int userId) =>
    SendRequestAsync<User>(HttpMethod.Get, $"/api/users/{userId}");
        public Task<List<ChapterModel>> GetChapters(int bookId) =>
            SendRequestAsync<List<ChapterModel>>(HttpMethod.Get, $"/api/chapters/book/{bookId}");
        public Task<ChapterModel> GetChapter(int chapterId) =>
            SendRequestAsync<ChapterModel>(HttpMethod.Get, $"/api/chapters/{chapterId}");
        public Task<ChapterModel> CreateChapter(CreateChapterDto chapterDto) =>
            SendRequestAsync<ChapterModel>(HttpMethod.Post, "/api/chapters", chapterDto);
        public Task UpdateChapter(int chapterId, UpdateChapterDto updateDto) =>
            SendRequestAsync<object>(HttpMethod.Put, $"/api/chapters/{chapterId}", updateDto);
        public Task DeleteChapter(int chapterId) =>
            SendRequestAsync<object>(HttpMethod.Delete, $"/api/chapters/{chapterId}");
        public Task<ChapterReadModel> GetChapterForRead(int chapterId) =>
            SendRequestAsync<ChapterReadModel>(HttpMethod.Get, $"/api/chapters/{chapterId}");
        public async Task<bool> CheckLike(int userId, int bookId)
        {
            try
            {
                var likes = await GetBookLikes(bookId);
                return likes.Any(l => l.UserId == userId);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CheckLike error: {ex.Message}");
                return false;
            }
        }
        public async Task<bool> CheckFavorite(int userId, int bookId)
        {
            try
            {
                return await SendRequestAsync<bool>(HttpMethod.Get, $"/api/favorites/check?userId={userId}&bookId={bookId}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CheckFavorite error: {ex.Message}");
                return false;
            }
        }
        public async Task<BookReferencesDto> GetBookReferences()
        {
            var genres = await GetGenres();
            var tags = await GetTags();
            var fandoms = await GetFandoms();
            var sizes = await GetSizes();
            var statuses = await GetStatuses();
            var ratings = await GetRatings();

            return new BookReferencesDto
            {
                Genres = genres,
                Tags = tags,
                Fandoms = fandoms,
                Sizes = sizes,
                Statuses = statuses,
                Ratings = ratings
            };
        }
        public Task<List<SizeDto>> GetSizes() =>
    SendRequestAsync<List<SizeDto>>(HttpMethod.Get, "/api/sizes");

        public Task<List<StatusDto>> GetStatuses() =>
            SendRequestAsync<List<StatusDto>>(HttpMethod.Get, "/api/statuses");

        public Task<List<RatingDto>> GetRatings() =>
            SendRequestAsync<List<RatingDto>>(HttpMethod.Get, "/api/ratings");
        public async Task<BookEditModel> GetBookForEdit(int bookId)
        {
            try
            {
                // Получаем книгу
                var book = await GetBook(bookId);
                if (book == null) return null;

                var editModel = new BookEditModel
                {
                    BookId = book.BookId,
                    Title = book.Title,
                    Summary = book.Summary,
                    SizeId = book.Size,
                    StatusId = book.Status,
                    RatingId = book.Rating,
                    SelectedGenreIds = new List<int>(),
                    SelectedTagIds = new List<int>(),
                    SelectedFandomIds = new List<int>()
                };

                // Получаем жанры книги
                var bookGenres = await GetBookGenres(bookId);
                editModel.SelectedGenreIds = bookGenres?.Select(g => g.GenreId).ToList() ?? new List<int>();

                // Получаем теги книги
                var bookTags = await GetBookTags(bookId);
                editModel.SelectedTagIds = bookTags?.Select(t => t.TagId).ToList() ?? new List<int>();

                // Получаем фандомы книги
                var bookFandoms = await GetBookFandoms(bookId);
                editModel.SelectedFandomIds = bookFandoms?.Select(f => f.FandomId).ToList() ?? new List<int>();

                return editModel;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetBookForEdit error: {ex.Message}");
                return null;
            }
        }
        public async Task<string> UploadBookCover(int bookId, byte[] imageData, string fileName)
        {
            using (var content = new MultipartFormDataContent())
            {
                var fileContent = new ByteArrayContent(imageData);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(GetContentType(fileName));
                content.Add(fileContent, "file", fileName);

                var response = await _httpClient.PostAsync($"/api/images/upload/book-cover/{bookId}", content);
                var json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var error = JsonConvert.DeserializeObject<ApiError>(json);
                    throw new Exception(error?.Message ?? "Ошибка загрузки");
                }

                var result = JsonConvert.DeserializeObject<UploadResult>(json);
                return result?.ImageUrl;
            }
        }

        public async Task<string> UploadUserAvatar(int userId, byte[] imageData, string fileName)
        {
            using (var content = new MultipartFormDataContent())
            {
                var fileContent = new ByteArrayContent(imageData);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(GetContentType(fileName));
                content.Add(fileContent, "file", fileName);

                var response = await _httpClient.PostAsync($"/api/images/upload/user-avatar/{userId}", content);
                var json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var error = JsonConvert.DeserializeObject<ApiError>(json);
                    throw new Exception(error?.Message ?? "Ошибка загрузки");
                }

                var result = JsonConvert.DeserializeObject<UploadResult>(json);
                return result?.ImageUrl;
            }
        }
        public async Task<byte[]> GetBookCoverImage(int bookId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/images/book-cover/{bookId}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsByteArrayAsync();
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<byte[]> GetUserAvatarImage(int userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"/api/images/user-avatar/{userId}");
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsByteArrayAsync();
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<BookCoverInfo> GetBookCoverInfo(int bookId)
        {
            try
            {
                return await SendRequestAsync<BookCoverInfo>(HttpMethod.Get, $"/api/images/info/book-cover/{bookId}");
            }
            catch
            {
                return new BookCoverInfo { HasCover = false };
            }
        }

        public async Task<UserAvatarInfo> GetUserAvatarInfo(int userId)
        {
            try
            {
                return await SendRequestAsync<UserAvatarInfo>(HttpMethod.Get, $"/api/images/info/user-avatar/{userId}");
            }
            catch
            {
                return new UserAvatarInfo { HasAvatar = false };
            }
        }

        public async Task<bool> DeleteBookCover(int bookId)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/images/delete/book-cover/{bookId}");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        private string GetContentType(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLower();
            switch (extension)
            {
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";
                case ".png":
                    return "image/png";
                case ".gif":
                    return "image/gif";
                case ".webp":
                    return "image/webp";
                case ".bmp":
                    return "image/bmp";
                default:
                    return "application/octet-stream";
            }
        }

        public class UploadResult
        {
            [JsonProperty("imageUrl")]
            public string ImageUrl { get; set; }

            [JsonProperty("imageId")]
            public int ImageId { get; set; }
        }
    }

        // DTO классы для запросов
        public class LoginDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class RegisterDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Bio { get; set; }
    }

    public class CreateBookDto
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("authorId")]
        public int AuthorId { get; set; }

        [JsonProperty("summary")]
        public string Summary { get; set; }

        [JsonProperty("rating")]
        public int? Rating { get; set; }

        [JsonProperty("size")]
        public int? Size { get; set; }

        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("genreIds")]  
        public List<int> GenreIds { get; set; }

        [JsonProperty("tagIds")] 
        public List<int> TagIds { get; set; }

        [JsonProperty("fandomIds")]  
        public List<int> FandomIds { get; set; }
    }

    public class UpdateBookDto
    {
        public string Title { get; set; }
        public string Summary { get; set; }
        public int? Rating { get; set; }
        public int? Size { get; set; }
        public int? Status { get; set; }
        public List<int> GenreIds { get; set; }
        public List<int> TagIds { get; set; }
        public List<int> FandomIds { get; set; }
    }

    public class GenreDto
    {
        [JsonProperty("genreId")]
        public int GenreId { get; set; }

        [JsonProperty("genreName")]
        public string GenreName { get; set; }

        [JsonProperty("booksCount")]
        public int BooksCount { get; set; }
    }

    public class TagDto
    {
        [JsonProperty("tagId")]
        public int TagId { get; set; }

        [JsonProperty("tagName")]
        public string TagName { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
    public class FandomDto
    {
        [JsonProperty("fandomId")]
        public int FandomId { get; set; }

        [JsonProperty("fandom")]
        public string Fandom { get; set; }

        [JsonProperty("booksCount")]
        public int BooksCount { get; set; }
    }

    public class PlatformStatisticsDto
    {
        public int TotalUsers { get; set; }
        public int TotalBooks { get; set; }
        public int TotalChapters { get; set; }
        public int TotalComments { get; set; }
        public int TotalLikes { get; set; }
        public long TotalViews { get; set; }
        public int NewBooksThisMonth { get; set; }
    }
    public class LikeDto
    {
        [JsonProperty("likeId")]
        public int LikeId { get; set; }

        [JsonProperty("userId")]
        public int UserId { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("bookId")]
        public int BookId { get; set; }

        [JsonProperty("dateAdded")]
        public DateTime DateAdded { get; set; }
    }

    public class StatusDto
    {
        public int StatusId { get; set; }
        public string StatusName { get; set; }
    }

    public class SizeDto
    {
        public int SizeId { get; set; }
        public string SizeName { get; set; }
    }

    public class RatingDto
    {
        public int RatingId { get; set; }
        public string RatingName { get; set; }
    }
    public class BookReferencesDto
    {
        public List<GenreDto> Genres { get; set; }
        public List<TagDto> Tags { get; set; }
        public List<FandomDto> Fandoms { get; set; }
        public List<SizeDto> Sizes { get; set; }
        public List<StatusDto> Statuses { get; set; }
        public List<RatingDto> Ratings { get; set; }
    }

    public class ReadingHistoryDto
    {
        public int HistoryId { get; set; }
        public int UserId { get; set; }
        public int ChapterId { get; set; }
        public DateTime ReadDate { get; set; }
        public ChapterDto Chapter { get; set; }
    }

    public class ChapterDto
    {
        public int ChapterId { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public int ChapterNumber { get; set; }
        public string Title { get; set; }
    }

    public class UpdateUserDto
    {
        public string Username { get; set; }
        public string Bio { get; set; }
    }
    public class FavoriteDto
    {
        [JsonProperty("favoriteId")]
        public int FavoriteId { get; set; }

        [JsonProperty("userId")]
        public int UserId { get; set; }

        [JsonProperty("bookId")]
        public int BookId { get; set; }

        [JsonProperty("book")]
        public Book Book { get; set; }

        [JsonProperty("dateAdded")]
        public DateTime DateAdded { get; set; }
    }
    public class CreateChapterDto
    {
        [JsonProperty("bookId")]
        public int BookId { get; set; }

        [JsonProperty("chapterNumber")]
        public int ChapterNumber { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }
    }

    public class UpdateChapterDto
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }
    }
    public class ChapterReadModel
    {
        [JsonProperty("chapterId")]
        public int ChapterId { get; set; }

        [JsonProperty("bookId")]
        public int BookId { get; set; }

        [JsonProperty("bookTitle")]
        public string BookTitle { get; set; }

        [JsonProperty("chapterNumber")]
        public int ChapterNumber { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("dateAdded")]
        public DateTime DateAdded { get; set; }

        [JsonProperty("nextChapterId")]
        public int? NextChapterId { get; set; }

        [JsonProperty("prevChapterId")]
        public int? PrevChapterId { get; set; }
    }
    public class BookCoverInfo
    {
        [JsonProperty("hasCover")]
        public bool HasCover { get; set; }

        [JsonProperty("imageId")]
        public int ImageId { get; set; }

        [JsonProperty("imageUrl")]
        public string ImageUrl { get; set; }

        [JsonProperty("fileName")]
        public string FileName { get; set; }

        [JsonProperty("fileSize")]
        public long FileSize { get; set; }

        [JsonProperty("contentType")]
        public string ContentType { get; set; }
    }
    public class UserAvatarInfo
{
    [JsonProperty("hasAvatar")]
    public bool HasAvatar { get; set; }
    
    [JsonProperty("imageId")]
    public int ImageId { get; set; }
    
    [JsonProperty("imageUrl")]
    public string ImageUrl { get; set; }
    
    [JsonProperty("fileName")]
    public string FileName { get; set; }
    
    [JsonProperty("fileSize")]
    public long FileSize { get; set; }
    
    [JsonProperty("contentType")]
    public string ContentType { get; set; }
}
}