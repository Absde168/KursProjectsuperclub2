using KursProjectsuperclub.Utills;

namespace KursProjectsuperclub.Model
{
    public class Groups : ViewModelBase
    {
        private int groupNumber;
        public int GroupNumber
        {
            get { return groupNumber; }
            set { groupNumber = value; OnPropertyChanged(nameof(GroupNumber)); }
        }

        private int maxParticipants;
        public int MaxParticipants
        {
            get { return maxParticipants; }
            set { maxParticipants = value; OnPropertyChanged(nameof(MaxParticipants)); }
        }
    }
}