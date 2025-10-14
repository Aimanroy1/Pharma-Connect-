using Microsoft.AspNetCore.Mvc;
using Project.Services;

namespace Project.Controllers
{
    public class EmailTestController : Controller
    {
        private readonly EmailService _emailService;

        public EmailTestController()
        {
            _emailService = new EmailService();
        }

        [HttpGet]
        public IActionResult TestEmail()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SendTestEmail(string email, string type)
        {
            try
            {
                bool result = false;
                
                switch (type.ToLower())
                {
                    case "welcome":
                        result = await _emailService.SendWelcomeEmailAsync(email, "Test User");
                        break;
                    case "login":
                        result = await _emailService.SendLoginNotificationEmailAsync(email, "Test User", DateTime.Now.ToString("MMM dd, yyyy 'at' HH:mm"), "192.168.1.1");
                        break;
                    case "contact":
                        result = await _emailService.SendContactAcknowledgementEmailAsync(email, "Test User");
                        break;
                    case "quote":
                        result = await _emailService.SendQuoteAcknowledgementEmailAsync(email, "Test User");
                        break;
                    case "profile":
                        result = await _emailService.SendProfileUpdateNotificationAsync(email, "Test User");
                        break;
                    default:
                        ViewBag.Message = "Invalid email type selected.";
                        return View("TestEmail");
                }

                if (result)
                {
                    ViewBag.Message = $"✅ {type} email sent successfully to {email}!";
                    ViewBag.MessageType = "success";
                }
                else
                {
                    ViewBag.Message = $"❌ Failed to send {type} email to {email}.";
                    ViewBag.MessageType = "error";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"❌ Error: {ex.Message}";
                ViewBag.MessageType = "error";
            }

            return View("TestEmail");
        }
    }
}
