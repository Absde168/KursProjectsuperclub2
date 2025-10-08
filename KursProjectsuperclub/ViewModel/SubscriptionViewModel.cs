using KursProjectsuperclub.Model;
using KursProjectsuperclub.Services;
using KursProjectsuperclub.Utills;
using System.Collections.ObjectModel;

namespace KursProjectsuperclub.ViewModel
{
    public class SubscriptionViewModel : ViewModelBase
    {
        private readonly SubscriptionService _subscriptionService;

        public SubscriptionViewModel()
        {
            _subscriptionService = new SubscriptionService();
            LoadSubscriptions();
            CurrentSubscription = new Subscription();

            // Инициализация команд
            SaveCommand = new RelayCommand(Save);
            UpdateCommand = new RelayCommand(Update);
            DeleteCommand = new RelayCommand(Delete);
        }

        #region Properties

        private ObservableCollection<Subscription> _subscriptions;
        public ObservableCollection<Subscription> Subscriptions
        {
            get { return _subscriptions; }
            set { _subscriptions = value; OnPropertyChanged(); }
        }

        private Subscription _currentSubscription;
        public Subscription CurrentSubscription
        {
            get { return _currentSubscription; }
            set { _currentSubscription = value; OnPropertyChanged(); }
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

        private void LoadSubscriptions()
        {
            try
            {
                var subscriptionsList = _subscriptionService.GetAll();
                Subscriptions = new ObservableCollection<Subscription>(subscriptionsList);
                Message = $"Загружено {Subscriptions.Count} абонементов.";
            }
            catch (Exception ex)
            {
                Message = $"Ошибка загрузки абонементов: {ex.Message}";
            }
        }

        private void Save(object parameter)
        {
            try
            {
                if (CurrentSubscription != null)
                {
                    bool isAdded = _subscriptionService.Add(CurrentSubscription);
                    if (isAdded)
                    {
                        LoadSubscriptions(); // Перезагружаем список
                        CurrentSubscription = new Subscription(); // Очищаем форму
                        Message = "Абонемент успешно добавлен.";
                    }
                    else
                    {
                        Message = "Ошибка добавления абонемента.";
                    }
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка добавления абонемента: {ex.Message}";
            }
        }

        private void Update(object parameter)
        {
            try
            {
                if (CurrentSubscription != null && CurrentSubscription.SubscriptionId > 0)
                {
                    bool isUpdated = _subscriptionService.Update(CurrentSubscription);
                    if (isUpdated)
                    {
                        LoadSubscriptions(); // Перезагружаем список
                        Message = "Абонемент успешно обновлен.";
                    }
                    else
                    {
                        Message = "Ошибка обновления абонемента.";
                    }
                }
                else
                {
                    Message = "Выберите абонемент для обновления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка обновления абонемента: {ex.Message}";
            }
        }

        private void Delete(object parameter)
        {
            try
            {
                if (CurrentSubscription != null && CurrentSubscription.SubscriptionId > 0)
                {
                    bool isDeleted = _subscriptionService.Delete(CurrentSubscription.SubscriptionId);
                    if (isDeleted)
                    {
                        LoadSubscriptions(); // Перезагружаем список
                        CurrentSubscription = new Subscription(); // Очищаем форму
                        Message = "Абонемент успешно удален.";
                    }
                    else
                    {
                        Message = "Ошибка удаления абонемента.";
                    }
                }
                else
                {
                    Message = "Выберите абонемент для удаления.";
                }
            }
            catch (Exception ex)
            {
                Message = $"Ошибка удаления абонемента: {ex.Message}";
            }
        }

        #endregion
    }
}