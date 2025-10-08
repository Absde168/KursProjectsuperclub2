using KursProjectsuperclub.Utills;

namespace KursProjectsuperclub.Model
{
    public class Schedule : ViewModelBase
    {
        private int scheduleId;
        public int ScheduleId
        {
            get { return scheduleId; }
            set { scheduleId = value; OnPropertyChanged(nameof(ScheduleId)); }
        }

        private string exerciseName;
        public string ExerciseName
        {
            get { return exerciseName; }
            set { exerciseName = value; OnPropertyChanged(nameof(ExerciseName)); }
        }

        private DateTime dateTime;
        public DateTime DateTime
        {
            get { return dateTime; }
            set { dateTime = value; OnPropertyChanged(nameof(DateTime)); }
        }

        private string location;
        public string Location
        {
            get { return location; }
            set { location = value; OnPropertyChanged(nameof(Location)); }
        }

        private int trainerId;
        public int TrainerId
        {
            get { return trainerId; }
            set { trainerId = value; OnPropertyChanged(nameof(TrainerId)); }
        }

        private int groupsId;
        public int GroupsId
        {
            get { return groupsId; }
            set { groupsId = value; OnPropertyChanged(nameof(GroupsId)); }
        }

        private int facilityId;
        public int FacilityId
        {
            get { return facilityId; }
            set { facilityId = value; OnPropertyChanged(nameof(FacilityId)); }
        }
    }
}