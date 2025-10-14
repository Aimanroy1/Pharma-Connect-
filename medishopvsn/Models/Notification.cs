using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class Notification
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CandidateId { get; set; }

        [Required]
        public required string Title { get; set; }

        [Required]
        public required string Message { get; set; }

        [Required]
        public required string Type { get; set; } // "Shortlisted", "Rejected", "Interview", etc.

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? ReadAt { get; set; }

        [Required]
        public int AdminId { get; set; }

        // Navigation properties
        public required CandidateRegistration Candidate { get; set; }
        public required AdminLogin Admin { get; set; }
    }
}
