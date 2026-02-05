using System.Collections.ObjectModel;
using Cinema1.Model;
using Cinema1.Services;
using Cinema1.Utills;

namespace Cinema1.ViewModel
{
    public class TicketViewModel : ViewModelBase
    {
        private TicketService ticketService;

        #region DisplayOperation
        private ObservableCollection<Ticket> ticketList;
        public ObservableCollection<Ticket> TicketList
        {
            get => ticketList;
            set
            {
                ticketList = value;
                OnPropertyChanged();
            }
        }

        private void LoadData()
        {
            TicketList = new ObservableCollection<Ticket>(ticketService.GetAll());
        }
        #endregion

        #region Properties
        private Ticket currentTicket;
        public Ticket CurrentTicket
        {
            get => currentTicket;
            set
            {
                currentTicket = value;
                OnPropertyChanged();
            }
        }

        private string message;
        public string Message
        {
            get => message;
            set
            {
                message = value;
                OnPropertyChanged();
            }
        }
        #endregion

        #region Commands
        private RelayCommandSQL saveCommand;
        public RelayCommandSQL SaveCommand => saveCommand;

        private RelayCommandSQL updateCommand;
        public RelayCommandSQL UpdateCommand => updateCommand;

        private RelayCommandSQL deleteCommand;
        public RelayCommandSQL DeleteCommand => deleteCommand;
        #endregion

        public TicketViewModel()
        {
            ticketService = new TicketService();
            LoadData();
            CurrentTicket = new Ticket();
            saveCommand = new RelayCommandSQL(Save);
            updateCommand = new RelayCommandSQL(Update);
            deleteCommand = new RelayCommandSQL(Delete);
        }

        #region SaveOperation
        public void Save()
        {
            try
            {
                var isSaved = ticketService.Add(CurrentTicket);
                LoadData();
                if (isSaved)
                    Message = "Билет добавлен";
                else
                    Message = "Ошибка при добавлении билета";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }
        #endregion

        #region UpdateOperation
        public void Update()
        {
            try
            {
                var isUpdated = ticketService.Update(CurrentTicket);
                LoadData();
                if (isUpdated)
                    Message = "Билет обновлён";
                else
                    Message = "Ошибка при обновлении билета";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }
        #endregion

        #region DeleteOperation
        public void Delete()
        {
            try
            {
                var isDeleted = ticketService.Delete(CurrentTicket.TicketID);
                LoadData();
                if (isDeleted)
                    Message = "Билет удалён";
                else
                    Message = "Ошибка при удалении билета";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }
        #endregion
    }
}