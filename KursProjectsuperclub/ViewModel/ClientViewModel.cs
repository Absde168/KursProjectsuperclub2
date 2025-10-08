using KursProjectsuperclub.Model;
using KursProjectsuperclub.Services;
using KursProjectsuperclub.Utills;
using System.Collections.ObjectModel;

namespace KursProjectsuperclub.ViewModel
{
    public class ClientViewModel : ViewModelBase
    {
        private readonly ClientService _clientService;

        public ClientViewModel()
        {
            _clientService = new ClientService();
            LoadClients();
            CurrentClient = new Client();

            // Инициализация команд
            SaveCommand = new RelayCommand(Save);
            UpdateCommand = new RelayCommand(Update);
            DeleteCommand = new RelayCommand(Delete);
        }

        #region Properties

        private ObservableCollection<Client> _clients;
        public ObservableCollection<Client> Clients
        {
            get { return _clients; }
            set { _clients = value; OnPropertyChanged(); }
        }

        private Client _currentClient;
        public Client CurrentClient
        {
            get { return _currentClient; }
            set { _currentClient = value; OnPropertyChanged(); }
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

        private void LoadClients()
        {
            try
            {
                var clientsList = _clientService.GetAll();
                Clients = new ObservableCollection<Client>(clientsList);
                Message = $"Загружено {Clients.Count} клиентов.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки клиентов: {ex.Message}";
            }
        }

        private void Save(object parameter)
        {
            try
            {
                if (CurrentClient != null)
                {
                    bool isAdded = _clientService.Add(CurrentClient);
                    if (isAdded)
                    {
                        LoadClients(); // Перезагружаем список
                        CurrentClient = new Client(); // Очищаем форму
                        Message = "Клиент успешно добавлен.";
                    }
                    else
                    {
                        Message = "Ошибка добавления клиента.";
                    }
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка добавления клиента: {ex.Message}";
            }
        }

        private void Update(object parameter)
        {
            try
            {
                if (CurrentClient != null && CurrentClient.SubscriptionId > 0)
                {
                    bool isUpdated = _clientService.Update(CurrentClient);
                    if (isUpdated)
                    {
                        LoadClients(); // Перезагружаем список
                        Message = "Клиент успешно обновлен.";
                    }
                    else
                    {
                        Message = "Ошибка обновления клиента.";
                    }
                }
                else
                {
                    Message = "Выберите клиента для обновления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка обновления клиента: {ex.Message}";
            }
        }

        private void Delete(object parameter)
        {
            try
            {
                if (CurrentClient != null && CurrentClient.SubscriptionId > 0)
                {
                    bool isDeleted = _clientService.Delete(CurrentClient.SubscriptionId);
                    if (isDeleted)
                    {
                        LoadClients(); // Перезагружаем список
                        CurrentClient = new Client(); // Очищаем форму
                        Message = "Клиент успешно удален.";
                    }
                    else
                    {
                        Message = "Ошибка удаления клиента.";
                    }
                }
                else
                {
                    Message = "Выберите клиента для удаления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка удаления клиента: {ex.Message}";
            }
        }

        #endregion
    }
}