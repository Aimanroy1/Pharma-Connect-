// Simple test to check AdminController compilation
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using Project.Services;

namespace Project.Controllers
{
    public class TestAdminController : Controller
    {
        private readonly CandidateContext _context;
        private readonly EmailService _emailService;

        public TestAdminController(CandidateContext context)
        {
            _context = context;
            _emailService = new EmailService();
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult login(string email, string password)
        {
            var Admin = _context.AdminLogins.FirstOrDefault(x =>
                x.Email.Equals(email) && (x.Role.Equals("SuperAdmin") || x.Role.Equals("Manager"))
            );

            if (Admin == null)
            {
                ViewBag.Message = "Invalid Email or Password";
                return View("Login");
            }

            var hashedPassword = HashPassword(password);
            if (Admin.Password != hashedPassword)
            {
                ViewBag.Message = "Invalid Email or Password";
                return View("Login");
            }

            HttpContext.Session.SetInt32("AdminId", Admin.Id);
            HttpContext.Session.SetString("AdminRole", Admin.Role);
            return RedirectToAction("Index");
        }

        private string HashPassword(string password)
        {
            using (var sha256 = System.Security.Cryptography.SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}
