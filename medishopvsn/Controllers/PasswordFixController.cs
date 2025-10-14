using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using System.Security.Cryptography;
using System.Text;

namespace Project.Controllers
{
    public class PasswordFixController : Controller
    {
        private readonly CandidateContext _context;

        public PasswordFixController(CandidateContext context)
        {
            _context = context;
        }

        public IActionResult FixAdminPasswords()
        {
            try
            {
                // Get all admin users
                var adminUsers = _context.AdminLogins.ToList();
                var results = new List<object>();

                foreach (var admin in adminUsers)
                {
                    var originalPassword = admin.Password;
                    var newHashedPassword = HashPassword("Admin@123"); // Hash the correct password
                    
                    // Update the password to the correct hash
                    admin.Password = newHashedPassword;
                    admin.UpdatedAt = DateTime.Now;
                    
                    results.Add(new
                    {
                        Id = admin.Id,
                        Name = admin.Name,
                        Email = admin.Email,
                        Role = admin.Role,
                        OriginalPassword = originalPassword,
                        NewHashedPassword = newHashedPassword,
                        Updated = true
                    });
                }

                // Save changes
                _context.SaveChanges();

                return Json(new
                {
                    Success = true,
                    Message = "Admin passwords updated successfully",
                    UpdatedUsers = results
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

        public IActionResult CheckPasswords()
        {
            try
            {
                var adminUsers = _context.AdminLogins.ToList();
                var testPassword = "Admin@123";
                var hashedPassword = HashPassword(testPassword);
                
                var results = adminUsers.Select(admin => new
                {
                    Id = admin.Id,
                    Name = admin.Name,
                    Email = admin.Email,
                    Role = admin.Role,
                    StoredPassword = admin.Password,
                    TestPassword = testPassword,
                    TestPasswordHash = hashedPassword,
                    PasswordMatches = admin.Password == hashedPassword,
                    IsPlainText = !admin.Password.Contains("=") || admin.Password.Length < 20
                }).ToList();

                return Json(new
                {
                    Success = true,
                    TestPassword = testPassword,
                    TestPasswordHash = hashedPassword,
                    AdminUsers = results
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
