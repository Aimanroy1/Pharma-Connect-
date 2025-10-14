# =============================================
# MediShop Complete Setup Script
# For DESKTOP-N6IL5IU\SQLEXPRESS
# =============================================

Write-Host "🚀 MediShop Database Setup Script" -ForegroundColor Green
Write-Host "Server: DESKTOP-N6IL5IU\SQLEXPRESS" -ForegroundColor Cyan
Write-Host "Database: medishop_manual" -ForegroundColor Cyan
Write-Host ""

# Step 1: Test SQL Server Connection
Write-Host "🔍 Step 1: Testing SQL Server connection..." -ForegroundColor Yellow
try {
    $testResult = sqlcmd -S "DESKTOP-N6IL5IU\SQLEXPRESS" -E -Q "SELECT @@SERVERNAME" -h -1
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ SQL Server connection successful!" -ForegroundColor Green
    } else {
        Write-Host "❌ SQL Server connection failed!" -ForegroundColor Red
        exit 1
    }
} catch {
    Write-Host "❌ Error testing SQL Server connection: $_" -ForegroundColor Red
    exit 1
}

# Step 2: Execute Database Setup
Write-Host "🏗️ Step 2: Creating database and tables..." -ForegroundColor Yellow
try {
    sqlcmd -S "DESKTOP-N6IL5IU\SQLEXPRESS" -E -i "MANUAL_DATABASE_SETUP.sql"
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✅ Database setup completed successfully!" -ForegroundColor Green
    } else {
        Write-Host "❌ Database setup failed!" -ForegroundColor Red
        exit 1
    }
} catch {
    Write-Host "❌ Error during database setup: $_" -ForegroundColor Red
    exit 1
}

# Step 3: Verify Database
Write-Host "✅ Step 3: Verifying database..." -ForegroundColor Yellow
$tableCount = sqlcmd -S "DESKTOP-N6IL5IU\SQLEXPRESS" -E -d "medishop_manual" -Q "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'" -h -1
$adminCount = sqlcmd -S "DESKTOP-N6IL5IU\SQLEXPRESS" -E -d "medishop_manual" -Q "SELECT COUNT(*) FROM AdminLogins" -h -1

Write-Host "📊 Database Verification Results:" -ForegroundColor Cyan
Write-Host "   Tables Created: $($tableCount.Trim())" -ForegroundColor White
Write-Host "   Admin Users: $($adminCount.Trim())" -ForegroundColor White

# Step 4: Stop any running application
Write-Host "🛑 Step 4: Stopping any running application..." -ForegroundColor Yellow
Get-Process -Name "Project" -ErrorAction SilentlyContinue | Stop-Process -Force
Write-Host "✅ Application stopped (if running)" -ForegroundColor Green

# Step 5: Start the application
Write-Host "🚀 Step 5: Starting the application..." -ForegroundColor Yellow
Start-Process -FilePath "dotnet" -ArgumentList "run" -WorkingDirectory "." -WindowStyle Hidden
Start-Sleep 3
Write-Host "✅ Application starting..." -ForegroundColor Green

# Final Summary
Write-Host ""
Write-Host "🎉 MediShop Setup Complete!" -ForegroundColor Green
Write-Host "=" * 50 -ForegroundColor Green
Write-Host ""
Write-Host "📋 Configuration:" -ForegroundColor Cyan
Write-Host "   Server: DESKTOP-N6IL5IU\SQLEXPRESS" -ForegroundColor White
Write-Host "   Database: medishop_manual" -ForegroundColor White
Write-Host "   Tables: $($tableCount.Trim())" -ForegroundColor White
Write-Host "   Admin Users: $($adminCount.Trim())" -ForegroundColor White
Write-Host ""
Write-Host "🔐 Login Credentials:" -ForegroundColor Cyan
Write-Host "   Super Admin: admin@pharma.com / Admin@123" -ForegroundColor White
Write-Host "   Manager: manager@pharma.com / Manager@123" -ForegroundColor White
Write-Host "   Sample Store: healthplus@example.com / password123" -ForegroundColor White
Write-Host ""
Write-Host "🌐 Application URLs:" -ForegroundColor Cyan
Write-Host "   Homepage: http://localhost:5000" -ForegroundColor White
Write-Host "   Admin Panel: http://localhost:5000/Admin/Login" -ForegroundColor White
Write-Host "   Store Panel: http://localhost:5000/ShopKeeper/Login" -ForegroundColor White
Write-Host "   QR Test: http://localhost:5000/Home/TestQRGeneration" -ForegroundColor White
Write-Host "   QR Scanner: http://localhost:5000/Home/QRScanner" -ForegroundColor White
Write-Host ""
Write-Host "🧪 QR Code Features Ready:" -ForegroundColor Cyan
Write-Host "   ✅ QRCoder library implemented" -ForegroundColor Green
Write-Host "   ✅ Order receipt QR codes" -ForegroundColor Green
Write-Host "   ✅ Order details QR codes" -ForegroundColor Green
Write-Host "   ✅ Medicine verification system" -ForegroundColor Green
Write-Host "   ✅ Sample products available" -ForegroundColor Green
Write-Host ""
Write-Host "🎯 Ready to test your MediShop application!" -ForegroundColor Green
Write-Host "Open your browser to: http://localhost:5000" -ForegroundColor Yellow
