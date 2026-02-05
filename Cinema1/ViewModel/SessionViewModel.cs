using System.Collections.ObjectModel;
using Cinema1.Model;
using Cinema1.Services;
using Cinema1.Utills;

namespace Cinema1.ViewModel
{
    public class SessionViewModel : ViewModelBase
    {
        private SessionService sessionService;

        #region DisplayOperation
        private ObservableCollection<Session> sessionList;
        public ObservableCollection<Session> SessionList
        {
            get => sessionList;
            set
            {
                sessionList = value;
                OnPropertyChanged();
            }
        }

        private void LoadData()
        {
            SessionList = new ObservableCollection<Session>(sessionService.GetAll());
        }
        #endregion

        #region Properties
        private Session currentSession;
        public Session CurrentSession
        {
            get => currentSession;
            set
            {
                currentSession = value;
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

        public SessionViewModel()
        {
            sessionService = new SessionService();
            LoadData();
            CurrentSession = new Session();
            saveCommand = new RelayCommandSQL(Save);
            updateCommand = new RelayCommandSQL(Update);
            deleteCommand = new RelayCommandSQL(Delete);
        }

        #region SaveOperation
        public void Save()
        {
            try
            {
                var isSaved = sessionService.Add(CurrentSession);
                LoadData();
                if (isSaved)
                    Message = "Сеанс добавлен";
                else
                    Message = "Ошибка при добавлении сеанса";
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
                var isUpdated = sessionService.Update(CurrentSession);
                LoadData();
                if (isUpdated)
                    Message = "Сеанс обновлён";
                else
                    Message = "Ошибка при обновлении сеанса";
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
                var isDeleted = sessionService.Delete(CurrentSession.SessionID);
                LoadData();
                if (isDeleted)
                    Message = "Сеанс удалён";
                else
                    Message = "Ошибка при удалении сеанса";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }
        #endregion
    }
}