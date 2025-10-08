using KursProjectsuperclub.Model;
using KursProjectsuperclub.Services;
using KursProjectsuperclub.Utills;
using System.Collections.ObjectModel;

namespace KursProjectsuperclub.ViewModel
{
    public class ScheduleViewModel : ViewModelBase
    {
        private readonly ScheduleService _scheduleService;

        public ScheduleViewModel()
        {
            _scheduleService = new ScheduleService();
            LoadSchedules();
            CurrentSchedule = new Schedule();

            SaveCommand = new RelayCommand(Save);
            UpdateCommand = new RelayCommand(Update);
            DeleteCommand = new RelayCommand(Delete);
        }

        #region Properties

        private ObservableCollection<Schedule> _schedules;
        public ObservableCollection<Schedule> Schedules
        {
            get { return _schedules; }
            set { _schedules = value; OnPropertyChanged(); }
        }

        private Schedule _currentSchedule;
        public Schedule CurrentSchedule
        {
            get { return _currentSchedule; }
            set { _currentSchedule = value; OnPropertyChanged(); }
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

        private void LoadSchedules()
        {
            try
            {
                var schedulesList = _scheduleService.GetAll();
                Schedules = new ObservableCollection<Schedule>(schedulesList);
                Message = $"Загружено {Schedules.Count} записей расписания.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки расписания: {ex.Message}";
            }
        }

        private void Save(object parameter)
        {
            try
            {
                if (CurrentSchedule != null)
                {
                    bool isAdded = _scheduleService.Add(CurrentSchedule);
                    if (isAdded)
                    {
                        LoadSchedules();
                        CurrentSchedule = new Schedule();
                        Message = "Запись расписания успешно добавлена.";
                    }
                    else
                    {
                        Message = "Ошибка добавления записи расписания.";
                    }
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка добавления записи расписания: {ex.Message}";
            }
        }

        private void Update(object parameter)
        {
            try
            {
                if (CurrentSchedule != null && CurrentSchedule.ScheduleId > 0)
                {
                    bool isUpdated = _scheduleService.Update(CurrentSchedule);
                    if (isUpdated)
                    {
                        LoadSchedules();
                        Message = "Запись расписания успешно обновлена.";
                    }
                    else
                    {
                        Message = "Ошибка обновления записи расписания.";
                    }
                }
                else
                {
                    Message = "Выберите запись расписания для обновления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка обновления записи расписания: {ex.Message}";
            }
        }

        private void Delete(object parameter)
        {
            try
            {
                if (CurrentSchedule != null && CurrentSchedule.ScheduleId > 0)
                {
                    bool isDeleted = _scheduleService.Delete(CurrentSchedule.ScheduleId);
                    if (isDeleted)
                    {
                        LoadSchedules();
                        CurrentSchedule = new Schedule();
                        Message = "Запись расписания успешно удалена.";
                    }
                    else
                    {
                        Message = "Ошибка удаления записи расписания.";
                    }
                }
                else
                {
                    Message = "Выберите запись расписания для удаления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка удаления записи расписания: {ex.Message}";
            }
        }

        #endregion
    }
}