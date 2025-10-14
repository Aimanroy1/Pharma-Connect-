using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using Project.Services;

namespace Project.Controllers
{
    public class CartController : Controller
    {
        private readonly CandidateContext _context;
        private readonly EmailService _emailService;

        public CartController(CandidateContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var sessionId = GetOrCreateSessionId();
            var cartItems = _context.Carts
                .Include(c => c.Product)
                .ThenInclude(p => p.Categories)
                .Include(c => c.Product)
                .ThenInclude(p => p.ShopKeeper)
                .Where(c => c.SessionId == sessionId)
                .ToList();

            return View(cartItems);
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            try
            {
                var product = await _context.Products
                    .Include(p => p.ShopKeeper)
                    .FirstOrDefaultAsync(p => p.Id == productId && p.IsActive && p.ShopKeeper != null && p.ShopKeeper.Status == "Approved");

                if (product == null)
                {
                    return Json(new { success = false, message = "Product not found" });
                }

                if (product.StockQuantity < quantity)
                {
                    return Json(new { success = false, message = "Insufficient stock" });
                }

                var sessionId = GetOrCreateSessionId();
                var existingCartItem = await _context.Carts
                    .FirstOrDefaultAsync(c => c.SessionId == sessionId && c.ProductId == productId);

                if (existingCartItem != null)
                {
                    existingCartItem.Quantity += quantity;
                    existingCartItem.UpdatedAt = DateTime.Now;
                }
                else
                {
                    var cartItem = new Cart
                    {
                        ProductId = productId,
                        Quantity = quantity,
                        Price = product.Price,
                        SessionId = sessionId,
                        CreatedAt = DateTime.Now
                    };

                    _context.Carts.Add(cartItem);
                }

                await _context.SaveChangesAsync();

                var cartCount = await _context.Carts
                    .Where(c => c.SessionId == sessionId)
                    .SumAsync(c => c.Quantity);

                return Json(new { success = true, message = "Product added to cart", cartCount = cartCount });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error adding product to cart: " + ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuantity(int cartId, int quantity)
        {
            var cartItem = await _context.Carts
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.Id == cartId);

            if (cartItem == null)
            {
                return Json(new { success = false, message = "Cart item not found" });
            }

            if (quantity <= 0)
            {
                _context.Carts.Remove(cartItem);
            }
            else
            {
                if (cartItem.Product.StockQuantity < quantity)
                {
                    return Json(new { success = false, message = "Insufficient stock" });
                }

                cartItem.Quantity = quantity;
                cartItem.UpdatedAt = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            var sessionId = GetOrCreateSessionId();
            var cartCount = await _context.Carts
                .Where(c => c.SessionId == sessionId)
                .SumAsync(c => c.Quantity);

            var totalPrice = cartItem.Quantity * cartItem.Price;

            return Json(new { 
                success = true, 
                cartCount = cartCount,
                totalPrice = totalPrice.ToString("C")
            });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveFromCart(int cartId)
        {
            var cartItem = await _context.Carts.FindAsync(cartId);
            if (cartItem != null)
            {
                _context.Carts.Remove(cartItem);
                await _context.SaveChangesAsync();
            }

            var sessionId = GetOrCreateSessionId();
            var cartCount = await _context.Carts
                .Where(c => c.SessionId == sessionId)
                .SumAsync(c => c.Quantity);

            return Json(new { success = true, cartCount = cartCount });
        }

        [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            var sessionId = GetOrCreateSessionId();
            var cartCount = await _context.Carts
                .Where(c => c.SessionId == sessionId)
                .SumAsync(c => c.Quantity);

            return Json(new { cartCount = cartCount });
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            try
            {
                var sessionId = GetOrCreateSessionId();
                var cartItems = _context.Carts
                    .Include(c => c.Product)
                    .ThenInclude(p => p.ShopKeeper)
                    .Where(c => c.SessionId == sessionId)
                    .ToList();

                if (!cartItems.Any())
                {
                    TempData["ErrorMessage"] = "Your cart is empty";
                    return RedirectToAction("Index");
                }

                var groupedItems = cartItems
                    .Where(c => c.Product.ShopKeeperId.HasValue)
                    .GroupBy(c => c.Product.ShopKeeperId!.Value)
                    .ToList();

                return View(groupedItems);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == -2) // Timeout
            {
                TempData["ErrorMessage"] = "Database connection timeout. Please try again.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while loading your cart. Please try again.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessCheckout(string customerName, string customerEmail, 
            string customerPhone, string deliveryAddress, string city, string notes)
        {
            try
            {
                var sessionId = GetOrCreateSessionId();
                var cartItems = _context.Carts
                    .Include(c => c.Product)
                    .ThenInclude(p => p.ShopKeeper)
                    .Where(c => c.SessionId == sessionId)
                    .ToList();

            if (!cartItems.Any())
            {
                TempData["ErrorMessage"] = "Your cart is empty";
                return RedirectToAction("Index");
            }

            var groupedItems = cartItems
                .Where(c => c.Product.ShopKeeperId.HasValue)
                .GroupBy(c => c.Product.ShopKeeperId!.Value)
                .ToList();

            foreach (var group in groupedItems)
            {
                var shopKeeperId = group.Key;
                var items = group.ToList();

                var subtotal = items.Sum(i => i.Quantity * i.Price);
                var taxRate = 0.15m;
                var taxAmount = subtotal * taxRate;
                var finalAmount = subtotal + taxAmount;
                var order = new Order
                {
                    ShopKeeperId = shopKeeperId,
                    CustomerName = customerName,
                    CustomerEmail = customerEmail,
                    CustomerPhone = customerPhone,
                    DeliveryAddress = deliveryAddress,
                    City = city,
                    TotalAmount = subtotal,
                    TaxAmount = taxAmount,
                    FinalAmount = finalAmount,
                    Status = "Pending",
                    Notes = notes,
                    CreatedAt = DateTime.Now
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                var orderNumber = $"ORD-{order.Id:D6}-{DateTime.Now:yyyyMMdd}";
                order.OrderNumber = orderNumber;
                await _context.SaveChangesAsync();
                
                Console.WriteLine("Generated Order Number: " + orderNumber + " for Order ID: " + order.Id + ", Email: " + customerEmail);
                foreach (var item in items)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        ProductName = item.Product.Name,
                        Quantity = item.Quantity,
                        UnitPrice = item.Price,
                        TotalPrice = item.Quantity * item.Price
                    };

                    _context.OrderItems.Add(orderItem);

                    item.Product.StockQuantity -= item.Quantity;
                    item.Product.UpdatedAt = DateTime.Now;
                    try
                    {
                        if (item.Product.ShopKeeper != null &&
                            (item.Product.StockQuantity <= item.Product.LowStockThreshold || item.Product.StockQuantity == 0))
                        {
                            var alertType = item.Product.StockQuantity == 0 ? "Out of Stock" : "Low Stock";
                            var msg = $"Product '{item.Product.Name}' has {item.Product.StockQuantity} units remaining (threshold {item.Product.LowStockThreshold}).";
                            await _emailService.SendInventoryAlertEmailAsync(
                                item.Product.ShopKeeper.Email,
                                alertType,
                                item.Product.Name,
                                msg
                            );
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Low stock email failed: {ex.Message}");
                    }
                }

                await _context.SaveChangesAsync();

                // Send confirmation email to customer for this order
                try
                {
                    var orderItems = _context.OrderItems
                        .Include(oi => oi.Product)
                        .Where(oi => oi.OrderId == order.Id)
                        .ToList();

                    await _emailService.SendOrderConfirmationEmailAsync(
                        customerEmail, 
                        customerName, 
                        orderNumber, 
                        order.FinalAmount, 
                        orderItems
                    );

                    await _emailService.SendOrderNotificationToAdminAsync(
                        customerName, 
                        customerEmail, 
                        orderNumber, 
                        order.FinalAmount, 
                        orderItems
                    );

                    var shopKeeper = await _context.ShopKeepers.FindAsync(shopKeeperId);
                    if (shopKeeper != null)
                    {
                        await _emailService.SendOrderNotificationToShopKeeperAsync(
                            shopKeeper.Email,
                            shopKeeper.StoreName,
                            customerName,
                            customerEmail,
                            orderNumber,
                            order.FinalAmount,
                            orderItems
                        );
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Email sending failed for order {orderNumber}: {ex.Message}");
                }
            }

                _context.Carts.RemoveRange(cartItems);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Order placed successfully! You will receive a confirmation email shortly.";
                return RedirectToAction("OrderConfirmation");
            }
            catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == -2) // Timeout
            {
                TempData["ErrorMessage"] = "Database connection timeout. Please try again.";
                return RedirectToAction("Checkout");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while processing your order. Please try again.";
                return RedirectToAction("Checkout");
            }
        }

        [HttpGet]
        public IActionResult OrderConfirmation()
        {
            return View();
        }

        private string GetOrCreateSessionId()
        {
            var sessionId = HttpContext.Session.GetString("CartSessionId");
            if (string.IsNullOrEmpty(sessionId))
            {
                sessionId = Guid.NewGuid().ToString();
                HttpContext.Session.SetString("CartSessionId", sessionId);
            }
            return sessionId;
        }
    }
}
