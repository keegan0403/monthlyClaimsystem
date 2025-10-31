using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using Microsoft.Win32;
using ContractClaimSystem.Models;
using System.Linq;

namespace ContractClaimSystem.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private Claim _selectedClaim;
        private ObservableCollection<Claim> _claims;

        public MainViewModel()
        {
            Claims = new ObservableCollection<Claim>();
            SelectedClaim = new Claim { ClaimDate = DateTime.Now };

            // Add some sample data for testing
            Claims.Add(new Claim
            {
                Id = 1,
                LecturerName = "Dr. Sarah Johnson",
                ClaimDate = DateTime.Now.AddDays(-5),
                HoursWorked = 40,
                HourlyRate = 250,
                Notes = "Monthly teaching services",
                Status = ClaimStatus.Submitted,
                SubmittedDate = DateTime.Now.AddDays(-3)
            });

            Claims.Add(new Claim
            {
                Id = 2,
                LecturerName = "Prof. Mike Peterson",
                ClaimDate = DateTime.Now.AddDays(-10),
                HoursWorked = 35,
                HourlyRate = 280,
                Notes = "Course development",
                Status = ClaimStatus.Approved,
                SubmittedDate = DateTime.Now.AddDays(-7)
            });
        }

        public ObservableCollection<Claim> Claims
        {
            get => _claims;
            set { _claims = value; OnPropertyChanged(nameof(Claims)); }
        }

        public Claim SelectedClaim
        {
            get => _selectedClaim;
            set { _selectedClaim = value; OnPropertyChanged(nameof(SelectedClaim)); }
        }

        // Commands
        public RelayCommand SubmitClaimCommand => new RelayCommand(SubmitClaim);
        public RelayCommand UploadDocumentCommand => new RelayCommand(UploadDocument);
        public RelayCommand ApproveClaimCommand => new RelayCommand(ApproveClaim);
        public RelayCommand RejectClaimCommand => new RelayCommand(RejectClaim);

        private void SubmitClaim(object parameter)
        {
            if (string.IsNullOrEmpty(SelectedClaim.LecturerName) ||
                SelectedClaim.HoursWorked <= 0 ||
                SelectedClaim.HourlyRate <= 0)
            {
                MessageBox.Show("Please fill in all required fields:\n- Lecturer Name\n- Hours Worked (must be greater than 0)\n- Hourly Rate (must be greater than 0)",
                    "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SelectedClaim.SubmittedDate = DateTime.Now;
            SelectedClaim.Status = ClaimStatus.Submitted;
            SelectedClaim.Id = Claims.Count > 0 ? Claims.Max(c => c.Id) + 1 : 1;

            Claims.Add(SelectedClaim);

            MessageBox.Show($"Claim submitted successfully!\n\nTotal Amount: R {SelectedClaim.TotalAmount:F2}",
                "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            // Reset form
            SelectedClaim = new Claim { ClaimDate = DateTime.Now };
        }

        private void UploadDocument(object parameter)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Supported files (*.pdf;*.docx;*.xlsx;*.jpg;*.png)|*.pdf;*.docx;*.xlsx;*.jpg;*.png|All files (*.*)|*.*",
                Title = "Select supporting document"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                // Check file size (5MB limit)
                var fileInfo = new System.IO.FileInfo(openFileDialog.FileName);
                if (fileInfo.Length > 5 * 1024 * 1024) // 5MB in bytes
                {
                    MessageBox.Show("File size must be less than 5MB.", "File Too Large",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                SelectedClaim.DocumentPath = openFileDialog.FileName;
                MessageBox.Show($"Document uploaded successfully!\n\nFile: {System.IO.Path.GetFileName(openFileDialog.FileName)}",
                    "Document Uploaded", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void ApproveClaim(object parameter)
        {
            if (parameter is Claim claim)
            {
                claim.Status = ClaimStatus.Approved;
                MessageBox.Show($"Claim #{claim.Id} has been approved!", "Approval Successful",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void RejectClaim(object parameter)
        {
            if (parameter is Claim claim)
            {
                var result = MessageBox.Show($"Are you sure you want to reject Claim #{claim.Id}?\n\nLecturer: {claim.LecturerName}\nAmount: R {claim.TotalAmount:F2}",
                    "Confirm Rejection", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    claim.Status = ClaimStatus.Rejected;
                    MessageBox.Show($"Claim #{claim.Id} has been rejected.", "Claim Rejected",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}