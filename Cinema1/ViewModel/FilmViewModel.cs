using System.Collections.ObjectModel;
using Cinema1.Model;
using Cinema1.Services;
using Cinema1.Utills;

namespace Cinema1.ViewModel
{
    public class FilmViewModel : ViewModelBase
    {
        private FilmService filmService;

        #region DisplayOperation
        private ObservableCollection<Film> filmList;
        public ObservableCollection<Film> FilmList
        {
            get => filmList;
            set
            {
                filmList = value;
                OnPropertyChanged();
            }
        }

        private void LoadData()
        {
            FilmList = new ObservableCollection<Film>(filmService.GetAll());
        }
        #endregion

        #region Properties
        private Film currentFilm;
        public Film CurrentFilm
        {
            get => currentFilm;
            set
            {
                currentFilm = value;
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

        public FilmViewModel()
        {
            filmService = new FilmService();
            LoadData();
            CurrentFilm = new Film();
            saveCommand = new RelayCommandSQL(Save);
            updateCommand = new RelayCommandSQL(Update);
            deleteCommand = new RelayCommandSQL(Delete);
        }

        #region SaveOperation
        public void Save()
        {
            try
            {
                var isSaved = filmService.Add(CurrentFilm);
                LoadData();
                if (isSaved)
                    Message = "Фильм добавлен";
                else
                    Message = "Ошибка при добавлении фильма";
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
                var isUpdated = filmService.Update(CurrentFilm);
                LoadData();
                if (isUpdated)
                    Message = "Фильм обновлён";
                else
                    Message = "Ошибка при обновлении фильма";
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
                var isDeleted = filmService.Delete(CurrentFilm.FilmID);
                LoadData();
                if (isDeleted)
                    Message = "Фильм удалён";
                else
                    Message = "Ошибка при удалении фильма";
            }
            catch (Exception ex)
            {
                Message = ex.Message;
            }
        }
        #endregion
    }
}