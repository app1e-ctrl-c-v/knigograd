using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Knigograd.ClientWPF.Models
{

    public class ChapterModel
    {
        [JsonProperty("chapterId")]
        public int ChapterId { get; set; }

        [JsonProperty("bookId")]
        public int BookId { get; set; }

        [JsonProperty("chapterNumber")]
        public int ChapterNumber { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("dateAdded")]
        public DateTime DateAdded { get; set; }
    }

   
}