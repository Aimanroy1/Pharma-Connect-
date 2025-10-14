using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class MedicineInteraction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Medicine 1")]
        public string Medicine1Name { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Display(Name = "Medicine 2")]
        public string Medicine2Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "Interaction Type")]
        public string InteractionType { get; set; } = string.Empty; // Severe, Moderate, Minor

        [Required]
        [StringLength(1000)]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        [Display(Name = "Recommendation")]
        public string Recommendation { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Clinical Evidence")]
        public string? ClinicalEvidence { get; set; }

        [Display(Name = "Severity Level")]
        public int SeverityLevel { get; set; } = 1; // 1-5 scale

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Updated At")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }

    public class MedicineInteractionCheck
    {
        public List<string> MedicineNames { get; set; } = new List<string>();
        public List<MedicineInteraction> Interactions { get; set; } = new List<MedicineInteraction>();
        public bool HasInteractions => Interactions.Any();
        public bool HasSevereInteractions => Interactions.Any(i => i.InteractionType == "Severe");
        public string OverallRisk => HasSevereInteractions ? "High" : 
                                   Interactions.Any(i => i.InteractionType == "Moderate") ? "Medium" : 
                                   Interactions.Any() ? "Low" : "None";
    }
}
