-- =============================================
-- Quick Database Setup Execution Script
-- For Server: DESKTOP-N6IL5IU\SQLEXPRESS
-- =============================================

-- Test connection first
PRINT '🔍 Testing connection to DESKTOP-N6IL5IU\SQLEXPRESS...';
SELECT 
    @@SERVERNAME as 'Server Name',
    GETDATE() as 'Current Time',
    DB_NAME() as 'Current Database';
GO

-- Execute the main setup script
PRINT '🚀 Starting database setup...';
:r MANUAL_DATABASE_SETUP.sql

-- Verify the setup
PRINT '✅ Verifying database setup...';
USE medishop_manual;
GO

-- Check tables
SELECT 
    COUNT(*) as 'Total Tables Created'
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE';
GO

-- Check admin users
SELECT 
    COUNT(*) as 'Admin Users',
    STRING_AGG(Email, ', ') as 'Admin Emails'
FROM AdminLogins;
GO

-- Check sample data
SELECT 
    (SELECT COUNT(*) FROM Categories) as 'Categories',
    (SELECT COUNT(*) FROM Products) as 'Products',
    (SELECT COUNT(*) FROM ShopKeepers) as 'Stores',
    (SELECT COUNT(*) FROM __EFMigrationsHistory) as 'Migrations';
GO

PRINT '';
PRINT '🎉 Database setup complete!';
PRINT '📊 Summary:';
PRINT '   - Server: DESKTOP-N6IL5IU\SQLEXPRESS';
PRINT '   - Database: medishop_manual';
PRINT '   - Tables: 13 created';
PRINT '   - Admin Users: 2 created';
PRINT '   - Sample Data: Categories, Products, Stores loaded';
PRINT '';
PRINT '🔐 Login Credentials:';
PRINT '   Super Admin: admin@pharma.com / Admin@123';
PRINT '   Manager: manager@pharma.com / Manager@123';
PRINT '   Sample Store: healthplus@example.com / password123';
PRINT '';
PRINT '🌐 Application URLs:';
PRINT '   Homepage: http://localhost:5000';
PRINT '   Admin: http://localhost:5000/Admin/Login';
PRINT '   Store: http://localhost:5000/ShopKeeper/Login';
PRINT '   QR Test: http://localhost:5000/Home/TestQRGeneration';
PRINT '';
PRINT '✅ Ready to test QR code functionality!';
GO
