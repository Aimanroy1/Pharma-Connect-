using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using System.Security.Cryptography;
using System.Text;

namespace Project.Controllers
{
    public class AdminTestController : Controller
    {
        private readonly CandidateContext _context;

        public AdminTestController(CandidateContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> TestAdmin()
        {
            try
            {
                // Test database connection
                var canConnect = await _context.Database.CanConnectAsync();
                
                // Get all admin users
                var adminUsers = await _context.AdminLogins.ToListAsync();
                
                // Test password hashing
                var testPassword = "Admin@123";
                var hashedPassword = HashPassword(testPassword);
                
                // Check if admin@pharma.com exists
                var adminUser = adminUsers.FirstOrDefault(a => a.Email == "admin@pharma.com");
                
                var result = new
                {
                    DatabaseConnected = canConnect,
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
                    AdminUserExists = adminUser != null,
                    AdminUserPasswordMatch = adminUser?.Password == hashedPassword,
                    AdminUserDetails = adminUser != null ? new
                    {
                        Id = adminUser.Id,
                        Name = adminUser.Name,
                        Email = adminUser.Email,
                        Role = adminUser.Role,
                        StoredPasswordHash = adminUser.Password
                    } : null
                };

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Error = ex.Message,
                    InnerException = ex.InnerException?.Message,
                    StackTrace = ex.StackTrace
                });
            }
        }

        public IActionResult CreateTestAdmin()
        {
            try
            {
                // Check if admin already exists
                var existingAdmin = _context.AdminLogins.FirstOrDefault(a => a.Email == "admin@pharma.com");
                
                if (existingAdmin != null)
                {
                    return Json(new
                    {
                        Success = false,
                        Message = "Admin user already exists",
                        AdminId = existingAdmin.Id,
                        AdminEmail = existingAdmin.Email
                    });
                }

                // Create new admin user
                var newAdmin = new Models.AdminLogin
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

                _context.AdminLogins.Add(newAdmin);
                _context.SaveChanges();

                return Json(new
                {
                    Success = true,
                    Message = "Admin user created successfully",
                    AdminId = newAdmin.Id,
                    AdminEmail = newAdmin.Email,
                    PasswordHash = newAdmin.Password
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    Success = false,
                    Error = ex.Message,
                    InnerException = ex.InnerException?.Message
                });
            }
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}
