using KursProjectsuperclub.Utills;
using System.Windows.Controls;  

namespace KursProjectsuperclub.ViewModel
{
    public class HomeViewModel : ViewModelBase
    {
        private Frame _mainFrame;

        public HomeViewModel(Frame mainFrame)
        {
            _mainFrame = mainFrame;

            NavigateToClientsCommand = new RelayCommand(NavigateToClients);
            NavigateToSubscriptionsCommand = new RelayCommand(NavigateToSubscriptions);
        }

        #region Commands

        public RelayCommand NavigateToClientsCommand { get; }
        public RelayCommand NavigateToSubscriptionsCommand { get; }

        #endregion

        #region Methods

        private void NavigateToClients(object parameter)
        {
            if (_mainFrame != null)
            {
                _mainFrame.Navigate(new Uri("View/ClientView.xaml", UriKind.Relative));
            }
        }

        private void NavigateToSubscriptions(object parameter)
        {
            if (_mainFrame != null)
            {
                _mainFrame.Navigate(new Uri("View/SubscriptionView.xaml", UriKind.Relative));
            }
        }


        #endregion
    }
}