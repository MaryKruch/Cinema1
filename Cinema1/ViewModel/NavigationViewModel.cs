using Cinema1.Utills;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Cinema1.ViewModel
{
    public class NavigationViewModel : ViewModelBase
    {
        private object _currentView;
        public object CurrentView
        {
            get { return _currentView; }
            set { _currentView = value; OnPropertyChanged(); }
        }
        public ICommand HomeCommand { get; set; }
        public ICommand FilmCommand { get; set; }
        private void HomePage(object obj) => CurrentView = new HomeViewModel();
        private void FilmPage(object obj) => CurrentView = new FilmViewModel();
        public NavigationViewModel()
        {
            HomeCommand = new RelayCommand(HomePage);
            FilmCommand = new RelayCommand(FilmPage);
            // Startup Page
            CurrentView = new HomeViewModel();
        }
    }
}