# QR Code Medicine Verification System

## Overview
This system provides QR code generation and scanning functionality for medicine verification in the MediShop application. It allows customers to verify their medicine purchases by scanning QR codes on receipts.

## Features

### 🔍 QR Code Generation
- **Automatic Generation**: QR codes are automatically generated on all receipts/invoices
- **Shopkeeper Details**: Contains complete store information (name, license, address, contact)
- **Medicine Information**: Includes medicine details, batch numbers, expiry dates
- **Purchase Data**: Order number, date, customer email, total amount
- **Verification URL**: Direct link to verification system

### 📱 QR Code Scanner
- **Built-in Scanner**: HTML5 camera-based QR code scanner
- **Real-time Scanning**: Live camera feed with QR code detection
- **Manual Verification**: Alternative input method using order number and email
- **Camera Controls**: Start/stop scanner, switch between front/back cameras
- **Mobile Responsive**: Optimized for both desktop and mobile devices

### ✅ Verification System
- **Database Validation**: Verifies QR code data against database records
- **Store Verification**: Confirms shopkeeper license and store details
- **Medicine Details**: Shows complete medicine information with batch numbers
- **Purchase History**: Displays full order details and verification status

## Technical Implementation

### Files Created/Modified

#### New Files:
1. **`Models/QRCodeData.cs`** - Data model for QR code information
2. **`Services/QRCodeService.cs`** - QR code generation and validation service
3. **`Views/Home/QRScanner.cshtml`** - QR scanner interface
4. **`QR_CODE_SYSTEM_README.md`** - This documentation

#### Modified Files:
1. **`Views/Order/PrintInvoice.cshtml`** - Added QR code generation to receipts
2. **`Controllers/HomeController.cs`** - Added QR verification endpoints
3. **`Program.cs`** - Registered QRCodeService
4. **`Views/Shared/_Layout.cshtml`** - Added QR scanner navigation link
5. **`Views/Shared/_AdminLayout.cshtml`** - Added QR scanner to admin navigation

### API Endpoints

#### QR Code Verification
```
POST /Home/VerifyQRCode
Content-Type: application/json
Body: QRCodeData object
Response: { success: boolean, data: object, message: string }
```

#### Manual Order Verification
```
POST /Home/VerifyOrder
Content-Type: application/json
Body: { orderNumber: string, customerEmail: string }
Response: { success: boolean, data: object, message: string }
```

### QR Code Data Structure
```json
{
  "orderNumber": "ORD-123456-20250101",
  "shopKeeperName": "John Doe",
  "storeName": "Health Plus Pharmacy",
  "storeLicense": "PH123456",
  "storeAddress": "123 Main St, City",
  "storePhone": "+1234567890",
  "storeEmail": "store@example.com",
  "purchaseDate": "2025-01-01T10:30:00Z",
  "customerEmail": "customer@example.com",
  "medicines": [
    {
      "medicineName": "Paracetamol 500mg",
      "batchNumber": "BATCH123456",
      "expiryDate": "2027-01-01T00:00:00Z",
      "quantity": 2,
      "unitPrice": 5.99,
      "category": "Pain Relief"
    }
  ],
  "totalAmount": 11.98,
  "verificationUrl": "https://localhost:5000/Home/VerifyMedicine?orderNumber=ORD-123456&shopKeeperId=1"
}
```

## Usage Instructions

### For Customers:
1. **Purchase Medicine**: Complete your order through the website
2. **Receive Receipt**: Get receipt with QR code at checkout
3. **Scan QR Code**: 
   - Go to "🔍 Verify Medicine" in navigation
   - Click "Start Scanner" and allow camera access
   - Point camera at QR code on receipt
   - View verification results
4. **Manual Verification**: If scanning fails, enter order number and email manually

### For Shopkeepers:
1. **Generate Receipts**: QR codes are automatically included on all receipts
2. **Print Receipts**: QR codes are included in printable invoices
3. **Customer Support**: Help customers verify purchases using the scanner

### For Administrators:
1. **Access Scanner**: Available in admin panel navigation
2. **Verify Orders**: Can scan QR codes to verify customer purchases
3. **Monitor System**: Track QR code generation and verification

## Security Features

### Data Validation:
- QR code data format validation
- Database record verification
- Shopkeeper license matching
- Order existence confirmation

### Privacy Protection:
- No sensitive customer data in QR codes
- Encrypted verification URLs
- Secure API endpoints
- Session-based authentication

## Browser Compatibility

### QR Scanner Requirements:
- **Modern Browsers**: Chrome, Firefox, Safari, Edge
- **Camera Access**: HTTPS required for camera access
- **JavaScript**: ES6+ support required
- **Mobile Support**: iOS Safari, Android Chrome

### Fallback Options:
- Manual verification form
- Google Charts API for QR generation
- Responsive design for all devices

## Dependencies

### External Libraries:
- **jsQR**: QR code detection library
- **Google Charts API**: QR code generation service
- **Bootstrap Icons**: UI icons
- **HTML5 Camera API**: Device camera access

### Internal Services:
- **QRCodeService**: Core QR functionality
- **EmailService**: Notification system
- **Entity Framework**: Database operations

## Future Enhancements

### Planned Features:
1. **Offline Verification**: Cache verification data for offline use
2. **Batch Verification**: Scan multiple QR codes at once
3. **Analytics Dashboard**: Track verification statistics
4. **Mobile App**: Dedicated mobile application
5. **Blockchain Integration**: Immutable verification records

### Security Improvements:
1. **Digital Signatures**: Cryptographically signed QR codes
2. **Time-based Tokens**: Expiring verification URLs
3. **Rate Limiting**: Prevent abuse of verification system
4. **Audit Logging**: Track all verification attempts

## Troubleshooting

### Common Issues:

#### Camera Not Working:
- Ensure HTTPS connection
- Check browser permissions
- Try different browser
- Use manual verification

#### QR Code Not Scanning:
- Ensure good lighting
- Hold steady and close to camera
- Clean camera lens
- Try manual verification

#### Verification Failed:
- Check internet connection
- Verify order number format
- Confirm email address
- Contact customer support

## Support

For technical support or questions about the QR code system:
- **Email**: support@innovamedix.com
- **Documentation**: This README file
- **Code Comments**: Inline documentation in source files

---

**Version**: 1.0.0  
**Last Updated**: January 2025  
**Author**: MediShop Development Team
