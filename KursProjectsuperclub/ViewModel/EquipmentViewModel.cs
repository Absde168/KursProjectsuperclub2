using KursProjectsuperclub.Model;
using KursProjectsuperclub.Services;
using KursProjectsuperclub.Utills;
using System.Collections.ObjectModel;

namespace KursProjectsuperclub.ViewModel
{
    public class EquipmentViewModel : ViewModelBase
    {
        private readonly EquipmentService _equipmentService;

        public EquipmentViewModel()
        {
            _equipmentService = new EquipmentService();
            LoadEquipment();
            CurrentEquipment = new Equipment();

            SaveCommand = new RelayCommand(Save);
            UpdateCommand = new RelayCommand(Update);
            DeleteCommand = new RelayCommand(Delete);
        }

        #region Properties

        private ObservableCollection<Equipment> _equipment;
        public ObservableCollection<Equipment> Equipment
        {
            get { return _equipment; }
            set { _equipment = value; OnPropertyChanged(); }
        }

        private Equipment _currentEquipment;
        public Equipment CurrentEquipment
        {
            get { return _currentEquipment; }
            set { _currentEquipment = value; OnPropertyChanged(); }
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

        private void LoadEquipment()
        {
            try
            {
                var equipmentList = _equipmentService.GetAll();
                Equipment = new ObservableCollection<Equipment>(equipmentList);
                Message = $"Загружено {Equipment.Count} единиц оборудования.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки оборудования: {ex.Message}";
            }
        }

        private void Save(object parameter)
        {
            try
            {
                if (CurrentEquipment != null)
                {
                    bool isAdded = _equipmentService.Add(CurrentEquipment);
                    if (isAdded)
                    {
                        LoadEquipment();
                        CurrentEquipment = new Equipment();
                        Message = "Оборудование успешно добавлено.";
                    }
                    else
                    {
                        Message = "Ошибка добавления оборудования.";
                    }
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка добавления оборудования: {ex.Message}";
            }
        }

        private void Update(object parameter)
        {
            try
            {
                if (CurrentEquipment != null && CurrentEquipment.EquipmentId > 0)
                {
                    bool isUpdated = _equipmentService.Update(CurrentEquipment);
                    if (isUpdated)
                    {
                        LoadEquipment();
                        Message = "Оборудование успешно обновлено.";
                    }
                    else
                    {
                        Message = "Ошибка обновления оборудования.";
                    }
                }
                else
                {
                    Message = "Выберите оборудование для обновления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка обновления оборудования: {ex.Message}";
            }
        }

        private void Delete(object parameter)
        {
            try
            {
                if (CurrentEquipment != null && CurrentEquipment.EquipmentId > 0)
                {
                    bool isDeleted = _equipmentService.Delete(CurrentEquipment.EquipmentId);
                    if (isDeleted)
                    {
                        LoadEquipment();
                        CurrentEquipment = new Equipment();
                        Message = "Оборудование успешно удалено.";
                    }
                    else
                    {
                        Message = "Ошибка удаления оборудования.";
                    }
                }
                else
                {
                    Message = "Выберите оборудование для удаления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка удаления оборудования: {ex.Message}";
            }
        }

        #endregion
    }
}