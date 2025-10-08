using KursProjectsuperclub.Utills;

namespace KursProjectsuperclub.Model
{
    public class Exercise : ViewModelBase
    {
        private string exerciseName;
        public string ExerciseName
        {
            get { return exerciseName; }
            set { exerciseName = value; OnPropertyChanged(nameof(ExerciseName)); }
        }

        private string duration;
        public string Duration
        {
            get { return duration; }
            set { duration = value; OnPropertyChanged(nameof(Duration)); }
        }

        private int maxParticipants;
        public int MaxParticipants
        {
            get { return maxParticipants; }
            set { maxParticipants = value; OnPropertyChanged(nameof(MaxParticipants)); }
        }
    }
}