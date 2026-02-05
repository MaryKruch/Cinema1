using Cinema1.Utills;
using System;

namespace Cinema1.Model
{
    public class Film : ViewModelBase
    {
        private int filmID;
        public int FilmID
        {
            get { return filmID; }
            set { filmID = value; OnPropertyChanged(); }
        }

        private string title;
        public string Title
        {
            get { return title; }
            set { title = value; OnPropertyChanged(); }
        }

        private string description;
        public string Description
        {
            get { return description; }
            set { description = value; OnPropertyChanged(); }
        }

        private int duration;
        public int Duration
        {
            get { return duration; }
            set { duration = value; OnPropertyChanged(); }
        }
    }
}