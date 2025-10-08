using KursProjectsuperclub.Utills;

namespace KursProjectsuperclub.Model
{
    public class Client : ViewModelBase
    {
        private int subscriptionId;
        public int SubscriptionId
        {
            get { return subscriptionId; }
            set { subscriptionId = value; OnPropertyChanged(nameof(SubscriptionId)); }
        }

        private string fullName;
        public string FullName
        {
            get { return fullName; }
            set { fullName = value; OnPropertyChanged(nameof(FullName)); }
        }

        private DateTime dateOfBirth;
        public DateTime DateOfBirth
        {
            get { return dateOfBirth; }
            set { dateOfBirth = value; OnPropertyChanged(nameof(DateOfBirth)); }
        }

        private string gender;
        public string Gender
        {
            get { return gender; }
            set { gender = value; OnPropertyChanged(nameof(Gender)); }
        }

        private string contactInformation;
        public string ContactInformation
        {
            get { return contactInformation; }
            set { contactInformation = value; OnPropertyChanged(nameof(ContactInformation)); }
        }

        private string healthGroup;
        public string HealthGroup
        {
            get { return healthGroup; }
            set { healthGroup = value; OnPropertyChanged(nameof(HealthGroup)); }
        }

        private int groupNumber;
        public int GroupNumber
        {
            get { return groupNumber; }
            set { groupNumber = value; OnPropertyChanged(nameof(GroupNumber)); }
        }
    }
}