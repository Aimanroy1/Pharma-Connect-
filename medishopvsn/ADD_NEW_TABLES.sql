-- Add new tables for Prescription Management, Medicine Interaction, and Inventory Alerts
-- Run this script to add the new features to your database

-- Create Prescriptions table
CREATE TABLE [dbo].[Prescriptions] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [CustomerEmail] nvarchar(450) NOT NULL,
    [CustomerName] nvarchar(100) NOT NULL,
    [DoctorName] nvarchar(100) NOT NULL,
    [DoctorLicense] nvarchar(50) NOT NULL,
    [PrescriptionDate] datetime2 NOT NULL,
    [PrescriptionImage] nvarchar(500) NULL,
    [Status] nvarchar(20) NOT NULL DEFAULT 'Pending',
    [RejectionReason] nvarchar(500) NULL,
    [VerifiedBy] nvarchar(200) NULL,
    [VerifiedAt] datetime2 NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    [UpdatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_Prescriptions] PRIMARY KEY ([Id])
);

-- Create PrescriptionItems table
CREATE TABLE [dbo].[PrescriptionItems] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [PrescriptionId] int NOT NULL,
    [MedicineName] nvarchar(200) NOT NULL,
    [Dosage] nvarchar(100) NOT NULL,
    [Instructions] nvarchar(200) NOT NULL,
    [Quantity] int NOT NULL,
    [Duration] nvarchar(100) NULL,
    [IsAvailable] bit NOT NULL DEFAULT 1,
    [AlternativeMedicine] nvarchar(200) NULL,
    CONSTRAINT [PK_PrescriptionItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PrescriptionItems_Prescriptions_PrescriptionId] FOREIGN KEY ([PrescriptionId]) REFERENCES [Prescriptions] ([Id]) ON DELETE CASCADE
);

-- Create MedicineInteractions table
CREATE TABLE [dbo].[MedicineInteractions] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [Medicine1Name] nvarchar(200) NOT NULL,
    [Medicine2Name] nvarchar(200) NOT NULL,
    [InteractionType] nvarchar(20) NOT NULL,
    [Description] nvarchar(1000) NOT NULL,
    [Recommendation] nvarchar(1000) NOT NULL,
    [ClinicalEvidence] nvarchar(500) NULL,
    [SeverityLevel] int NOT NULL DEFAULT 1,
    [IsActive] bit NOT NULL DEFAULT 1,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    [UpdatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_MedicineInteractions] PRIMARY KEY ([Id])
);

-- Create InventoryAlerts table
CREATE TABLE [dbo].[InventoryAlerts] (
    [Id] int IDENTITY(1,1) NOT NULL,
    [ProductId] int NOT NULL,
    [ProductName] nvarchar(200) NOT NULL,
    [CurrentStock] int NOT NULL,
    [LowStockThreshold] int NOT NULL,
    [ExpiryDate] datetime2 NULL,
    [AlertType] nvarchar(20) NOT NULL,
    [Priority] nvarchar(20) NOT NULL,
    [Message] nvarchar(500) NOT NULL,
    [IsResolved] bit NOT NULL DEFAULT 0,
    [ResolvedAt] datetime2 NULL,
    [ResolvedBy] nvarchar(200) NULL,
    [CreatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    [UpdatedAt] datetime2 NOT NULL DEFAULT GETDATE(),
    CONSTRAINT [PK_InventoryAlerts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_InventoryAlerts_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);

-- Add new columns to Products table for enhanced medicine management
ALTER TABLE [dbo].[Products] ADD [LowStockThreshold] int NOT NULL DEFAULT 10;
ALTER TABLE [dbo].[Products] ADD [ExpiryDate] datetime2 NULL;
ALTER TABLE [dbo].[Products] ADD [ManufacturingDate] datetime2 NULL;
ALTER TABLE [dbo].[Products] ADD [BatchNumber] nvarchar(100) NULL;
ALTER TABLE [dbo].[Products] ADD [Manufacturer] nvarchar(200) NULL;
ALTER TABLE [dbo].[Products] ADD [DosageForm] nvarchar(100) NULL;
ALTER TABLE [dbo].[Products] ADD [ActiveIngredients] nvarchar(200) NULL;
ALTER TABLE [dbo].[Products] ADD [RequiresPrescription] bit NOT NULL DEFAULT 0;

-- Create indexes for better performance
CREATE INDEX [IX_Prescriptions_CustomerEmail] ON [dbo].[Prescriptions] ([CustomerEmail]);
CREATE INDEX [IX_Prescriptions_Status] ON [dbo].[Prescriptions] ([Status]);
CREATE INDEX [IX_PrescriptionItems_PrescriptionId] ON [dbo].[PrescriptionItems] ([PrescriptionId]);
CREATE UNIQUE INDEX [IX_MedicineInteractions_Medicine1Name_Medicine2Name] ON [dbo].[MedicineInteractions] ([Medicine1Name], [Medicine2Name]);
CREATE INDEX [IX_InventoryAlerts_AlertType] ON [dbo].[InventoryAlerts] ([AlertType]);
CREATE INDEX [IX_InventoryAlerts_IsResolved] ON [dbo].[InventoryAlerts] ([IsResolved]);
CREATE INDEX [IX_InventoryAlerts_ProductId] ON [dbo].[InventoryAlerts] ([ProductId]);

-- Insert sample medicine interactions data
INSERT INTO [dbo].[MedicineInteractions] ([Medicine1Name], [Medicine2Name], [InteractionType], [Description], [Recommendation], [SeverityLevel])
VALUES 
('Warfarin', 'Aspirin', 'Severe', 'Increased risk of bleeding when taken together', 'Monitor INR closely and consider alternative pain relief', 5),
('Warfarin', 'Ibuprofen', 'Severe', 'Increased risk of bleeding and gastrointestinal complications', 'Avoid NSAIDs, use acetaminophen instead', 5),
('Digoxin', 'Furosemide', 'Moderate', 'Furosemide can increase digoxin levels', 'Monitor digoxin levels and adjust dose if needed', 3),
('ACE Inhibitors', 'Potassium Supplements', 'Moderate', 'Risk of hyperkalemia when combined', 'Monitor potassium levels regularly', 3),
('Metformin', 'Contrast Dye', 'Moderate', 'Risk of lactic acidosis with contrast procedures', 'Discontinue metformin 48 hours before procedure', 3),
('Statins', 'Grapefruit Juice', 'Moderate', 'Grapefruit juice can increase statin levels', 'Avoid grapefruit juice while taking statins', 3),
('Antibiotics', 'Birth Control Pills', 'Minor', 'Antibiotics may reduce effectiveness of birth control', 'Use additional contraception during antibiotic treatment', 2),
('Calcium', 'Iron Supplements', 'Minor', 'Calcium can reduce iron absorption', 'Take iron supplements 2 hours before or after calcium', 2);

PRINT 'New tables and columns added successfully!';
PRINT 'Sample medicine interaction data inserted.';
PRINT 'All indexes created for optimal performance.';
