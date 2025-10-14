using Project.Data;
using System.Text;

namespace Project.Services
{
    public class KnowledgeBaseService
    {
        public string BuildSiteContext(CandidateContext context)
        {
            var categoriesCount = context.Categories.Count();
            var productsCount = context.Products.Count();
            var approvedProducts = context.Products.Where(p => p.IsActive && p.IsApproved).Count();
            var shopKeepersCount = context.ShopKeepers.Count();

            var topCategories = context.Categories
                .OrderBy(c => c.Name)
                .Take(6)
                .Select(c => c.Name)
                .ToList();

            var featuredProducts = context.Products
                .Where(p => p.IsActive && p.IsApproved)
                .OrderByDescending(p => p.CreatedAt)
                .Take(6)
                .Select(p => p.Name)
                .ToList();

            var recentProducts = context.Products
                .Where(p => p.IsActive && p.IsApproved)
                .OrderByDescending(p => p.CreatedAt)
                .Take(3)
                .Select(p => new { p.Id, p.Name, p.Price })
                .ToList();

            var sb = new StringBuilder();
            sb.Append("Site Snapshot: ");
            sb.Append($"Categories={categoriesCount}, Products={productsCount}, ApprovedProducts={approvedProducts}, Stores={shopKeepersCount}. ");
            if (topCategories.Any())
            {
                sb.Append("TopCategories=[");
                sb.Append(string.Join(", ", topCategories));
                sb.Append("]. ");
            }
            if (featuredProducts.Any())
            {
                sb.Append("FeaturedProducts=[");
                sb.Append(string.Join(", ", featuredProducts));
                sb.Append("]. ");
            }

            if (recentProducts.Any())
            {
                sb.Append("RecentProducts=[");
                sb.Append(string.Join(", ", recentProducts.Select(p => $"{p.Name} (₹{p.Price:0.##}) -> /Products/Details/{p.Id}")));
                sb.Append("]. ");
            }

            sb.Append("StoreHours=Mon-Fri 9:00-21:00, Sat 9:00-19:00, Sun 10:00-18:00. ");
            sb.Append("Policies=No medical diagnosis; prescription required for restricted medicines; 7-day return window for unopened items (subject to approval). ");

            sb.Append("KeyLinks=[/Home/Login, /Products, /Cart, /Chat/Index, /Contact]. ");

            sb.Append("FAQ: ");
            sb.Append("HowToOrder=Browse Products -> Add to Cart -> Checkout. ");
            sb.Append("Returns=Unopened items within 7 days may be considered for return; restricted medicines excluded. ");
            sb.Append("Prescription=Some medicines require a valid prescription during checkout or collection. ");

            return sb.ToString();
        }
    }
}


