using System.ComponentModel.DataAnnotations;

namespace Project.Models
{
    public class QRCodeData
    {
        public string OrderNumber { get; set; } = string.Empty;
        public string ShopKeeperName { get; set; } = string.Empty;
        public string StoreName { get; set; } = string.Empty;
        public string StoreLicense { get; set; } = string.Empty;
        public string StoreAddress { get; set; } = string.Empty;
        public string StorePhone { get; set; } = string.Empty;
        public string StoreEmail { get; set; } = string.Empty;
        public DateTime PurchaseDate { get; set; }
        public string CustomerEmail { get; set; } = string.Empty;
        public List<QRMedicineItem> Medicines { get; set; } = new List<QRMedicineItem>();
        public decimal TotalAmount { get; set; }
        public string VerificationUrl { get; set; } = string.Empty;
    }

    public class QRMedicineItem
    {
        public string MedicineName { get; set; } = string.Empty;
        public string BatchNumber { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string Category { get; set; } = string.Empty;
    }
}
