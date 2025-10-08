using KursProjectsuperclub.Model;
using KursProjectsuperclub.Services;
using KursProjectsuperclub.Utills;
using System.Collections.ObjectModel;

namespace KursProjectsuperclub.ViewModel
{
    public class FacilityViewModel : ViewModelBase
    {
        private readonly FacilityService _facilityService;

        public FacilityViewModel()
        {
            _facilityService = new FacilityService();
            LoadFacilities();
            CurrentFacility = new Facility();

            SaveCommand = new RelayCommand(Save);
            UpdateCommand = new RelayCommand(Update);
            DeleteCommand = new RelayCommand(Delete);
        }

        #region Properties

        private ObservableCollection<Facility> _facilities;
        public ObservableCollection<Facility> Facilities
        {
            get { return _facilities; }
            set { _facilities = value; OnPropertyChanged(); }
        }

        private Facility _currentFacility;
        public Facility CurrentFacility
        {
            get { return _currentFacility; }
            set { _currentFacility = value; OnPropertyChanged(); }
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

        private void LoadFacilities()
        {
            try
            {
                var facilitiesList = _facilityService.GetAll();
                Facilities = new ObservableCollection<Facility>(facilitiesList);
                Message = $"Загружено {Facilities.Count} залов.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки залов: {ex.Message}";
            }
        }

        private void Save(object parameter)
        {
            try
            {
                if (CurrentFacility != null)
                {
                    bool isAdded = _facilityService.Add(CurrentFacility);
                    if (isAdded)
                    {
                        LoadFacilities();
                        CurrentFacility = new Facility();
                        Message = "Зал успешно добавлен.";
                    }
                    else
                    {
                        Message = "Ошибка добавления зала.";
                    }
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка добавления зала: {ex.Message}";
            }
        }

        private void Update(object parameter)
        {
            try
            {
                if (CurrentFacility != null && CurrentFacility.FacilityId > 0)
                {
                    bool isUpdated = _facilityService.Update(CurrentFacility);
                    if (isUpdated)
                    {
                        LoadFacilities();
                        Message = "Зал успешно обновлен.";
                    }
                    else
                    {
                        Message = "Ошибка обновления зала.";
                    }
                }
                else
                {
                    Message = "Выберите зал для обновления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка обновления зала: {ex.Message}";
            }
        }

        private void Delete(object parameter)
        {
            try
            {
                if (CurrentFacility != null && CurrentFacility.FacilityId > 0)
                {
                    bool isDeleted = _facilityService.Delete(CurrentFacility.FacilityId);
                    if (isDeleted)
                    {
                        LoadFacilities();
                        CurrentFacility = new Facility();
                        Message = "Зал успешно удален.";
                    }
                    else
                    {
                        Message = "Ошибка удаления зала.";
                    }
                }
                else
                {
                    Message = "Выберите зал для удаления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка удаления зала: {ex.Message}";
            }
        }

        #endregion
    }
}