using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Project.Models;

namespace Project.Services
{
    public class EmailService
    {
        private readonly string _fromEmail;
        private readonly string _fromPassword;
        private readonly string _fromName;
        private readonly string _adminEmail;

        public EmailService()
        {
            _fromEmail = "officialsrehman90@gmail.com";
            _fromPassword = "woso ybhv dzfz jlzv";
            _fromName = "InnovaMedix Pharmaceuticals";
            _adminEmail = "officialsrehman90@gmail.com";
        }

        public async Task<bool> SendEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
        {
            try
            {
                var message = new MailMessage
                {
                    From = new MailAddress(_fromEmail, _fromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = isHtml
                };

                message.To.Add(toEmail);

                var smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(_fromEmail, _fromPassword),
                    EnableSsl = true
                };

                await smtp.SendMailAsync(message);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email sending failed: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> SendWelcomeEmailAsync(string toEmail, string userName)
        {
            var subject = "🎉 Welcome to InnovaMedix Pharmaceuticals!";
            var body = GetWelcomeEmailTemplate(userName);
            return await SendEmailAsync(toEmail, subject, body);
        }

        public async Task<bool> SendLoginNotificationEmailAsync(string toEmail, string userName, string loginTime, string ipAddress)
        {
            var subject = "🔐 Login Notification - InnovaMedix Pharmaceuticals";
            var body = GetLoginNotificationEmailTemplate(userName, loginTime, ipAddress);
            return await SendEmailAsync(toEmail, subject, body);
        }

        public async Task<bool> SendContactAcknowledgementEmailAsync(string toEmail, string userName)
        {
            var subject = "✅ Thank you for contacting InnovaMedix Pharmaceuticals";
            var body = GetContactAcknowledgementEmailTemplate(userName);
            return await SendEmailAsync(toEmail, subject, body);
        }

        public async Task<bool> SendContactNotificationToAdminAsync(string userName, string userEmail, string subject, string message)
        {
            var adminSubject = $"📧 New Contact Message from {userName}";
            var adminBody = GetContactNotificationToAdminTemplate(userName, userEmail, subject, message);
            return await SendEmailAsync(_adminEmail, adminSubject, adminBody);
        }

        public async Task<bool> SendQuoteAcknowledgementEmailAsync(string toEmail, string userName)
        {
            var subject = "📋 Quote Request Received - InnovaMedix Pharmaceuticals";
            var body = GetQuoteAcknowledgementEmailTemplate(userName);
            return await SendEmailAsync(toEmail, subject, body);
        }

        public async Task<bool> SendQuoteNotificationToAdminAsync(string userName, string companyName, string email, string phone, string comments)
        {
            var adminSubject = $"📋 New Quote Request from {userName} - {companyName}";
            var adminBody = GetQuoteNotificationToAdminTemplate(userName, companyName, email, phone, comments);
            return await SendEmailAsync(_adminEmail, adminSubject, adminBody);
        }

        public async Task<bool> SendCareerApplicationNotificationToAdminAsync(string candidateName, string email, string phone, string position)
        {
            var adminSubject = $"📄 New Career Application from {candidateName}";
            var adminBody = GetCareerApplicationNotificationToAdminTemplate(candidateName, email, phone, position);
            return await SendEmailAsync(_adminEmail, adminSubject, adminBody);
        }

        // New Prescription Management Email Methods
        public async Task<bool> SendPrescriptionNotificationToAdminAsync(string customerName, string customerEmail, string doctorName, string doctorLicense, int prescriptionId)
        {
            var adminSubject = $"📋 New Prescription Upload - {customerName}";
            var adminBody = GetPrescriptionNotificationToAdminTemplate(customerName, customerEmail, doctorName, doctorLicense, prescriptionId);
            return await SendEmailAsync(_adminEmail, adminSubject, adminBody);
        }

        public async Task<bool> SendPrescriptionStatusUpdateEmailAsync(string customerEmail, string customerName, int prescriptionId, string status, string? rejectionReason = null)
        {
            var subject = $"📋 Prescription Status Update - {status}";
            var body = GetPrescriptionStatusUpdateEmailTemplate(customerName, prescriptionId, status, rejectionReason);
            return await SendEmailAsync(customerEmail, subject, body);
        }

        // New Inventory Alert Email Methods
        public async Task<bool> SendInventoryAlertEmailAsync(string adminEmail, string alertType, string productName, string message)
        {
            var subject = $"⚠️ Inventory Alert - {alertType}";
            var body = GetInventoryAlertEmailTemplate(alertType, productName, message);
            return await SendEmailAsync(adminEmail, subject, body);
        }

        public async Task<bool> SendProfileUpdateNotificationAsync(string toEmail, string userName)
        {
            var subject = "👤 Profile Updated - InnovaMedix Pharmaceuticals";
            var body = GetProfileUpdateNotificationTemplate(userName);
            return await SendEmailAsync(toEmail, subject, body);
        }

        public async Task<bool> SendOrderConfirmationEmailAsync(string toEmail, string customerName, string orderNumber, decimal totalAmount, List<OrderItem> orderItems)
        {
            var subject = "✅ Order Confirmation - InnovaMedix Pharmaceuticals";
            var body = GetOrderConfirmationEmailTemplate(customerName, orderNumber, totalAmount, orderItems);
            return await SendEmailAsync(toEmail, subject, body);
        }

        public async Task<bool> SendOrderNotificationToAdminAsync(string customerName, string customerEmail, string orderNumber, decimal totalAmount, List<OrderItem> orderItems)
        {
            var adminSubject = $"🛒 New Order Received - #{orderNumber}";
            var adminBody = GetOrderNotificationToAdminTemplate(customerName, customerEmail, orderNumber, totalAmount, orderItems);
            return await SendEmailAsync(_adminEmail, adminSubject, adminBody);
        }

        public async Task<bool> SendOrderNotificationToShopKeeperAsync(string shopKeeperEmail, string storeName, string customerName, string customerEmail, string orderNumber, decimal totalAmount, List<OrderItem> orderItems)
        {
            var subject = $"🛒 New Order for {storeName} - #{orderNumber}";
            var body = GetOrderNotificationToShopKeeperTemplate(storeName, customerName, customerEmail, orderNumber, totalAmount, orderItems);
            return await SendEmailAsync(shopKeeperEmail, subject, body);
        }

        // Order Status Update Email Methods
        public async Task<bool> SendOrderStatusUpdateEmailAsync(string customerEmail, string customerName, string orderNumber, string oldStatus, string newStatus, string? notes = null)
        {
            var subject = $"📦 Order Status Update - #{orderNumber}";
            var body = GetOrderStatusUpdateEmailTemplate(customerName, orderNumber, oldStatus, newStatus, notes);
            return await SendEmailAsync(customerEmail, subject, body);
        }

        public async Task<bool> SendOrderConfirmedEmailAsync(string customerEmail, string customerName, string orderNumber, decimal totalAmount)
        {
            var subject = $"✅ Order Confirmed - #{orderNumber}";
            var body = GetOrderConfirmedEmailTemplate(customerName, orderNumber, totalAmount);
            return await SendEmailAsync(customerEmail, subject, body);
        }

        public async Task<bool> SendOrderProcessingEmailAsync(string customerEmail, string customerName, string orderNumber)
        {
            var subject = $"⚙️ Order Processing Started - #{orderNumber}";
            var body = GetOrderProcessingEmailTemplate(customerName, orderNumber);
            return await SendEmailAsync(customerEmail, subject, body);
        }

        public async Task<bool> SendOrderShippedEmailAsync(string customerEmail, string customerName, string orderNumber, string? trackingNumber = null)
        {
            var subject = $"🚚 Order Shipped - #{orderNumber}";
            var body = GetOrderShippedEmailTemplate(customerName, orderNumber, trackingNumber);
            return await SendEmailAsync(customerEmail, subject, body);
        }

        public async Task<bool> SendOrderDeliveredEmailAsync(string customerEmail, string customerName, string orderNumber, decimal totalAmount)
        {
            var subject = $"🎉 Order Delivered - #{orderNumber}";
            var body = GetOrderDeliveredEmailTemplate(customerName, orderNumber, totalAmount);
            return await SendEmailAsync(customerEmail, subject, body);
        }

        public async Task<bool> SendOrderCancelledEmailAsync(string customerEmail, string customerName, string orderNumber, string? reason = null)
        {
            var subject = $"❌ Order Cancelled - #{orderNumber}";
            var body = GetOrderCancelledEmailTemplate(customerName, orderNumber, reason);
            return await SendEmailAsync(customerEmail, subject, body);
        }

        private string GetWelcomeEmailTemplate(string userName)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Welcome to InnovaMedix Pharmaceuticals</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #007bff 0%, #0056b3 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 28px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .welcome-message {{ font-size: 18px; color: #333; line-height: 1.6; margin-bottom: 25px; }}
        .features {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .feature-item {{ display: flex; align-items: center; margin-bottom: 15px; }}
        .feature-icon {{ font-size: 20px; margin-right: 15px; width: 30px; }}
        .cta-button {{ display: inline-block; background: linear-gradient(135deg, #007bff 0%, #0056b3 100%); color: white; padding: 15px 30px; text-decoration: none; border-radius: 25px; font-weight: 600; margin: 20px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
        .social-links {{ margin: 20px 0; }}
        .social-links a {{ color: #007bff; text-decoration: none; margin: 0 10px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🎉 Welcome to InnovaMedix!</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Your account has been successfully created</p>
        </div>
        
        <div class='content'>
            <div class='welcome-message'>
                <p>Dear <strong>{userName}</strong>,</p>
                <p>Welcome to InnovaMedix Pharmaceuticals! We're thrilled to have you join our community of healthcare professionals and pharmaceutical enthusiasts.</p>
            </div>

            <div class='features'>
                <h3 style='color: #007bff; margin-top: 0;'>What you can do now:</h3>
                <div class='feature-item'>
                    <span class='feature-icon'>👤</span>
                    <span>Complete your profile and update your information</span>
                </div>
                <div class='feature-item'>
                    <span class='feature-icon'>📋</span>
                    <span>Apply for career opportunities</span>
                </div>
                <div class='feature-item'>
                    <span class='feature-icon'>💬</span>
                    <span>Contact our team for inquiries</span>
                </div>
                <div class='feature-item'>
                    <span class='feature-icon'>📊</span>
                    <span>Request quotes for pharmaceutical products</span>
                </div>
                <div class='feature-item'>
                    <span class='feature-icon'>🔔</span>
                    <span>Receive notifications about your applications</span>
                </div>
            </div>

            <div style='text-align: center;'>
                <a href='#' class='cta-button'>Get Started</a>
            </div>

            <div style='background-color: #e3f2fd; padding: 20px; border-radius: 8px; margin: 25px 0;'>
                <h4 style='color: #1976d2; margin-top: 0;'>🔒 Account Security</h4>
                <p style='margin-bottom: 0; font-size: 14px;'>Keep your account secure by not sharing your login credentials with anyone. We'll never ask for your password via email.</p>
            </div>
        </div>

        <div class='footer'>
            <div class='social-links'>
                <a href='#'>Website</a> | <a href='#'>Support</a> | <a href='#'>Privacy Policy</a>
            </div>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated message. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetLoginNotificationEmailTemplate(string userName, string loginTime, string ipAddress)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Login Notification</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #28a745 0%, #20c997 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 24px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .login-details {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .detail-row {{ display: flex; justify-content: space-between; margin-bottom: 10px; padding: 8px 0; border-bottom: 1px solid #dee2e6; }}
        .detail-row:last-child {{ border-bottom: none; }}
        .detail-label {{ font-weight: 600; color: #495057; }}
        .detail-value {{ color: #007bff; }}
        .security-notice {{ background-color: #fff3cd; border: 1px solid #ffeaa7; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🔐 Login Notification</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Your account was accessed</p>
        </div>
        
        <div class='content'>
            <p>Dear <strong>{userName}</strong>,</p>
            <p>We're writing to inform you that your InnovaMedix Pharmaceuticals account was accessed. Here are the details:</p>

            <div class='login-details'>
                <div class='detail-row'>
                    <span class='detail-label'>👤 User:</span>
                    <span class='detail-value'>{userName}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>🕐 Time:</span>
                    <span class='detail-value'>{loginTime}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>🌐 IP Address:</span>
                    <span class='detail-value'>{ipAddress}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>✅ Status:</span>
                    <span class='detail-value'>Successful Login</span>
                </div>
            </div>

            <div class='security-notice'>
                <h4 style='color: #856404; margin-top: 0;'>🛡️ Security Notice</h4>
                <p style='margin-bottom: 0; font-size: 14px;'>If you didn't perform this login, please contact our support team immediately and consider changing your password.</p>
            </div>

            <p>If you have any concerns about this login activity, please don't hesitate to contact our support team.</p>
        </div>

        <div class='footer'>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated security notification. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetContactAcknowledgementEmailTemplate(string userName)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Contact Acknowledgement</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #17a2b8 0%, #138496 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 24px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .response-time {{ background-color: #d1ecf1; border: 1px solid #bee5eb; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .contact-info {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>✅ Message Received</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Thank you for contacting us</p>
        </div>
        
        <div class='content'>
            <p>Dear <strong>{userName}</strong>,</p>
            <p>Thank you for reaching out to InnovaMedix Pharmaceuticals. We have received your message and our team will review it carefully.</p>

            <div class='response-time'>
                <h4 style='color: #0c5460; margin-top: 0;'>⏰ Response Time</h4>
                <p style='margin-bottom: 0;'>We typically respond to all inquiries within <strong>24-48 hours</strong> during business days.</p>
            </div>

            <div class='contact-info'>
                <h4 style='color: #495057; margin-top: 0;'>📞 Need Immediate Assistance?</h4>
                <p style='margin-bottom: 5px;'><strong>Phone:</strong> +1 (555) 987-6543</p>
                <p style='margin-bottom: 5px;'><strong>Email:</strong> info@innovamedix.com</p>
                <p style='margin-bottom: 0;'><strong>Business Hours:</strong> Monday - Friday, 9:00 AM - 6:00 PM</p>
            </div>

            <p>We appreciate your interest in our pharmaceutical services and look forward to assisting you.</p>
        </div>

        <div class='footer'>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated acknowledgement. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetContactNotificationToAdminTemplate(string userName, string userEmail, string subject, string message)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>New Contact Message</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #dc3545 0%, #c82333 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 24px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .message-details {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .detail-row {{ display: flex; justify-content: space-between; margin-bottom: 10px; padding: 8px 0; border-bottom: 1px solid #dee2e6; }}
        .detail-row:last-child {{ border-bottom: none; }}
        .detail-label {{ font-weight: 600; color: #495057; }}
        .detail-value {{ color: #007bff; }}
        .message-content {{ background-color: #fff; border: 1px solid #dee2e6; padding: 20px; border-radius: 8px; margin: 20px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>📧 New Contact Message</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Action Required</p>
        </div>
        
        <div class='content'>
            <p>A new contact form submission has been received on the InnovaMedix Pharmaceuticals website.</p>

            <div class='message-details'>
                <div class='detail-row'>
                    <span class='detail-label'>👤 Name:</span>
                    <span class='detail-value'>{userName}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📧 Email:</span>
                    <span class='detail-value'>{userEmail}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📋 Subject:</span>
                    <span class='detail-value'>{subject}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>🕐 Time:</span>
                    <span class='detail-value'>{DateTime.Now:MMM dd, yyyy HH:mm}</span>
                </div>
            </div>

            <div class='message-content'>
                <h4 style='color: #495057; margin-top: 0;'>Message Content:</h4>
                <p style='white-space: pre-wrap; line-height: 1.6;'>{message}</p>
            </div>

            <p><strong>Action Required:</strong> Please respond to this inquiry within 24-48 hours to maintain our service standards.</p>
        </div>

        <div class='footer'>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated notification from the website contact form.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetQuoteAcknowledgementEmailTemplate(string userName)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Quote Request Received</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #6f42c1 0%, #5a32a3 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 24px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .next-steps {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .step-item {{ display: flex; align-items: flex-start; margin-bottom: 15px; }}
        .step-number {{ background-color: #6f42c1; color: white; width: 25px; height: 25px; border-radius: 50%; display: flex; align-items: center; justify-content: center; font-weight: bold; margin-right: 15px; flex-shrink: 0; }}
        .contact-info {{ background-color: #e2e3e5; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>📋 Quote Request Received</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Thank you for your interest</p>
        </div>
        
        <div class='content'>
            <p>Dear <strong>{userName}</strong>,</p>
            <p>Thank you for submitting your quote request to InnovaMedix Pharmaceuticals. We have received your inquiry and our sales team will review your requirements.</p>

            <div class='next-steps'>
                <h4 style='color: #6f42c1; margin-top: 0;'>📋 What happens next?</h4>
                <div class='step-item'>
                    <div class='step-number'>1</div>
                    <div>Our sales team will review your requirements within 24 hours</div>
                </div>
                <div class='step-item'>
                    <div class='step-number'>2</div>
                    <div>We'll prepare a customized quote based on your needs</div>
                </div>
                <div class='step-item'>
                    <div class='step-number'>3</div>
                    <div>You'll receive a detailed proposal via email</div>
                </div>
                <div class='step-item'>
                    <div class='step-number'>4</div>
                    <div>Our team will follow up to discuss the proposal</div>
                </div>
            </div>

            <div class='contact-info'>
                <h4 style='color: #495057; margin-top: 0;'>📞 Need Immediate Assistance?</h4>
                <p style='margin-bottom: 5px;'><strong>Sales Team:</strong> +1 (555) 987-6543</p>
                <p style='margin-bottom: 5px;'><strong>Email:</strong> sales@innovamedix.com</p>
                <p style='margin-bottom: 0;'><strong>Business Hours:</strong> Monday - Friday, 9:00 AM - 6:00 PM</p>
            </div>

            <p>We appreciate your interest in our pharmaceutical products and services.</p>
        </div>

        <div class='footer'>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated acknowledgement. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetQuoteNotificationToAdminTemplate(string userName, string companyName, string email, string phone, string comments)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>New Quote Request</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #fd7e14 0%, #e8590c 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 24px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .quote-details {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .detail-row {{ display: flex; justify-content: space-between; margin-bottom: 10px; padding: 8px 0; border-bottom: 1px solid #dee2e6; }}
        .detail-row:last-child {{ border-bottom: none; }}
        .detail-label {{ font-weight: 600; color: #495057; }}
        .detail-value {{ color: #007bff; }}
        .comments-content {{ background-color: #fff; border: 1px solid #dee2e6; padding: 20px; border-radius: 8px; margin: 20px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>📋 New Quote Request</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Sales Opportunity</p>
        </div>
        
        <div class='content'>
            <p>A new quote request has been submitted on the InnovaMedix Pharmaceuticals website.</p>

            <div class='quote-details'>
                <div class='detail-row'>
                    <span class='detail-label'>👤 Contact Person:</span>
                    <span class='detail-value'>{userName}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>🏢 Company:</span>
                    <span class='detail-value'>{companyName}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📧 Email:</span>
                    <span class='detail-value'>{email}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📞 Phone:</span>
                    <span class='detail-value'>{phone}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>🕐 Submitted:</span>
                    <span class='detail-value'>{DateTime.Now:MMM dd, yyyy HH:mm}</span>
                </div>
            </div>

            <div class='comments-content'>
                <h4 style='color: #495057; margin-top: 0;'>Requirements/Comments:</h4>
                <p style='white-space: pre-wrap; line-height: 1.6;'>{comments}</p>
            </div>

            <p><strong>Action Required:</strong> Please prepare a quote and respond to this inquiry within 24 hours to maintain our service standards.</p>
        </div>

        <div class='footer'>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated notification from the website quote form.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetCareerApplicationNotificationToAdminTemplate(string candidateName, string email, string phone, string position)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>New Career Application</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #20c997 0%, #17a2b8 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 24px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .application-details {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .detail-row {{ display: flex; justify-content: space-between; margin-bottom: 10px; padding: 8px 0; border-bottom: 1px solid #dee2e6; }}
        .detail-row:last-child {{ border-bottom: none; }}
        .detail-label {{ font-weight: 600; color: #495057; }}
        .detail-value {{ color: #007bff; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>📄 New Career Application</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>HR Action Required</p>
        </div>
        
        <div class='content'>
            <p>A new career application has been submitted on the InnovaMedix Pharmaceuticals website.</p>

            <div class='application-details'>
                <div class='detail-row'>
                    <span class='detail-label'>👤 Candidate Name:</span>
                    <span class='detail-value'>{candidateName}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📧 Email:</span>
                    <span class='detail-value'>{email}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📞 Phone:</span>
                    <span class='detail-value'>{phone}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>💼 Position:</span>
                    <span class='detail-value'>{position}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>🕐 Applied:</span>
                    <span class='detail-value'>{DateTime.Now:MMM dd, yyyy HH:mm}</span>
                </div>
            </div>

            <p><strong>Action Required:</strong> Please review the application and resume in the admin panel. Consider scheduling an interview or sending an acknowledgment email.</p>
        </div>

        <div class='footer'>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated notification from the career application system.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetProfileUpdateNotificationTemplate(string userName)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Profile Updated</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #6c757d 0%, #495057 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 24px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .update-info {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>👤 Profile Updated</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Your information has been updated</p>
        </div>
        
        <div class='content'>
            <p>Dear <strong>{userName}</strong>,</p>
            <p>This is to confirm that your profile information has been successfully updated on InnovaMedix Pharmaceuticals.</p>

            <div class='update-info'>
                <h4 style='color: #495057; margin-top: 0;'>✅ Update Confirmed</h4>
                <p style='margin-bottom: 5px;'><strong>Updated:</strong> {DateTime.Now:MMM dd, yyyy 'at' HH:mm}</p>
                <p style='margin-bottom: 0;'>Your profile changes have been saved and are now active in our system.</p>
            </div>

            <p>If you didn't make these changes, please contact our support team immediately to secure your account.</p>
        </div>

        <div class='footer'>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated notification. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetOrderConfirmationEmailTemplate(string customerName, string orderNumber, decimal totalAmount, List<OrderItem> orderItems)
        {
            var orderItemsHtml = string.Join("", orderItems.Select(item => $@"
                <tr>
                    <td style='padding: 10px; border-bottom: 1px solid #dee2e6;'>
                        <strong>{item.Product?.Name ?? "Unknown Product"}</strong><br>
                        <small style='color: #6c757d;'>Quantity: {item.Quantity}</small>
                    </td>
                    <td style='padding: 10px; border-bottom: 1px solid #dee2e6; text-align: right;'>
                        ${(item.Quantity * item.UnitPrice):N2}
                    </td>
                </tr>"));

            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Order Confirmation</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #28a745 0%, #20c997 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 28px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .order-details {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .detail-row {{ display: flex; justify-content: space-between; margin-bottom: 10px; padding: 8px 0; border-bottom: 1px solid #dee2e6; }}
        .detail-row:last-child {{ border-bottom: none; }}
        .detail-label {{ font-weight: 600; color: #495057; }}
        .detail-value {{ color: #007bff; }}
        .order-items {{ margin: 25px 0; }}
        .order-items table {{ width: 100%; border-collapse: collapse; }}
        .order-items th {{ background-color: #e9ecef; padding: 12px; text-align: left; font-weight: 600; }}
        .total-section {{ background-color: #d4edda; border: 1px solid #c3e6cb; padding: 20px; border-radius: 8px; margin: 25px 0; text-align: center; }}
        .total-amount {{ font-size: 24px; font-weight: bold; color: #155724; }}
        .next-steps {{ background-color: #e3f2fd; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>✅ Order Confirmed!</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Thank you for your order</p>
        </div>
        
        <div class='content'>
            <p>Dear <strong>{customerName}</strong>,</p>
            <p>Thank you for your order! We have received your order and will process it shortly.</p>

            <div class='order-details'>
                <div class='detail-row'>
                    <span class='detail-label'>📋 Order Number:</span>
                    <span class='detail-value'>{orderNumber}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📅 Order Date:</span>
                    <span class='detail-value'>{DateTime.Now:MMM dd, yyyy HH:mm}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📦 Items:</span>
                    <span class='detail-value'>{orderItems.Count} item(s)</span>
                </div>
            </div>

            <div class='order-items'>
                <h4 style='color: #495057; margin-bottom: 15px;'>Order Items:</h4>
                <table>
                    <thead>
                        <tr>
                            <th>Product</th>
                            <th style='text-align: right;'>Price</th>
                        </tr>
                    </thead>
                    <tbody>
                        {orderItemsHtml}
                    </tbody>
                </table>
            </div>

            <div class='total-section'>
                <h4 style='margin-top: 0; color: #155724;'>Total Amount</h4>
                <div class='total-amount'>${totalAmount:N2}</div>
            </div>

            <div class='next-steps'>
                <h4 style='color: #1976d2; margin-top: 0;'>📋 What's Next?</h4>
                <ul style='margin-bottom: 0; padding-left: 20px;'>
                    <li>The medical store will confirm your order</li>
                    <li>Your order will be prepared and shipped</li>
                    <li>You can track your order status</li>
                    <li>You will receive shipping updates via email</li>
                </ul>
            </div>

            <p>If you have any questions about your order, please don't hesitate to contact our customer service team.</p>
        </div>

        <div class='footer'>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated order confirmation. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetOrderNotificationToAdminTemplate(string customerName, string customerEmail, string orderNumber, decimal totalAmount, List<OrderItem> orderItems)
        {
            var orderItemsHtml = string.Join("", orderItems.Select(item => $@"
                <tr>
                    <td style='padding: 10px; border-bottom: 1px solid #dee2e6;'>
                        <strong>{item.Product?.Name ?? "Unknown Product"}</strong><br>
                        <small style='color: #6c757d;'>Quantity: {item.Quantity}</small>
                    </td>
                    <td style='padding: 10px; border-bottom: 1px solid #dee2e6; text-align: right;'>
                        ${(item.Quantity * item.UnitPrice):N2}
                    </td>
                </tr>"));

            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>New Order Notification</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #dc3545 0%, #c82333 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 24px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .order-details {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .detail-row {{ display: flex; justify-content: space-between; margin-bottom: 10px; padding: 8px 0; border-bottom: 1px solid #dee2e6; }}
        .detail-row:last-child {{ border-bottom: none; }}
        .detail-label {{ font-weight: 600; color: #495057; }}
        .detail-value {{ color: #007bff; }}
        .order-items {{ margin: 25px 0; }}
        .order-items table {{ width: 100%; border-collapse: collapse; }}
        .order-items th {{ background-color: #e9ecef; padding: 12px; text-align: left; font-weight: 600; }}
        .total-section {{ background-color: #d1ecf1; border: 1px solid #bee5eb; padding: 20px; border-radius: 8px; margin: 25px 0; text-align: center; }}
        .total-amount {{ font-size: 24px; font-weight: bold; color: #0c5460; }}
        .action-required {{ background-color: #fff3cd; border: 1px solid #ffeaa7; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🛒 New Order Received</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Action Required</p>
        </div>
        
        <div class='content'>
            <p>A new order has been placed on the InnovaMedix Pharmaceuticals website.</p>

            <div class='order-details'>
                <div class='detail-row'>
                    <span class='detail-label'>📋 Order Number:</span>
                    <span class='detail-value'>{orderNumber}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>👤 Customer:</span>
                    <span class='detail-value'>{customerName}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📧 Email:</span>
                    <span class='detail-value'>{customerEmail}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📅 Order Date:</span>
                    <span class='detail-value'>{DateTime.Now:MMM dd, yyyy HH:mm}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📦 Items:</span>
                    <span class='detail-value'>{orderItems.Count} item(s)</span>
                </div>
            </div>

            <div class='order-items'>
                <h4 style='color: #495057; margin-bottom: 15px;'>Order Items:</h4>
                <table>
                    <thead>
                        <tr>
                            <th>Product</th>
                            <th style='text-align: right;'>Price</th>
                        </tr>
                    </thead>
                    <tbody>
                        {orderItemsHtml}
                    </tbody>
                </table>
            </div>

            <div class='total-section'>
                <h4 style='margin-top: 0; color: #0c5460;'>Total Amount</h4>
                <div class='total-amount'>${totalAmount:N2}</div>
            </div>

            <div class='action-required'>
                <h4 style='color: #856404; margin-top: 0;'>⚡ Action Required</h4>
                <p style='margin-bottom: 0;'>Please process this order and send confirmation to the customer. Update the order status in the admin panel.</p>
            </div>
        </div>

        <div class='footer'>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated notification from the order system.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetOrderNotificationToShopKeeperTemplate(string storeName, string customerName, string customerEmail, string orderNumber, decimal totalAmount, List<OrderItem> orderItems)
        {
            var orderItemsHtml = string.Join("", orderItems.Select(item => $@"
                <tr>
                    <td style='padding: 10px; border-bottom: 1px solid #dee2e6;'>
                        <strong>{item.Product?.Name ?? "Unknown Product"}</strong><br>
                        <small style='color: #6c757d;'>Quantity: {item.Quantity}</small>
                    </td>
                    <td style='padding: 10px; border-bottom: 1px solid #dee2e6; text-align: right;'>
                        ${(item.Quantity * item.UnitPrice):N2}
                    </td>
                </tr>"));

            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>New Order for {storeName}</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #28a745 0%, #20c997 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 24px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .order-details {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .detail-row {{ display: flex; justify-content: space-between; margin-bottom: 10px; padding: 8px 0; border-bottom: 1px solid #dee2e6; }}
        .detail-row:last-child {{ border-bottom: none; }}
        .detail-label {{ font-weight: 600; color: #495057; }}
        .detail-value {{ color: #007bff; }}
        .order-items {{ margin: 25px 0; }}
        .order-items table {{ width: 100%; border-collapse: collapse; }}
        .order-items th {{ background-color: #e9ecef; padding: 12px; text-align: left; font-weight: 600; }}
        .total-section {{ background-color: #d1ecf1; border: 1px solid #bee5eb; padding: 20px; border-radius: 8px; margin: 25px 0; text-align: center; }}
        .total-amount {{ font-size: 24px; font-weight: bold; color: #0c5460; }}
        .action-required {{ background-color: #fff3cd; border: 1px solid #ffeaa7; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🛒 New Order for {storeName}</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Action Required</p>
        </div>
        
        <div class='content'>
            <p>Dear <strong>{storeName}</strong> Team,</p>
            <p>A new order has been placed for your products on the InnovaMedix Pharmaceuticals website.</p>

            <div class='order-details'>
                <h3 style='color: #28a745; margin-top: 0;'>📋 Order Information</h3>
                <div class='detail-row'>
                    <span class='detail-label'>Order Number:</span>
                    <span class='detail-value'>#{orderNumber}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>Customer Name:</span>
                    <span class='detail-value'>{customerName}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>Customer Email:</span>
                    <span class='detail-value'>{customerEmail}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>Order Date:</span>
                    <span class='detail-value'>{DateTime.Now:dddd, MMMM dd, yyyy 'at' h:mm tt}</span>
                </div>
            </div>

            <div class='order-items'>
                <h3 style='color: #28a745;'>📦 Ordered Items</h3>
                <table>
                    <thead>
                        <tr>
                            <th>Product</th>
                            <th style='text-align: right;'>Total</th>
                        </tr>
                    </thead>
                    <tbody>
                        {orderItemsHtml}
                    </tbody>
                </table>
            </div>

            <div class='total-section'>
                <h3 style='margin-top: 0; color: #0c5460;'>💰 Order Total</h3>
                <div class='total-amount'>${totalAmount:N2}</div>
            </div>

            <div class='action-required'>
                <h4 style='color: #856404; margin-top: 0;'>⚠️ Action Required</h4>
                <p style='margin-bottom: 0;'>Please log into your shopkeeper dashboard to:</p>
                <ul style='margin: 10px 0 0 20px;'>
                    <li>Review the order details</li>
                    <li>Confirm the order</li>
                    <li>Update order status as you process it</li>
                    <li>Contact the customer if needed</li>
                </ul>
            </div>

            <div style='background-color: #e3f2fd; padding: 20px; border-radius: 8px; margin: 25px 0;'>
                <h4 style='color: #1976d2; margin-top: 0;'>🔗 Quick Access</h4>
                <p style='margin-bottom: 0;'>Access your dashboard to manage this order and view all your orders.</p>
            </div>
        </div>

        <div class='footer'>
            <p><strong>InnovaMedix Pharmaceuticals</strong></p>
            <p>📧 support@innovamedix.com | 📞 +1 (555) 123-4567</p>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated notification from the order system.</p>
        </div>
    </div>
</body>
</html>";
        }

        // Medical Store Registration Email Methods
        public async Task<bool> SendMedicalStoreRegistrationNotificationToAdminAsync(string storeName, string ownerName, string email, string phone, string city)
        {
            var subject = "🏥 New Medical Store Registration - " + storeName;
            var body = GetMedicalStoreRegistrationNotificationTemplate(storeName, ownerName, email, phone, city);
            return await SendEmailAsync(_adminEmail, subject, body);
        }

        public async Task<bool> SendMedicalStoreApprovalEmailAsync(string storeName, string ownerName, string email)
        {
            var subject = "✅ Medical Store Registration Approved - " + storeName;
            var body = GetMedicalStoreApprovalEmailTemplate(storeName, ownerName);
            return await SendEmailAsync(email, subject, body);
        }

        public async Task<bool> SendMedicalStoreRejectionEmailAsync(string storeName, string ownerName, string email, string reason)
        {
            var subject = "❌ Medical Store Registration Update - " + storeName;
            var body = GetMedicalStoreRejectionEmailTemplate(storeName, ownerName, reason);
            return await SendEmailAsync(email, subject, body);
        }

        private string GetMedicalStoreRegistrationNotificationTemplate(string storeName, string ownerName, string email, string phone, string city)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>New Medical Store Registration</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #049EBB 0%, #20B2D3 100%); color: white; padding: 30px; text-align: center; }}
        .content {{ padding: 30px; }}
        .info-section {{ background-color: #f8f9fa; padding: 20px; border-radius: 8px; margin: 20px 0; }}
        .info-item {{ margin: 10px 0; }}
        .label {{ font-weight: bold; color: #495057; }}
        .value {{ color: #212529; }}
        .action-required {{ background-color: #fff3cd; border: 1px solid #ffeaa7; padding: 20px; border-radius: 8px; margin: 20px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 20px; text-align: center; color: #6c757d; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1 style='margin: 0; font-size: 24px;'>🏥 New Medical Store Registration</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px;'>A new medical store has applied for registration</p>
        </div>
        
        <div class='content'>
            <h2 style='color: #049EBB; margin-top: 0;'>Registration Details</h2>
            
            <div class='info-section'>
                <div class='info-item'>
                    <span class='label'>Store Name:</span>
                    <span class='value'>{storeName}</span>
                </div>
                <div class='info-item'>
                    <span class='label'>Owner Name:</span>
                    <span class='value'>{ownerName}</span>
                </div>
                <div class='info-item'>
                    <span class='label'>Email:</span>
                    <span class='value'>{email}</span>
                </div>
                <div class='info-item'>
                    <span class='label'>Phone:</span>
                    <span class='value'>{phone}</span>
                </div>
                <div class='info-item'>
                    <span class='label'>City:</span>
                    <span class='value'>{city}</span>
                </div>
                <div class='info-item'>
                    <span class='label'>Registration Date:</span>
                    <span class='value'>{DateTime.Now:MMMM dd, yyyy 'at' HH:mm}</span>
                </div>
            </div>

            <div class='action-required'>
                <h4 style='color: #856404; margin-top: 0;'>⚡ Action Required</h4>
                <p style='margin-bottom: 0;'>Please review this medical store registration in the admin panel. Verify all documents and approve or reject the application.</p>
            </div>
        </div>
        
        <div class='footer'>
            <p style='margin: 0;'>This is an automated notification from InnovaMedix Pharmaceuticals.</p>
            <p style='margin: 5px 0 0 0;'>Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetMedicalStoreApprovalEmailTemplate(string storeName, string ownerName)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Medical Store Registration Approved</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #28a745 0%, #20c997 100%); color: white; padding: 30px; text-align: center; }}
        .content {{ padding: 30px; }}
        .success-section {{ background-color: #d4edda; border: 1px solid #c3e6cb; padding: 20px; border-radius: 8px; margin: 20px 0; }}
        .next-steps {{ background-color: #f8f9fa; padding: 20px; border-radius: 8px; margin: 20px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 20px; text-align: center; color: #6c757d; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1 style='margin: 0; font-size: 24px;'>✅ Registration Approved!</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px;'>Welcome to InnovaMedix Platform</p>
        </div>
        
        <div class='content'>
            <h2 style='color: #28a745; margin-top: 0;'>Congratulations {ownerName}!</h2>
            
            <div class='success-section'>
                <h3 style='color: #155724; margin-top: 0;'>🎉 Your medical store '{storeName}' has been approved!</h3>
                <p style='margin-bottom: 0; color: #155724;'>You can now start using our platform to manage your medical products and orders.</p>
            </div>

            <div class='next-steps'>
                <h4 style='color: #495057; margin-top: 0;'>Next Steps:</h4>
                <ul style='color: #495057;'>
                    <li>Log in to your medical store dashboard</li>
                    <li>Add your medical products to the catalog</li>
                    <li>Set up your store profile and policies</li>
                    <li>Start receiving orders from customers</li>
                </ul>
            </div>

            <p style='color: #495057;'>If you have any questions or need assistance, please don't hesitate to contact our support team.</p>
        </div>
        
        <div class='footer'>
            <p style='margin: 0;'>Thank you for choosing InnovaMedix Pharmaceuticals.</p>
            <p style='margin: 5px 0 0 0;'>This is an automated message. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetMedicalStoreRejectionEmailTemplate(string storeName, string ownerName, string reason)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Medical Store Registration Update</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #dc3545 0%, #c82333 100%); color: white; padding: 30px; text-align: center; }}
        .content {{ padding: 30px; }}
        .rejection-section {{ background-color: #f8d7da; border: 1px solid #f5c6cb; padding: 20px; border-radius: 8px; margin: 20px 0; }}
        .reason-section {{ background-color: #f8f9fa; padding: 20px; border-radius: 8px; margin: 20px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 20px; text-align: center; color: #6c757d; font-size: 12px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1 style='margin: 0; font-size: 24px;'>❌ Registration Update</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px;'>Medical Store Registration Status</p>
        </div>
        
        <div class='content'>
            <h2 style='color: #dc3545; margin-top: 0;'>Dear {ownerName},</h2>
            
            <div class='rejection-section'>
                <h3 style='color: #721c24; margin-top: 0;'>Unfortunately, your medical store registration for '{storeName}' could not be approved at this time.</h3>
            </div>

            <div class='reason-section'>
                <h4 style='color: #495057; margin-top: 0;'>Reason for Rejection:</h4>
                <p style='color: #495057; margin-bottom: 0;'>{reason}</p>
            </div>

            <p style='color: #495057;'>You may submit a new application with the required corrections. If you have any questions about the requirements, please contact our support team.</p>
        </div>
        
        <div class='footer'>
            <p style='margin: 0;'>Thank you for your interest in InnovaMedix Pharmaceuticals.</p>
            <p style='margin: 5px 0 0 0;'>This is an automated message. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }

        // Order Status Update Email Templates
        private string GetOrderStatusUpdateEmailTemplate(string customerName, string orderNumber, string oldStatus, string newStatus, string? notes)
        {
            var statusColors = new Dictionary<string, string>
            {
                { "Pending", "#ffc107" },
                { "Confirmed", "#17a2b8" },
                { "Processing", "#6f42c1" },
                { "Shipped", "#fd7e14" },
                { "Delivered", "#28a745" },
                { "Cancelled", "#dc3545" }
            };

            var statusIcons = new Dictionary<string, string>
            {
                { "Pending", "⏳" },
                { "Confirmed", "✅" },
                { "Processing", "⚙️" },
                { "Shipped", "🚚" },
                { "Delivered", "🎉" },
                { "Cancelled", "❌" }
            };

            var newStatusColor = statusColors.GetValueOrDefault(newStatus, "#6c757d");
            var newStatusIcon = statusIcons.GetValueOrDefault(newStatus, "📦");

            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Order Status Update</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, {newStatusColor} 0%, {newStatusColor}dd 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 28px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .status-update {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; text-align: center; }}
        .status-badge {{ display: inline-block; background-color: {newStatusColor}; color: white; padding: 10px 20px; border-radius: 25px; font-weight: bold; font-size: 18px; }}
        .order-details {{ background-color: #e9ecef; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .detail-row {{ display: flex; justify-content: space-between; margin-bottom: 10px; padding: 8px 0; border-bottom: 1px solid #dee2e6; }}
        .detail-row:last-child {{ border-bottom: none; }}
        .detail-label {{ font-weight: 600; color: #495057; }}
        .detail-value {{ color: #007bff; }}
        .notes-section {{ background-color: #fff3cd; border: 1px solid #ffeaa7; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>{newStatusIcon} Order Status Update</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Your order status has been updated</p>
        </div>
        
        <div class='content'>
            <p>Dear <strong>{customerName}</strong>,</p>
            <p>We're writing to inform you that your order status has been updated.</p>

            <div class='status-update'>
                <h3 style='margin-top: 0; color: #495057;'>Status Changed</h3>
                <p style='margin: 10px 0;'><strong>From:</strong> {oldStatus}</p>
                <div class='status-badge'>{newStatusIcon} {newStatus}</div>
            </div>

            <div class='order-details'>
                <div class='detail-row'>
                    <span class='detail-label'>📋 Order Number:</span>
                    <span class='detail-value'>{orderNumber}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📅 Updated:</span>
                    <span class='detail-value'>{DateTime.Now:MMM dd, yyyy 'at' HH:mm}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📦 New Status:</span>
                    <span class='detail-value'>{newStatus}</span>
                </div>
            </div>

            {(string.IsNullOrEmpty(notes) ? "" : $@"
            <div class='notes-section'>
                <h4 style='color: #856404; margin-top: 0;'>📝 Additional Notes</h4>
                <p style='margin-bottom: 0;'>{notes}</p>
            </div>")}

            <p>You can track your order status anytime by visiting our website or contacting our customer service team.</p>
        </div>

        <div class='footer'>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated status update. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetOrderConfirmedEmailTemplate(string customerName, string orderNumber, decimal totalAmount)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Order Confirmed</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #17a2b8 0%, #138496 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 28px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .confirmation-section {{ background-color: #d4edda; border: 1px solid #c3e6cb; padding: 25px; border-radius: 8px; margin: 25px 0; text-align: center; }}
        .order-details {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .detail-row {{ display: flex; justify-content: space-between; margin-bottom: 10px; padding: 8px 0; border-bottom: 1px solid #dee2e6; }}
        .detail-row:last-child {{ border-bottom: none; }}
        .detail-label {{ font-weight: 600; color: #495057; }}
        .detail-value {{ color: #007bff; }}
        .next-steps {{ background-color: #e3f2fd; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>✅ Order Confirmed!</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Your order has been confirmed</p>
        </div>
        
        <div class='content'>
            <p>Dear <strong>{customerName}</strong>,</p>
            <p>Great news! Your order has been confirmed and we're preparing it for you.</p>

            <div class='confirmation-section'>
                <h3 style='color: #155724; margin-top: 0;'>🎉 Order Confirmed!</h3>
                <p style='margin-bottom: 0; color: #155724;'>We've received your order and confirmed all details. Your medical supplies are being prepared.</p>
            </div>

            <div class='order-details'>
                <div class='detail-row'>
                    <span class='detail-label'>📋 Order Number:</span>
                    <span class='detail-value'>{orderNumber}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📅 Confirmed:</span>
                    <span class='detail-value'>{DateTime.Now:MMM dd, yyyy 'at' HH:mm}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>💰 Total Amount:</span>
                    <span class='detail-value'>${totalAmount:N2}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📦 Status:</span>
                    <span class='detail-value'>Confirmed</span>
                </div>
            </div>

            <div class='next-steps'>
                <h4 style='color: #1976d2; margin-top: 0;'>📋 What's Next?</h4>
                <ul style='margin-bottom: 0; padding-left: 20px;'>
                    <li>We're preparing your medical supplies</li>
                    <li>You'll receive another email when processing starts</li>
                    <li>We'll notify you when your order ships</li>
                    <li>You can track your order status anytime</li>
                </ul>
            </div>

            <p>If you have any questions about your order, please don't hesitate to contact our customer service team.</p>
        </div>

        <div class='footer'>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated confirmation. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetOrderProcessingEmailTemplate(string customerName, string orderNumber)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Order Processing</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #6f42c1 0%, #5a32a3 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 28px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .processing-section {{ background-color: #e2e3f1; border: 1px solid #c7c8e8; padding: 25px; border-radius: 8px; margin: 25px 0; text-align: center; }}
        .order-details {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .detail-row {{ display: flex; justify-content: space-between; margin-bottom: 10px; padding: 8px 0; border-bottom: 1px solid #dee2e6; }}
        .detail-row:last-child {{ border-bottom: none; }}
        .detail-label {{ font-weight: 600; color: #495057; }}
        .detail-value {{ color: #007bff; }}
        .timeline {{ background-color: #f8f9fa; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .timeline-item {{ display: flex; align-items: center; margin-bottom: 15px; }}
        .timeline-icon {{ width: 30px; height: 30px; border-radius: 50%; display: flex; align-items: center; justify-content: center; margin-right: 15px; font-weight: bold; }}
        .timeline-icon.completed {{ background-color: #28a745; color: white; }}
        .timeline-icon.current {{ background-color: #6f42c1; color: white; }}
        .timeline-icon.pending {{ background-color: #e9ecef; color: #6c757d; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>⚙️ Order Processing Started</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>We're preparing your order</p>
        </div>
        
        <div class='content'>
            <p>Dear <strong>{customerName}</strong>,</p>
            <p>Great news! We've started processing your order and are preparing your medical supplies.</p>

            <div class='processing-section'>
                <h3 style='color: #5a32a3; margin-top: 0;'>⚙️ Processing in Progress</h3>
                <p style='margin-bottom: 0; color: #5a32a3;'>Our team is carefully preparing your medical supplies with the highest quality standards.</p>
            </div>

            <div class='order-details'>
                <div class='detail-row'>
                    <span class='detail-label'>📋 Order Number:</span>
                    <span class='detail-value'>{orderNumber}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📅 Processing Started:</span>
                    <span class='detail-value'>{DateTime.Now:MMM dd, yyyy 'at' HH:mm}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📦 Status:</span>
                    <span class='detail-value'>Processing</span>
                </div>
            </div>

            <div class='timeline'>
                <h4 style='color: #495057; margin-top: 0;'>📋 Order Timeline</h4>
                <div class='timeline-item'>
                    <div class='timeline-icon completed'>✓</div>
                    <div>Order Placed</div>
                </div>
                <div class='timeline-item'>
                    <div class='timeline-icon completed'>✓</div>
                    <div>Order Confirmed</div>
                </div>
                <div class='timeline-item'>
                    <div class='timeline-icon current'>⚙️</div>
                    <div><strong>Processing (Current)</strong></div>
                </div>
                <div class='timeline-item'>
                    <div class='timeline-icon pending'>📦</div>
                    <div>Shipped</div>
                </div>
                <div class='timeline-item'>
                    <div class='timeline-icon pending'>🎉</div>
                    <div>Delivered</div>
                </div>
            </div>

            <p>We'll notify you as soon as your order is ready to ship. Thank you for choosing InnovaMedix Pharmaceuticals!</p>
        </div>

        <div class='footer'>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated processing update. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetOrderShippedEmailTemplate(string customerName, string orderNumber, string? trackingNumber)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Order Shipped</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #fd7e14 0%, #e8590c 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 28px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .shipped-section {{ background-color: #fff3cd; border: 1px solid #ffeaa7; padding: 25px; border-radius: 8px; margin: 25px 0; text-align: center; }}
        .order-details {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .detail-row {{ display: flex; justify-content: space-between; margin-bottom: 10px; padding: 8px 0; border-bottom: 1px solid #dee2e6; }}
        .detail-row:last-child {{ border-bottom: none; }}
        .detail-label {{ font-weight: 600; color: #495057; }}
        .detail-value {{ color: #007bff; }}
        .tracking-section {{ background-color: #e3f2fd; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🚚 Order Shipped!</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Your order is on its way</p>
        </div>
        
        <div class='content'>
            <p>Dear <strong>{customerName}</strong>,</p>
            <p>Excellent news! Your order has been shipped and is on its way to you.</p>

            <div class='shipped-section'>
                <h3 style='color: #856404; margin-top: 0;'>🚚 Shipped Successfully!</h3>
                <p style='margin-bottom: 0; color: #856404;'>Your medical supplies are now in transit and should arrive soon.</p>
            </div>

            <div class='order-details'>
                <div class='detail-row'>
                    <span class='detail-label'>📋 Order Number:</span>
                    <span class='detail-value'>{orderNumber}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📅 Shipped:</span>
                    <span class='detail-value'>{DateTime.Now:MMM dd, yyyy 'at' HH:mm}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📦 Status:</span>
                    <span class='detail-value'>Shipped</span>
                </div>
                {(string.IsNullOrEmpty(trackingNumber) ? "" : $@"
                <div class='detail-row'>
                    <span class='detail-label'>🔍 Tracking Number:</span>
                    <span class='detail-value'>{trackingNumber}</span>
                </div>")}
            </div>

            {(string.IsNullOrEmpty(trackingNumber) ? "" : $@"
            <div class='tracking-section'>
                <h4 style='color: #1976d2; margin-top: 0;'>🔍 Track Your Order</h4>
                <p style='margin-bottom: 10px;'>Use the tracking number above to monitor your package's progress.</p>
                <p style='margin-bottom: 0;'>You can also track your order on our website or contact our customer service team for updates.</p>
            </div>")}

            <p>We'll notify you once your order has been delivered. Thank you for choosing InnovaMedix Pharmaceuticals!</p>
        </div>

        <div class='footer'>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated shipping notification. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetOrderDeliveredEmailTemplate(string customerName, string orderNumber, decimal totalAmount)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Order Delivered</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #28a745 0%, #20c997 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 28px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .delivered-section {{ background-color: #d4edda; border: 1px solid #c3e6cb; padding: 25px; border-radius: 8px; margin: 25px 0; text-align: center; }}
        .order-details {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .detail-row {{ display: flex; justify-content: space-between; margin-bottom: 10px; padding: 8px 0; border-bottom: 1px solid #dee2e6; }}
        .detail-row:last-child {{ border-bottom: none; }}
        .detail-label {{ font-weight: 600; color: #495057; }}
        .detail-value {{ color: #007bff; }}
        .feedback-section {{ background-color: #e3f2fd; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🎉 Order Delivered!</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Your order has been successfully delivered</p>
        </div>
        
        <div class='content'>
            <p>Dear <strong>{customerName}</strong>,</p>
            <p>Fantastic! Your order has been successfully delivered. We hope you're satisfied with your medical supplies.</p>

            <div class='delivered-section'>
                <h3 style='color: #155724; margin-top: 0;'>🎉 Delivered Successfully!</h3>
                <p style='margin-bottom: 0; color: #155724;'>Your medical supplies have arrived safely. Thank you for choosing InnovaMedix Pharmaceuticals!</p>
            </div>

            <div class='order-details'>
                <div class='detail-row'>
                    <span class='detail-label'>📋 Order Number:</span>
                    <span class='detail-value'>{orderNumber}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📅 Delivered:</span>
                    <span class='detail-value'>{DateTime.Now:MMM dd, yyyy 'at' HH:mm}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>💰 Total Amount:</span>
                    <span class='detail-value'>${totalAmount:N2}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📦 Status:</span>
                    <span class='detail-value'>Delivered</span>
                </div>
            </div>

            <div class='feedback-section'>
                <h4 style='color: #1976d2; margin-top: 0;'>💬 We Value Your Feedback</h4>
                <p style='margin-bottom: 10px;'>We hope you're satisfied with your order and our service. Your feedback helps us improve.</p>
                <p style='margin-bottom: 0;'>If you have any questions or concerns about your order, please don't hesitate to contact our customer service team.</p>
            </div>

            <p>Thank you for choosing InnovaMedix Pharmaceuticals for your medical supply needs. We look forward to serving you again!</p>
        </div>

        <div class='footer'>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated delivery confirmation. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetOrderCancelledEmailTemplate(string customerName, string orderNumber, string? reason)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Order Cancelled</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #dc3545 0%, #c82333 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 28px; font-weight: 600; }}
        .content {{ padding: 40px 30px; }}
        .cancelled-section {{ background-color: #f8d7da; border: 1px solid #f5c6cb; padding: 25px; border-radius: 8px; margin: 25px 0; text-align: center; }}
        .order-details {{ background-color: #f8f9fa; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .detail-row {{ display: flex; justify-content: space-between; margin-bottom: 10px; padding: 8px 0; border-bottom: 1px solid #dee2e6; }}
        .detail-row:last-child {{ border-bottom: none; }}
        .detail-label {{ font-weight: 600; color: #495057; }}
        .detail-value {{ color: #007bff; }}
        .reason-section {{ background-color: #fff3cd; border: 1px solid #ffeaa7; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .refund-section {{ background-color: #e3f2fd; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>❌ Order Cancelled</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Your order has been cancelled</p>
        </div>
        
        <div class='content'>
            <p>Dear <strong>{customerName}</strong>,</p>
            <p>We're writing to inform you that your order has been cancelled.</p>

            <div class='cancelled-section'>
                <h3 style='color: #721c24; margin-top: 0;'>❌ Order Cancelled</h3>
                <p style='margin-bottom: 0; color: #721c24;'>We apologize for any inconvenience this may cause.</p>
            </div>

            <div class='order-details'>
                <div class='detail-row'>
                    <span class='detail-label'>📋 Order Number:</span>
                    <span class='detail-value'>{orderNumber}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📅 Cancelled:</span>
                    <span class='detail-value'>{DateTime.Now:MMM dd, yyyy 'at' HH:mm}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📦 Status:</span>
                    <span class='detail-value'>Cancelled</span>
                </div>
            </div>

            {(string.IsNullOrEmpty(reason) ? "" : $@"
            <div class='reason-section'>
                <h4 style='color: #856404; margin-top: 0;'>📝 Cancellation Reason</h4>
                <p style='margin-bottom: 0;'>{reason}</p>
            </div>")}

            <div class='refund-section'>
                <h4 style='color: #1976d2; margin-top: 0;'>💰 Refund Information</h4>
                <p style='margin-bottom: 10px;'>If payment was processed, a full refund will be issued to your original payment method within 3-5 business days.</p>
                <p style='margin-bottom: 0;'>If you have any questions about the cancellation or refund, please contact our customer service team.</p>
            </div>

            <p>We apologize for any inconvenience and hope to serve you better in the future. If you need to place a new order, please don't hesitate to visit our website.</p>
        </div>

        <div class='footer'>
            <p>© 2025 InnovaMedix Pharmaceuticals. All rights reserved.</p>
            <p style='font-size: 12px; margin-top: 10px;'>This is an automated cancellation notice. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";
        }

        // New Email Templates for Prescription and Inventory Management
        private string GetPrescriptionNotificationToAdminTemplate(string customerName, string customerEmail, string doctorName, string doctorLicense, int prescriptionId)
        {
            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>New Prescription Upload</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 20px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #049EBB 0%, #036B8A 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 24px; }}
        .content {{ padding: 40px 30px; }}
        .prescription-section {{ background-color: #e3f2fd; border: 1px solid #bbdefb; padding: 25px; border-radius: 8px; margin: 25px 0; }}
        .detail-row {{ display: flex; justify-content: space-between; margin-bottom: 10px; padding: 8px 0; border-bottom: 1px solid #dee2e6; }}
        .detail-row:last-child {{ border-bottom: none; }}
        .detail-label {{ font-weight: 600; color: #495057; }}
        .detail-value {{ color: #007bff; }}
        .action-section {{ background-color: #fff3cd; border: 1px solid #ffeaa7; padding: 20px; border-radius: 8px; margin: 25px 0; text-align: center; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>📋 New Prescription Upload</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>A new prescription requires verification</p>
        </div>
        
        <div class='content'>
            <p>Dear Admin,</p>
            <p>A new prescription has been uploaded and requires your verification.</p>

            <div class='prescription-section'>
                <h3 style='color: #1976d2; margin-top: 0;'>📋 Prescription Details</h3>
                <div class='detail-row'>
                    <span class='detail-label'>👤 Customer Name:</span>
                    <span class='detail-value'>{customerName}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📧 Customer Email:</span>
                    <span class='detail-value'>{customerEmail}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>👨‍⚕️ Doctor Name:</span>
                    <span class='detail-value'>{doctorName}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>🆔 Doctor License:</span>
                    <span class='detail-value'>{doctorLicense}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📋 Prescription ID:</span>
                    <span class='detail-value'>#{prescriptionId}</span>
                </div>
                <div class='detail-row'>
                    <span class='detail-label'>📅 Uploaded:</span>
                    <span class='detail-value'>{DateTime.Now:MMM dd, yyyy 'at' HH:mm}</span>
                </div>
            </div>

            <div class='action-section'>
                <h4 style='color: #856404; margin-top: 0;'>⚡ Action Required</h4>
                <p style='margin-bottom: 0;'>Please review and verify this prescription in the admin panel.</p>
            </div>

            <p>Thank you for maintaining the quality and safety of our pharmaceutical services.</p>
        </div>
        
        <div class='footer'>
            <p><strong>InnovaMedix Pharmaceuticals</strong></p>
            <p>Your trusted partner in healthcare</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetPrescriptionStatusUpdateEmailTemplate(string customerName, int prescriptionId, string status, string? rejectionReason)
        {
            var statusColors = new Dictionary<string, string>
            {
                { "Verified", "#28a745" },
                { "Rejected", "#dc3545" },
                { "Pending", "#ffc107" }
            };

            var statusIcons = new Dictionary<string, string>
            {
                { "Verified", "✅" },
                { "Rejected", "❌" },
                { "Pending", "⏳" }
            };

            var statusColor = statusColors.GetValueOrDefault(status, "#6c757d");
            var statusIcon = statusIcons.GetValueOrDefault(status, "📋");

            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Prescription Status Update</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 20px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #049EBB 0%, #036B8A 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 24px; }}
        .content {{ padding: 40px 30px; }}
        .status-section {{ background-color: {statusColor}20; border: 1px solid {statusColor}; padding: 25px; border-radius: 8px; margin: 25px 0; text-align: center; }}
        .status-badge {{ display: inline-block; background-color: {statusColor}; color: white; padding: 10px 20px; border-radius: 25px; font-weight: bold; font-size: 16px; }}
        .detail-row {{ display: flex; justify-content: space-between; margin-bottom: 10px; padding: 8px 0; border-bottom: 1px solid #dee2e6; }}
        .detail-row:last-child {{ border-bottom: none; }}
        .detail-label {{ font-weight: 600; color: #495057; }}
        .detail-value {{ color: #007bff; }}
        .reason-section {{ background-color: #fff3cd; border: 1px solid #ffeaa7; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>{statusIcon} Prescription Status Update</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Your prescription status has been updated</p>
        </div>
        
        <div class='content'>
            <p>Dear <strong>{customerName}</strong>,</p>
            <p>We're writing to inform you about the status of your prescription.</p>

            <div class='status-section'>
                <h3 style='color: {statusColor}; margin-top: 0;'>{statusIcon} Status Update</h3>
                <div class='status-badge'>{statusIcon} {status}</div>
            </div>

            <div class='detail-row'>
                <span class='detail-label'>📋 Prescription ID:</span>
                <span class='detail-value'>#{prescriptionId}</span>
            </div>
            <div class='detail-row'>
                <span class='detail-label'>📅 Updated:</span>
                <span class='detail-value'>{DateTime.Now:MMM dd, yyyy 'at' HH:mm}</span>
            </div>

            {(status == "Rejected" && !string.IsNullOrEmpty(rejectionReason) ? $@"
            <div class='reason-section'>
                <h4 style='color: #856404; margin-top: 0;'>📝 Rejection Reason</h4>
                <p style='margin-bottom: 0;'>{rejectionReason}</p>
            </div>" : "")}

            <p>Thank you for choosing InnovaMedix Pharmaceuticals for your healthcare needs.</p>
        </div>
        
        <div class='footer'>
            <p><strong>InnovaMedix Pharmaceuticals</strong></p>
            <p>Your trusted partner in healthcare</p>
        </div>
    </div>
</body>
</html>";
        }

        private string GetInventoryAlertEmailTemplate(string alertType, string productName, string message)
        {
            var alertColors = new Dictionary<string, string>
            {
                { "Low Stock", "#ffc107" },
                { "Expiring", "#fd7e14" },
                { "Out of Stock", "#dc3545" },
                { "Expired", "#dc3545" }
            };

            var alertIcons = new Dictionary<string, string>
            {
                { "Low Stock", "⚠️" },
                { "Expiring", "⏰" },
                { "Out of Stock", "❌" },
                { "Expired", "🚫" }
            };

            var alertColor = alertColors.GetValueOrDefault(alertType, "#6c757d");
            var alertIcon = alertIcons.GetValueOrDefault(alertType, "⚠️");

            return $@"
<!DOCTYPE html>
<html lang='en'>
<head>
    <meta charset='UTF-8'>
    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    <title>Inventory Alert</title>
    <style>
        body {{ font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; margin: 0; padding: 0; background-color: #f8f9fa; }}
        .container {{ max-width: 600px; margin: 0 auto; background-color: white; border-radius: 10px; overflow: hidden; box-shadow: 0 4px 20px rgba(0,0,0,0.1); }}
        .header {{ background: linear-gradient(135deg, #049EBB 0%, #036B8A 100%); color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 24px; }}
        .content {{ padding: 40px 30px; }}
        .alert-section {{ background-color: {alertColor}20; border: 1px solid {alertColor}; padding: 25px; border-radius: 8px; margin: 25px 0; text-align: center; }}
        .alert-badge {{ display: inline-block; background-color: {alertColor}; color: white; padding: 10px 20px; border-radius: 25px; font-weight: bold; font-size: 16px; }}
        .product-section {{ background-color: #f8f9fa; border: 1px solid #dee2e6; padding: 20px; border-radius: 8px; margin: 25px 0; }}
        .action-section {{ background-color: #e3f2fd; border: 1px solid #bbdefb; padding: 20px; border-radius: 8px; margin: 25px 0; text-align: center; }}
        .footer {{ background-color: #f8f9fa; padding: 25px; text-align: center; color: #6c757d; font-size: 14px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>{alertIcon} Inventory Alert</h1>
            <p style='margin: 10px 0 0 0; font-size: 16px; opacity: 0.9;'>Immediate attention required</p>
        </div>
        
        <div class='content'>
            <p>Dear Admin,</p>
            <p>An inventory alert has been generated that requires your immediate attention.</p>

            <div class='alert-section'>
                <h3 style='color: {alertColor}; margin-top: 0;'>{alertIcon} Alert Type</h3>
                <div class='alert-badge'>{alertIcon} {alertType}</div>
            </div>

            <div class='product-section'>
                <h4 style='color: #495057; margin-top: 0;'>📦 Product Information</h4>
                <p><strong>Product Name:</strong> {productName}</p>
                <p><strong>Alert Message:</strong> {message}</p>
                <p><strong>Generated:</strong> {DateTime.Now:MMM dd, yyyy 'at' HH:mm}</p>
            </div>

            <div class='action-section'>
                <h4 style='color: #1976d2; margin-top: 0;'>⚡ Action Required</h4>
                <p style='margin-bottom: 0;'>Please review this alert and take appropriate action in the inventory management system.</p>
            </div>

            <p>Thank you for maintaining optimal inventory levels.</p>
        </div>
        
        <div class='footer'>
            <p><strong>InnovaMedix Pharmaceuticals</strong></p>
            <p>Inventory Management System</p>
        </div>
    </div>
</body>
</html>";
        }
    }
}
