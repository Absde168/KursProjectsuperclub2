using KursProjectsuperclub.Utills;

namespace KursProjectsuperclub.Model
{
    public class Trainer : ViewModelBase
    {
        private int trainerId;
        public int TrainerId
        {
            get { return trainerId; }
            set { trainerId = value; OnPropertyChanged(nameof(TrainerId)); }
        }

        private string fullName;
        public string FullName
        {
            get { return fullName; }
            set { fullName = value; OnPropertyChanged(nameof(FullName)); }
        }

        private string specialization;
        public string Specialization
        {
            get { return specialization; }
            set { specialization = value; OnPropertyChanged(nameof(Specialization)); }
        }

        private string experience;
        public string Experience
        {
            get { return experience; }
            set { experience = value; OnPropertyChanged(nameof(Experience)); }
        }

        private string contactInformation;
        public string ContactInformation
        {
            get { return contactInformation; }
            set { contactInformation = value; OnPropertyChanged(nameof(ContactInformation)); }
        }
    }
}