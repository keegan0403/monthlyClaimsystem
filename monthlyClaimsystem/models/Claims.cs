using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.ComponentModel;

namespace ContractClaimSystem.Models
{
    public class Claim : INotifyPropertyChanged
    {
        private string _lecturerName;
        private DateTime _claimDate;
        private decimal _hoursWorked;
        private decimal _hourlyRate;
        private string _notes;
        private string _documentPath;
        private ClaimStatus _status;
        private DateTime _submittedDate;

        public int Id { get; set; }

        public string LecturerName
        {
            get => _lecturerName;
            set { _lecturerName = value; OnPropertyChanged(nameof(LecturerName)); }
        }

        public DateTime ClaimDate
        {
            get => _claimDate;
            set { _claimDate = value; OnPropertyChanged(nameof(ClaimDate)); }
        }

        public decimal HoursWorked
        {
            get => _hoursWorked;
            set { _hoursWorked = value; OnPropertyChanged(nameof(HoursWorked)); OnPropertyChanged(nameof(TotalAmount)); }
        }

        public decimal HourlyRate
        {
            get => _hourlyRate;
            set { _hourlyRate = value; OnPropertyChanged(nameof(HourlyRate)); OnPropertyChanged(nameof(TotalAmount)); }
        }

        public decimal TotalAmount => HoursWorked * HourlyRate;

        public string Notes
        {
            get => _notes;
            set { _notes = value; OnPropertyChanged(nameof(Notes)); }
        }

        public string DocumentPath
        {
            get => _documentPath;
            set { _documentPath = value; OnPropertyChanged(nameof(DocumentPath)); }
        }

        public ClaimStatus Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(nameof(Status)); }
        }

        public DateTime SubmittedDate
        {
            get => _submittedDate;
            set { _submittedDate = value; OnPropertyChanged(nameof(SubmittedDate)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public enum ClaimStatus
    {
        Submitted,
        UnderReview,
        Approved,
        Rejected,
        Paid
    }
}