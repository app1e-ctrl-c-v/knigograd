using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Knigograd.ClientWPF.Models
{
    public class BookEditModel
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string Summary { get; set; }
        public int? RatingId { get; set; }
        public int? SizeId { get; set; }
        public int? StatusId { get; set; }
        public List<int> SelectedGenreIds { get; set; }
        public List<int> SelectedTagIds { get; set; }
        public List<int> SelectedFandomIds { get; set; }
    }


    public class ReferenceItem : INotifyPropertyChanged
    {
        private bool _isSelected;

        public int Id { get; set; }
        public string Name { get; set; }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
