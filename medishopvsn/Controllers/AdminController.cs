using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Project.Data;
using Project.Models;
using Project.Services;
using System;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Project.Controllers
{
    public class AdminController : Controller
    {
        private readonly CandidateContext _context;
        private readonly EmailService _emailService;

        public AdminController(CandidateContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var dashboardData = new
            {
                ShopKeepersCount = _context.ShopKeepers.Count(),
                QuotesCount = _context.Quotes.Count(),
                ContactsCount = _context.Contacts.Count(),
                CandidatesCount = _context.Candidates.Count(),
                MedicalStoreRegistrationsCount = _context.MedicalStoreRegistrations.Count(),
                SubAdminsCount = _context.AdminLogins.Where(a => a.Role == "subadmin").Count()
            };
            
            ViewBag.DashboardData = dashboardData;
           return View();
        }

        [HttpGet]
        [HttpPost]
        public IActionResult AdminRegister(AdminLogin Admin)
        {
            if (!_context.AdminLogins.Any(x => x.Email == "admin@gmail.com"))
            {
                var defaultAdmin = new AdminLogin
                {
                    Name = "admin",
                    Email = "admin@gmail.com",
                    Phone = "03123456789",
                    Password = "admin",
                    Address = "admin",
                    Role = "admin",
                    CreatedAt = DateTime.Now
                };

                _context.AdminLogins.Add(defaultAdmin);
                _context.SaveChanges();
            }

            if (ModelState.IsValid)
            {
                Admin.CreatedAt = DateTime.Now;
                _context.AdminLogins.Add(Admin);
                _context.SaveChanges();
                ViewBag.Message = "Account created successfully!";
                return RedirectToAction("Login");
            }

            return View(Admin);
        }



        [HttpGet]
        public IActionResult Login()
        {
             return View();
        }

        [HttpGet]
        public IActionResult DebugLogin()
        {
            try
            {
                EnsureAdminUserExists();
                
                var adminUsers = _context.AdminLogins.ToList();
                var testPassword = "Admin@123";
                var hashedPassword = HashPassword(testPassword);
                
                var result = new
                {
                    TotalAdminUsers = adminUsers.Count,
                    AdminUsers = adminUsers.Select(a => new
                    {
                        Id = a.Id,
                        Name = a.Name,
                        Email = a.Email,
                        Role = a.Role,
                        PasswordLength = a.Password?.Length ?? 0,
                        PasswordHash = a.Password
                    }).ToList(),
                    TestPassword = testPassword,
                    TestPasswordHash = hashedPassword,
                    AdminUserExists = adminUsers.Any(a => a.Email == "admin@pharma.com"),
                    AdminUserPasswordMatch = adminUsers.Any(a => a.Email == "admin@pharma.com" && a.Password == hashedPassword)
                };

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Error = ex.Message,
                    InnerException = ex.InnerException?.Message
                });
            }
        }

        [HttpPost]
        public IActionResult login(string email, string password)
        {
            try
            {
                EnsureAdminUserExists();

            var Admin = _context.AdminLogins.FirstOrDefault(x =>
                x.Email.Equals(email) && (x.Role.Equals("SuperAdmin") || x.Role.Equals("Manager") || x.Role.Equals("admin") || x.Role.Equals("subadmin"))
            );

            if (Admin == null)
            {
                    ViewBag.Message = "Invalid Email or Password - User not found";
                return View("Login");
            }

            var hashedPassword = HashPassword(password);
                bool passwordMatches = false;
                
                if (Admin.Password == password)
                {
                    passwordMatches = true;
                    Admin.Password = hashedPassword;
                    Admin.UpdatedAt = DateTime.Now;
                    _context.SaveChanges();
                }
                else if (Admin.Password == hashedPassword)
                {
                    passwordMatches = true;
                }
                
                if (!passwordMatches)
            {
                ViewBag.Message = "Invalid Email or Password";
                return View("Login");
            }

            HttpContext.Session.SetInt32("AdminId", Admin.Id);
            HttpContext.Session.SetString("AdminRole", Admin.Role);
            return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Message = "Login error: " + ex.Message;
                return View("Login");
            }
        }

        private void EnsureAdminUserExists()
        {
            if (!_context.AdminLogins.Any(a => a.Email == "admin@pharma.com"))
            {
                var defaultAdmin = new AdminLogin
                {
                    Name = "Super Admin",
                    Email = "admin@pharma.com",
                    Phone = "03001234567",
                    Password = HashPassword("Admin@123"),
                    Address = "123 Admin Street, Karachi",
                    Role = "SuperAdmin",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _context.AdminLogins.Add(defaultAdmin);
                _context.SaveChanges();
            }

            if (!_context.AdminLogins.Any(a => a.Email == "manager@pharma.com"))
            {
                var managerAdmin = new AdminLogin
                {
                    Name = "Manager Admin",
                    Email = "manager@pharma.com",
                    Phone = "03007654321",
                    Password = HashPassword("Manager@123"),
                    Address = "456 Manager Avenue, Lahore",
                    Role = "Manager",
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };
                _context.AdminLogins.Add(managerAdmin);
                _context.SaveChanges();
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> ShortlistCandidate(int candidateId, string action)
        {
            var adminId = HttpContext.Session.GetInt32("AdminId");
            if (adminId == null)
            {
                return RedirectToAction("Login");
            }

            var candidate = await _context.Candidates.FindAsync(candidateId);
            if (candidate == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction("UserView");
            }

            var admin = await _context.AdminLogins.FindAsync(adminId);
            if (admin == null)
            {
                return RedirectToAction("Login");
            }

            string newStatus = action switch
            {
                "shortlist" => "Shortlisted",
                "reject" => "Rejected",
                "interview" => "Interview",
                "hire" => "Hired",
                _ => "Applied"
            };

            candidate.Status = newStatus;
            candidate.UpdatedAt = DateTime.Now;
            var notification = new Notification
            {
                CandidateId = candidateId,
                Title = GetNotificationTitle(action),
                Message = GetNotificationMessage(action, candidate.Name),
                Type = newStatus,
                AdminId = adminId.Value,
                Candidate = candidate,
                Admin = admin
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            await SendCandidateNotificationEmail(candidate, notification);

            TempData["SuccessMessage"] = $"User {candidate.Name} has been {newStatus.ToLower()}.";
            return RedirectToAction("UserView");
        }

        private string GetNotificationTitle(string action)
        {
            return action switch
            {
                "shortlist" => "🎉 Congratulations! You've been Shortlisted",
                "reject" => "Application Update",
                "interview" => "📞 Interview Invitation",
                "hire" => "🎊 Job Offer - Congratulations!",
                _ => "Application Update"
            };
        }

        private string GetNotificationMessage(string action, string candidateName)
        {
            return action switch
            {
                "shortlist" => $"Dear {candidateName}, we are pleased to inform you that your application has been shortlisted. Our HR team will contact you soon with next steps.",
                "reject" => $"Dear {candidateName}, thank you for your interest in our company. While your qualifications are impressive, we have decided to move forward with other candidates at this time.",
                "interview" => $"Dear {candidateName}, congratulations! You have been selected for an interview. Our HR team will contact you shortly to schedule your interview.",
                "hire" => $"Dear {candidateName}, we are delighted to offer you a position at our company! Please check your email for detailed information about your job offer.",
                _ => $"Dear {candidateName}, your application status has been updated."
            };
        }

        private async Task SendCandidateNotificationEmail(CandidateRegistration candidate, Notification notification)
        {
            try
            {
                var fromEmail = "officialsrehman90@gmail.com";
                var fromPassword = "woso ybhv dzfz jlzv";

                var message = new MailMessage();
                message.From = new MailAddress(fromEmail, "InnovaMedix Pharmaceuticals - HR Department");
                message.To.Add(candidate.Email);
                message.Subject = notification.Title;

                var emailBody = $@"
                    <html>
                    <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                        <div style='max-width: 600px; margin: 0 auto; padding: 20px; border: 1px solid #ddd; border-radius: 10px;'>
                            <header style='text-align: center; margin-bottom: 30px;'>
                                <h1 style='color: #007bff; margin-bottom: 10px;'>InnovaMedix Pharmaceuticals</h1>
                                <h2 style='color: #6c757d; font-weight: normal;'>{notification.Title}</h2>
                            </header>
                            
                            <div style='background: #f8f9fa; padding: 20px; border-radius: 5px; margin-bottom: 20px;'>
                                <p style='margin-bottom: 15px; font-size: 16px;'>{notification.Message}</p>
                                
                                <div style='margin-top: 20px; padding: 15px; background: white; border-left: 4px solid #007bff; border-radius: 3px;'>
                                    <strong>Application Status:</strong> <span style='color: #007bff; font-weight: bold;'>{candidate.Status}</span><br>
                                    <strong>Date:</strong> {notification.CreatedAt:dddd, MMMM dd, yyyy 'at' h:mm tt}
                                </div>
                            </div>
                            
                            <div style='text-align: center; margin-top: 30px;'>
                                <p style='color: #6c757d; font-size: 14px; margin-bottom: 10px;'>
                                    For any questions, please contact our HR department
                                </p>
                                <p style='color: #007bff; font-weight: bold;'>
                                    📧 hr@innovamedix.com | 📞 +1 (555) 987-6543
                                </p>
                            </div>
                            
                            <footer style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px solid #eee;'>
                                <p style='color: #6c757d; font-size: 12px;'>
                                    © 2025 InnovaMedix Pharmaceuticals. All rights reserved.<br>
                                    This is an automated notification. Please do not reply to this email.
                                </p>
                            </footer>
                        </div>
                    </body>
                    </html>";

                message.Body = emailBody;
                message.IsBodyHtml = true;

                var smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(fromEmail, fromPassword),
                    EnableSsl = true
                };

                await smtp.SendMailAsync(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email sending failed: {ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetNotifications()
        {
            var adminId = HttpContext.Session.GetInt32("AdminId");
            if (adminId == null)
            {
                return Json(new { success = false, message = "Not authenticated" });
            }

            var notifications = await _context.Notifications
                .Include(n => n.Candidate)
                .Where(n => n.AdminId == adminId.Value)
                .OrderByDescending(n => n.CreatedAt)
                .Take(10)
                .Select(n => new
                {
                    id = n.Id,
                    title = n.Title,
                    message = n.Message,
                    candidateName = n.Candidate.Name,
                    type = n.Type,
                    isRead = n.IsRead,
                    createdAt = n.CreatedAt.ToString("MMM dd, yyyy HH:mm")
                })
                .ToListAsync();

            var unreadCount = await _context.Notifications
                .Where(n => n.AdminId == adminId.Value && !n.IsRead)
                .CountAsync();

            return Json(new { 
                success = true, 
                notifications = notifications, 
                unreadCount = unreadCount 
            });
        }

        [HttpPost]
        public async Task<IActionResult> MarkNotificationAsRead(int notificationId)
        {
            var adminId = HttpContext.Session.GetInt32("AdminId");
            if (adminId == null)
            {
                return Json(new { success = false, message = "Not authenticated" });
            }

            var notification = await _context.Notifications
                .FirstOrDefaultAsync(n => n.Id == notificationId && n.AdminId == adminId.Value);

            if (notification != null)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }

            return Json(new { success = true });
        }

       

        public IActionResult ProfileView()
        {
            var AdminId = HttpContext.Session.GetInt32("AdminId");
            if (AdminId == null)
            {
                return RedirectToAction("Login");
            }

            var admin = _context.AdminLogins.FirstOrDefault(a => a.Id == AdminId);
            if (admin == null)
            {
                return NotFound();
            }

            return View(admin);
        }

        public IActionResult ProfileUpdate(AdminLogin Admindata)
        {
            var AdminId = HttpContext.Session.GetInt32("AdminId");
            if (AdminId == null)
            {
                return RedirectToAction("Login");
            }

            var Admin = _context.AdminLogins.FirstOrDefault(a => a.Id == AdminId);
            if (Admin == null)
            {
                return RedirectToAction("Login");
            }

            Admin.Name = Admindata.Name;
            Admin.Email = Admindata.Email;
            Admin.Phone = Admindata.Phone;
            Admin.Password = Admindata.Password;
            Admin.Address = Admindata.Address;

            _context.SaveChanges();

            ViewBag.Message = "Profile updated successfully!";
            return View("ProfileView", Admin);
        }
        [HttpGet]
        public IActionResult ContactUs()
        {
            var Contact = _context.Contacts.ToList();
            return View("ContactUs", Contact);
        }

        [HttpGet]
        public IActionResult Products()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ShopKeepers()
        {
            var shopKeepers = _context.ShopKeepers.ToList();
            return View(shopKeepers);
        }

        [HttpPost]
        public IActionResult ApproveShopKeeper(int id)
        {
            var shopKeeper = _context.ShopKeepers.Find(id);
            if (shopKeeper != null)
            {
                shopKeeper.Status = "Approved";
                shopKeeper.UpdatedAt = DateTime.Now;
                _context.SaveChanges();
                TempData["SuccessMessage"] = "ShopKeeper approved successfully!";
            }
            return RedirectToAction("ShopKeepers");
        }

        [HttpPost]
        public IActionResult RejectShopKeeper(int id)
        {
            var shopKeeper = _context.ShopKeepers.Find(id);
            if (shopKeeper != null)
            {
                shopKeeper.Status = "Rejected";
                shopKeeper.UpdatedAt = DateTime.Now;
                _context.SaveChanges();
                TempData["SuccessMessage"] = "ShopKeeper rejected successfully!";
            }
            return RedirectToAction("ShopKeepers");
        }

        [HttpPost]
        public IActionResult DeleteShopKeeper(int id)
        {
            var shopKeeper = _context.ShopKeepers.Find(id);
            if (shopKeeper != null)
            {
                _context.ShopKeepers.Remove(shopKeeper);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "ShopKeeper deleted successfully!";
            }
            return RedirectToAction("ShopKeepers");
        }

        [HttpGet]
        public IActionResult Quotes()
        {
            var Quote = _context.Quotes.ToList();
            return View(Quote);
        }

        [HttpGet]
        public IActionResult UserView()
        {
            var candidates = _context.Candidates.ToList();
            return View(candidates);
        }

        [HttpPost]
        public IActionResult DeleteUser(int id)
        {
            var candidate = _context.Candidates.FirstOrDefault(c => c.Id == id);
            if (candidate != null)
            {
                _context.Candidates.Remove(candidate);
                _context.SaveChanges();
            }

            return RedirectToAction("UserView");
        }

        public IActionResult ManageAdmins()
        {
            var pending = _context.AdminLogins.Where(a => a.Role == "pending").ToList();
            var approved = _context.AdminLogins.Where(a => a.Role == "subadmin").ToList();

            ViewBag.Pending = pending;
            ViewBag.Approved = approved;

            return View();
        }

        [HttpGet]
        public IActionResult ReturnRequests()
        {
            var list = _context.ReturnRequests
                .Include(r => r.Order)
                .ThenInclude(o => o.ShopKeeper)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();

            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ApproveReturn(int id, string? notes)
        {
            var adminId = HttpContext.Session.GetInt32("AdminId");
            var rr = _context.ReturnRequests.Include(r => r.Order).FirstOrDefault(r => r.Id == id);
            if (rr == null) return RedirectToAction("ReturnRequests");

            rr.Status = "Approved";
            rr.ReviewedAt = DateTime.Now;
            rr.ReviewedByAdminId = adminId;
            rr.ResolutionNotes = notes;

            if (rr.Order != null)
            {
                rr.Order.Status = "Return Approved";
                rr.Order.UpdatedAt = DateTime.Now;
            }

            _context.SaveChanges();
            return RedirectToAction("ReturnRequests");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RejectReturn(int id, string? notes)
        {
            var adminId = HttpContext.Session.GetInt32("AdminId");
            var rr = _context.ReturnRequests.Include(r => r.Order).FirstOrDefault(r => r.Id == id);
            if (rr == null) return RedirectToAction("ReturnRequests");

            rr.Status = "Rejected";
            rr.ReviewedAt = DateTime.Now;
            rr.ReviewedByAdminId = adminId;
            rr.ResolutionNotes = notes;

            _context.SaveChanges();
            return RedirectToAction("ReturnRequests");
        }

        [HttpPost]
        public IActionResult Approve(int id)
        {
            var admin = _context.AdminLogins.Find(id);
            if (admin != null)
            {
                admin.Role = "subadmin";
                _context.SaveChanges();
            }
            return RedirectToAction("ManageAdmins");
        }

        [HttpPost]
        public IActionResult Reject(int id)
        {
            var admin = _context.AdminLogins.Find(id);
            if (admin != null)
            {
                _context.AdminLogins.Remove(admin);
                _context.SaveChanges();
            }
            return RedirectToAction("ManageAdmins");
        }

        [HttpPost]
        public IActionResult DeleteApproved(int id)
        {
            var admin = _context.AdminLogins.Find(id);
            if (admin != null && admin.Role == "subadmin")
            {
                _context.AdminLogins.Remove(admin);
                _context.SaveChanges();
            }
            return RedirectToAction("ManageAdmins");
        }

        [HttpGet]
        public IActionResult MedicineApprovals()
        {
            var pendingMedicines = _context.Products
                .Include(p => p.ShopKeeper)
                .Include(p => p.Categories)
                .Where(p => !p.IsApproved)
                .OrderBy(p => p.CreatedAt)
                .ToList();

            return View(pendingMedicines);
        }

        [HttpGet]
        public IActionResult ApproveMedicine(int id)
        {
            var medicine = _context.Products
                .Include(p => p.ShopKeeper)
                .Include(p => p.Categories)
                .FirstOrDefault(p => p.Id == id);

            if (medicine == null)
            {
                return NotFound();
            }

            return View(medicine);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveMedicine(int id, string action, string reason = "")
        {
            var medicine = await _context.Products.FindAsync(id);
            var adminId = HttpContext.Session.GetInt32("AdminId");

            if (medicine == null || adminId == null)
            {
                return NotFound();
            }

            if (action == "approve")
            {
                medicine.IsApproved = true;
                medicine.ApprovedAt = DateTime.Now;
                medicine.ApprovedBy = adminId;
                medicine.RejectionReason = null;
                TempData["SuccessMessage"] = "Medicine approved successfully!";
            }
            else if (action == "reject")
            {
                medicine.IsApproved = false;
                medicine.RejectionReason = reason;
                medicine.ApprovedAt = null;
                medicine.ApprovedBy = null;
                TempData["SuccessMessage"] = "Medicine rejected successfully!";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("MedicineApprovals");
        }

        [HttpGet]
        public IActionResult AllMedicines()
        {
            var medicines = _context.Products
                .Include(p => p.ShopKeeper)
                .Include(p => p.Categories)
                .Include(p => p.ApprovedByAdmin)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            return View(medicines);
        }

        [HttpPost]
        public async Task<IActionResult> BulkApproveMedicines(int[] medicineIds, string action)
        {
            var adminId = HttpContext.Session.GetInt32("AdminId");
            if (adminId == null)
            {
                return RedirectToAction("Login");
            }

            Console.WriteLine($"BulkApproveMedicines called with action: {action}");
            Console.WriteLine($"Medicine IDs received: {string.Join(", ", medicineIds ?? new int[0])}");

            if (medicineIds == null || medicineIds.Length == 0)
            {
                TempData["ErrorMessage"] = "No medicines selected for approval.";
                return RedirectToAction("MedicineApprovals");
            }

            var medicines = _context.Products.Where(p => medicineIds.Contains(p.Id)).ToList();
            Console.WriteLine($"Found {medicines.Count} medicines to process");

            foreach (var medicine in medicines)
            {
                if (action == "approve")
                {
                    medicine.IsApproved = true;
                    medicine.ApprovedAt = DateTime.Now;
                    medicine.ApprovedBy = adminId;
                    medicine.RejectionReason = null;
                }
                else if (action == "reject")
                {
                    medicine.IsApproved = false;
                    medicine.RejectionReason = "Bulk rejection";
                    medicine.ApprovedAt = null;
                    medicine.ApprovedBy = null;
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Successfully {action}d {medicines.Count} medicines!";
            return RedirectToAction("MedicineApprovals");
        }

        [HttpGet]
        public IActionResult MedicineDetails(int id)
        {
            var medicine = _context.Products
                .Include(p => p.ShopKeeper)
                .Include(p => p.Categories)
                .Include(p => p.ApprovedByAdmin)
                .FirstOrDefault(p => p.Id == id);

            if (medicine == null)
            {
                return NotFound();
            }

            return View(medicine);
        }

        [HttpGet]
        public IActionResult ApprovedOrders()
        {
            var approvedOrders = _context.Orders
                .Include(o => o.ShopKeeper)
                .Include(o => o.OrderItems)
                .Where(o => o.Status == "Confirmed" || o.Status == "Processing" || o.Status == "Shipped" || o.Status == "Delivered")
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(approvedOrders);
        }

        [HttpGet]
        public IActionResult OrderDetails(int id)
        {
            var order = _context.Orders
                .Include(o => o.ShopKeeper)
                .Include(o => o.OrderItems)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderStatus(int orderId, string status)
        {
            var adminId = HttpContext.Session.GetInt32("AdminId");
            if (adminId == null)
            {
                return RedirectToAction("Login");
            }

            var order = _context.Orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null)
            {
                TempData["ErrorMessage"] = "Order not found.";
                return RedirectToAction("ApprovedOrders");
            }

            order.Status = status;
            order.UpdatedAt = DateTime.Now;
            
            if (status == "Delivered")
            {
                order.DeliveredAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Order status updated to {status} successfully!";
            
            return RedirectToAction("ApprovedOrders");
        }

        [HttpGet]
        public IActionResult MedicalStoreRegistrations()
        {
            var pendingRegistrations = _context.MedicalStoreRegistrations
                .Where(r => r.Status == "Pending")
                .OrderByDescending(r => r.SubmittedAt)
                .ToList();

            var approvedStores = _context.ShopKeepers
                .OrderByDescending(s => s.CreatedAt)
                .ToList();

            var allStores = new
            {
                PendingRegistrations = pendingRegistrations,
                ApprovedStores = approvedStores,
                TotalPending = pendingRegistrations.Count,
                TotalApproved = approvedStores.Count
            };

            return View(allStores);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveMedicalStore(int id)
        {
            var registration = await _context.MedicalStoreRegistrations.FindAsync(id);
            if (registration != null)
            {
                registration.Status = "Approved";
                registration.ReviewedAt = DateTime.Now;
                registration.ReviewedBy = HttpContext.Session.GetInt32("AdminId");

                var shopKeeper = new ShopKeeper
                {
                    StoreName = registration.StoreName,
                    OwnerName = registration.OwnerName,
                    Email = registration.Email,
                    Phone = registration.Phone,
                    Address = registration.Address,
                    City = registration.City,
                    LicenseNumber = registration.LicenseNumber,
                    Password = "TempPassword123!",
                    Status = "Approved",
                    CreatedAt = DateTime.Now
                };

                _context.ShopKeepers.Add(shopKeeper);
                await _context.SaveChangesAsync();

                await _emailService.SendMedicalStoreApprovalEmailAsync(
                    registration.StoreName,
                    registration.OwnerName,
                    registration.Email
                );

                TempData["SuccessMessage"] = "Medical store registration approved successfully!";
            }
            return RedirectToAction("MedicalStoreRegistrations");
        }

        [HttpPost]
        public async Task<IActionResult> RejectMedicalStore(int id, string reviewNotes)
        {
            var registration = await _context.MedicalStoreRegistrations.FindAsync(id);
            if (registration != null)
            {
                registration.Status = "Rejected";
                registration.ReviewNotes = reviewNotes;
                registration.ReviewedAt = DateTime.Now;
                registration.ReviewedBy = HttpContext.Session.GetInt32("AdminId");

                await _context.SaveChangesAsync();

                await _emailService.SendMedicalStoreRejectionEmailAsync(
                    registration.StoreName,
                    registration.OwnerName,
                    registration.Email,
                    reviewNotes
                );

                TempData["SuccessMessage"] = "Medical store registration rejected.";
            }
            return RedirectToAction("MedicalStoreRegistrations");
        }

        [HttpPost]
        public async Task<IActionResult> SendMedicalStoreEmail(int registrationId, string emailTo, string emailSubject, string emailText)
        {
            try
            {
                await _emailService.SendEmailAsync(emailTo, emailSubject, emailText);
                TempData["SuccessMessage"] = "Email sent successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error sending email: " + ex.Message;
            }
            return RedirectToAction("MedicalStoreRegistrations");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStoreStatus(int storeId, string status)
        {
            var adminId = HttpContext.Session.GetInt32("AdminId");
            if (adminId == null)
            {
                return RedirectToAction("Login");
            }

            var store = _context.ShopKeepers.FirstOrDefault(s => s.Id == storeId);
            if (store == null)
            {
                TempData["ErrorMessage"] = "Store not found.";
                return RedirectToAction("MedicalStoreRegistrations");
            }

            store.Status = status;
            store.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Store status updated to {status} successfully!";
            
            return RedirectToAction("MedicalStoreRegistrations");
        }
    }
}
