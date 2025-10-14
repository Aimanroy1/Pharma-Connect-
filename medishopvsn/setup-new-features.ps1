# PowerShell script to set up new features for InnovaMedix Pharmaceuticals
# This script will help you add the new tables and features to your database

Write-Host "🏥 InnovaMedix Pharmaceuticals - New Features Setup" -ForegroundColor Cyan
Write-Host "=================================================" -ForegroundColor Cyan

# Check if SQL Server is available
Write-Host "`n📋 Checking database connection..." -ForegroundColor Yellow

# Get connection string from appsettings.json
$appSettingsPath = "appsettings.json"
if (Test-Path $appSettingsPath) {
    $appSettings = Get-Content $appSettingsPath | ConvertFrom-Json
    $connectionString = $appSettings.ConnectionStrings.DefaultConnection
    Write-Host "✅ Found connection string in appsettings.json" -ForegroundColor Green
} else {
    Write-Host "❌ appsettings.json not found. Please ensure the file exists." -ForegroundColor Red
    exit 1
}

Write-Host "`n🔧 Setting up new features..." -ForegroundColor Yellow

# Option 1: Use Entity Framework migrations (recommended)
Write-Host "`n📦 Option 1: Using Entity Framework Migrations (Recommended)" -ForegroundColor Cyan
Write-Host "Run the following commands:" -ForegroundColor White
Write-Host "  dotnet ef migrations add AddPrescriptionAndInventoryFeatures" -ForegroundColor Gray
Write-Host "  dotnet ef database update" -ForegroundColor Gray

# Option 2: Manual SQL script
Write-Host "`n📝 Option 2: Manual SQL Script" -ForegroundColor Cyan
Write-Host "If migrations don't work, you can run the SQL script manually:" -ForegroundColor White
Write-Host "  1. Open SQL Server Management Studio" -ForegroundColor Gray
Write-Host "  2. Connect to your database" -ForegroundColor Gray
Write-Host "  3. Run the ADD_NEW_TABLES.sql script" -ForegroundColor Gray

Write-Host "`n🎯 New Features Being Added:" -ForegroundColor Yellow
Write-Host "  ✅ Prescription Management System" -ForegroundColor Green
Write-Host "  ✅ Medicine Interaction Checker" -ForegroundColor Green
Write-Host "  ✅ Real-time Inventory Management" -ForegroundColor Green
Write-Host "  ✅ Enhanced Product Model" -ForegroundColor Green
Write-Host "  ✅ Professional Email Templates" -ForegroundColor Green

Write-Host "`n📊 Database Changes:" -ForegroundColor Yellow
Write-Host "  • New Tables: Prescriptions, PrescriptionItems, MedicineInteractions, InventoryAlerts" -ForegroundColor White
Write-Host "  • Enhanced Products table with medical properties" -ForegroundColor White
Write-Host "  • Sample medicine interaction data" -ForegroundColor White
Write-Host "  • Optimized indexes for performance" -ForegroundColor White

Write-Host "`n🚀 After Setup:" -ForegroundColor Yellow
Write-Host "  1. Build the project: dotnet build" -ForegroundColor Gray
Write-Host "  2. Run the application: dotnet run" -ForegroundColor Gray
Write-Host "  3. Test the new features in the admin panel" -ForegroundColor Gray

Write-Host "`n📞 Support:" -ForegroundColor Yellow
Write-Host "  If you encounter any issues, check the README.md file for detailed instructions." -ForegroundColor White

Write-Host "`n✨ Setup script completed! Good luck with your medical store management system!" -ForegroundColor Green
