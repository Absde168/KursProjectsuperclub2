using KursProjectsuperclub.Utills;
using System.Windows.Controls; // Для Frame
using System.Windows.Input; // Для ICommand

namespace KursProjectsuperclub.ViewModel
{
    public class NavigationViewModel : ViewModelBase
    {
        private readonly Frame _mainFrame; // Ссылка на Frame в MainWindow для навигации

        public NavigationViewModel(Frame mainFrame)
        {
            _mainFrame = mainFrame ?? throw new ArgumentNullException(nameof(mainFrame));

            // Инициализация команд навигации
            NavigateToHomeCommand = new RelayCommand(NavigateToHome);
            NavigateToClientsCommand = new RelayCommand(NavigateToClients);
            NavigateToSubscriptionsCommand = new RelayCommand(NavigateToSubscriptions);
            NavigateToTrainersCommand = new RelayCommand(NavigateToTrainers);
            NavigateToExercisesCommand = new RelayCommand(NavigateToExercises);
            NavigateToSchedulesCommand = new RelayCommand(NavigateToSchedules);
            NavigateToGroupsCommand = new RelayCommand(NavigateToGroups);
            NavigateToFacilitiesCommand = new RelayCommand(NavigateToFacilities);
            NavigateToEquipmentCommand = new RelayCommand(NavigateToEquipment);

            // По умолчанию показываем домашнюю страницу или первую страницу
            NavigateToHome(null);
        }

        #region Commands

        public ICommand NavigateToHomeCommand { get; }
        public ICommand NavigateToClientsCommand { get; }
        public ICommand NavigateToSubscriptionsCommand { get; }
        public ICommand NavigateToTrainersCommand { get; }
        public ICommand NavigateToExercisesCommand { get; }
        public ICommand NavigateToSchedulesCommand { get; }
        public ICommand NavigateToGroupsCommand { get; }
        public ICommand NavigateToFacilitiesCommand { get; }
        public ICommand NavigateToEquipmentCommand { get; }

        #endregion

        #region Methods

        private void NavigateToHome(object parameter)
        {
            // Здесь можно создать и отобразить домашнюю View, если она есть
            // Например: _mainFrame.Navigate(new HomeView());
            // Или просто очистить Frame
            _mainFrame.Content = null;
        }

        private void NavigateToClients(object parameter)
        {
            try
            {
                // Предполагаем, что View называются так же, как и в примере
                _mainFrame.Navigate(new Uri("View/ClientView.xaml", UriKind.Relative));
            }
            catch (Exception ex)
            {
                // В реальном приложении здесь должна быть логика обработки ошибок
                System.Diagnostics.Debug.WriteLine($"Ошибка навигации к ClientView: {ex.Message}");
            }
        }

        private void NavigateToSubscriptions(object parameter)
        {
            try
            {
                _mainFrame.Navigate(new Uri("View/SubscriptionView.xaml", UriKind.Relative));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка навигации к SubscriptionView: {ex.Message}");
            }
        }

        private void NavigateToTrainers(object parameter)
        {
            try
            {
                _mainFrame.Navigate(new Uri("View/TrainerView.xaml", UriKind.Relative));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка навигации к TrainerView: {ex.Message}");
            }
        }

        private void NavigateToExercises(object parameter)
        {
            try
            {
                _mainFrame.Navigate(new Uri("View/ExerciseView.xaml", UriKind.Relative));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка навигации к ExerciseView: {ex.Message}");
            }
        }

        private void NavigateToSchedules(object parameter)
        {
            try
            {
                _mainFrame.Navigate(new Uri("View/ScheduleView.xaml", UriKind.Relative));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка навигации к ScheduleView: {ex.Message}");
            }
        }

        private void NavigateToGroups(object parameter)
        {
            try
            {
                _mainFrame.Navigate(new Uri("View/GroupsView.xaml", UriKind.Relative));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка навигации к GroupsView: {ex.Message}");
            }
        }

        private void NavigateToFacilities(object parameter)
        {
            try
            {
                _mainFrame.Navigate(new Uri("View/FacilityView.xaml", UriKind.Relative));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка навигации к FacilityView: {ex.Message}");
            }
        }

        private void NavigateToEquipment(object parameter)
        {
            try
            {
                _mainFrame.Navigate(new Uri("View/EquipmentView.xaml", UriKind.Relative));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка навигации к EquipmentView: {ex.Message}");
            }
        }

        #endregion
    }
}