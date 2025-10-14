-- =============================================
-- Connection String Update Instructions
-- Server: DESKTOP-N6IL5IU\SQLEXPRESS
-- Database: medishop_manual
-- =============================================

-- STEP 1: Update your appsettings.json file
-- Replace the ConnectionStrings section with:

/*
{
  "ConnectionStrings": {
    "CandidateContext": "Server=DESKTOP-N6IL5IU\\SQLEXPRESS;Database=medishop_manual;Trusted_Connection=true;TrustServerCertificate=True;MultipleActiveResultSets=true;Encrypt=False"
  }
}
*/

-- STEP 1.1: IMPORTANT! Also update appsettings.Development.json
-- Replace the ConnectionStrings section with:

/*
{
  "ConnectionStrings": {
    "CandidateContext": "Server=DESKTOP-N6IL5IU\\SQLEXPRESS;Database=medishop_manual;Trusted_Connection=true;TrustServerCertificate=True;MultipleActiveResultSets=true;Encrypt=False"
  }
}
*/

-- STEP 2: Execute the main database setup script
-- Run the MANUAL_DATABASE_SETUP.sql script in SQL Server Management Studio

-- STEP 3: Verify database creation
-- Execute these queries to verify everything was created correctly:

USE medishop_manual;
GO

-- Check all tables were created
SELECT 
    TABLE_NAME as 'Table Name',
    TABLE_TYPE as 'Type'
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- Check migration history
SELECT 
    MigrationId,
    ProductVersion 
FROM __EFMigrationsHistory 
ORDER BY MigrationId;

-- Check admin users
SELECT 
    Id,
    Name,
    Email,
    Role,
    CreatedAt
FROM AdminLogins;

-- Check sample categories
SELECT 
    Id,
    Name,
    Description
FROM Categories;

-- Check sample shopkeepers
SELECT 
    Id,
    StoreName,
    OwnerName,
    Email,
    Status
FROM ShopKeepers;

-- Check sample products (with QR support)
SELECT 
    p.Id,
    p.Name,
    p.Price,
    p.IsApproved,
    c.Name as Category,
    s.StoreName
FROM Products p
LEFT JOIN Categories c ON p.CategoryId = c.Id
LEFT JOIN ShopKeepers s ON p.ShopKeeperId = s.Id;

PRINT '✅ Database verification complete!';
PRINT '🚀 You can now start your application with: dotnet run';
