using KursProjectsuperclub.Utills;

namespace KursProjectsuperclub.Model
{
    public class Equipment : ViewModelBase
    {
        private int equipmentId;
        public int EquipmentId
        {
            get { return equipmentId; }
            set { equipmentId = value; OnPropertyChanged(nameof(EquipmentId)); }
        }

        private string equipmentName;
        public string EquipmentName
        {
            get { return equipmentName; }
            set { equipmentName = value; OnPropertyChanged(nameof(EquipmentName)); }
        }

        private string status;
        public string Status
        {
            get { return status; }
            set { status = value; OnPropertyChanged(nameof(Status)); }
        }

        private DateTime lastMaintenanceDate;
        public DateTime LastMaintenanceDate
        {
            get { return lastMaintenanceDate; }
            set { lastMaintenanceDate = value; OnPropertyChanged(nameof(LastMaintenanceDate)); }
        }

        private int facilityId;
        public int FacilityId
        {
            get { return facilityId; }
            set { facilityId = value; OnPropertyChanged(nameof(FacilityId)); }
        }
    }
}