using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;

namespace Project.Controllers
{
    public class TestNewFeaturesController : Controller
    {
        private readonly CandidateContext _context;

        public TestNewFeaturesController(CandidateContext context)
        {
            _context = context;
        }

        // GET: TestNewFeatures
        public IActionResult Index()
        {
            return View();
        }

        // GET: TestNewFeatures/TestPrescription
        public async Task<IActionResult> TestPrescription()
        {
            try
            {
                // Test if Prescriptions table exists and is accessible
                var prescriptionCount = await _context.Prescriptions.CountAsync();
                ViewBag.PrescriptionCount = prescriptionCount;
                ViewBag.PrescriptionStatus = "✅ Prescriptions table is accessible";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.PrescriptionStatus = $"❌ Error accessing Prescriptions: {ex.Message}";
                return View();
            }
        }

        // GET: TestNewFeatures/TestMedicineInteraction
        public async Task<IActionResult> TestMedicineInteraction()
        {
            try
            {
                // Test if MedicineInteractions table exists and has data
                var interactionCount = await _context.MedicineInteractions.CountAsync();
                var sampleInteractions = await _context.MedicineInteractions
                    .Take(3)
                    .Select(mi => new { mi.Medicine1Name, mi.Medicine2Name, mi.InteractionType })
                    .ToListAsync();

                ViewBag.InteractionCount = interactionCount;
                ViewBag.SampleInteractions = sampleInteractions;
                ViewBag.InteractionStatus = "✅ MedicineInteractions table is accessible";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.InteractionStatus = $"❌ Error accessing MedicineInteractions: {ex.Message}";
                return View();
            }
        }

        // GET: TestNewFeatures/TestInventoryAlert
        public async Task<IActionResult> TestInventoryAlert()
        {
            try
            {
                // Test if InventoryAlerts table exists and is accessible
                var alertCount = await _context.InventoryAlerts.CountAsync();
                ViewBag.AlertCount = alertCount;
                ViewBag.AlertStatus = "✅ InventoryAlerts table is accessible";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.AlertStatus = $"❌ Error accessing InventoryAlerts: {ex.Message}";
                return View();
            }
        }

        // GET: TestNewFeatures/TestEnhancedProducts
        public async Task<IActionResult> TestEnhancedProducts()
        {
            try
            {
                // Test if Products table has new columns
                var productsWithNewFields = await _context.Products
                    .Where(p => p.ExpiryDate != null || p.Manufacturer != null || p.RequiresPrescription)
                    .Take(5)
                    .Select(p => new { 
                        p.Name, 
                        p.Manufacturer, 
                        p.ExpiryDate, 
                        p.RequiresPrescription,
                        p.StockStatus 
                    })
                    .ToListAsync();

                var totalProducts = await _context.Products.CountAsync();
                ViewBag.TotalProducts = totalProducts;
                ViewBag.ProductsWithNewFields = productsWithNewFields;
                ViewBag.ProductStatus = "✅ Enhanced Products table is accessible";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ProductStatus = $"❌ Error accessing enhanced Products: {ex.Message}";
                return View();
            }
        }

        // POST: TestNewFeatures/CreateSampleData
        [HttpPost]
        public async Task<IActionResult> CreateSampleData()
        {
            try
            {
                // Create sample prescription
                var samplePrescription = new Prescription
                {
                    CustomerEmail = "test@example.com",
                    CustomerName = "Test Customer",
                    DoctorName = "Dr. Test Doctor",
                    DoctorLicense = "DOC123456",
                    PrescriptionDate = DateTime.Now,
                    Status = "Pending",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                _context.Prescriptions.Add(samplePrescription);
                await _context.SaveChangesAsync();

                // Create sample inventory alert
                var firstProduct = await _context.Products.FirstOrDefaultAsync();
                if (firstProduct != null)
                {
                    var sampleAlert = new InventoryAlert
                    {
                        ProductId = firstProduct.Id,
                        ProductName = firstProduct.Name,
                        CurrentStock = firstProduct.StockQuantity,
                        LowStockThreshold = firstProduct.LowStockThreshold,
                        AlertType = "Low Stock",
                        Priority = "Medium",
                        Message = $"Product '{firstProduct.Name}' has low stock",
                        CreatedAt = DateTime.Now
                    };

                    _context.InventoryAlerts.Add(sampleAlert);
                    await _context.SaveChangesAsync();
                }

                TempData["SuccessMessage"] = "Sample data created successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error creating sample data: {ex.Message}";
                return RedirectToAction("Index");
            }
        }
    }
}
