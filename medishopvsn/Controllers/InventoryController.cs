using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;

namespace Project.Controllers
{
    public class InventoryController : Controller
    {
        private readonly CandidateContext _context;
        private readonly Project.Services.EmailService _emailService;

        public InventoryController(CandidateContext context)
        {
            _context = context;
            _emailService = new Project.Services.EmailService();
        }

        // GET: Inventory/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var products = await _context.Products
                .Include(p => p.Categories)
                .Include(p => p.ShopKeeper)
                .Where(p => p.IsActive)
                .ToListAsync();

            var summary = new InventorySummary
            {
                TotalProducts = products.Count,
                LowStockProducts = products.Count(p => p.IsLowStock),
                ExpiringProducts = products.Count(p => p.IsExpiringSoon),
                OutOfStockProducts = products.Count(p => p.StockQuantity == 0),
                ExpiredProducts = products.Count(p => p.IsExpired),
                TotalInventoryValue = products.Sum(p => p.Price * p.StockQuantity),
                RecentAlerts = await GetRecentAlerts()
            };

            return View(summary);
        }

        // GET: Inventory/Alerts
        public async Task<IActionResult> Alerts()
        {
            var alerts = await _context.InventoryAlerts
                .Include(a => a.Product)
                .Where(a => !a.IsResolved)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return View(alerts);
        }

        // GET: Inventory/GenerateAlerts
        public async Task<IActionResult> GenerateAlerts()
        {
            var products = await _context.Products
                .Include(p => p.ShopKeeper)
                .Where(p => p.IsActive)
                .ToListAsync();

            var newAlerts = new List<InventoryAlert>();

            foreach (var product in products)
            {
                // Check for low stock
                if (product.IsLowStock && !product.IsExpired)
                {
                    var existingAlert = await _context.InventoryAlerts
                        .FirstOrDefaultAsync(a => a.ProductId == product.Id && 
                                                 a.AlertType == "Low Stock" && 
                                                 !a.IsResolved);

                    if (existingAlert == null)
                    {
                        newAlerts.Add(new InventoryAlert
                        {
                            ProductId = product.Id,
                            ProductName = product.Name,
                            CurrentStock = product.StockQuantity,
                            LowStockThreshold = product.LowStockThreshold,
                            AlertType = "Low Stock",
                            Priority = product.StockQuantity == 0 ? "High" : "Medium",
                            Message = $"Product '{product.Name}' has low stock ({product.StockQuantity} units remaining).",
                            CreatedAt = DateTime.Now
                        });

                        // Email the shopkeeper about low/out-of-stock
                        try
                        {
                            if (product.ShopKeeper != null)
                            {
                                var alertType = product.StockQuantity == 0 ? "Out of Stock" : "Low Stock";
                                var msg = $"Product '{product.Name}' has {product.StockQuantity} units remaining (threshold {product.LowStockThreshold}).";
                                await _emailService.SendInventoryAlertEmailAsync(product.ShopKeeper.Email, alertType, product.Name, msg);
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Low stock email (GenerateAlerts) failed: {ex.Message}");
                        }
                    }
                }

                // Check for expiring products
                if (product.IsExpiringSoon && !product.IsExpired)
                {
                    var existingAlert = await _context.InventoryAlerts
                        .FirstOrDefaultAsync(a => a.ProductId == product.Id && 
                                                 a.AlertType == "Expiring" && 
                                                 !a.IsResolved);

                    if (existingAlert == null)
                    {
                        newAlerts.Add(new InventoryAlert
                        {
                            ProductId = product.Id,
                            ProductName = product.Name,
                            CurrentStock = product.StockQuantity,
                            ExpiryDate = product.ExpiryDate,
                            AlertType = "Expiring",
                            Priority = "High",
                            Message = $"Product '{product.Name}' is expiring on {product.ExpiryDate:MMM dd, yyyy}.",
                            CreatedAt = DateTime.Now
                        });
                    }
                }

                // Check for expired products
                if (product.IsExpired)
                {
                    var existingAlert = await _context.InventoryAlerts
                        .FirstOrDefaultAsync(a => a.ProductId == product.Id && 
                                                 a.AlertType == "Expired" && 
                                                 !a.IsResolved);

                    if (existingAlert == null)
                    {
                        newAlerts.Add(new InventoryAlert
                        {
                            ProductId = product.Id,
                            ProductName = product.Name,
                            CurrentStock = product.StockQuantity,
                            ExpiryDate = product.ExpiryDate,
                            AlertType = "Expired",
                            Priority = "High",
                            Message = $"Product '{product.Name}' has expired on {product.ExpiryDate:MMM dd, yyyy}.",
                            CreatedAt = DateTime.Now
                        });
                    }
                }
            }

            if (newAlerts.Any())
            {
                _context.InventoryAlerts.AddRange(newAlerts);
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = $"Generated {newAlerts.Count} new inventory alerts.";
            return RedirectToAction("Alerts");
        }

        // POST: Inventory/ResolveAlert/{id}
        [HttpPost]
        public async Task<IActionResult> ResolveAlert(int id)
        {
            var alert = await _context.InventoryAlerts.FindAsync(id);
            if (alert == null)
            {
                return NotFound();
            }

            alert.IsResolved = true;
            alert.ResolvedAt = DateTime.Now;
            alert.ResolvedBy = "Admin"; // In real app, get from session
            alert.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Alert resolved successfully!";
            return RedirectToAction("Alerts");
        }

        // GET: Inventory/Products
        public async Task<IActionResult> Products()
        {
            var products = await _context.Products
                .Include(p => p.Categories)
                .Include(p => p.ShopKeeper)
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();

            return View(products);
        }

        // GET: Inventory/UpdateStock/{id}
        public async Task<IActionResult> UpdateStock(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Inventory/UpdateStock
        [HttpPost]
        public async Task<IActionResult> UpdateStock(int id, int newStock)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            product.StockQuantity = newStock;
            product.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            // Email shopkeeper if low or out of stock after update
            try
            {
                await _context.Entry(product).Reference(p => p.ShopKeeper).LoadAsync();
                if (product.ShopKeeper != null && (product.StockQuantity <= product.LowStockThreshold || product.StockQuantity == 0))
                {
                    var alertType = product.StockQuantity == 0 ? "Out of Stock" : "Low Stock";
                    var msg = $"Product '{product.Name}' has {product.StockQuantity} units remaining (threshold {product.LowStockThreshold}).";
                    await _emailService.SendInventoryAlertEmailAsync(product.ShopKeeper.Email, alertType, product.Name, msg);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Low stock email (manual update) failed: {ex.Message}");
            }

            // Resolve related alerts
            var alerts = await _context.InventoryAlerts
                .Where(a => a.ProductId == id && 
                           (a.AlertType == "Low Stock" || a.AlertType == "Out of Stock") && 
                           !a.IsResolved)
                .ToListAsync();

            foreach (var alert in alerts)
            {
                alert.IsResolved = true;
                alert.ResolvedAt = DateTime.Now;
                alert.ResolvedBy = "Admin";
                alert.UpdatedAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Stock updated successfully!";
            return RedirectToAction("Products");
        }

        private async Task<List<InventoryAlert>> GetRecentAlerts()
        {
            return await _context.InventoryAlerts
                .Include(a => a.Product)
                .Where(a => !a.IsResolved)
                .OrderByDescending(a => a.CreatedAt)
                .Take(10)
                .ToListAsync();
        }
    }
}
