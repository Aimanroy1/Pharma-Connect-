using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class ReturnRequest
    {
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        [MaxLength(500)]
        public string Reason { get; set; } = string.Empty;

        // Pending, Approved, Rejected
        [Required]
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ReviewedAt { get; set; }

        public int? ReviewedByAdminId { get; set; }
        public string? ResolutionNotes { get; set; }

        // Navigation
        public virtual Order Order { get; set; } = null!;
    }
}


