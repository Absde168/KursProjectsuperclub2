using KursProjectsuperclub.Model;
using KursProjectsuperclub.Services;
using KursProjectsuperclub.Utills;
using System.Collections.ObjectModel;

namespace kursproject3.ViewModel
{
    public class ExerciseViewModel : ViewModelBase
    {
        private readonly ExerciseService _exerciseService;

        public ExerciseViewModel()
        {
            _exerciseService = new ExerciseService();
            LoadExercises();
            CurrentExercise = new Exercise();

            SaveCommand = new RelayCommand(Save);
            UpdateCommand = new RelayCommand(Update);
            DeleteCommand = new RelayCommand(Delete);
        }

        #region Properties

        private ObservableCollection<Exercise> _exercises;
        public ObservableCollection<Exercise> Exercises
        {
            get { return _exercises; }
            set { _exercises = value; OnPropertyChanged(); }
        }

        private Exercise _currentExercise;
        public Exercise CurrentExercise
        {
            get { return _currentExercise; }
            set { _currentExercise = value; OnPropertyChanged(); }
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

        private void LoadExercises()
        {
            try
            {
                var exercisesList = _exerciseService.GetAll();
                Exercises = new ObservableCollection<Exercise>(exercisesList);
                Message = $"Загружено {Exercises.Count} занятий.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки занятий: {ex.Message}";
            }
        }

        private void Save(object parameter)
        {
            try
            {
                if (CurrentExercise != null)
                {
                    bool isAdded = _exerciseService.Add(CurrentExercise);
                    if (isAdded)
                    {
                        LoadExercises();
                        CurrentExercise = new Exercise();
                        Message = "Занятие успешно добавлено.";
                    }
                    else
                    {
                        Message = "Ошибка добавления занятия.";
                    }
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка добавления занятия: {ex.Message}";
            }
        }

        private void Update(object parameter)
        {
            try
            {
                if (CurrentExercise != null && !string.IsNullOrEmpty(CurrentExercise.ExerciseName))
                {
                    bool isUpdated = _exerciseService.Update(CurrentExercise);
                    if (isUpdated)
                    {
                        LoadExercises();
                        Message = "Занятие успешно обновлено.";
                    }
                    else
                    {
                        Message = "Ошибка обновления занятия.";
                    }
                }
                else
                {
                    Message = "Выберите занятие для обновления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка обновления занятия: {ex.Message}";
            }
        }

        private void Delete(object parameter)
        {
            try
            {
                if (CurrentExercise != null && !string.IsNullOrEmpty(CurrentExercise.ExerciseName))
                {
                    bool isDeleted = _exerciseService.Delete(CurrentExercise.ExerciseName);
                    if (isDeleted)
                    {
                        LoadExercises();
                        CurrentExercise = new Exercise();
                        Message = "Занятие успешно удалено.";
                    }
                    else
                    {
                        Message = "Ошибка удаления занятия.";
                    }
                }
                else
                {
                    Message = "Выберите занятие для удаления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка удаления занятия: {ex.Message}";
            }
        }

        #endregion
    }
}