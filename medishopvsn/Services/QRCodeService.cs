using System.Text.Json;
using Project.Models;
using Microsoft.Extensions.Configuration;
using QRCoder;

namespace Project.Services
{
    public class QRCodeService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        public QRCodeService(IWebHostEnvironment env, IConfiguration configuration)
        {
            _env = env;
            _configuration = configuration;
        }

        public string GenerateQRCodeData(Order order, ShopKeeper shopKeeper, List<OrderItem> orderItems)
        {
            // Ensure we have a proper order number
            var orderNumber = order.OrderNumber;
            if (string.IsNullOrEmpty(orderNumber))
            {
                orderNumber = $"ORD-{order.Id:D6}-{order.CreatedAt:yyyyMMdd}";
            }

            // Create simple, clean QR code data
            var simpleData = $"Order: {orderNumber}\n" +
                           $"Email: {order.CustomerEmail}\n" +
                           $"Store: {shopKeeper.StoreName}\n" +
                           $"Date: {order.CreatedAt:yyyy-MM-dd}\n" +
                           $"Amount: ${order.TotalAmount:N2}\n" +
                           $"Status: Verified Purchase\n" +
                           $"Verify: {GetBaseUrl()}/Home/VerifyMedicine?order={orderNumber}";

            return simpleData;
        }

        public byte[] GenerateQRCodeImage(string data, int size = 200)
        {
            try
            {
                // Generate actual QR code using QRCoder library
                using var qrGenerator = new QRCodeGenerator();
                using var qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
                using var qrCode = new PngByteQRCode(qrCodeData);
                var qrCodeBytes = qrCode.GetGraphic(20); // 20 pixels per module
                
                // Return the QR code bytes directly without resizing for now
                return qrCodeBytes;
            }
            catch (Exception ex)
            {
                // Return empty byte array on error
                return new byte[0];
            }
        }

        public string GenerateQRCodeImageAsBase64(string data, int size = 200)
        {
            try
            {
                var qrCodeBytes = GenerateQRCodeImage(data, size);
                return Convert.ToBase64String(qrCodeBytes);
            }
            catch (Exception ex)
            {
                // Fallback to Google Charts API if QRCoder fails
                return GenerateFallbackQRCode(data, "fallback");
            }
        }

        // Simple test method to generate a basic QR code
        public string GenerateTestQRCode(string orderNumber)
        {
            var testData = $"{{\"orderNumber\":\"{orderNumber}\",\"test\":\"true\",\"timestamp\":\"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\"}}";
            return GenerateQRCodeImageAsBase64(testData);
        }

        // Generate order-specific QR code data
        public string GenerateOrderQRCode(string orderNumber, int orderId)
        {
            // Format: ORDER:orderNumber:orderId:timestamp
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            return $"ORDER:{orderNumber}:{orderId}:{timestamp}";
        }

        private string GenerateFallbackQRCode(string qrData, string orderNumber)
        {
            // Create a simple fallback QR code representation
            var fallbackData = $"Order: {orderNumber}\nVerified Purchase";
            var encodedData = Uri.EscapeDataString(fallbackData);
            return $"https://chart.googleapis.com/chart?chs=300x300&cht=qr&chl={encodedData}";
        }

        private string GenerateBatchNumber()
        {
            // Generate a random batch number
            var random = new Random();
            return $"BATCH{random.Next(100000, 999999)}";
        }

        private string GetBaseUrl()
        {
            // Try to get from configuration first
            var baseUrl = _configuration["QRCodeSettings:BaseUrl"];
            
            if (!string.IsNullOrEmpty(baseUrl))
            {
                return baseUrl;
            }

            // Fallback for development
            if (_env.IsDevelopment())
            {
                return "http://localhost:5000"; // HTTP for better compatibility
            }

            // Production fallback - use HTTP for better browser compatibility
            return "http://localhost:5000";
        }

        public Project.Models.QRCodeData? ParseQRCodeData(string qrCodeJson)
        {
            try
            {
                return JsonSerializer.Deserialize<Project.Models.QRCodeData>(qrCodeJson, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });
            }
            catch
            {
                return null;
            }
        }

        public bool ValidateQRCodeData(Project.Models.QRCodeData qrData)
        {
            if (qrData == null) return false;
            
            return !string.IsNullOrEmpty(qrData.OrderNumber) &&
                   !string.IsNullOrEmpty(qrData.StoreName) &&
                   !string.IsNullOrEmpty(qrData.ShopKeeperName) &&
                   !string.IsNullOrEmpty(qrData.StoreLicense) &&
                   qrData.PurchaseDate != default &&
                   qrData.Medicines.Any();
        }
    }
}
