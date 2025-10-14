-- =============================================
-- Multi-Medical Store Platform Database Setup
-- =============================================
-- This script creates all necessary tables for the pharmaceutical website
-- Run this script in SQL Server Management Studio or via sqlcmd

USE [project44]
GO

-- =============================================
-- 1. Create ShopKeepers Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'ShopKeepers')
BEGIN
    CREATE TABLE ShopKeepers (
        Id int IDENTITY(1,1) PRIMARY KEY,
        StoreName nvarchar(max) NOT NULL,
        OwnerName nvarchar(max) NOT NULL,
        Email nvarchar(max) NOT NULL,
        Phone nvarchar(max) NOT NULL,
        Password nvarchar(max) NOT NULL,
        Address nvarchar(max) NOT NULL,
        City nvarchar(max) NOT NULL,
        LicenseNumber nvarchar(max) NOT NULL,
        Status nvarchar(max) NOT NULL DEFAULT 'Pending',
        CreatedAt datetime2 NOT NULL DEFAULT GETDATE(),
        UpdatedAt datetime2 NULL
    )
    PRINT 'ShopKeepers table created successfully'
END
ELSE
BEGIN
    PRINT 'ShopKeepers table already exists'
END
GO

-- =============================================
-- 2. Update Products Table (Add new columns)
-- =============================================
-- Check if columns exist before adding them
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Products' AND COLUMN_NAME = 'ShopKeeperId')
BEGIN
    ALTER TABLE Products ADD ShopKeeperId int NULL
    PRINT 'Added ShopKeeperId column to Products table'
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Products' AND COLUMN_NAME = 'Price')
BEGIN
    ALTER TABLE Products ADD Price decimal(18,2) NOT NULL DEFAULT 0
    PRINT 'Added Price column to Products table'
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Products' AND COLUMN_NAME = 'StockQuantity')
BEGIN
    ALTER TABLE Products ADD StockQuantity int NOT NULL DEFAULT 0
    PRINT 'Added StockQuantity column to Products table'
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Products' AND COLUMN_NAME = 'IsActive')
BEGIN
    ALTER TABLE Products ADD IsActive bit NOT NULL DEFAULT 1
    PRINT 'Added IsActive column to Products table'
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Products' AND COLUMN_NAME = 'CreatedAt')
BEGIN
    ALTER TABLE Products ADD CreatedAt datetime2 NOT NULL DEFAULT GETDATE()
    PRINT 'Added CreatedAt column to Products table'
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Products' AND COLUMN_NAME = 'UpdatedAt')
BEGIN
    ALTER TABLE Products ADD UpdatedAt datetime2 NULL
    PRINT 'Added UpdatedAt column to Products table'
END
GO

-- =============================================
-- 3. Create Carts Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Carts')
BEGIN
    CREATE TABLE Carts (
        Id int IDENTITY(1,1) PRIMARY KEY,
        ProductId int NOT NULL,
        Quantity int NOT NULL,
        Price decimal(18,2) NOT NULL,
        SessionId nvarchar(max) NULL,
        ShopKeeperId int NULL,
        CreatedAt datetime2 NOT NULL DEFAULT GETDATE(),
        UpdatedAt datetime2 NULL,
        FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE CASCADE,
        FOREIGN KEY (ShopKeeperId) REFERENCES ShopKeepers(Id) ON DELETE NO ACTION
    )
    PRINT 'Carts table created successfully'
END
ELSE
BEGIN
    PRINT 'Carts table already exists'
END
GO

-- =============================================
-- 4. Create Orders Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Orders')
BEGIN
    CREATE TABLE Orders (
        Id int IDENTITY(1,1) PRIMARY KEY,
        OrderNumber nvarchar(max) NOT NULL,
        ShopKeeperId int NOT NULL,
        CustomerName nvarchar(max) NOT NULL,
        CustomerEmail nvarchar(max) NOT NULL,
        CustomerPhone nvarchar(max) NOT NULL,
        DeliveryAddress nvarchar(max) NOT NULL,
        City nvarchar(max) NOT NULL,
        TotalAmount decimal(18,2) NOT NULL,
        TaxAmount decimal(18,2) NOT NULL,
        FinalAmount decimal(18,2) NOT NULL,
        Status nvarchar(max) NOT NULL DEFAULT 'Pending',
        Notes nvarchar(max) NULL,
        CreatedAt datetime2 NOT NULL DEFAULT GETDATE(),
        UpdatedAt datetime2 NULL,
        DeliveredAt datetime2 NULL,
        FOREIGN KEY (ShopKeeperId) REFERENCES ShopKeepers(Id) ON DELETE CASCADE
    )
    PRINT 'Orders table created successfully'
END
ELSE
BEGIN
    PRINT 'Orders table already exists'
END
GO

-- =============================================
-- 5. Create OrderItems Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'OrderItems')
BEGIN
    CREATE TABLE OrderItems (
        Id int IDENTITY(1,1) PRIMARY KEY,
        OrderId int NOT NULL,
        ProductId int NOT NULL,
        ProductName nvarchar(max) NOT NULL,
        Quantity int NOT NULL,
        UnitPrice decimal(18,2) NOT NULL,
        TotalPrice decimal(18,2) NOT NULL,
        FOREIGN KEY (OrderId) REFERENCES Orders(Id) ON DELETE CASCADE,
        FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE CASCADE
    )
    PRINT 'OrderItems table created successfully'
END
ELSE
BEGIN
    PRINT 'OrderItems table already exists'
END
GO

-- =============================================
-- 6. Add Foreign Key Constraint for Products.ShopKeeperId
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Products_ShopKeepers_ShopKeeperId')
BEGIN
    ALTER TABLE Products 
    ADD CONSTRAINT FK_Products_ShopKeepers_ShopKeeperId 
    FOREIGN KEY (ShopKeeperId) REFERENCES ShopKeepers(Id) ON DELETE NO ACTION
    PRINT 'Added foreign key constraint for Products.ShopKeeperId'
END
ELSE
BEGIN
    PRINT 'Foreign key constraint already exists'
END
GO

-- =============================================
-- 7. Create Indexes for Better Performance
-- =============================================
-- Index on ShopKeepers.Email for faster lookups (using nvarchar(255) instead of nvarchar(max))
-- Note: nvarchar(max) cannot be used in indexes, so we'll skip this index
-- IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ShopKeepers_Email')
-- BEGIN
--     CREATE INDEX IX_ShopKeepers_Email ON ShopKeepers(Email)
--     PRINT 'Created index on ShopKeepers.Email'
-- END

-- Index on Carts.SessionId for faster cart lookups (commented out due to nvarchar(max))
-- IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Carts_SessionId')
-- BEGIN
--     CREATE INDEX IX_Carts_SessionId ON Carts(SessionId)
--     PRINT 'Created index on Carts.SessionId'
-- END

-- Index on Orders.OrderNumber for faster order lookups (commented out due to nvarchar(max))
-- IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Orders_OrderNumber')
-- BEGIN
--     CREATE INDEX IX_Orders_OrderNumber ON Orders(OrderNumber)
--     PRINT 'Created index on Orders.OrderNumber'
-- END

-- Index on Products.ShopKeeperId for faster product filtering
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Products_ShopKeeperId')
BEGIN
    CREATE INDEX IX_Products_ShopKeeperId ON Products(ShopKeeperId)
    PRINT 'Created index on Products.ShopKeeperId'
END
GO

-- =============================================
-- 8. Insert Sample Data (Data Seeding)
-- =============================================

-- Insert sample shopkeeper
IF NOT EXISTS (SELECT * FROM ShopKeepers WHERE Email = 'pharmacy@medstore.com')
BEGIN
    INSERT INTO ShopKeepers (StoreName, OwnerName, Email, Phone, Password, Address, City, LicenseNumber, Status, CreatedAt)
    VALUES ('MediCare Pharmacy', 'Dr. Ahmed Hassan', 'pharmacy@medstore.com', '03001234567', 'pharmacy123', '123 Health Street, Block 6', 'Karachi', 'PH-LIC-2024-001', 'Approved', GETDATE())
    PRINT 'Sample shopkeeper inserted: MediCare Pharmacy'
END

-- Insert sample category if it doesn't exist
IF NOT EXISTS (SELECT * FROM Categories WHERE Name = 'Medicines')
BEGIN
    INSERT INTO Categories (Name) VALUES ('Medicines')
    PRINT 'Sample category inserted: Medicines'
END

-- Insert another category
IF NOT EXISTS (SELECT * FROM Categories WHERE Name = 'Medical Equipment')
BEGIN
    INSERT INTO Categories (Name) VALUES ('Medical Equipment')
    PRINT 'Sample category inserted: Medical Equipment'
END

-- Insert sample products
IF NOT EXISTS (SELECT * FROM Products WHERE Name = 'Paracetamol 500mg')
BEGIN
    DECLARE @ShopKeeperId int = (SELECT Id FROM ShopKeepers WHERE Email = 'pharmacy@medstore.com')
    DECLARE @CategoryId int = (SELECT Id FROM Categories WHERE Name = 'Medicines')
    
    INSERT INTO Products (Name, Description, Image, CategoryId, ShopKeeperId, Price, StockQuantity, IsActive, CreatedAt)
    VALUES ('Paracetamol 500mg', 'Pain relief and fever reducer tablets', '/uploads/paracetamol.jpg', @CategoryId, @ShopKeeperId, 25.50, 500, 1, GETDATE())
    PRINT 'Sample product inserted: Paracetamol 500mg'
END

-- Insert another sample product
IF NOT EXISTS (SELECT * FROM Products WHERE Name = 'Digital Thermometer')
BEGIN
    DECLARE @ShopKeeperId2 int = (SELECT Id FROM ShopKeepers WHERE Email = 'pharmacy@medstore.com')
    DECLARE @CategoryId2 int = (SELECT Id FROM Categories WHERE Name = 'Medical Equipment')
    
    INSERT INTO Products (Name, Description, Image, CategoryId, ShopKeeperId, Price, StockQuantity, IsActive, CreatedAt)
    VALUES ('Digital Thermometer', 'Fast and accurate digital thermometer for home use', '/uploads/thermometer.jpg', @CategoryId2, @ShopKeeperId2, 850.00, 50, 1, GETDATE())
    PRINT 'Sample product inserted: Digital Thermometer'
END
GO

-- =============================================
-- 9. Verification Queries
-- =============================================
PRINT '============================================='
PRINT 'Database Setup Complete!'
PRINT '============================================='

-- Show all tables
PRINT 'Tables created:'
SELECT name FROM sys.tables WHERE name IN ('ShopKeepers', 'Carts', 'Orders', 'OrderItems', 'Products', 'Categories')
ORDER BY name

-- Show table row counts
PRINT 'Table row counts:'
SELECT 
    'ShopKeepers' as TableName, COUNT(*) as [RowCount] FROM ShopKeepers
UNION ALL
SELECT 
    'Products' as TableName, COUNT(*) as [RowCount] FROM Products
UNION ALL
SELECT 
    'Carts' as TableName, COUNT(*) as [RowCount] FROM Carts
UNION ALL
SELECT 
    'Orders' as TableName, COUNT(*) as [RowCount] FROM Orders
UNION ALL
SELECT 
    'OrderItems' as TableName, COUNT(*) as [RowCount] FROM OrderItems

PRINT '============================================='
PRINT 'Setup completed successfully!'
PRINT 'You can now run your application.'
PRINT '============================================='
