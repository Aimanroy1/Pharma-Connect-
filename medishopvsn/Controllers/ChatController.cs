using Microsoft.AspNetCore.Mvc;
using Project.Services;
using Microsoft.EntityFrameworkCore;

namespace Project.Controllers
{
    public class ChatController : Controller
    {
        private readonly GeminiChatService _chat;
        private readonly KnowledgeBaseService _kb;
        private readonly Project.Data.CandidateContext _db;

        public ChatController(GeminiChatService chat, KnowledgeBaseService kb, Project.Data.CandidateContext db)
        {
            _chat = chat;
            _kb = kb;
            _db = db;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> TestApi()
        {
            try
            {
                var result = await _chat.GetReplyAsync("test");
                return Json(new { 
                    success = true, 
                    message = result,
                    timestamp = DateTime.Now
                });
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    message = $"Error: {ex.Message}",
                    timestamp = DateTime.Now
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Send([FromBody] ChatRequest req)
        {
            try
            {
                var message = req?.Message ?? string.Empty;
                if (string.IsNullOrWhiteSpace(message))
                {
                    return Json(new { reply = "Please enter a message to get help! 😊" });
                }

                var baseContext = BuildUserContext();
                var siteContext = _kb.BuildSiteContext(_db);
                var context = baseContext + " " + siteContext;
                
                var reply = await _chat.GetReplyAsync(message, context);
                return Json(new { reply });
            }
            catch (Exception ex)
            {
                return Json(new { reply = "Sorry, I'm having trouble right now. Please try again in a moment. 🔄" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Track([FromBody] TrackOrderRequest req)
        {
            try
            {
                var orderNumber = req?.OrderNumber?.Trim() ?? string.Empty;
                var email = req?.CustomerEmail?.Trim() ?? string.Empty;

                if (string.IsNullOrEmpty(orderNumber) || string.IsNullOrEmpty(email))
                {
                    return Json(new { success = false, message = "Order number and email are required." });
                }

                var order = _db.Orders
                    .Include(o => o.ShopKeeper)
                    .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                    .FirstOrDefault(o => o.OrderNumber == orderNumber && o.CustomerEmail == email);

                if (order == null)
                {
                    return Json(new { success = false, message = "Order not found. Please check your order number and email." });
                }

                return Json(new {
                    success = true,
                    orderNumber = order.OrderNumber,
                    status = order.Status,
                    shop = order.ShopKeeper?.StoreName,
                    total = order.FinalAmount,
                    createdAt = order.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                    updatedAt = order.UpdatedAt?.ToString("yyyy-MM-dd HH:mm"),
                    items = order.OrderItems.Select(i => new { i.ProductName, i.Quantity, i.UnitPrice }).ToList()
                });
            }
            catch
            {
                return Json(new { success = false, message = "Unable to track order at the moment. Please try again later." });
            }
        }

        private string BuildUserContext()
        {
            var context = new List<string>();
            
            var candidateId = HttpContext.Session.GetInt32("CandidateId");
            var adminId = HttpContext.Session.GetInt32("AdminId");
            
            if (adminId != null)
            {
                context.Add("User is an Admin with full access to the system.");
            }
            else if (candidateId != null)
            {
                context.Add("User is a registered customer with account access.");
            }
            else
            {
                context.Add("User is a guest visitor browsing the store.");
            }
            
            var controller = HttpContext.Request.RouteValues["controller"]?.ToString();
            var action = HttpContext.Request.RouteValues["action"]?.ToString();
            
            if (!string.IsNullOrEmpty(controller) && !string.IsNullOrEmpty(action))
            {
                context.Add($"User is currently on the {controller}/{action} page.");
            }
            
            var currentHour = DateTime.Now.Hour;
            if (currentHour >= 9 && currentHour <= 17)
            {
                context.Add("It's business hours (9 AM - 5 PM).");
            }
            else
            {
                context.Add("It's outside business hours, but online services are available 24/7.");
            }
            
            return string.Join(" ", context);
        }
    }

    public class ChatRequest
    {
        public string? Message { get; set; }
    }

    public class TrackOrderRequest
    {
        public string? OrderNumber { get; set; }
        public string? CustomerEmail { get; set; }
    }
}


