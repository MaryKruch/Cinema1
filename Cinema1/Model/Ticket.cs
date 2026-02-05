using Cinema1.Utills;

namespace Cinema1.Model
{
    public class Ticket : ViewModelBase
    {
        private int ticketID;
        public int TicketID
        {
            get { return ticketID; }
            set { ticketID = value; OnPropertyChanged(); }
        }

        private int sessionID;
        public int SessionID
        {
            get { return sessionID; }
            set { sessionID = value; OnPropertyChanged(); }
        }

        private int seatNumber;
        public int SeatNumber
        {
            get { return seatNumber; }
            set { seatNumber = value; OnPropertyChanged(); }
        }

        private decimal price;
        public decimal Price
        {
            get { return price; }
            set { price = value; OnPropertyChanged(); }
        }

        private bool isSold;
        public bool IsSold
        {
            get { return isSold; }
            set { isSold = value; OnPropertyChanged(); }
        }
    }
}