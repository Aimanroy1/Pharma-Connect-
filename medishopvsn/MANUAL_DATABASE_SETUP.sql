-- =============================================
-- MediShop Complete Database Setup Script
-- Manual Database Creation with All Tables
-- Server: DESKTOP-N6IL5IU\SQLEXPRESS
-- Database: medishop_manual
-- =============================================

-- Create Database
USE master;
GO

-- Drop existing database if it exists
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'medishop_manual')
BEGIN
    PRINT 'Dropping existing medishop_manual database...';
    ALTER DATABASE medishop_manual SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE medishop_manual;
    PRINT 'Existing database dropped.';
END
GO

-- Create new database
PRINT 'Creating new medishop_manual database...';
CREATE DATABASE medishop_manual;
GO

USE medishop_manual;
GO

PRINT 'Using medishop_manual database...';
GO

-- =============================================
-- 1. Create Migration History Table
-- =============================================
CREATE TABLE [__EFMigrationsHistory] (
    [MigrationId] nvarchar(150) NOT NULL,
    [ProductVersion] nvarchar(32) NOT NULL,
    CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
);
GO

-- =============================================
-- 2. Create Categories Table
-- =============================================
CREATE TABLE [Categories] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [Image] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
);
GO

-- =============================================
-- 3. Create AdminLogins Table
-- =============================================
CREATE TABLE [AdminLogins] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Password] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [Role] nvarchar(max) NOT NULL DEFAULT 'Admin',
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_AdminLogins] PRIMARY KEY ([Id])
);
GO

-- =============================================
-- 4. Create ShopKeepers Table
-- =============================================
CREATE TABLE [ShopKeepers] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [StoreName] nvarchar(max) NOT NULL,
    [OwnerName] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Password] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [City] nvarchar(max) NOT NULL,
    [LicenseNumber] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL DEFAULT 'Pending',
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_ShopKeepers] PRIMARY KEY ([Id])
);
GO

-- =============================================
-- 5. Create Products Table (with QR Code Support)
-- =============================================
CREATE TABLE [Products] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [Image] nvarchar(max) NOT NULL,
    [CategoryId] int NOT NULL,
    [ShopKeeperId] int NULL,
    [Price] decimal(18,2) NOT NULL,
    [StockQuantity] int NOT NULL,
    [IsActive] bit NOT NULL DEFAULT 1,
    [IsApproved] bit NOT NULL DEFAULT 0,
    [ApprovedAt] datetime2 NULL,
    [ApprovedBy] int NULL,
    [RejectionReason] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Products_ShopKeepers_ShopKeeperId] FOREIGN KEY ([ShopKeeperId]) REFERENCES [ShopKeepers] ([Id]),
    CONSTRAINT [FK_Products_AdminLogins_ApprovedBy] FOREIGN KEY ([ApprovedBy]) REFERENCES [AdminLogins] ([Id])
);
GO

-- =============================================
-- 6. Create Candidates Table
-- =============================================
CREATE TABLE [Candidates] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Password] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    [UpdatedAt] datetime2 NULL,
    CONSTRAINT [PK_Candidates] PRIMARY KEY ([Id])
);
GO

-- =============================================
-- 7. Create Contacts Table
-- =============================================
CREATE TABLE [Contacts] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Name] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Subject] nvarchar(max) NOT NULL,
    [Message] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_Contacts] PRIMARY KEY ([Id])
);
GO

-- =============================================
-- 8. Create Quotes Table
-- =============================================
CREATE TABLE [Quotes] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Full_Name] nvarchar(max) NOT NULL,
    [Company_Name] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Comments] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_Quotes] PRIMARY KEY ([Id])
);
GO

-- =============================================
-- 9. Create Carts Table
-- =============================================
CREATE TABLE [Carts] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [ProductId] int NOT NULL,
    [Quantity] int NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [SessionId] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_Carts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Carts_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);
GO

-- =============================================
-- 10. Create Orders Table
-- =============================================
CREATE TABLE [Orders] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [OrderNumber] nvarchar(max) NOT NULL,
    [ShopKeeperId] int NOT NULL,
    [CustomerName] nvarchar(max) NOT NULL,
    [CustomerEmail] nvarchar(max) NOT NULL,
    [CustomerPhone] nvarchar(max) NOT NULL,
    [DeliveryAddress] nvarchar(max) NOT NULL,
    [City] nvarchar(max) NOT NULL,
    [TotalAmount] decimal(18,2) NOT NULL,
    [TaxAmount] decimal(18,2) NOT NULL,
    [FinalAmount] decimal(18,2) NOT NULL,
    [Status] nvarchar(max) NOT NULL DEFAULT 'Pending',
    [Notes] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    [UpdatedAt] datetime2 NULL,
    [DeliveredAt] datetime2 NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Orders_ShopKeepers_ShopKeeperId] FOREIGN KEY ([ShopKeeperId]) REFERENCES [ShopKeepers] ([Id]) ON DELETE CASCADE
);
GO

-- =============================================
-- 11. Create OrderItems Table
-- =============================================
CREATE TABLE [OrderItems] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [OrderId] int NOT NULL,
    [ProductId] int NOT NULL,
    [ProductName] nvarchar(max) NOT NULL,
    [Quantity] int NOT NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [TotalPrice] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_OrderItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrderItems_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrderItems_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);
GO

-- =============================================
-- 12. Create Notifications Table
-- =============================================
CREATE TABLE [Notifications] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [CandidateId] int NULL,
    [AdminId] int NULL,
    [Title] nvarchar(max) NOT NULL,
    [Message] nvarchar(max) NOT NULL,
    [Type] nvarchar(max) NOT NULL DEFAULT 'Info',
    [IsRead] bit NOT NULL DEFAULT 0,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    [ReadAt] datetime2 NULL,
    CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Notifications_Candidates_CandidateId] FOREIGN KEY ([CandidateId]) REFERENCES [Candidates] ([Id]),
    CONSTRAINT [FK_Notifications_AdminLogins_AdminId] FOREIGN KEY ([AdminId]) REFERENCES [AdminLogins] ([Id])
);
GO

-- =============================================
-- 13. Create MedicalStoreRegistrations Table
-- =============================================
CREATE TABLE [MedicalStoreRegistrations] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [StoreName] nvarchar(max) NOT NULL,
    [OwnerName] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [City] nvarchar(max) NOT NULL,
    [State] nvarchar(max) NOT NULL,
    [Pincode] nvarchar(max) NOT NULL,
    [LicenseNumber] nvarchar(max) NOT NULL,
    [GstNumber] nvarchar(max) NOT NULL,
    [BusinessType] nvarchar(max) NOT NULL,
    [YearsInBusiness] int NULL,
    [NumberOfEmployees] int NULL,
    [AnnualTurnover] decimal(18,2) NULL,
    [Specialization] nvarchar(max) NULL,
    [AdditionalInfo] nvarchar(max) NULL,
    [LicenseDocument] nvarchar(max) NULL,
    [GstDocument] nvarchar(max) NULL,
    [BusinessRegistrationDocument] nvarchar(max) NULL,
    [Status] nvarchar(max) NOT NULL DEFAULT 'Pending',
    [SubmittedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    [ReviewedAt] datetime2 NULL,
    [ReviewNotes] nvarchar(max) NULL,
    [ReviewedBy] int NULL,
    CONSTRAINT [PK_MedicalStoreRegistrations] PRIMARY KEY ([Id])
);
GO

-- =============================================
-- 14. Create Indexes for Performance
-- =============================================

-- Products indexes
CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
CREATE INDEX [IX_Products_ShopKeeperId] ON [Products] ([ShopKeeperId]);
CREATE INDEX [IX_Products_ApprovedBy] ON [Products] ([ApprovedBy]);
CREATE INDEX [IX_Products_IsActive] ON [Products] ([IsActive]);
CREATE INDEX [IX_Products_IsApproved] ON [Products] ([IsApproved]);

-- Orders indexes
CREATE INDEX [IX_Orders_ShopKeeperId] ON [Orders] ([ShopKeeperId]);
CREATE INDEX [IX_Orders_Status] ON [Orders] ([Status]);
CREATE INDEX [IX_Orders_CreatedAt] ON [Orders] ([CreatedAt]);

-- OrderItems indexes
CREATE INDEX [IX_OrderItems_OrderId] ON [OrderItems] ([OrderId]);
CREATE INDEX [IX_OrderItems_ProductId] ON [OrderItems] ([ProductId]);

-- Carts indexes
CREATE INDEX [IX_Carts_ProductId] ON [Carts] ([ProductId]);
CREATE INDEX [IX_Carts_SessionId] ON [Carts] ([SessionId]);

-- Notifications indexes
CREATE INDEX [IX_Notifications_CandidateId] ON [Notifications] ([CandidateId]);
CREATE INDEX [IX_Notifications_AdminId] ON [Notifications] ([AdminId]);
CREATE INDEX [IX_Notifications_IsRead] ON [Notifications] ([IsRead]);

-- ShopKeepers indexes
CREATE INDEX [IX_ShopKeepers_Status] ON [ShopKeepers] ([Status]);
CREATE INDEX [IX_ShopKeepers_Email] ON [ShopKeepers] ([Email]);

-- =============================================
-- 15. Insert Migration History
-- =============================================
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES
('20250927173246_InitialCreate', '9.0.6'),
('20250927182820_AddMedicineApprovalSystem', '9.0.6'),
('20251001202146_AddMedicalStoreRegistration', '9.0.6'),
('20251001202547_new1', '9.0.6'),
('20251001214213_new2', '9.0.6'),
('20251002181739_UpdateQRCodeSystem', '9.0.6'),
('20251002181915_FixAnnualTurnoverPrecision', '9.0.6');
GO

-- =============================================
-- 16. Insert Default Admin Users
-- =============================================
INSERT INTO [AdminLogins] ([Name], [Email], [Phone], [Password], [Address], [Role], [CreatedAt], [UpdatedAt])
VALUES 
('Super Admin', 'admin@pharma.com', '03001234567', 'jGl25bVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRg=', '123 Admin Street, Karachi', 'SuperAdmin', GETDATE(), GETDATE()),
('Manager Admin', 'manager@pharma.com', '03007654321', 'IbVBBBW96Qi9Te4V37Fnqchz/Eu4qB9vKrRIqRgGl25b=', '456 Manager Avenue, Lahore', 'Manager', GETDATE(), GETDATE());
GO

-- =============================================
-- 17. Insert Sample Categories
-- =============================================
INSERT INTO [Categories] ([Name], [Description], [Image], [CreatedAt])
VALUES 
('Pain Relief', 'Medicines for pain management', '/images/categories/pain-relief.jpg', GETDATE()),
('Antibiotics', 'Antibiotic medications', '/images/categories/antibiotics.jpg', GETDATE()),
('Vitamins', 'Vitamin supplements', '/images/categories/vitamins.jpg', GETDATE()),
('Cold & Flu', 'Cold and flu remedies', '/images/categories/cold-flu.jpg', GETDATE()),
('Digestive Health', 'Digestive system medicines', '/images/categories/digestive.jpg', GETDATE()),
('Heart Health', 'Cardiovascular medicines', '/images/categories/heart.jpg', GETDATE()),
('Diabetes', 'Diabetes management', '/images/categories/diabetes.jpg', GETDATE()),
('Skin Care', 'Dermatological products', '/images/categories/skincare.jpg', GETDATE());
GO

-- =============================================
-- 18. Insert Sample ShopKeeper (for testing)
-- =============================================
INSERT INTO [ShopKeepers] ([StoreName], [OwnerName], [Email], [Phone], [Password], [Address], [City], [LicenseNumber], [Status], [CreatedAt])
VALUES 
('HealthPlus Pharmacy', 'Dr. Ahmad Khan', 'healthplus@example.com', '03001111111', 'password123', '123 Main Street', 'Karachi', 'PH-KHI-001', 'Approved', GETDATE()),
('MediCare Store', 'Dr. Fatima Sheikh', 'medicare@example.com', '03002222222', 'password123', '456 Health Avenue', 'Lahore', 'PH-LHR-002', 'Approved', GETDATE());
GO

-- =============================================
-- 19. Insert Sample Products (for testing QR codes)
-- =============================================
INSERT INTO [Products] ([Name], [Description], [Image], [CategoryId], [ShopKeeperId], [Price], [StockQuantity], [IsActive], [IsApproved], [ApprovedAt], [ApprovedBy], [CreatedAt])
VALUES 
('Paracetamol 500mg', 'Pain relief and fever reducer', '/images/products/paracetamol.jpg', 1, 1, 15.50, 100, 1, 1, GETDATE(), 1, GETDATE()),
('Amoxicillin 250mg', 'Antibiotic for bacterial infections', '/images/products/amoxicillin.jpg', 2, 1, 45.00, 50, 1, 1, GETDATE(), 1, GETDATE()),
('Vitamin C 1000mg', 'Immune system support', '/images/products/vitamin-c.jpg', 3, 2, 25.00, 75, 1, 1, GETDATE(), 1, GETDATE()),
('Cough Syrup', 'Relief for dry and wet cough', '/images/products/cough-syrup.jpg', 4, 2, 35.75, 30, 1, 1, GETDATE(), 1, GETDATE());
GO

-- =============================================
-- Database Setup Complete!
-- =============================================

PRINT '✅ Database "medishop_manual" created successfully!';
PRINT '✅ All tables created with proper relationships';
PRINT '✅ Indexes created for performance optimization';
PRINT '✅ Migration history recorded';
PRINT '✅ Default admin users inserted';
PRINT '✅ Sample data inserted for testing';
PRINT '';
PRINT '🔐 Admin Login Credentials:';
PRINT '   Email: admin@pharma.com';
PRINT '   Password: Admin@123';
PRINT '';
PRINT '🏪 Sample Store Login Credentials:';
PRINT '   Email: healthplus@example.com';
PRINT '   Password: password123';
PRINT '';
PRINT '🚀 Ready to test QR code functionality!';
GO
