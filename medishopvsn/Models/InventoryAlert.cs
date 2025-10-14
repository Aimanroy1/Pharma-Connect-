using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Models
{
    public class InventoryAlert
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [StringLength(200)]
        [Display(Name = "Product Name")]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Current Stock")]
        public int CurrentStock { get; set; }

        [Required]
        [Display(Name = "Low Stock Threshold")]
        public int LowStockThreshold { get; set; } = 10;

        [Display(Name = "Expiry Date")]
        public DateTime? ExpiryDate { get; set; }

        [Display(Name = "Is Expiring Soon")]
        public bool IsExpiringSoon => ExpiryDate.HasValue && ExpiryDate <= DateTime.Now.AddDays(30);

        [Required]
        [StringLength(20)]
        [Display(Name = "Alert Type")]
        public string AlertType { get; set; } = string.Empty; // Low Stock, Expiring, Out of Stock, Expired

        [Required]
        [StringLength(20)]
        [Display(Name = "Priority")]
        public string Priority { get; set; } = string.Empty; // High, Medium, Low

        [StringLength(500)]
        [Display(Name = "Message")]
        public string Message { get; set; } = string.Empty;

        [Display(Name = "Is Resolved")]
        public bool IsResolved { get; set; } = false;

        [Display(Name = "Resolved At")]
        public DateTime? ResolvedAt { get; set; }

        [StringLength(200)]
        [Display(Name = "Resolved By")]
        public string? ResolvedBy { get; set; }

        [Display(Name = "Created At")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Updated At")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation property
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; } = null!;
    }

    public class InventorySummary
    {
        public int TotalProducts { get; set; }
        public int LowStockProducts { get; set; }
        public int ExpiringProducts { get; set; }
        public int OutOfStockProducts { get; set; }
        public int ExpiredProducts { get; set; }
        public decimal TotalInventoryValue { get; set; }
        public List<InventoryAlert> RecentAlerts { get; set; } = new List<InventoryAlert>();
    }
}
