using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class Cart
    {
        public int Id { get; set; }
        
        [Required]
        public int ProductId { get; set; }
        
        [Required]
        public int Quantity { get; set; }
        
        [Required]
        public decimal Price { get; set; }
        
        public string? SessionId { get; set; } // For guest users
        public int? ShopKeeperId { get; set; } // For registered shopkeepers
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        
        // Navigation properties
        public virtual Product Product { get; set; } = null!;
        public virtual ShopKeeper? ShopKeeper { get; set; }
    }
}
