using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using Project.Services;

namespace Project.Controllers
{
    public class OrderController : Controller
    {
        private readonly CandidateContext _context;
        private readonly QRCodeService _qrCodeService;

        public OrderController(CandidateContext context, QRCodeService qrCodeService)
        {
            _context = context;
            _qrCodeService = qrCodeService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var sessionId = HttpContext.Session.GetString("CartSessionId");
            if (string.IsNullOrEmpty(sessionId))
            {
                return View(new List<Order>());
            }

            // Get orders for the current session (guest orders)
            var orders = _context.Orders
                .Include(o => o.ShopKeeper)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.CustomerEmail == sessionId) // Using sessionId as email for guest orders
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders);
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var order = _context.Orders
                .Include(o => o.ShopKeeper)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpGet]
        public IActionResult TrackOrder(string? orderNumber = null, bool found = false)
        {
            if (!string.IsNullOrEmpty(orderNumber) && found)
            {
                ViewBag.OrderNumber = orderNumber;
                ViewBag.SuccessMessage = "Order found! QR code generated below.";
            }
            return View();
        }

        [HttpPost]
        public IActionResult TrackOrder(string orderNumber, string customerEmail)
        {
            // Debug: Log the search parameters
            Console.WriteLine("Searching for Order Number: " + orderNumber + " and Email: " + customerEmail);

            // Debug: Check all orders in database
            var allOrders = _context.Orders.ToList();
            Console.WriteLine("Total orders in database: " + allOrders.Count);
            foreach (var o in allOrders)
            {
                Console.WriteLine("Order ID: " + o.Id + ", OrderNumber: " + o.OrderNumber + ", Email: " + o.CustomerEmail);
            }

            var order = _context.Orders
                .Include(o => o.ShopKeeper)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.OrderNumber == orderNumber && o.CustomerEmail == customerEmail);

            if (order == null)
            {
                ViewBag.ErrorMessage = "Order not found. Please check your order number and email. Searched for: " + orderNumber + " and " + customerEmail;
                return View();
            }

            // Redirect to OrderDetails (the order slip) with the order ID
            return RedirectToAction("OrderDetails", new { id = order.Id });
        }

        [HttpGet]
        public IActionResult OrderDetails(int id)
        {
            var order = _context.Orders
                .Include(o => o.ShopKeeper)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null && order.Status == "Pending")
            {
                var oldStatus = order.Status;
                order.Status = "Cancelled";
                order.UpdatedAt = DateTime.Now;

                // Restore stock quantities
                var orderItems = await _context.OrderItems
                    .Include(oi => oi.Product)
                    .Where(oi => oi.OrderId == id)
                    .ToListAsync();

                foreach (var item in orderItems)
                {
                    item.Product.StockQuantity += item.Quantity;
                    item.Product.UpdatedAt = DateTime.Now;
                }

                await _context.SaveChangesAsync();

                // Send cancellation email to customer
                await SendOrderCancellationEmail(order);

                TempData["SuccessMessage"] = "Order cancelled successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Order cannot be cancelled";
            }

            return RedirectToAction("Details", new { id = id });
        }

        private async Task SendOrderCancellationEmail(Order order)
        {
            try
            {
                var emailService = new EmailService();
                await emailService.SendOrderCancelledEmailAsync(
                    order.CustomerEmail, 
                    order.CustomerName, 
                    order.OrderNumber, 
                    "Order cancelled by customer");
            }
            catch (Exception ex)
            {
                // Log the error but don't fail the order cancellation
                Console.WriteLine($"Failed to send order cancellation email: {ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult OrderHistory()
        {
            // This would typically require user authentication
            // For now, we'll show orders based on session
            var sessionId = HttpContext.Session.GetString("CartSessionId");
            if (string.IsNullOrEmpty(sessionId))
            {
                return View(new List<Order>());
            }

            var orders = _context.Orders
                .Include(o => o.ShopKeeper)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.CustomerEmail == sessionId)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

            return View(orders);
        }

        [HttpGet]
        public IActionResult OrderStatus(int id)
        {
            var order = _context.Orders
                .Include(o => o.ShopKeeper)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return Json(new { 
                orderNumber = order.OrderNumber,
                status = order.Status,
                createdAt = order.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                updatedAt = order.UpdatedAt?.ToString("yyyy-MM-dd HH:mm"),
                deliveredAt = order.DeliveredAt?.ToString("yyyy-MM-dd HH:mm")
            });
        }

        [HttpGet]
        public IActionResult PrintInvoice(int id)
        {
            var order = _context.Orders
                .Include(o => o.ShopKeeper)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefault(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpGet]
        public IActionResult GetOrderStatus(string orderNumber)
        {
            var order = _context.Orders
                .Include(o => o.ShopKeeper)
                .FirstOrDefault(o => o.OrderNumber == orderNumber);

            if (order == null)
            {
                return Json(new { success = false, message = "Order not found" });
            }

            return Json(new { 
                success = true,
                orderNumber = order.OrderNumber,
                status = order.Status,
                shopKeeperName = order.ShopKeeper.StoreName,
                createdAt = order.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                updatedAt = order.UpdatedAt?.ToString("yyyy-MM-dd HH:mm"),
                deliveredAt = order.DeliveredAt?.ToString("yyyy-MM-dd HH:mm")
            });
        }
    }
}
