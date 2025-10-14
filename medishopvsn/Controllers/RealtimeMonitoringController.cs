using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using System.Text.Json;

namespace Project.Controllers
{
    public class RealtimeMonitoringController : Controller
    {
        private readonly CandidateContext _context;

        public RealtimeMonitoringController(CandidateContext context)
        {
            _context = context;
        }

        // GET: RealtimeMonitoring
        public IActionResult Index()
        {
            return View();
        }

        // GET: RealtimeMonitoring/PrescriptionDashboard
        public async Task<IActionResult> PrescriptionDashboard()
        {
            var prescriptions = await _context.Prescriptions
                .Include(p => p.PrescriptionItems)
                .OrderByDescending(p => p.CreatedAt)
                .Take(10)
                .ToListAsync();

            var stats = new
            {
                Total = await _context.Prescriptions.CountAsync(),
                Pending = await _context.Prescriptions.CountAsync(p => p.Status == "Pending"),
                Verified = await _context.Prescriptions.CountAsync(p => p.Status == "Verified"),
                Rejected = await _context.Prescriptions.CountAsync(p => p.Status == "Rejected"),
                Today = await _context.Prescriptions.CountAsync(p => p.CreatedAt.Date == DateTime.Today)
            };

            ViewBag.Prescriptions = prescriptions;
            ViewBag.Stats = stats;
            return View();
        }

        // GET: RealtimeMonitoring/InventoryDashboard - ADMIN ONLY
        public async Task<IActionResult> InventoryDashboard()
        {
            // Check if user is admin
            var adminId = HttpContext.Session.GetInt32("AdminId");
            var adminRole = HttpContext.Session.GetString("AdminRole");
            
            if (adminId == null || (adminRole != "admin" && adminRole != "SuperAdmin" && adminRole != "Manager"))
            {
                TempData["ErrorMessage"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Login", "Admin");
            }

            var products = await _context.Products
                .Where(p => p.IsActive)
                .ToListAsync();

            var alerts = await _context.InventoryAlerts
                .Where(a => !a.IsResolved)
                .OrderByDescending(a => a.CreatedAt)
                .Take(10)
                .ToListAsync();

            var stats = new
            {
                TotalProducts = products.Count,
                LowStock = products.Count(p => p.IsLowStock),
                ExpiringSoon = products.Count(p => p.IsExpiringSoon),
                Expired = products.Count(p => p.IsExpired),
                OutOfStock = products.Count(p => p.StockQuantity == 0),
                ActiveAlerts = alerts.Count
            };

            ViewBag.Products = products;
            ViewBag.Alerts = alerts;
            ViewBag.Stats = stats;
            return View();
        }

        // GET: RealtimeMonitoring/MedicineInteractionDashboard
        public async Task<IActionResult> MedicineInteractionDashboard()
        {
            var interactions = await _context.MedicineInteractions
                .Where(i => i.IsActive)
                .OrderByDescending(i => i.SeverityLevel)
                .Take(20)
                .ToListAsync();

            var stats = new
            {
                TotalInteractions = await _context.MedicineInteractions.CountAsync(i => i.IsActive),
                Severe = await _context.MedicineInteractions.CountAsync(i => i.InteractionType == "Severe"),
                Moderate = await _context.MedicineInteractions.CountAsync(i => i.InteractionType == "Moderate"),
                Minor = await _context.MedicineInteractions.CountAsync(i => i.InteractionType == "Minor")
            };

            ViewBag.Interactions = interactions;
            ViewBag.Stats = stats;
            return View();
        }

        // GET: RealtimeMonitoring/EnhancedProductsDashboard - ADMIN ONLY
        public async Task<IActionResult> EnhancedProductsDashboard()
        {
            // Check if user is admin
            var adminId = HttpContext.Session.GetInt32("AdminId");
            var adminRole = HttpContext.Session.GetString("AdminRole");
            
            if (adminId == null || (adminRole != "admin" && adminRole != "SuperAdmin" && adminRole != "Manager"))
            {
                TempData["ErrorMessage"] = "Access denied. Admin privileges required.";
                return RedirectToAction("Login", "Admin");
            }

            var products = await _context.Products
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.UpdatedAt)
                .Take(20)
                .ToListAsync();

            var stats = new
            {
                TotalProducts = await _context.Products.CountAsync(p => p.IsActive),
                WithExpiryDate = await _context.Products.CountAsync(p => p.ExpiryDate != null),
                WithManufacturer = await _context.Products.CountAsync(p => !string.IsNullOrEmpty(p.Manufacturer)),
                RequiresPrescription = await _context.Products.CountAsync(p => p.RequiresPrescription),
                WithBatchNumber = await _context.Products.CountAsync(p => !string.IsNullOrEmpty(p.BatchNumber))
            };

            ViewBag.Products = products;
            ViewBag.Stats = stats;
            return View();
        }

        // API: Get real-time prescription updates
        [HttpGet]
        public async Task<IActionResult> GetPrescriptionUpdates()
        {
            var recentPrescriptions = await _context.Prescriptions
                .Where(p => p.CreatedAt >= DateTime.Now.AddHours(-1))
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .Select(p => new
                {
                    p.Id,
                    p.CustomerName,
                    p.DoctorName,
                    p.Status,
                    p.CreatedAt,
                    ItemsCount = p.PrescriptionItems.Count
                })
                .ToListAsync();

            return Json(recentPrescriptions);
        }

        // API: Get real-time inventory alerts
        [HttpGet]
        public async Task<IActionResult> GetInventoryAlerts()
        {
            var alerts = await _context.InventoryAlerts
                .Include(a => a.Product)
                    .ThenInclude(p => p.ShopKeeper)
                .Where(a => !a.IsResolved && a.CreatedAt >= DateTime.Now.AddHours(-24) && a.AlertType != "Test Alert")
                .OrderByDescending(a => a.CreatedAt)
                .Take(10)
                .Select(a => new
                {
                    id = a.Id,
                    productName = a.ProductName,
                    alertType = a.AlertType,
                    priority = a.Priority,
                    message = a.Message,
                    createdAt = a.CreatedAt,
                    currentStock = a.CurrentStock,
                    shopKeeperName = a.Product != null && a.Product.ShopKeeper != null ? a.Product.ShopKeeper.OwnerName : string.Empty,
                    storeName = a.Product != null && a.Product.ShopKeeper != null ? a.Product.ShopKeeper.StoreName : string.Empty,
                    shopKeeperEmail = a.Product != null && a.Product.ShopKeeper != null ? a.Product.ShopKeeper.Email : string.Empty,
                    shopKeeperPhone = a.Product != null && a.Product.ShopKeeper != null ? a.Product.ShopKeeper.Phone : string.Empty
                })
                .ToListAsync();

            // Re-validate alerts against current product state to avoid stale/incorrect entries
            var filtered = alerts.Where(a =>
                (a.alertType == "Low Stock" && a.currentStock <= ( _context.Products.Where(p => p.Name == a.productName).Select(p => p.LowStockThreshold).FirstOrDefault())) ||
                (a.alertType == "Out of Stock" && a.currentStock == 0) ||
                (a.alertType != "Low Stock" && a.alertType != "Out of Stock")
            ).ToList();

            return Json(filtered);
        }

        // API: Aggregate inventory data for dashboard
        [HttpGet]
        public async Task<IActionResult> GetInventoryData()
        {
            var products = await _context.Products
                .Include(p => p.Categories)
                .Include(p => p.ShopKeeper)
                .Where(p => p.IsActive)
                .ToListAsync();

            var alerts = await _context.InventoryAlerts
                .Include(a => a.Product)
                    .ThenInclude(p => p.ShopKeeper)
                .Where(a => !a.IsResolved && a.AlertType != "Test Alert")
                .OrderByDescending(a => a.CreatedAt)
                .Take(10)
                .ToListAsync();

            // Synthesize missing low/out-of-stock alerts so UI matches stats even if DB alert wasn't created yet
            var missingLowStockAlerts = new List<InventoryAlert>();
            var lowStockAlertProductIds = alerts
                .Where(a => a.AlertType == "Low Stock")
                .Select(a => a.ProductId)
                .ToHashSet();

            foreach (var p in products)
            {
                if (p.StockQuantity == 0 || p.StockQuantity <= p.LowStockThreshold)
                {
                    if (!lowStockAlertProductIds.Contains(p.Id))
                    {
                        missingLowStockAlerts.Add(new InventoryAlert
                        {
                            ProductId = p.Id,
                            ProductName = p.Name,
                            CurrentStock = p.StockQuantity,
                            LowStockThreshold = p.LowStockThreshold,
                            AlertType = p.StockQuantity == 0 ? "Out of Stock" : "Low Stock",
                            Priority = p.StockQuantity == 0 ? "High" : "Medium",
                            Message = p.StockQuantity == 0
                                ? $"Product '{p.Name}' is out of stock."
                                : $"Product '{p.Name}' has low stock ({p.StockQuantity} units remaining).",
                            CreatedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now,
                            // attach product for projection
                            Product = p
                        });
                    }
                }
            }

            var combinedAlerts = alerts.Concat(missingLowStockAlerts).ToList();

            var payload = new
            {
                products = products.Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    category = p.Categories != null ? p.Categories.Name : string.Empty,
                    stockQuantity = p.StockQuantity,
                    lowStockThreshold = p.LowStockThreshold,
                    expiryDate = p.ExpiryDate?.ToString("yyyy-MM-dd"),
                    stockStatus = p.StockStatus
                }).ToList(),
                alerts = combinedAlerts
                    .Where(a =>
                        (a.AlertType == "Low Stock" && a.Product != null && a.Product.StockQuantity <= a.LowStockThreshold) ||
                        (a.AlertType == "Out of Stock" && a.Product != null && a.Product.StockQuantity == 0) ||
                        (a.AlertType == "Expiring" && a.ExpiryDate.HasValue && a.ExpiryDate.Value.Date > DateTime.Now.Date && a.ExpiryDate.Value <= DateTime.Now.AddDays(30)) ||
                        (a.AlertType == "Expired" && a.ExpiryDate.HasValue && a.ExpiryDate.Value < DateTime.Now)
                    )
                    .Select(a => new
                {
                    id = a.Id,
                    type = a.AlertType,
                    title = $"{a.AlertType} Alert",
                    message = a.Message,
                    timestamp = a.CreatedAt.ToString("t"),
                    productId = a.ProductId,
                    shopKeeperName = a.Product?.ShopKeeper?.OwnerName ?? string.Empty,
                    storeName = a.Product?.ShopKeeper?.StoreName ?? string.Empty,
                    shopKeeperEmail = a.Product?.ShopKeeper?.Email ?? string.Empty,
                    shopKeeperPhone = a.Product?.ShopKeeper?.Phone ?? string.Empty
                }).ToList(),
                stats = new
                {
                    totalProducts = products.Count,
                    lowStockCount = products.Count(p => p.IsLowStock),
                    expiringCount = products.Count(p => p.IsExpiringSoon),
                    expiredCount = products.Count(p => p.IsExpired)
                }
            };

            return Json(payload);
        }

        // API: Check medicine interactions in real-time
        [HttpPost]
        public async Task<IActionResult> CheckMedicineInteractions([FromBody] List<string> medicineNames)
        {
            if (medicineNames == null || medicineNames.Count < 2)
            {
                return Json(new { error = "Please provide at least 2 medicine names" });
            }

            var interactions = await _context.MedicineInteractions
                .Where(i => i.IsActive && 
                    (medicineNames.Contains(i.Medicine1Name) && medicineNames.Contains(i.Medicine2Name)))
                .Select(i => new
                {
                    i.Medicine1Name,
                    i.Medicine2Name,
                    i.InteractionType,
                    i.Description,
                    i.Recommendation,
                    i.SeverityLevel
                })
                .ToListAsync();

            var result = new
            {
                MedicineNames = medicineNames,
                Interactions = interactions,
                HasInteractions = interactions.Any(),
                HasSevereInteractions = interactions.Any(i => i.InteractionType == "Severe"),
                OverallRisk = interactions.Any(i => i.InteractionType == "Severe") ? "High" :
                             interactions.Any(i => i.InteractionType == "Moderate") ? "Medium" :
                             interactions.Any() ? "Low" : "None"
            };

            return Json(result);
        }

        // API: Get real-time product status
        [HttpGet]
        public async Task<IActionResult> GetProductStatus()
        {
            var products = await _context.Products
                .Where(p => p.IsActive)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.StockQuantity,
                    p.LowStockThreshold,
                    p.ExpiryDate,
                    p.StockStatus,
                    p.IsLowStock,
                    p.IsExpiringSoon,
                    p.IsExpired,
                    p.RequiresPrescription
                })
                .ToListAsync();

            return Json(products);
        }

        // POST: Create test prescription
        [HttpPost]
        public async Task<IActionResult> CreateTestPrescription()
        {
            try
            {
                var testPrescription = new Prescription
                {
                    CustomerEmail = $"test{DateTime.Now.Ticks}@example.com",
                    CustomerName = "Test Customer " + DateTime.Now.ToString("HH:mm:ss"),
                    DoctorName = "Dr. Test Doctor",
                    DoctorLicense = "DOC" + DateTime.Now.Ticks.ToString().Substring(0, 6),
                    PrescriptionDate = DateTime.Now,
                    Status = "Pending",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.Prescriptions.Add(testPrescription);
                await _context.SaveChangesAsync();

                return Json(new { success = true, prescriptionId = testPrescription.Id });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        // POST: Generate inventory alert
        [HttpPost]
        public async Task<IActionResult> GenerateTestAlert()
        {
            try
            {
                var product = await _context.Products.FirstOrDefaultAsync();
                if (product == null)
                {
                    return Json(new { success = false, error = "No products found" });
                }

                var alert = new InventoryAlert
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    CurrentStock = product.StockQuantity,
                    LowStockThreshold = product.LowStockThreshold,
                    AlertType = "Test Alert",
                    Priority = "Medium",
                    Message = $"Test alert generated for {product.Name} at {DateTime.Now:HH:mm:ss}",
                    CreatedAt = DateTime.Now
                };

                _context.InventoryAlerts.Add(alert);
                await _context.SaveChangesAsync();

                return Json(new { success = true, alertId = alert.Id });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }
    }
}
