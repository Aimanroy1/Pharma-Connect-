-- Fix Admin Password Hash
-- This script updates the admin password to the correct hash

USE medishop_db;
GO

-- Update admin@pharma.com password to correct hash
UPDATE AdminLogins 
SET Password = '6G94qKPK8LYNjnTIICqm2G3BUM08AZOK7yW30tfjrMc=',
    UpdatedAt = GETDATE()
WHERE Email = 'admin@pharma.com';

-- Update manager@pharma.com password to correct hash  
UPDATE AdminLogins 
SET Password = '6G94qKPK8LYNjnTIICqm2G3BUM08AZOK7yW30tfjrMc=',
    UpdatedAt = GETDATE()
WHERE Email = 'manager@pharma.com';

-- Verify the updates
SELECT Id, Name, Email, Role, Password, UpdatedAt
FROM AdminLogins
WHERE Email IN ('admin@pharma.com', 'manager@pharma.com');

PRINT 'Admin passwords updated successfully!';
PRINT 'Both admin users now have the correct hashed password for: Admin@123';
GO
