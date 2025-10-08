using KursProjectsuperclub.Utills;

namespace KursProjectsuperclub.Model
{
    public class Subscription : ViewModelBase
    {
        private int subscriptionId;
        public int SubscriptionId
        {
            get { return subscriptionId; }
            set { subscriptionId = value; OnPropertyChanged(nameof(SubscriptionId)); }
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

        private decimal cost;
        public decimal Cost
        {
            get { return cost; }
            set { cost = value; OnPropertyChanged(nameof(Cost)); }
        }

        private string description;
        public string Description
        {
            get { return description; }
            set { description = value; OnPropertyChanged(nameof(Description)); }
        }
    }
}