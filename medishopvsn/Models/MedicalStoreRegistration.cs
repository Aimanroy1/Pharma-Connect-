using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    [Table("MedicalStoreRegistrations")]
    public class MedicalStoreRegistration
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Store name is required")]
        [Display(Name = "Store Name")]
        public string StoreName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Owner name is required")]
        [Display(Name = "Owner Name")]
        public string OwnerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        [Display(Name = "Store Address")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        [Display(Name = "City")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "State is required")]
        [Display(Name = "State")]
        public string State { get; set; } = string.Empty;

        [Required(ErrorMessage = "Pincode is required")]
        [Display(Name = "Pincode")]
        public string Pincode { get; set; } = string.Empty;

        [Required(ErrorMessage = "License number is required")]
        [Display(Name = "Drug License Number")]
        public string LicenseNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "GST number is required")]
        [Display(Name = "GST Number")]
        public string GstNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Business type is required")]
        [Display(Name = "Business Type")]
        public string BusinessType { get; set; } = string.Empty;

        [Display(Name = "Years in Business")]
        public int? YearsInBusiness { get; set; }

        [Display(Name = "Number of Employees")]
        public int? NumberOfEmployees { get; set; }

        [Display(Name = "Annual Turnover")]
        public decimal? AnnualTurnover { get; set; }

        [Display(Name = "Specialization")]
        public string? Specialization { get; set; }

        [Display(Name = "Additional Information")]
        public string? AdditionalInfo { get; set; }

        [Display(Name = "License Document")]
        public string? LicenseDocument { get; set; }

        [Display(Name = "GST Document")]
        public string? GstDocument { get; set; }

        [Display(Name = "Business Registration Document")]
        public string? BusinessRegistrationDocument { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public DateTime? ReviewedAt { get; set; }

        public string? ReviewNotes { get; set; }

        public int? ReviewedBy { get; set; }
    }
}
