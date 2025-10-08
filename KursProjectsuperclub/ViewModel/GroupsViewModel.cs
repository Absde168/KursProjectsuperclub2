using KursProjectsuperclub.Model;
using KursProjectsuperclub.Services;
using KursProjectsuperclub.Utills;
using System.Collections.ObjectModel;

namespace KursProjectsuperclub.ViewModel
{
    public class GroupsViewModel : ViewModelBase
    {
        private readonly GroupsService _groupsService;

        public GroupsViewModel()
        {
            _groupsService = new GroupsService();
            LoadGroups();
            CurrentGroup = new Groups();

            SaveCommand = new RelayCommand(Save);
            UpdateCommand = new RelayCommand(Update);
            DeleteCommand = new RelayCommand(Delete);
        }

        #region Properties

        private ObservableCollection<Groups> _groups;
        public ObservableCollection<Groups> Groups
        {
            get { return _groups; }
            set { _groups = value; OnPropertyChanged(); }
        }

        private Groups _currentGroup;
        public Groups CurrentGroup
        {
            get { return _currentGroup; }
            set { _currentGroup = value; OnPropertyChanged(); }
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

        private void LoadGroups()
        {
            try
            {
                var groupsList = _groupsService.GetAll();
                Groups = new ObservableCollection<Groups>(groupsList);
                Message = $"Загружено {Groups.Count} групп.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки групп: {ex.Message}";
            }
        }

        private void Save(object parameter)
        {
            try
            {
                if (CurrentGroup != null)
                {
                    bool isAdded = _groupsService.Add(CurrentGroup);
                    if (isAdded)
                    {
                        LoadGroups();
                        CurrentGroup = new Groups();
                        Message = "Группа успешно добавлена.";
                    }
                    else
                    {
                        Message = "Ошибка добавления группы.";
                    }
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка добавления группы: {ex.Message}";
            }
        }

        private void Update(object parameter)
        {
            try
            {
                if (CurrentGroup != null && CurrentGroup.GroupNumber > 0)
                {
                    bool isUpdated = _groupsService.Update(CurrentGroup);
                    if (isUpdated)
                    {
                        LoadGroups();
                        Message = "Группа успешно обновлена.";
                    }
                    else
                    {
                        Message = "Ошибка обновления группы.";
                    }
                }
                else
                {
                    Message = "Выберите группу для обновления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка обновления группы: {ex.Message}";
            }
        }

        private void Delete(object parameter)
        {
            try
            {
                if (CurrentGroup != null && CurrentGroup.GroupNumber > 0)
                {
                    bool isDeleted = _groupsService.Delete(CurrentGroup.GroupNumber);
                    if (isDeleted)
                    {
                        LoadGroups();
                        CurrentGroup = new Groups();
                        Message = "Группа успешно удалена.";
                    }
                    else
                    {
                        Message = "Ошибка удаления группы.";
                    }
                }
                else
                {
                    Message = "Выберите группу для удаления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка удаления группы: {ex.Message}";
            }
        }

        #endregion
    }
}