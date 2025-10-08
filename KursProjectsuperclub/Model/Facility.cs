using KursProjectsuperclub.Utills;

namespace KursProjectsuperclub.Model
{
    public class Facility : ViewModelBase
    {
        private int facilityId;
        public int FacilityId
        {
            get { return facilityId; }
            set { facilityId = value; OnPropertyChanged(nameof(FacilityId)); }
        }

        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; OnPropertyChanged(nameof(Name)); }
        }

        private string type;
        public string Type
        {
            get { return type; }
            set { type = value; OnPropertyChanged(nameof(Type)); }
        }

        private string status;
        public string Status
        {
            get { return status; }
            set { status = value; OnPropertyChanged(nameof(Status)); }
        }
    }
}