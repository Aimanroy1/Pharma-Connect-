using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using Project.Services;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ClosedXML.Excel;

namespace Project.Controllers
{
    public class ShopKeeperController : Controller
    {
        private readonly CandidateContext _context;

        public ShopKeeperController(CandidateContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(ShopKeeper shopKeeper)
        {
            if (ModelState.IsValid)
            {
                // Check if email already exists
                if (await _context.ShopKeepers.AnyAsync(s => s.Email == shopKeeper.Email))
                {
                    ModelState.AddModelError("Email", "Email already exists");
                    return View(shopKeeper);
                }

                // Check if license number already exists
                if (await _context.ShopKeepers.AnyAsync(s => s.LicenseNumber == shopKeeper.LicenseNumber))
                {
                    ModelState.AddModelError("LicenseNumber", "License number already exists");
                    return View(shopKeeper);
                }

                shopKeeper.Status = "Pending";
                shopKeeper.CreatedAt = DateTime.Now;

                _context.ShopKeepers.Add(shopKeeper);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Registration successful! Your account is pending admin approval.";
                return RedirectToAction("Login");
            }

            return View(shopKeeper);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            var shopKeeper = await _context.ShopKeepers
                .FirstOrDefaultAsync(s => s.Email == email && s.Password == password);

            if (shopKeeper == null)
            {
                ViewBag.ErrorMessage = "Invalid email or password";
                return View();
            }

            if (shopKeeper.Status != "Approved")
            {
                ViewBag.ErrorMessage = "Your account is not approved yet. Please wait for admin approval.";
                return View();
            }

            HttpContext.Session.SetInt32("ShopKeeperId", shopKeeper.Id);
            HttpContext.Session.SetString("ShopKeeperName", shopKeeper.StoreName);
            HttpContext.Session.SetString("ShopKeeperEmail", shopKeeper.Email);

            return RedirectToAction("Dashboard");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // Return requests for this shopkeeper
        [HttpGet]
        public IActionResult ReturnRequests()
        {
            var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
            if (shopKeeperId == null) return RedirectToAction("Login");

            var list = _context.ReturnRequests
                .Include(r => r.Order)
                .Where(r => r.Order.ShopKeeperId == shopKeeperId.Value)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApproveReturn(int id, string? notes)
        {
            var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
            if (shopKeeperId == null) return RedirectToAction("Login");

            var rr = _context.ReturnRequests.Include(r => r.Order).FirstOrDefault(r => r.Id == id && r.Order.ShopKeeperId == shopKeeperId.Value);
            if (rr == null) return RedirectToAction("ReturnRequests");

            rr.Status = "Approved";
            rr.ReviewedAt = DateTime.Now;
            rr.ResolutionNotes = notes;

            // Update order status
            rr.Order.Status = "Return Approved";
            rr.Order.UpdatedAt = DateTime.Now;

            _context.SaveChanges();
            return RedirectToAction("ReturnRequests");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RejectReturn(int id, string? notes)
        {
            var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
            if (shopKeeperId == null) return RedirectToAction("Login");

            var rr = _context.ReturnRequests.Include(r => r.Order).FirstOrDefault(r => r.Id == id && r.Order.ShopKeeperId == shopKeeperId.Value);
            if (rr == null) return RedirectToAction("ReturnRequests");

            rr.Status = "Rejected";
            rr.ReviewedAt = DateTime.Now;
            rr.ResolutionNotes = notes;

            _context.SaveChanges();
            return RedirectToAction("ReturnRequests");
        }

        [HttpGet]
        public IActionResult Dashboard()
        {
            var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
            if (shopKeeperId == null)
            {
                return RedirectToAction("Login");
            }

            var shopKeeper = _context.ShopKeepers.Find(shopKeeperId);
            if (shopKeeper == null)
            {
                return RedirectToAction("Login");
            }

            // Get dashboard statistics
            var totalProducts = _context.Products.Count(p => p.ShopKeeperId == shopKeeperId);
            var totalOrders = _context.Orders.Count(o => o.ShopKeeperId == shopKeeperId);
            var pendingOrders = _context.Orders.Count(o => o.ShopKeeperId == shopKeeperId && o.Status == "Pending");
            var totalRevenue = _context.Orders
                .Where(o => o.ShopKeeperId == shopKeeperId && o.Status == "Delivered")
                .Sum(o => o.FinalAmount);

            ViewBag.TotalProducts = totalProducts;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.PendingOrders = pendingOrders;
            ViewBag.TotalRevenue = totalRevenue;

            return View(shopKeeper);
        }

        [HttpGet]
        public IActionResult Products()
        {
            var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
            if (shopKeeperId == null)
            {
                return RedirectToAction("Login");
            }

            var products = _context.Products
                .Include(p => p.Categories)
                .Where(p => p.ShopKeeperId == shopKeeperId)
                .ToList();

            return View(products);
        }

        [HttpGet]
        public IActionResult CreateProduct()
        {
            var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
            if (shopKeeperId == null)
            {
                return RedirectToAction("Login");
            }

            // Ensure we have some categories
            var categories = _context.Categories.ToList();
            if (!categories.Any())
            {
                // Add default categories if none exist
                var defaultCategories = new List<Category>
                {
                    new Category { Name = "Pain Relief", Products = new List<Product>() },
                    new Category { Name = "Antibiotics", Products = new List<Product>() },
                    new Category { Name = "Vitamins", Products = new List<Product>() },
                    new Category { Name = "Cold & Flu", Products = new List<Product>() },
                    new Category { Name = "Digestive Health", Products = new List<Product>() }
                };

                _context.Categories.AddRange(defaultCategories);
                _context.SaveChanges();
                categories = _context.Categories.ToList();
            }

            ViewBag.Categories = categories;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(Product product, IFormFile imageFile)
        {
            var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
            if (shopKeeperId == null)
            {
                return RedirectToAction("Login");
            }

            // Check if image file is provided
            if (imageFile == null || imageFile.Length == 0)
            {
                ModelState.AddModelError("imageFile", "Product image is required");
            }

            // Remove Image validation from ModelState since we handle it manually
            ModelState.Remove("Image");

            // Debug: Log model state
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"Validation Error: {error.ErrorMessage}");
                }
                
                // Ensure we have categories for the view
                var categories = _context.Categories.ToList();
                if (!categories.Any())
                {
                    var defaultCategories = new List<Category>
                    {
                        new Category { Name = "Pain Relief", Products = new List<Product>() },
                        new Category { Name = "Antibiotics", Products = new List<Product>() },
                        new Category { Name = "Vitamins", Products = new List<Product>() },
                        new Category { Name = "Cold & Flu", Products = new List<Product>() },
                        new Category { Name = "Digestive Health", Products = new List<Product>() }
                    };
                    _context.Categories.AddRange(defaultCategories);
                    _context.SaveChanges();
                    categories = _context.Categories.ToList();
                }
                
                ViewBag.Categories = categories;
                return View(product);
            }

            try
            {
                // Handle image upload
                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    product.Image = "/uploads/" + fileName;
                }

                // Set required fields
                product.ShopKeeperId = shopKeeperId.Value;
                product.CreatedAt = DateTime.Now;
                product.IsActive = true; // Set to active by default
                product.IsApproved = false; // New products need admin approval
                product.StockQuantity = product.StockQuantity > 0 ? product.StockQuantity : 0;

                // Load the category to satisfy navigation property
                product.Categories = _context.Categories.Find(product.CategoryId);

                _context.Products.Add(product);
                _context.SaveChanges();

                TempData["SuccessMessage"] = "Product added successfully! It will be reviewed by admin before being published.";
                return RedirectToAction("Products");
            }
            catch (Exception ex)
            {
                // Log the error
                Console.WriteLine($"Error creating product: {ex.Message}");
                
                // Add error to model state
                ModelState.AddModelError("", "An error occurred while creating the product. Please try again.");
                
                // Return to view with error
                ViewBag.Categories = _context.Categories.ToList();
                return View(product);
            }
        }

        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
            if (shopKeeperId == null)
            {
                return RedirectToAction("Login");
            }

            var product = _context.Products
                .Include(p => p.Categories)
                .FirstOrDefault(p => p.Id == id && p.ShopKeeperId == shopKeeperId);

            if (product == null)
            {
                return NotFound();
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(Product product, IFormFile imageFile)
        {
            var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
            if (shopKeeperId == null)
            {
                return RedirectToAction("Login");
            }

            if (ModelState.IsValid)
            {
                var existingProduct = await _context.Products
                    .FirstOrDefaultAsync(p => p.Id == product.Id && p.ShopKeeperId == shopKeeperId);

                if (existingProduct == null)
                {
                    return NotFound();
                }

                // Handle image upload
                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    existingProduct.Image = "/uploads/" + fileName;
                }

                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.CategoryId = product.CategoryId;
                existingProduct.Price = product.Price;
                existingProduct.StockQuantity = product.StockQuantity;
                existingProduct.IsActive = product.IsActive;
                existingProduct.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Product updated successfully!";
                return RedirectToAction("Products");
            }

            ViewBag.Categories = _context.Categories.ToList();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
            if (shopKeeperId == null)
            {
                return RedirectToAction("Login");
            }

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id && p.ShopKeeperId == shopKeeperId);

            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Product deleted successfully!";
            }

            return RedirectToAction("Products");
        }

        [HttpGet]
        public IActionResult Orders()
        {
            var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
            if (shopKeeperId == null)
            {
                return RedirectToAction("Login");
            }

            var orders = _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.ShopKeeperId == shopKeeperId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, string status)
        {
            var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
            if (shopKeeperId == null)
            {
                return RedirectToAction("Login");
            }

            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.ShopKeeperId == shopKeeperId);

            if (order != null)
            {
                var oldStatus = order.Status;
                order.Status = status;
                order.UpdatedAt = DateTime.Now;

                if (status == "Delivered")
                {
                    order.DeliveredAt = DateTime.Now;
                }

                await _context.SaveChangesAsync();

                // Send email notification to customer
                await SendOrderStatusUpdateEmail(order, oldStatus, status);

                TempData["SuccessMessage"] = "Order status updated successfully!";
            }

            return RedirectToAction("Orders");
        }

        private async Task SendOrderStatusUpdateEmail(Order order, string oldStatus, string newStatus)
        {
            try
            {
                var emailService = new EmailService();
                
                switch (newStatus.ToLower())
                {
                    case "confirmed":
                        await emailService.SendOrderConfirmedEmailAsync(
                            order.CustomerEmail, 
                            order.CustomerName, 
                            order.OrderNumber, 
                            order.FinalAmount);
                        break;
                        
                    case "processing":
                        await emailService.SendOrderProcessingEmailAsync(
                            order.CustomerEmail, 
                            order.CustomerName, 
                            order.OrderNumber);
                        break;
                        
                    case "shipped":
                        await emailService.SendOrderShippedEmailAsync(
                            order.CustomerEmail, 
                            order.CustomerName, 
                            order.OrderNumber);
                        break;
                        
                    case "delivered":
                        await emailService.SendOrderDeliveredEmailAsync(
                            order.CustomerEmail, 
                            order.CustomerName, 
                            order.OrderNumber, 
                            order.FinalAmount);
                        break;
                        
                    case "cancelled":
                        await emailService.SendOrderCancelledEmailAsync(
                            order.CustomerEmail, 
                            order.CustomerName, 
                            order.OrderNumber, 
                            order.Notes);
                        break;
                        
                    default:
                        // Send generic status update email
                        await emailService.SendOrderStatusUpdateEmailAsync(
                            order.CustomerEmail, 
                            order.CustomerName, 
                            order.OrderNumber, 
                            oldStatus, 
                            newStatus, 
                            order.Notes);
                        break;
                }
            }
            catch (Exception ex)
            {
                // Log the error but don't fail the order update
                Console.WriteLine($"Failed to send order status update email: {ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult Profile()
        {
            var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
            if (shopKeeperId == null)
            {
                return RedirectToAction("Login");
            }

            var shopKeeper = _context.ShopKeepers.Find(shopKeeperId);
            if (shopKeeper == null)
            {
                return RedirectToAction("Login");
            }

            return View(shopKeeper);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(ShopKeeper shopKeeper)
        {
            var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
            if (shopKeeperId == null)
            {
                return RedirectToAction("Login");
            }

            var existingShopKeeper = await _context.ShopKeepers.FindAsync(shopKeeperId);
            if (existingShopKeeper == null)
            {
                return RedirectToAction("Login");
            }

            if (ModelState.IsValid)
            {
                existingShopKeeper.StoreName = shopKeeper.StoreName;
                existingShopKeeper.OwnerName = shopKeeper.OwnerName;
                existingShopKeeper.Phone = shopKeeper.Phone;
                existingShopKeeper.Address = shopKeeper.Address;
                existingShopKeeper.City = shopKeeper.City;
                existingShopKeeper.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Profile updated successfully!";
                return RedirectToAction("Profile");
            }

            return View(shopKeeper);
        }

        // Notification System
        [HttpGet]
        public IActionResult GetNotifications()
        {
            try
            {
                var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
                if (shopKeeperId == null)
                {
                    return Json(new { success = false, message = "Not authenticated" });
                }

                // Get notifications for this shopkeeper (medicine approvals, order updates, etc.)
                var notifications = new List<object>
                {
                    new
                    {
                        id = 1,
                        title = "Welcome to Medical Store Panel",
                        message = "Your medical store has been successfully registered and is pending approval.",
                        type = "Info",
                        isRead = true,
                        createdAt = DateTime.Now.AddDays(-1).ToString("MMM dd, yyyy HH:mm")
                    }
                };

                return Json(new
                {
                    success = true,
                    notifications = notifications,
                    unreadCount = 0
                });
            }
            catch (Exception)
            {
                return Json(new
                {
                    success = false,
                    message = "Error loading notifications"
                });
            }
        }

        // Analytics Methods
        [HttpGet]
        public async Task<IActionResult> Analytics()
        {
            var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
            if (shopKeeperId == null)
            {
                return RedirectToAction("Login");
            }

            var analytics = await GetAnalyticsData(shopKeeperId.Value, "30", null, null);
            return View(analytics);
        }

        [HttpGet]
        public async Task<IActionResult> GetAnalyticsData(string dateRange = "30", DateTime? fromDate = null, DateTime? toDate = null)
        {
            try
            {
                var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
                if (shopKeeperId == null)
                {
                    return Json(new AnalyticsDataResponse { Success = false, Message = "Not authenticated" });
                }

                var analytics = await GetAnalyticsData(shopKeeperId.Value, dateRange, fromDate, toDate);
                var chartData = ConvertToChartData(analytics);

                return Json(new AnalyticsDataResponse
                {
                    Success = true,
                    Analytics = chartData
                });
            }
            catch (Exception ex)
            {
                return Json(new AnalyticsDataResponse
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetAnalyticsDataPost([FromBody] AnalyticsDataRequest? request)
        {
            try
            {
                var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
                if (shopKeeperId == null)
                {
                    return Json(new AnalyticsDataResponse { Success = false, Message = "Not authenticated" });
                }

                // Provide default values if request is null
                var dateRange = request?.DateRange ?? "30";
                var fromDate = request?.FromDate;
                var toDate = request?.ToDate;

                var analytics = await GetAnalyticsData(shopKeeperId.Value, dateRange, fromDate, toDate);
                var chartData = ConvertToChartData(analytics);

                return Json(new AnalyticsDataResponse
                {
                    Success = true,
                    Analytics = chartData
                });
            }
            catch (Exception ex)
            {
                return Json(new AnalyticsDataResponse
                {
                    Success = false,
                    Message = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> ExportAnalytics(string format, string dateRange, DateTime? fromDate, DateTime? toDate)
        {
            try
            {
                var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
                if (shopKeeperId == null)
                {
                    return RedirectToAction("Login");
                }

                var analytics = await GetAnalyticsData(shopKeeperId.Value, dateRange, fromDate, toDate);
                
                switch (format.ToLower())
                {
                    case "pdf":
                        return await ExportToPdf(analytics);
                    case "excel":
                        return await ExportToExcel(analytics);
                    default:
                        return BadRequest("Unsupported format");
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Error exporting data: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> ExportTable(string format, string table)
        {
            try
            {
                var shopKeeperId = HttpContext.Session.GetInt32("ShopKeeperId");
                if (shopKeeperId == null)
                {
                    return RedirectToAction("Login");
                }

                switch (format.ToLower())
                {
                    case "csv":
                        return await ExportTableToCsv(shopKeeperId.Value, table);
                    case "excel":
                        return await ExportTableToExcel(shopKeeperId.Value, table);
                    default:
                        return BadRequest("Unsupported format");
                }
            }
            catch (Exception ex)
            {
                return BadRequest($"Error exporting table: {ex.Message}");
            }
        }


        // Private helper methods
        private async Task<AnalyticsViewModel> GetAnalyticsData(int shopKeeperId, string dateRange, DateTime? fromDate, DateTime? toDate)
        {
            var endDate = DateTime.Now;
            var startDate = GetStartDate(dateRange, fromDate, toDate);

            var analytics = new AnalyticsViewModel();

            // Get orders for the date range
            var orders = await _context.Orders
                .Where(o => o.ShopKeeperId == shopKeeperId && o.CreatedAt >= startDate && o.CreatedAt <= endDate)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ToListAsync();

            // Calculate basic metrics
            analytics.TotalRevenue = orders.Sum(o => o.TotalAmount);
            analytics.TotalOrders = orders.Count;
            analytics.TotalProducts = orders.SelectMany(o => o.OrderItems).Sum(oi => oi.Quantity);
            analytics.TotalCustomers = orders.Select(o => o.CustomerEmail).Distinct().Count();

            // Calculate growth percentages (compared to previous period)
            var previousStartDate = startDate.AddDays(-(endDate - startDate).Days);
            var previousOrders = await _context.Orders
                .Where(o => o.ShopKeeperId == shopKeeperId && o.CreatedAt >= previousStartDate && o.CreatedAt < startDate)
                .ToListAsync();

            var previousRevenue = previousOrders.Sum(o => o.TotalAmount);
            var previousOrderCount = previousOrders.Count;
            var previousProductCount = await _context.OrderItems
                .Where(oi => oi.Order.ShopKeeperId == shopKeeperId && oi.Order.CreatedAt >= previousStartDate && oi.Order.CreatedAt < startDate)
                .SumAsync(oi => oi.Quantity);
            var previousCustomerCount = previousOrders.Select(o => o.CustomerEmail).Distinct().Count();

            analytics.RevenueGrowth = previousRevenue > 0 ? ((analytics.TotalRevenue - previousRevenue) / previousRevenue) * 100 : 0;
            analytics.OrderGrowth = previousOrderCount > 0 ? ((analytics.TotalOrders - previousOrderCount) / (decimal)previousOrderCount) * 100 : 0;
            analytics.ProductGrowth = previousProductCount > 0 ? ((analytics.TotalProducts - previousProductCount) / (decimal)previousProductCount) * 100 : 0;
            analytics.CustomerGrowth = previousCustomerCount > 0 ? ((analytics.TotalCustomers - previousCustomerCount) / (decimal)previousCustomerCount) * 100 : 0;

            // Generate daily reports
            analytics.DailyReports = GenerateDailyReports(orders, startDate, endDate);

            // Get top products
            analytics.TopProducts = GetTopProducts(orders);

            // Get order status distribution
            analytics.OrderStatusData = GetOrderStatusData(orders);

            // Get customer demographics (simplified)
            analytics.CustomerDemographics = GetCustomerDemographics(orders);

            return analytics;
        }

        private DateTime GetStartDate(string dateRange, DateTime? fromDate, DateTime? toDate)
        {
            if (dateRange == "custom" && fromDate.HasValue)
            {
                return fromDate.Value;
            }

            return dateRange switch
            {
                "7" => DateTime.Now.AddDays(-7),
                "30" => DateTime.Now.AddDays(-30),
                "90" => DateTime.Now.AddDays(-90),
                "365" => DateTime.Now.AddDays(-365),
                _ => DateTime.Now.AddDays(-30)
            };
        }

        private List<DailyReport> GenerateDailyReports(List<Order> orders, DateTime startDate, DateTime endDate)
        {
            var reports = new List<DailyReport>();
            var currentDate = startDate;

            while (currentDate <= endDate)
            {
                var dayOrders = orders.Where(o => o.CreatedAt.Date == currentDate.Date).ToList();
                var report = new DailyReport
                {
                    Date = currentDate,
                    Orders = dayOrders.Count,
                    Revenue = dayOrders.Sum(o => o.TotalAmount),
                    ProductsSold = dayOrders.SelectMany(o => o.OrderItems).Sum(oi => oi.Quantity),
                    NewCustomers = dayOrders.Select(o => o.CustomerEmail).Distinct().Count(),
                    AverageOrderValue = dayOrders.Any() ? dayOrders.Average(o => o.TotalAmount) : 0,
                    ConversionRate = dayOrders.Any() ? 100 : 0 // Simplified conversion rate
                };

                reports.Add(report);
                currentDate = currentDate.AddDays(1);
            }

            return reports;
        }

        private List<TopProduct> GetTopProducts(List<Order> orders)
        {
            var productSales = orders
                .SelectMany(o => o.OrderItems)
                .GroupBy(oi => oi.Product.Name)
                .Select(g => new TopProduct
                {
                    Name = g.Key,
                    QuantitySold = g.Sum(oi => oi.Quantity),
                    Revenue = g.Sum(oi => oi.Quantity * oi.UnitPrice)
                })
                .OrderByDescending(p => p.Revenue)
                .Take(5)
                .ToList();

            var totalRevenue = productSales.Sum(p => p.Revenue);
            foreach (var product in productSales)
            {
                product.Percentage = totalRevenue > 0 ? (product.Revenue / totalRevenue) * 100 : 0;
            }

            return productSales;
        }

        private List<OrderStatusData> GetOrderStatusData(List<Order> orders)
        {
            var statusGroups = orders
                .GroupBy(o => o.Status)
                .Select(g => new OrderStatusData
                {
                    Status = g.Key,
                    Count = g.Count()
                })
                .ToList();

            var totalOrders = statusGroups.Sum(s => s.Count);
            foreach (var status in statusGroups)
            {
                status.Percentage = totalOrders > 0 ? (status.Count / (decimal)totalOrders) * 100 : 0;
            }

            return statusGroups;
        }

        private List<CustomerDemographic> GetCustomerDemographics(List<Order> orders)
        {
            // Simplified demographics - in a real app, you'd have more customer data
            var demographics = new List<CustomerDemographic>
            {
                new CustomerDemographic { Category = "New Customers", Count = orders.Select(o => o.CustomerEmail).Distinct().Count() },
                new CustomerDemographic { Category = "Returning Customers", Count = 0 }, // Would need more complex logic
                new CustomerDemographic { Category = "VIP Customers", Count = 0 } // Would need more complex logic
            };

            var totalCustomers = demographics.Sum(d => d.Count);
            foreach (var demo in demographics)
            {
                demo.Percentage = totalCustomers > 0 ? (demo.Count / (decimal)totalCustomers) * 100 : 0;
            }

            return demographics;
        }

        private AnalyticsChartData ConvertToChartData(AnalyticsViewModel analytics)
        {
            return new AnalyticsChartData
            {
                RevenueData = new ChartData
                {
                    Labels = analytics.DailyReports.Select(r => r.Date.ToString("MMM dd")).ToList(),
                    Values = analytics.DailyReports.Select(r => r.Revenue).ToList()
                },
                TopProducts = new ChartData
                {
                    Labels = analytics.TopProducts.Select(p => p.Name).ToList(),
                    Values = analytics.TopProducts.Select(p => p.Revenue).ToList()
                },
                OrderStatus = new ChartData
                {
                    Labels = analytics.OrderStatusData.Select(s => s.Status).ToList(),
                    Values = analytics.OrderStatusData.Select(s => (decimal)s.Count).ToList()
                },
                CustomerDemographics = new ChartData
                {
                    Labels = analytics.CustomerDemographics.Select(d => d.Category).ToList(),
                    Values = analytics.CustomerDemographics.Select(d => (decimal)d.Count).ToList()
                }
            };
        }

        private Task<IActionResult> ExportToExcel(AnalyticsViewModel analytics)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Analytics Report");

            // Add headers
            worksheet.Cell(1, 1).Value = "Analytics Report";
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 16;

            // Add summary data
            worksheet.Cell(3, 1).Value = "Total Revenue:";
            worksheet.Cell(3, 2).Value = analytics.TotalRevenue;
            worksheet.Cell(4, 1).Value = "Total Orders:";
            worksheet.Cell(4, 2).Value = analytics.TotalOrders;
            worksheet.Cell(5, 1).Value = "Total Products:";
            worksheet.Cell(5, 2).Value = analytics.TotalProducts;
            worksheet.Cell(6, 1).Value = "Total Customers:";
            worksheet.Cell(6, 2).Value = analytics.TotalCustomers;

            // Add daily reports
            var startRow = 8;
            worksheet.Cell(startRow, 1).Value = "Date";
            worksheet.Cell(startRow, 2).Value = "Orders";
            worksheet.Cell(startRow, 3).Value = "Revenue";
            worksheet.Cell(startRow, 4).Value = "Products Sold";
            worksheet.Cell(startRow, 5).Value = "New Customers";
            worksheet.Cell(startRow, 6).Value = "Avg Order Value";
            worksheet.Cell(startRow, 7).Value = "Conversion Rate";

            for (int i = 0; i < analytics.DailyReports.Count; i++)
            {
                var report = analytics.DailyReports[i];
                var row = startRow + 1 + i;
                worksheet.Cell(row, 1).Value = report.Date.ToString("yyyy-MM-dd");
                worksheet.Cell(row, 2).Value = report.Orders;
                worksheet.Cell(row, 3).Value = report.Revenue;
                worksheet.Cell(row, 4).Value = report.ProductsSold;
                worksheet.Cell(row, 5).Value = report.NewCustomers;
                worksheet.Cell(row, 6).Value = report.AverageOrderValue;
                worksheet.Cell(row, 7).Value = report.ConversionRate;
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return Task.FromResult<IActionResult>(File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "analytics_report.xlsx"));
        }

        private Task<IActionResult> ExportToPdf(AnalyticsViewModel analytics)
        {
            // For PDF export, you would typically use a library like iTextSharp or similar
            // For now, return a simple text file
            var content = $"Analytics Report\n\n" +
                         $"Total Revenue: {analytics.TotalRevenue:C}\n" +
                         $"Total Orders: {analytics.TotalOrders}\n" +
                         $"Total Products: {analytics.TotalProducts}\n" +
                         $"Total Customers: {analytics.TotalCustomers}\n\n" +
                         $"Daily Reports:\n" +
                         string.Join("\n", analytics.DailyReports.Select(r => 
                             $"{r.Date:yyyy-MM-dd}: {r.Orders} orders, {r.Revenue:C} revenue"));

            var bytes = Encoding.UTF8.GetBytes(content);
            return Task.FromResult<IActionResult>(File(bytes, "text/plain", "analytics_report.txt"));
        }

        private async Task<IActionResult> ExportTableToCsv(int shopKeeperId, string table)
        {
            var csv = new StringBuilder();
            
            switch (table.ToLower())
            {
                case "analytics":
                    var analytics = await GetAnalyticsData(shopKeeperId, "30", null, null);
                    csv.AppendLine("Date,Orders,Revenue,Products Sold,New Customers,Avg Order Value,Conversion Rate");
                    foreach (var report in analytics.DailyReports)
                    {
                        csv.AppendLine($"{report.Date:yyyy-MM-dd},{report.Orders},{report.Revenue},{report.ProductsSold},{report.NewCustomers},{report.AverageOrderValue},{report.ConversionRate}");
                    }
                    break;
                default:
                    return BadRequest("Unknown table");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", $"{table}_export.csv");
        }

        private async Task<IActionResult> ExportTableToExcel(int shopKeeperId, string table)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add(table);

            switch (table.ToLower())
            {
                case "analytics":
                    var analytics = await GetAnalyticsData(shopKeeperId, "30", null, null);
                    
                    // Headers
                    worksheet.Cell(1, 1).Value = "Date";
                    worksheet.Cell(1, 2).Value = "Orders";
                    worksheet.Cell(1, 3).Value = "Revenue";
                    worksheet.Cell(1, 4).Value = "Products Sold";
                    worksheet.Cell(1, 5).Value = "New Customers";
                    worksheet.Cell(1, 6).Value = "Avg Order Value";
                    worksheet.Cell(1, 7).Value = "Conversion Rate";

                    // Data
                    for (int i = 0; i < analytics.DailyReports.Count; i++)
                    {
                        var report = analytics.DailyReports[i];
                        var row = i + 2;
                        worksheet.Cell(row, 1).Value = report.Date.ToString("yyyy-MM-dd");
                        worksheet.Cell(row, 2).Value = report.Orders;
                        worksheet.Cell(row, 3).Value = report.Revenue;
                        worksheet.Cell(row, 4).Value = report.ProductsSold;
                        worksheet.Cell(row, 5).Value = report.NewCustomers;
                        worksheet.Cell(row, 6).Value = report.AverageOrderValue;
                        worksheet.Cell(row, 7).Value = report.ConversionRate;
                    }
                    break;
                default:
                    return BadRequest("Unknown table");
            }

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            var content = stream.ToArray();

            return File(content, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{table}_export.xlsx");
        }

    }
}
