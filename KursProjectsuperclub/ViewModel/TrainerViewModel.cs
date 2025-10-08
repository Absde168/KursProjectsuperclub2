using KursProjectsuperclub.Model;
using KursProjectsuperclub.Services;
using KursProjectsuperclub.Utills;
using System.Collections.ObjectModel;

namespace KursProjectsuperclub.ViewModel
{
    public class TrainerViewModel : ViewModelBase
    {
        private readonly TrainerService _trainerService;

        public TrainerViewModel()
        {
            _trainerService = new TrainerService();
            LoadTrainers();
            CurrentTrainer = new Trainer();

            SaveCommand = new RelayCommand(Save);
            UpdateCommand = new RelayCommand(Update);
            DeleteCommand = new RelayCommand(Delete);
        }

        #region Properties

        private ObservableCollection<Trainer> _trainers;
        public ObservableCollection<Trainer> Trainers
        {
            get { return _trainers; }
            set { _trainers = value; OnPropertyChanged(); }
        }

        private Trainer _currentTrainer;
        public Trainer CurrentTrainer
        {
            get { return _currentTrainer; }
            set { _currentTrainer = value; OnPropertyChanged(); }
        }

        private string _message;
        public string Message
        {
            get { return _message; }
            set { _message = value; OnPropertyChanged(); }
        }

        #endregion

        #region Commands

        public RelayCommand SaveCommand { get; }
        public RelayCommand UpdateCommand { get; }
        public RelayCommand DeleteCommand { get; }

        #endregion

        #region Methods

        private void LoadTrainers()
        {
            try
            {
                var trainersList = _trainerService.GetAll();
                Trainers = new ObservableCollection<Trainer>(trainersList);
                Message = $"Загружено {Trainers.Count} тренеров.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки тренеров: {ex.Message}";
            }
        }

        private void Save(object parameter)
        {
            try
            {
                if (CurrentTrainer != null)
                {
                    bool isAdded = _trainerService.Add(CurrentTrainer);
                    if (isAdded)
                    {
                        LoadTrainers();
                        CurrentTrainer = new Trainer();
                        Message = "Тренер успешно добавлен.";
                    }
                    else
                    {
                        Message = "Ошибка добавления тренера.";
                    }
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка добавления тренера: {ex.Message}";
            }
        }

        private void Update(object parameter)
        {
            try
            {
                if (CurrentTrainer != null && CurrentTrainer.TrainerId > 0)
                {
                    bool isUpdated = _trainerService.Update(CurrentTrainer);
                    if (isUpdated)
                    {
                        LoadTrainers();
                        Message = "Тренер успешно обновлен.";
                    }
                    else
                    {
                        Message = "Ошибка обновления тренера.";
                    }
                }
                else
                {
                    Message = "Выберите тренера для обновления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка обновления тренера: {ex.Message}";
            }
        }

        private void Delete(object parameter)
        {
            try
            {
                if (CurrentTrainer != null && CurrentTrainer.TrainerId > 0)
                {
                    bool isDeleted = _trainerService.Delete(CurrentTrainer.TrainerId);
                    if (isDeleted)
                    {
                        LoadTrainers();
                        CurrentTrainer = new Trainer();
                        Message = "Тренер успешно удален.";
                    }
                    else
                    {
                        Message = "Ошибка удаления тренера.";
                    }
                }
                else
                {
                    Message = "Выберите тренера для удаления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка удаления тренера: {ex.Message}";
            }
        }

        #endregion
    }
}