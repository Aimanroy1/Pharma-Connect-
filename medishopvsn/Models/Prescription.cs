using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class Prescription
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Customer Email")]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Customer Name")]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Doctor Name")]
        public string DoctorName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Display(Name = "Doctor License Number")]
        public string DoctorLicense { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Prescription Date")]
        public DateTime PrescriptionDate { get; set; }

        [StringLength(500)]
        [Display(Name = "Prescription Image")]
        public string? PrescriptionImage { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Verified, Rejected

        [StringLength(500)]
        [Display(Name = "Rejection Reason")]
        public string? RejectionReason { get; set; }

        [Display(Name = "Verified By")]
        public string? VerifiedBy { get; set; }

        [Display(Name = "Verified At")]
        public DateTime? VerifiedAt { get; set; }

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Updated At")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<PrescriptionItem> PrescriptionItems { get; set; } = new List<PrescriptionItem>();
    }

    public class PrescriptionItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PrescriptionId { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Medicine Name")]
        public string MedicineName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Display(Name = "Dosage")]
        public string Dosage { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Display(Name = "Instructions")]
        public string Instructions { get; set; } = string.Empty;

        [Required]
        [Range(1, int.MaxValue)]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; }

        [StringLength(100)]
        [Display(Name = "Duration")]
        public string? Duration { get; set; }

        [Display(Name = "Is Available")]
        public bool IsAvailable { get; set; } = true;

        [StringLength(200)]
        [Display(Name = "Alternative Medicine")]
        public string? AlternativeMedicine { get; set; }

        // Navigation property
        [ForeignKey("PrescriptionId")]
        public virtual Prescription Prescription { get; set; } = null!;
    }
}
