using Cinema1.Utills;

namespace Cinema1.Model
{
    public class Session : ViewModelBase
    {
        private int sessionID;
        public int SessionID
        {
            get { return sessionID; }
            set { sessionID = value; OnPropertyChanged(); }
        }

        private int filmID;
        public int FilmID
        {
            get { return filmID; }
            set { filmID = value; OnPropertyChanged(); }
        }

        private int hallID;
        public int HallID
        {
            get { return hallID; }
            set { hallID = value; OnPropertyChanged(); }
        }

        private DateTime sessionTime;
        public DateTime SessionTime
        {
            get { return sessionTime; }
            set { sessionTime = value; OnPropertyChanged(); }
        }
    }
}