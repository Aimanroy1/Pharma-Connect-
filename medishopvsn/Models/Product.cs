using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Project.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        public required string Name { get; set; }

        public string? Description { get; set; }

        [Required(ErrorMessage = "Image is required")]
        public required string Image { get; set; }

        [Required(ErrorMessage = "Category is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a valid category")]
        public int CategoryId { get; set; }

        public int? ShopKeeperId { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Stock quantity is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative")]
        public int StockQuantity { get; set; }

        [Display(Name = "Low Stock Threshold")]
        public int LowStockThreshold { get; set; } = 10;

        [Display(Name = "Expiry Date")]
        public DateTime? ExpiryDate { get; set; }

        [Display(Name = "Manufacturing Date")]
        public DateTime? ManufacturingDate { get; set; }

        [StringLength(100)]
        [Display(Name = "Batch Number")]
        public string? BatchNumber { get; set; }

        [StringLength(200)]
        [Display(Name = "Manufacturer")]
        public string? Manufacturer { get; set; }

        [StringLength(100)]
        [Display(Name = "Dosage Form")]
        public string? DosageForm { get; set; } // Tablet, Capsule, Syrup, etc.

        [StringLength(200)]
        [Display(Name = "Active Ingredients")]
        public string? ActiveIngredients { get; set; }

        [Display(Name = "Requires Prescription")]
        public bool RequiresPrescription { get; set; } = false;

        public bool IsActive { get; set; } = true;

        // Computed properties
        public bool IsLowStock => StockQuantity <= LowStockThreshold;
        public bool IsExpiringSoon => ExpiryDate.HasValue && ExpiryDate <= DateTime.Now.AddDays(30);
        public bool IsExpired => ExpiryDate.HasValue && ExpiryDate < DateTime.Now;
        public string StockStatus => IsExpired ? "Expired" : 
                                   IsExpiringSoon ? "Expiring Soon" : 
                                   IsLowStock ? "Low Stock" : 
                                   StockQuantity == 0 ? "Out of Stock" : "In Stock";

        // Medicine Approval System
        public bool IsApproved { get; set; } = false;
        public DateTime? ApprovedAt { get; set; }
        public int? ApprovedBy { get; set; }
        public string? RejectionReason { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public Category? Categories { get; set; }
        public ShopKeeper? ShopKeeper { get; set; }
        public AdminLogin? ApprovedByAdmin { get; set; }
        public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
