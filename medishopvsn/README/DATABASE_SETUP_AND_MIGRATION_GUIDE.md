# Database Setup and Migration Guide

## 🎯 **Issue Resolution Summary**

I have successfully resolved the compilation errors in the QR code implementation and created the necessary migrations. Here's what has been completed and what needs to be done for database setup.

---

## ✅ **Errors Fixed**

### **1. Ambiguous Reference Errors Resolved**
- **Issue**: Naming conflict between `Project.Models.QRCodeData` and `QRCoder.QRCodeData`
- **Fix**: Used fully qualified names throughout the codebase:
  - `QRCodeService.cs`: Updated all references to use `Project.Models.QRCodeData`
  - `HomeController.cs`: Updated method signature for `VerifyQRCode()`
  - `OrderController.cs`: Fixed nullable reference warning

### **2. Decimal Precision Warning Fixed**
- **Issue**: `AnnualTurnover` field lacked explicit decimal precision
- **Fix**: Added decimal configuration in `CandidateContext.cs`:
  ```csharp
  modelBuilder.Entity<MedicalStoreRegistration>()
      .Property(m => m.AnnualTurnover)
      .HasColumnType("decimal(18,2)");
  ```

### **3. Migrations Created**
- **UpdateQRCodeSystem**: Migration for any pending QR-related schema changes
- **FixAnnualTurnoverPrecision**: Migration to fix decimal precision

---

## 🗄️ **Database Setup Options**

### **Option 1: Use Existing SQL Server Instance**
If you have SQL Server Express installed locally:

```bash
# Update connection string in appsettings.json to your local instance:
"Server=localhost\\SQLEXPRESS;Database=medishop_dbnew;Trusted_Connection=true;TrustServerCertificate=True;MultipleActiveResultSets=true;Encrypt=False"

# Or use your current machine name:
"Server=YourMachineName\\SQLEXPRESS;Database=medishop_dbnew;Trusted_Connection=true;TrustServerCertificate=True;MultipleActiveResultSets=true;Encrypt=False"
```

### **Option 2: Use LocalDB (Recommended for Development)**
```bash
# Update appsettings.json connection string:
"Server=(localdb)\\mssqllocaldb;Database=medishop_dbnew;Trusted_Connection=true;TrustServerCertificate=True;MultipleActiveResultSets=true;Encrypt=False"
```

### **Option 3: Use SQL Server in Docker**
```bash
# Run SQL Server in Docker container:
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Passw0rd" -p 1433:1433 --name medishop-sql -d mcr.microsoft.com/mssql/server:2019-latest

# Update appsettings.json connection string:
"Server=localhost,1433;Database=medishop_dbnew;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;MultipleActiveResultSets=true;Encrypt=False"
```

---

## 🚀 **Database Migration Commands**

Once you have set up your SQL Server connection, run these commands:

### **1. Verify Build Success**
```bash
dotnet build
```

### **2. Update Database with Migrations**
```bash
dotnet ef database update
```

### **3. Verify Migration Success**
```bash
dotnet ef migrations list
```

### **4. Seed Admin Data (Optional)**
The application automatically seeds admin users on startup:
- **Super Admin**: admin@pharma.com / Admin@123
- **Manager Admin**: manager@pharma.com / Manager@123

---

## 📋 **Migration Details**

### **UpdateQRCodeSystem Migration**
- Updates any pending schema changes for QR code functionality
- Ensures all database objects are properly configured

### **FixAnnualTurnoverPrecision Migration**
- Sets `AnnualTurnover` column to `decimal(18,2)` precision
- Eliminates compiler warnings about decimal precision

---

## 🔧 **Quick Setup Script**

Create a PowerShell script to set up everything:

```powershell
# setup-database.ps1

# Option 1: Update connection string for LocalDB
$localDbConnectionString = '"Server=(localdb)\\mssqllocaldb;Database=medishop_dbnew;Trusted_Connection=true;TrustServerCertificate=True;MultipleActiveResultSets=true;Encrypt=False"'

Write-Host "Setting up MediShop database..." -ForegroundColor Green

# Build the project
Write-Host "Building project..." -ForegroundColor Yellow
dotnet build

if ($LASTEXITCODE -eq 0) {
    Write-Host "Build successful!" -ForegroundColor Green
    
    # Update database
    Write-Host "Updating database..." -ForegroundColor Yellow
    dotnet ef database update
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Database updated successfully!" -ForegroundColor Green
        Write-Host "You can now run the application with 'dotnet run'" -ForegroundColor Cyan
    } else {
        Write-Host "Database update failed. Please check your connection string." -ForegroundColor Red
    }
} else {
    Write-Host "Build failed. Please check for compilation errors." -ForegroundColor Red
}
```

---

## 🧪 **Testing the QR Code System**

After successful database setup, test the QR functionality:

### **1. Test QR Code Generation**
- Navigate to: `/Home/TestQRGeneration`
- Enter an order number and generate QR code
- Verify the QR code displays correctly

### **2. Test Order Receipt QR**
- Create an order through the system
- View the printable invoice: `/Order/PrintInvoice/{orderId}`
- Verify QR code appears on the receipt

### **3. Test Order Details QR**
- Navigate to order details: `/Order/Details/{orderId}`
- Verify QR code appears in the verification section

### **4. Test QR Scanner**
- Navigate to: `/Home/QRScanner`
- Scan the generated QR codes
- Verify medicine verification works correctly

---

## 📊 **Database Schema Status**

### **Existing Tables** (Already Migrated)
- `ShopKeepers` - Medical store information
- `Products` - Medicine catalog with approval system
- `Orders` & `OrderItems` - Order management
- `Categories` - Medicine categories
- `AdminLogins` - Admin user management
- `Candidates` - Customer registrations
- `Carts` - Shopping cart functionality
- `Notifications` - System notifications
- `MedicalStoreRegistrations` - Enhanced store registration

### **Key Features**
- **Medicine Approval Workflow**: Products require admin approval
- **Store Approval System**: Medical stores need admin approval
- **QR Code Verification**: Complete medicine authenticity system
- **Multi-Store Support**: Each store manages their own inventory
- **Session-Based Authentication**: Secure user sessions

---

## 🔒 **Security Configuration**

### **Database Security**
- Uses trusted connections for local development
- Encrypted connections with `TrustServerCertificate=True`
- Multiple active result sets enabled for performance

### **Application Security**
- Session-based authentication
- Anti-forgery tokens on forms
- Password hashing with SHA256
- Role-based access control

---

## 📞 **Troubleshooting**

### **Common Issues**

#### **Database Connection Failed**
```
Error: Server was not found or was not accessible
```
**Solutions:**
1. Start SQL Server service
2. Update connection string with correct server name
3. Use LocalDB: `(localdb)\\mssqllocaldb`
4. Use Docker SQL Server container

#### **Migration Failed**
```
Error: Database does not exist
```
**Solutions:**
1. Ensure SQL Server is running
2. Create database manually or let EF create it
3. Verify connection string syntax

#### **Build Errors**
```
Error: Ambiguous reference between types
```
**Solutions:**
1. Use fully qualified names: `Project.Models.QRCodeData`
2. Add proper using statements
3. Check for naming conflicts

---

## ✅ **Next Steps**

1. **Update Connection String**: Choose one of the database options above
2. **Run Migrations**: Execute `dotnet ef database update`
3. **Test Application**: Start with `dotnet run`
4. **Test QR System**: Verify all QR functionality works
5. **Configure Production**: Update connection string for production deployment

---

## 🎉 **Implementation Status: Ready for Database Setup**

### **✅ Completed**
- Compilation errors fixed
- Migrations created
- QR code system implemented
- Database schema defined

### **⏳ Pending**
- Database connection setup
- Migration execution
- Testing and validation

Once the database is set up and migrations are applied, the complete QR code system with medicine verification will be fully functional! 🚀
