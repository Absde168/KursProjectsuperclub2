using kursproject3.ViewModel;
using KursProjectsuperclub.ViewModel;
using System.Windows;

namespace KursProjectsuperclub
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            System.Windows.Controls.Frame mainFrame = null;
            // Передаем ссылку на mainFrame в NavigationViewModel
            DataContext = new NavigationViewModel(mainFrame);
        }
    }
}