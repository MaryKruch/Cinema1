using Cinema1.Utills;

namespace Cinema1.Model
{
    public class Hall : ViewModelBase
    {
        private int hallID;
        public int HallID
        {
            get { return hallID; }
            set { hallID = value; OnPropertyChanged(); }
        }

        private string hallName;
        public string HallName
        {
            get { return hallName; }
            set { hallName = value; OnPropertyChanged(); }
        }

        private int totalSeats;
        public int TotalSeats
        {
            get { return totalSeats; }
            set { totalSeats = value; OnPropertyChanged(); }
        }
    }
}