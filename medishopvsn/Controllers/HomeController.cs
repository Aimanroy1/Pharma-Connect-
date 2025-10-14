using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using Project.Services;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Project.Controllers
{
    public class HomeController : Controller
    {
        private readonly CandidateContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly EmailService _emailService;
        private readonly QRCodeService _qrCodeService;

        public HomeController(CandidateContext context, IWebHostEnvironment env, EmailService emailService, QRCodeService qrCodeService)
        {
            _context = context;
            _env = env;
            _emailService = emailService;
            _qrCodeService = qrCodeService;
        }

        // Helper: check if an admin is logged in (via session)
        private bool IsAdminLoggedIn()
        {
            return HttpContext.Session.GetInt32("AdminId").HasValue;
        }

        // Helper: mask all but last 3 characters for display to non-admins
        private string MaskKeepLast3(string? value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            var length = value.Length;
            var keep = Math.Min(3, length);
            var maskedCount = length - keep;
            if (maskedCount <= 0) return value;
            return new string('*', maskedCount) + value.Substring(length - keep, keep);
        }

        public IActionResult Index() => View();

        public IActionResult About() => View();


        public IActionResult Test() => Content("Test route is working!");

        public IActionResult RealtimeFeatures() => View();

        [HttpPost]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CandidateRegistration candidate)
        {
            if (!ModelState.IsValid)
            {
                return View("Login", candidate);
            }

            candidate.CreatedAt = DateTime.Now;
            _context.Candidates.Add(candidate);
            _context.SaveChanges();

            // Send welcome email
            await _emailService.SendWelcomeEmailAsync(candidate.Email, candidate.Name);

            ViewBag.Message = "Account created successfully!";
            return RedirectToAction("Login");
        }


        public IActionResult Contact() => View();

        [HttpPost]
        public async Task<IActionResult> Contactus(Contact Contacts)
        {
            if (!ModelState.IsValid)
            {
                return View("Contact", Contacts);
            }

            _context.Contacts.Add(Contacts);
            _context.SaveChanges();

            // Send acknowledgement email to user
            await _emailService.SendContactAcknowledgementEmailAsync(Contacts.Email, Contacts.Name);
            
            // Send notification email to admin
            await _emailService.SendContactNotificationToAdminAsync(Contacts.Name, Contacts.Email, Contacts.Subject, Contacts.Message);

            TempData["Message"] = "Message sent successfully!";
            return RedirectToAction("Index");
        }


        public IActionResult Products(string search = "", string categoryId = "", string sortBy = "name")
        {
            // Get approved products from approved shopkeepers
            var products = _context.Products
                .Include(p => p.Categories)
                .Include(p => p.ShopKeeper)
                .Where(p => p.IsActive && p.ShopKeeper != null && p.ShopKeeper.Status == "Approved")
                .AsQueryable();
            
            // Search filter
            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(p => p.Name.Contains(search) || 
                                             (p.Description != null && p.Description.Contains(search)) ||
                                             (p.Categories != null && p.Categories.Name.Contains(search)) ||
                                             (p.ShopKeeper != null && p.ShopKeeper.StoreName.Contains(search)));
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
                        (p.Categories.Name.ToLower().Contains("antibiotic") || 
                         p.Categories.Name.ToLower().Contains("antimicrobial"))),
                    "vitamins" => products.Where(p => p.Categories != null && 
                        (p.Categories.Name.ToLower().Contains("vitamin") || 
                         p.Categories.Name.ToLower().Contains("supplement"))),
                    "cold-flu" => products.Where(p => p.Categories != null && 
                        (p.Categories.Name.ToLower().Contains("cold") || 
                         p.Categories.Name.ToLower().Contains("flu") ||
                         p.Categories.Name.ToLower().Contains("respiratory"))),
                    "digestive-health" => products.Where(p => p.Categories != null && 
                        (p.Categories.Name.ToLower().Contains("digestive") || 
                         p.Categories.Name.ToLower().Contains("stomach") ||
                         p.Categories.Name.ToLower().Contains("gastro"))),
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
                "name_desc" => products.OrderByDescending(p => p.Name),
                "price" => products.OrderBy(p => p.Price),
                "price_desc" => products.OrderByDescending(p => p.Price),
                "stock" => products.OrderBy(p => p.StockQuantity),
                "stock_desc" => products.OrderByDescending(p => p.StockQuantity),
                "category" => products.OrderBy(p => p.Categories != null ? p.Categories.Name : ""),
                "category_desc" => products.OrderByDescending(p => p.Categories != null ? p.Categories.Name : ""),
                "store" => products.OrderBy(p => p.ShopKeeper != null ? p.ShopKeeper.StoreName : ""),
                "store_desc" => products.OrderByDescending(p => p.ShopKeeper != null ? p.ShopKeeper.StoreName : ""),
                _ => products.OrderBy(p => p.Name)
            };
            
            // Pass search parameters to view
            ViewBag.Search = search;
            ViewBag.CategoryId = categoryId;
            ViewBag.SortBy = sortBy;
            ViewBag.Categories = _context.Categories.ToList();
            
            return View(products.ToList());
        }

        public IActionResult ProductDetails(int id)
        {
            var product = _context.Products
                .Include(p => p.Categories)
                .Include(p => p.ShopKeeper)
                .FirstOrDefault(p => p.Id == id && p.IsActive && p.ShopKeeper != null && p.ShopKeeper.Status == "Approved");

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        public IActionResult Quote() => View();

        [HttpPost]
        public async Task<IActionResult> Quoteus(Quote quotes)
        {
            quotes.CreatedAt = DateTime.Now;
            _context.Quotes.Add(quotes);
            _context.SaveChanges();

            // Send acknowledgement email to user
            await _emailService.SendQuoteAcknowledgementEmailAsync(quotes.Email, quotes.Full_Name);
            
            // Send notification email to admin
            await _emailService.SendQuoteNotificationToAdminAsync(quotes.Full_Name, quotes.Company_Name, quotes.Email, quotes.Phone, quotes.Comments);

            return RedirectToAction("Index");
        }

        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Profile(string email, string password)
        {
            var candidate = _context.Candidates.FirstOrDefault(x => x.Email.Equals(email) && x.Password.Equals(password));
            if (candidate == null)
            {
                ViewBag.Message = "Invalid Email or Password";
                return View("Login");
            }

            HttpContext.Session.SetInt32("CandidateId", candidate.Id);

            // Send login notification email
            var loginTime = DateTime.Now.ToString("MMM dd, yyyy 'at' HH:mm");
            var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            await _emailService.SendLoginNotificationEmailAsync(candidate.Email, candidate.Name, loginTime, ipAddress);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Profile()
        {
            var id = HttpContext.Session.GetInt32("CandidateId");
            if (id == null) return RedirectToAction("Login");

            var candidate = _context.Candidates.FirstOrDefault(c => c.Id == id);
            if (candidate == null) return RedirectToAction("Login");

            return View(candidate);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProfile(CandidateRegistration updatedCandidate)
        {
            var candidateId = HttpContext.Session.GetInt32("CandidateId");
            if (candidateId == null) return RedirectToAction("Login");

            var candidate = _context.Candidates.FirstOrDefault(c => c.Id == candidateId);
            if (candidate == null) return RedirectToAction("Login");

            candidate.UpdatedAt = DateTime.Now;
            candidate.Name = updatedCandidate.Name;
            candidate.Phone = updatedCandidate.Phone;
            candidate.Password = updatedCandidate.Password;
            candidate.Address = updatedCandidate.Address;

            _context.SaveChanges();

            // Send profile update notification email
            await _emailService.SendProfileUpdateNotificationAsync(candidate.Email, candidate.Name);

            ViewBag.Message = "Profile updated successfully!";
            return View("Profile", candidate);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        public IActionResult MedicalStoreRegistration()
        {
            var candidateId = HttpContext.Session.GetInt32("CandidateId");
            if (candidateId == null)
                return RedirectToAction("Login");

            var latestRegistration = _context.MedicalStoreRegistrations
                .Where(r => r.Email == HttpContext.Session.GetString("CandidateEmail"))
                .OrderByDescending(r => r.SubmittedAt)
                .FirstOrDefault();

            ViewBag.LatestRegistration = latestRegistration;
            return View(); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MedicalStoreRegistration(MedicalStoreRegistration request, IFormFile licenseFile, IFormFile gstFile, IFormFile businessFile)
        {
            try
            {
                // Handle file uploads
                string uploadsPath = Path.Combine(_env.WebRootPath, "uploads", "medical-stores");
                if (!Directory.Exists(uploadsPath))
                {
                    Directory.CreateDirectory(uploadsPath);
                }

                // Upload license document
                if (licenseFile != null && licenseFile.Length > 0)
                {
                    string licenseFileName = $"license_{request.StoreName}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(licenseFile.FileName)}";
                    string licenseFilePath = Path.Combine(uploadsPath, licenseFileName);
                    using (var stream = new FileStream(licenseFilePath, FileMode.Create))
                    {
                        await licenseFile.CopyToAsync(stream);
                    }
                    request.LicenseDocument = $"/uploads/medical-stores/{licenseFileName}";
                }

                // Upload GST document
                if (gstFile != null && gstFile.Length > 0)
                {
                    string gstFileName = $"gst_{request.StoreName}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(gstFile.FileName)}";
                    string gstFilePath = Path.Combine(uploadsPath, gstFileName);
                    using (var stream = new FileStream(gstFilePath, FileMode.Create))
                    {
                        await gstFile.CopyToAsync(stream);
                    }
                    request.GstDocument = $"/uploads/medical-stores/{gstFileName}";
                }

                // Upload business registration document
                if (businessFile != null && businessFile.Length > 0)
                {
                    string businessFileName = $"business_{request.StoreName}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(businessFile.FileName)}";
                    string businessFilePath = Path.Combine(uploadsPath, businessFileName);
                    using (var stream = new FileStream(businessFilePath, FileMode.Create))
                    {
                        await businessFile.CopyToAsync(stream);
                    }
                    request.BusinessRegistrationDocument = $"/uploads/medical-stores/{businessFileName}";
                }

            request.SubmittedAt = DateTime.Now;
            request.Status = "Pending";

                _context.MedicalStoreRegistrations.Add(request);
                await _context.SaveChangesAsync();

                // Send admin notification email
                await _emailService.SendMedicalStoreRegistrationNotificationToAdminAsync(
                    request.StoreName,
                    request.OwnerName,
                    request.Email,
                    request.Phone,
                    request.City
                );

                TempData["Message"] = "Medical store registration submitted successfully! We will review your application and contact you soon.";
                return RedirectToAction("MedicalStoreRegistration");
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Error submitting registration. Please try again.";
                return View(request);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCandidateNotifications()
        {
            var candidateId = HttpContext.Session.GetInt32("CandidateId");
            if (candidateId == null)
            {
                return Json(new { success = false, message = "Not authenticated" });
            }

            var notifications = await _context.Notifications
                .Include(n => n.Admin)
                .Where(n => n.CandidateId == candidateId.Value)
                .OrderByDescending(n => n.CreatedAt)
                .Take(10)
                .Select(n => new
                {
                    id = n.Id,
                    title = n.Title,
                    message = n.Message,
                    type = n.Type,
                    isRead = n.IsRead,
                    createdAt = n.CreatedAt.ToString("MMM dd, yyyy HH:mm")
                })
                .ToListAsync();

            var unreadCount = await _context.Notifications
                .Where(n => n.CandidateId == candidateId.Value && !n.IsRead)
                .CountAsync();

            return Json(new { 
                success = true, 
                notifications = notifications, 
                unreadCount = unreadCount 
            });
        }

        [HttpPost]
        public async Task<IActionResult> MarkCandidateNotificationAsRead(int notificationId)
        {
            var candidateId = HttpContext.Session.GetInt32("CandidateId");
            if (candidateId == null)
            {
                return Json(new { success = false, message = "Not authenticated" });
            }

            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationId && n.CandidateId == candidateId.Value);

            if (notification != null)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true });
        }

        // QR Scanner Page
        public IActionResult QRScanner()
        {
            return View();
        }

        public IActionResult SimpleQRScanner()
        {
            return View();
        }

        // Verify QR Code from simple text format
        [HttpPost]
        public async Task<IActionResult> VerifySimpleQRCode([FromBody] dynamic request)
        {
            try
            {
                string qrText = request.qrText?.ToString() ?? string.Empty;
                Console.WriteLine($"VerifySimpleQRCode called with qrText: '{qrText}'");
                
                // Test database connection
                var dbTest = await _context.Orders.CountAsync();
                Console.WriteLine($"Database connection test - Total orders: {dbTest}");
                
                if (string.IsNullOrEmpty(qrText))
                {
                    return Json(new { success = false, message = "No QR code data provided" });
                }

                // Parse the simple text format
                var lines = qrText.Split('\n');
                string orderNumber = "";
                string storeName = "";
                string date = "";
                string amount = "";

                Console.WriteLine($"Parsing {lines.Length} lines from QR text");
                
                foreach (var line in lines)
                {
                    var lowerLine = line.ToLower().Trim();
                    Console.WriteLine($"Processing line: '{line}' -> lower: '{lowerLine}'");
                    
                    if (lowerLine.StartsWith("order:"))
                    {
                        orderNumber = line.Split(':')[1]?.Trim() ?? string.Empty;
                        Console.WriteLine($"Found order number: '{orderNumber}'");
                    }
                    else if (lowerLine.StartsWith("store:"))
                    {
                        storeName = line.Split(':')[1]?.Trim() ?? string.Empty;
                        Console.WriteLine($"Found store name: '{storeName}'");
                    }
                    else if (lowerLine.StartsWith("date:"))
                    {
                        date = line.Split(':')[1]?.Trim() ?? string.Empty;
                        Console.WriteLine($"Found date: '{date}'");
                    }
                    else if (lowerLine.StartsWith("amount:"))
                    {
                        amount = line.Split(':')[1]?.Trim() ?? string.Empty;
                        Console.WriteLine($"Found amount: '{amount}'");
                    }
                }

                Console.WriteLine($"Parsed order number: '{orderNumber}'");
                
                if (string.IsNullOrEmpty(orderNumber))
                {
                    return Json(new { success = false, message = "Order number not found in QR code" });
                }

                // Find the order in database - try multiple approaches
                var order = await _context.Orders
                    .Include(o => o.ShopKeeper)
                    .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                            .ThenInclude(p => p.Categories)
                    .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);

                // If not found with exact match, try to find by ID if the order number contains ID
                if (order == null && orderNumber.Contains("ORD-"))
                {
                    var parts = orderNumber.Split('-');
                    if (parts.Length >= 2 && int.TryParse(parts[1], out int orderId))
                    {
                        order = await _context.Orders
                            .Include(o => o.ShopKeeper)
                            .Include(o => o.OrderItems)
                                .ThenInclude(oi => oi.Product)
                                    .ThenInclude(p => p.Categories)
                            .FirstOrDefaultAsync(o => o.Id == orderId);
                    }
                }

                if (order == null)
                {
                    // Log the failed verification attempt for debugging
                    Console.WriteLine($"QR Verification Failed - Order Number: '{orderNumber}', Parsed from QR: '{qrText}'");
                    
                    // Check if any orders exist at all
                    var totalOrders = await _context.Orders.CountAsync();
                    Console.WriteLine($"Total orders in database: {totalOrders}");
                    
                    // Check if any orders with similar numbers exist
                    var similarOrders = await _context.Orders
                        .Where(o => o.OrderNumber.Contains("ORD-000001"))
                        .Select(o => o.OrderNumber)
                        .ToListAsync();
                    Console.WriteLine($"Similar orders found: {string.Join(", ", similarOrders)}");
                    
                    return Json(new { success = false, message = $"Order '{orderNumber}' not found in our records. Please ensure you're scanning a valid medicine receipt QR code." });
                }

                // Log successful verification
                Console.WriteLine($"QR Verification Success - Order Number: '{orderNumber}', Order ID: {order.Id}, Customer: {order.CustomerEmail}");

                var isAdmin = IsAdminLoggedIn();

                // Return verification data with conditional masking
                var verificationData = new
                {
                    orderNumber = order.OrderNumber,
                    customerEmail = order.CustomerEmail,
                    shopKeeperName = order.ShopKeeper?.OwnerName,
                    storeName = order.ShopKeeper?.StoreName,
                    storeLicense = isAdmin ? (order.ShopKeeper?.LicenseNumber ?? string.Empty) : MaskKeepLast3(order.ShopKeeper?.LicenseNumber),
                    storeAddress = isAdmin ? (order.ShopKeeper?.Address ?? string.Empty) : MaskKeepLast3(order.ShopKeeper?.Address),
                    storePhone = isAdmin ? (order.ShopKeeper?.Phone ?? string.Empty) : MaskKeepLast3(order.ShopKeeper?.Phone),
                    storeEmail = order.ShopKeeper?.Email,
                    purchaseDate = order.CreatedAt,
                    totalAmount = order.TotalAmount,
                    medicines = order.OrderItems.Select(oi => new
                    {
                        medicineName = oi.Product?.Name ?? "Unknown Medicine",
                        batchNumber = $"BATCH{oi.Id:D6}",
                        expiryDate = DateTime.Now.AddYears(2),
                        quantity = oi.Quantity,
                        unitPrice = oi.UnitPrice,
                        category = oi.Product?.Categories?.Name ?? "General"
                    }).ToList()
                };

                return Json(new { success = true, data = verificationData });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error verifying QR code: " + ex.Message });
            }
        }

        // Test QR Code Generation
        public IActionResult TestQRCode()
        {
            try
            {
                var testOrderNumber = "ORD-123456-20250101";
                var qrCodeUrl = _qrCodeService.GenerateTestQRCode(testOrderNumber);
                
                ViewBag.QRCodeUrl = qrCodeUrl;
                ViewBag.TestOrderNumber = testOrderNumber;
                
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }

        // Test QR Code Verification
        [HttpPost]
        public async Task<IActionResult> TestQRVerification([FromBody] dynamic request)
        {
            try
            {
                string qrText = request.qrText?.ToString() ?? string.Empty;
                Console.WriteLine($"Test QR Verification - Input: '{qrText}'");
                
                // Call the actual verification method
                var result = await VerifySimpleQRCode(request);
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Test QR Verification Error: {ex.Message}");
                return Json(new { success = false, message = "Test verification failed: " + ex.Message });
            }
        }

        // Create Test Order for QR Verification
        [HttpGet]
        public async Task<IActionResult> CreateTestOrder()
        {
            try
            {
                // Get or create a test shopkeeper
                var shopKeeper = await _context.ShopKeepers.FirstOrDefaultAsync();
                if (shopKeeper == null)
                {
                    shopKeeper = new ShopKeeper
                    {
                        StoreName = "HealthPlus Pharmacy",
                        OwnerName = "Dr. John Smith",
                        Email = "healthplus@example.com",
                        Password = "test123", // Required field
                        Phone = "123-456-7890",
                        Address = "123 Main Street",
                        City = "Karachi",
                        LicenseNumber = "PH-KHI-001",
                        Status = "Approved",
                        CreatedAt = DateTime.Now
                    };
                    _context.ShopKeepers.Add(shopKeeper);
                    await _context.SaveChangesAsync();
                }

                // Create test order
                var order = new Order
                {
                    ShopKeeperId = shopKeeper.Id,
                    CustomerName = "Test Customer",
                    CustomerEmail = "test@example.com",
                    CustomerPhone = "123-456-7890",
                    DeliveryAddress = "Test Address",
                    City = "Karachi",
                    TotalAmount = 45.00m,
                    TaxAmount = 0.00m,
                    FinalAmount = 45.00m,
                    Status = "Delivered",
                    CreatedAt = DateTime.Now
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Generate order number
                var orderNumber = $"ORD-{order.Id:D6}-{DateTime.Now:yyyyMMdd}";
                order.OrderNumber = orderNumber;
                await _context.SaveChangesAsync();

                // Create test order items
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = 1, // Assuming product with ID 1 exists
                    ProductName = "Test Medicine",
                    Quantity = 2,
                    UnitPrice = 22.50m,
                    TotalPrice = 45.00m
                };

                _context.OrderItems.Add(orderItem);
                await _context.SaveChangesAsync();

                Console.WriteLine($"Created test order: {orderNumber}");

                return Json(new { 
                    success = true, 
                    message = "Test order created successfully",
                    orderNumber = orderNumber,
                    orderId = order.Id
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Create Test Order Error: {ex.Message}");
                return Json(new { success = false, message = "Failed to create test order: " + ex.Message });
            }
        }

        // Create specific test order for ORD-000001-20251003
        [HttpGet]
        public async Task<IActionResult> CreateSpecificTestOrder()
        {
            try
            {
                // Get or create a test shopkeeper
                var shopKeeper = await _context.ShopKeepers.FirstOrDefaultAsync();
                if (shopKeeper == null)
                {
                    shopKeeper = new ShopKeeper
                    {
                        StoreName = "HealthPlus Pharmacy",
                        OwnerName = "Dr. John Smith",
                        Email = "healthplus@example.com",
                        Password = "test123", // Required field
                        Phone = "123-456-7890",
                        Address = "123 Main Street",
                        City = "Karachi",
                        LicenseNumber = "PH-KHI-001",
                        Status = "Approved",
                        CreatedAt = DateTime.Now
                    };
                    _context.ShopKeepers.Add(shopKeeper);
                    await _context.SaveChangesAsync();
                }

                // Check if the specific order already exists
                var existingOrder = await _context.Orders.FirstOrDefaultAsync(o => o.OrderNumber == "ORD-000001-20251003");
                if (existingOrder != null)
                {
                    return Json(new { 
                        success = true, 
                        message = "Test order ORD-000001-20251003 already exists",
                        orderNumber = existingOrder.OrderNumber,
                        orderId = existingOrder.Id
                    });
                }

                // Create the specific test order
                var order = new Order
                {
                    ShopKeeperId = shopKeeper.Id,
                    OrderNumber = "ORD-000001-20251003", // Set the exact order number
                    CustomerName = "Test Customer",
                    CustomerEmail = "test@example.com",
                    CustomerPhone = "123-456-7890",
                    DeliveryAddress = "Test Address",
                    City = "Karachi",
                    TotalAmount = 45.00m,
                    TaxAmount = 0.00m,
                    FinalAmount = 45.00m,
                    Status = "Delivered",
                    CreatedAt = DateTime.Parse("2025-10-03") // Set the exact date
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                // Create test order items
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = 1, // Assuming product with ID 1 exists
                    ProductName = "Test Medicine",
                    Quantity = 2,
                    UnitPrice = 22.50m,
                    TotalPrice = 45.00m
                };

                _context.OrderItems.Add(orderItem);
                await _context.SaveChangesAsync();

                Console.WriteLine($"Created specific test order: ORD-000001-20251003");

                return Json(new { 
                    success = true, 
                    message = "Specific test order ORD-000001-20251003 created successfully",
                    orderNumber = order.OrderNumber,
                    orderId = order.Id
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Create Specific Test Order Error: {ex.Message}");
                return Json(new { success = false, message = "Failed to create specific test order: " + ex.Message });
            }
        }

        // Test QR Code Generation with API
        public IActionResult TestQRGeneration()
        {
            return View();
        }

        // API endpoint for QR code generation
        [HttpGet]
        public async Task<IActionResult> GenerateQRCode(string orderNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(orderNumber))
                {
                    return Json(new { success = false, message = "Order number is required" });
                }

                // Find the order
                var order = await _context.Orders
                    .Include(o => o.ShopKeeper)
                    .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                            .ThenInclude(p => p.Categories)
                    .FirstOrDefaultAsync(o => o.OrderNumber == orderNumber);

                if (order == null)
                {
                    return Json(new { success = false, message = "Order not found" });
                }

                // Generate QR code
                var qrData = _qrCodeService.GenerateQRCodeData(order, order.ShopKeeper, order.OrderItems.ToList());
                var qrCodeBase64 = _qrCodeService.GenerateQRCodeImageAsBase64(qrData, 300);

                return Json(new { 
                    success = true, 
                    qrCodeBase64 = qrCodeBase64,
                    qrData = qrData,
                    orderNumber = orderNumber,
                    storeName = order.ShopKeeper?.StoreName,
                    purchaseDate = order.CreatedAt
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error generating QR code: " + ex.Message });
            }
        }

        // Process QR Image (for older browsers)
        [HttpPost]
        public IActionResult ProcessQRImage([FromBody] dynamic request)
        {
            try
            {
                string imageData = request.imageData;
                if (string.IsNullOrEmpty(imageData))
                {
                    return Json(new { success = false, message = "No image data provided" });
                }

                // Remove data URL prefix if present
                if (imageData.StartsWith("data:image"))
                {
                    imageData = imageData.Split(',')[1];
                }

                // Convert base64 to byte array
                byte[] imageBytes = Convert.FromBase64String(imageData);

                // For now, return a simple response
                // In a real implementation, you would use a server-side QR code library
                return Json(new { 
                    success = false, 
                    message = "Server-side QR processing not implemented. Please use a modern browser or manual input." 
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error processing image: " + ex.Message });
            }
        }

        // Verify QR Code Data
        [HttpPost]
        public async Task<IActionResult> VerifyQRCode([FromBody] Project.Models.QRCodeData qrData)
        {
            try
            {
                if (!_qrCodeService.ValidateQRCodeData(qrData))
                {
                    return Json(new { success = false, message = "Invalid QR code data format" });
                }

                // Verify the order exists in database
                var order = await _context.Orders
                    .Include(o => o.ShopKeeper)
                    .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                            .ThenInclude(p => p.Categories)
                    .FirstOrDefaultAsync(o => o.OrderNumber == qrData.OrderNumber);

                if (order == null)
                {
                    return Json(new { success = false, message = "Order not found in our records" });
                }

                // Verify shopkeeper matches
                if (order.ShopKeeper?.Id.ToString() != qrData.StoreLicense)
                {
                    return Json(new { success = false, message = "Store information mismatch" });
                }

                var isAdmin = IsAdminLoggedIn();

                // Return verification data with conditional masking
                var verificationData = new
                {
                    orderNumber = order.OrderNumber,
                    shopKeeperName = order.ShopKeeper?.OwnerName,
                    storeName = order.ShopKeeper?.StoreName,
                    storeLicense = isAdmin ? (order.ShopKeeper?.LicenseNumber ?? string.Empty) : MaskKeepLast3(order.ShopKeeper?.LicenseNumber),
                    storeAddress = isAdmin ? (order.ShopKeeper?.Address ?? string.Empty) : MaskKeepLast3(order.ShopKeeper?.Address),
                    storePhone = isAdmin ? (order.ShopKeeper?.Phone ?? string.Empty) : MaskKeepLast3(order.ShopKeeper?.Phone),
                    storeEmail = order.ShopKeeper?.Email,
                    purchaseDate = order.CreatedAt,
                    customerEmail = order.CustomerEmail,
                    totalAmount = order.TotalAmount,
                    medicines = order.OrderItems.Select(oi => new
                    {
                        medicineName = oi.Product?.Name ?? "Unknown Medicine",
                        batchNumber = $"BATCH{oi.Id:D6}", // Generate batch number
                        expiryDate = DateTime.Now.AddYears(2), // Default expiry
                        quantity = oi.Quantity,
                        unitPrice = oi.UnitPrice,
                        category = oi.Product?.Categories?.Name ?? "General"
                    }).ToList()
                };

                return Json(new { success = true, data = verificationData });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Verification failed. Please try again." });
            }
        }

        // Verify Order by Order Number and Email
        [HttpPost]
        public async Task<IActionResult> VerifyOrder([FromBody] VerifyOrderRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request.OrderNumber) || string.IsNullOrEmpty(request.CustomerEmail))
                {
                    return Json(new { success = false, message = "Order number and email are required" });
                }

                var order = await _context.Orders
                    .Include(o => o.ShopKeeper)
                    .Include(o => o.OrderItems)
                        .ThenInclude(oi => oi.Product)
                            .ThenInclude(p => p.Categories)
                    .FirstOrDefaultAsync(o => o.OrderNumber == request.OrderNumber && 
                                            o.CustomerEmail == request.CustomerEmail);

                if (order == null)
                {
                    return Json(new { success = false, message = "Order not found. Please check your order number and email." });
                }

                var isAdmin = IsAdminLoggedIn();

                // Return verification data with conditional masking
                var verificationData = new
                {
                    orderNumber = order.OrderNumber,
                    shopKeeperName = order.ShopKeeper?.OwnerName,
                    storeName = order.ShopKeeper?.StoreName,
                    storeLicense = isAdmin ? (order.ShopKeeper?.LicenseNumber ?? string.Empty) : MaskKeepLast3(order.ShopKeeper?.LicenseNumber),
                    storeAddress = isAdmin ? (order.ShopKeeper?.Address ?? string.Empty) : MaskKeepLast3(order.ShopKeeper?.Address),
                    storePhone = isAdmin ? (order.ShopKeeper?.Phone ?? string.Empty) : MaskKeepLast3(order.ShopKeeper?.Phone),
                    storeEmail = order.ShopKeeper?.Email,
                    purchaseDate = order.CreatedAt,
                    customerEmail = order.CustomerEmail,
                    totalAmount = order.TotalAmount,
                    medicines = order.OrderItems.Select(oi => new
                    {
                        medicineName = oi.Product?.Name ?? "Unknown Medicine",
                        batchNumber = $"BATCH{oi.Id:D6}",
                        expiryDate = DateTime.Now.AddYears(2),
                        quantity = oi.Quantity,
                        unitPrice = oi.UnitPrice,
                        category = oi.Product?.Categories?.Name ?? "General"
                    }).ToList()
                };

                return Json(new { success = true, data = verificationData });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Verification failed. Please try again." });
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

    }

    // Helper class for order verification request
    public class VerifyOrderRequest
    {
        public string OrderNumber { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
    }
}
