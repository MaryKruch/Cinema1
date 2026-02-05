using System.Collections.ObjectModel;
using Cinema1.Model;
using Cinema1.Services;
using Cinema1.Utills;

namespace Cinema1.ViewModel
{
    public class HallViewModel : ViewModelBase
    {
        private HallService hallService;

        #region DisplayOperation
        private ObservableCollection<Hall> hallList;
        public ObservableCollection<Hall> HallList
        {
            get => hallList;
            set
            {
                hallList = value;
                OnPropertyChanged();
            }
        }

        private void LoadData()
        {
            HallList = new ObservableCollection<Hall>(hallService.GetAll());
        }
        #endregion

        #region Properties
        private Hall currentHall;
        public Hall CurrentHall
        {
            get => currentHall;
            set
            {
                currentHall = value;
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

        public HallViewModel()
        {
            hallService = new HallService();
            LoadData();
            CurrentHall = new Hall();
            saveCommand = new RelayCommandSQL(Save);
            updateCommand = new RelayCommandSQL(Update);
            deleteCommand = new RelayCommandSQL(Delete);
        }

        #region SaveOperation
        public void Save()
        {
            try
            {
                var isSaved = hallService.Add(CurrentHall);
                LoadData();
                if (isSaved)
                    Message = "Зал добавлен";
                else
                    Message = "Ошибка при добавлении зала";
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
                var isUpdated = hallService.Update(CurrentHall);
                LoadData();
                if (isUpdated)
                    Message = "Зал обновлён";
                else
                    Message = "Ошибка при обновлении зала";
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
                var isDeleted = hallService.Delete(CurrentHall.HallID);
                LoadData();
                if (isDeleted)
                    Message = "Зал удалён";
                else
                    Message = "Ошибка при удалении зала";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }
        #endregion
    }
}