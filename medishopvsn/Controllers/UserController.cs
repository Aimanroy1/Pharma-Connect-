using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Project.Controllers
{
    public class UserController : Controller
    {
        private readonly CandidateContext _context;

        public UserController(CandidateContext context)
        {
            _context = context;
        }

        // Dashboard for logged-in user (Candidate)
        public async Task<IActionResult> Dashboard()
        {
            var candidateId = HttpContext.Session.GetInt32("CandidateId");
            if (candidateId == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.Id == candidateId.Value);
            if (candidate == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var userEmail = candidate.Email;

            // Fetch recent orders by customer email
            var orders = await _context.Orders
                .Include(o => o.ShopKeeper)
                .Where(o => o.CustomerEmail == userEmail)
                .OrderByDescending(o => o.CreatedAt)
                .Take(10)
                .ToListAsync();

            // Fetch recent prescriptions by email if table exists
            var prescriptions = await _context.Prescriptions
                .Where(p => p.CustomerEmail == userEmail)
                .OrderByDescending(p => p.PrescriptionDate)
                .Take(10)
                .ToListAsync();

            // Return request statuses for shown orders
            var orderIds = orders.Select(o => o.Id).ToList();
            var rrStatuses = await _context.ReturnRequests
                .Where(r => orderIds.Contains(r.OrderId))
                .GroupBy(r => r.OrderId)
                .Select(g => new { OrderId = g.Key, Latest = g.OrderByDescending(x => x.CreatedAt).FirstOrDefault() })
                .ToListAsync();
            var statusMap = rrStatuses.ToDictionary(x => x.OrderId, x => x.Latest?.Status ?? "");

            ViewBag.Candidate = candidate;
            ViewBag.Orders = orders;
            ViewBag.Prescriptions = prescriptions;
            ViewBag.ReturnStatusMap = statusMap;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> RequestReturn(int orderId)
        {
            var candidateId = HttpContext.Session.GetInt32("CandidateId");
            if (candidateId == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var order = await _context.Orders
                .Include(o => o.ShopKeeper)
                .FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null)
            {
                return NotFound();
            }

            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.Id == candidateId.Value);
            if (candidate == null || !string.Equals(order.CustomerEmail, candidate.Email, StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            // Enforce 15-day return window from DeliveredAt (fallback to CreatedAt)
            var anchorDate = order.DeliveredAt ?? order.CreatedAt;
            var daysSince = (DateTime.Now - anchorDate).TotalDays;
            ViewBag.IsEligible = daysSince <= 15 && order.Status == "Delivered";
            ViewBag.DaysSince = Math.Floor(daysSince);
            ViewBag.Order = order;

            // Existing pending request info
            ViewBag.ExistingRequest = await _context.ReturnRequests.FirstOrDefaultAsync(r => r.OrderId == orderId && r.Status == "Pending");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestReturn(int orderId, string reason)
        {
            var candidateId = HttpContext.Session.GetInt32("CandidateId");
            if (candidateId == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null)
            {
                return NotFound();
            }

            // Ensure user owns this order via email
            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.Id == candidateId.Value);
            if (candidate == null || !string.Equals(order.CustomerEmail, candidate.Email, StringComparison.OrdinalIgnoreCase))
            {
                return Forbid();
            }

            // Enforce 15-day return window from DeliveredAt (fallback to CreatedAt)
            var anchorDate = order.DeliveredAt ?? order.CreatedAt;
            if ((DateTime.Now - anchorDate).TotalDays > 15 || order.Status != "Delivered")
            {
                TempData["ErrorMessage"] = "This order is not eligible for return (15-day window, delivered orders only).";
                return RedirectToAction("Dashboard");
            }

            // Prevent duplicate pending requests
            var existing = await _context.ReturnRequests.FirstOrDefaultAsync(r => r.OrderId == orderId && r.Status == "Pending");
            if (existing == null)
            {
                var rr = new Project.Models.ReturnRequest
                {
                    OrderId = orderId,
                    Reason = reason ?? string.Empty
                };
                _context.ReturnRequests.Add(rr);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Dashboard");
        }

        // User product browsing
        public IActionResult Products(string search = "", string categoryId = "", string sortBy = "name")
        {
            var products = _context.Products
                .Include(p => p.Categories)
                .Include(p => p.ShopKeeper)
                .Where(p => p.IsActive && p.IsApproved)
                .AsQueryable();

            // Search filter
            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(p => p.Name.Contains(search) || 
                                             p.Description.Contains(search));
            }

            // Category filter - map medical categories to database categories
            if (!string.IsNullOrEmpty(categoryId))
            {
                products = categoryId.ToLower() switch
                {
                    "pain-relief" => products.Where(p => p.Categories != null && 
                        (p.Categories.Name.ToLower().Contains("pain") || 
                         p.Categories.Name.ToLower().Contains("relief") ||
                         p.Categories.Name.ToLower().Contains("analgesic"))),
                    "antibiotics" => products.Where(p => p.Categories != null && 
                        p.Categories.Name.ToLower().Contains("antibiotic")),
                    "vitamins" => products.Where(p => p.Categories != null && 
                        p.Categories.Name.ToLower().Contains("vitamin")),
                    "cold-flu" => products.Where(p => p.Categories != null && 
                        (p.Categories.Name.ToLower().Contains("cold") || 
                         p.Categories.Name.ToLower().Contains("flu") ||
                         p.Categories.Name.ToLower().Contains("cough"))),
                    "digestive-health" => products.Where(p => p.Categories != null && 
                        (p.Categories.Name.ToLower().Contains("digestive") || 
                         p.Categories.Name.ToLower().Contains("stomach") ||
                         p.Categories.Name.ToLower().Contains("gastric"))),
                    "heart-health" => products.Where(p => p.Categories != null && 
                        (p.Categories.Name.ToLower().Contains("heart") || 
                         p.Categories.Name.ToLower().Contains("cardiac") ||
                         p.Categories.Name.ToLower().Contains("cardiovascular"))),
                    "diabetes-care" => products.Where(p => p.Categories != null && 
                        (p.Categories.Name.ToLower().Contains("diabetes") || 
                         p.Categories.Name.ToLower().Contains("diabetic") ||
                         p.Categories.Name.ToLower().Contains("glucose"))),
                    "skin-care" => products.Where(p => p.Categories != null && 
                        (p.Categories.Name.ToLower().Contains("skin") || 
                         p.Categories.Name.ToLower().Contains("dermatology") ||
                         p.Categories.Name.ToLower().Contains("topical"))),
                    _ => products
                };
            }

            // Sorting
            products = sortBy.ToLower() switch
            {
                "name" => products.OrderBy(p => p.Name),
                "price" => products.OrderBy(p => p.Price),
                "price-desc" => products.OrderByDescending(p => p.Price),
                "stock" => products.OrderBy(p => p.StockQuantity),
                "store" => products.OrderBy(p => p.ShopKeeper.StoreName),
                _ => products.OrderBy(p => p.Name)
            };

            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;
            ViewBag.SortBy = sortBy;

            return View(products.ToList());
        }

        // User product details
        public async Task<IActionResult> ProductDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Categories)
                .Include(p => p.ShopKeeper)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // User profile
        public IActionResult Profile()
        {
            return View();
        }

        // User orders
        public async Task<IActionResult> Orders()
        {
            var candidateId = HttpContext.Session.GetInt32("CandidateId");
            if (candidateId == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.Id == candidateId.Value);
            if (candidate == null)
            {
                return RedirectToAction("Login", "Home");
            }

            var orders = await _context.Orders
                .Include(o => o.ShopKeeper)
                .Include(o => o.OrderItems)
                .Where(o => o.CustomerEmail == candidate.Email)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var orderIds = orders.Select(o => o.Id).ToList();
            var rrStatuses = await _context.ReturnRequests
                .Where(r => orderIds.Contains(r.OrderId))
                .GroupBy(r => r.OrderId)
                .Select(g => new { OrderId = g.Key, Latest = g.OrderByDescending(x => x.CreatedAt).FirstOrDefault() })
                .ToListAsync();
            var statusMap = rrStatuses.ToDictionary(x => x.OrderId, x => x.Latest?.Status ?? "");

            ViewBag.ReturnStatusMap = statusMap;
            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            var candidateId = HttpContext.Session.GetInt32("CandidateId");
            if (candidateId == null) return RedirectToAction("Login", "Home");

            var candidate = await _context.Candidates.FirstOrDefaultAsync(c => c.Id == candidateId.Value);
            if (candidate == null) return RedirectToAction("Login", "Home");

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.CustomerEmail == candidate.Email);
            if (order == null)
            {
                TempData["ErrorMessage"] = "Order not found.";
                return RedirectToAction("Orders");
            }

            if (order.Status != "Pending")
            {
                TempData["ErrorMessage"] = "Only pending orders can be cancelled.";
                return RedirectToAction("Orders");
            }

            var oldStatus = order.Status;
            order.Status = "Cancelled";
            order.UpdatedAt = DateTime.Now;

            // restore stock
            foreach (var item in order.OrderItems)
            {
                if (item.Product != null)
                {
                    item.Product.StockQuantity += item.Quantity;
                    item.Product.UpdatedAt = DateTime.Now;
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Order cancelled successfully.";
            return RedirectToAction("Orders");
        }

        // User prescriptions
        public IActionResult Prescriptions()
        {
            return View();
        }
    }
}
