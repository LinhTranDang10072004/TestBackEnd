-- ============================================
-- Script Seed Dữ liệu trực tiếp vào Database
-- Chạy script này trong SQL Server Management Studio
-- ============================================

USE Like68DB;
GO

-- Kiểm tra và tạo Roles nếu chưa có
IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Name = 'Admin')
BEGIN
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), 'Admin', 'ADMIN', NEWID());
    PRINT 'Đã tạo Role: Admin';
END
ELSE
BEGIN
    PRINT 'Role Admin đã tồn tại';
END
GO

IF NOT EXISTS (SELECT 1 FROM AspNetRoles WHERE Name = 'Manager')
BEGIN
    INSERT INTO AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
    VALUES (NEWID(), 'Manager', 'MANAGER', NEWID());
    PRINT 'Đã tạo Role: Manager';
END
ELSE
BEGIN
    PRINT 'Role Manager đã tồn tại';
END
GO

-- Tạo Users (chỉ tạo nếu chưa tồn tại)
-- Lưu ý: Password sẽ được hash bởi ASP.NET Identity, nên cần tạo qua API hoặc code

PRINT '';
PRINT '========================================';
PRINT 'LƯU Ý:';
PRINT '========================================';
PRINT 'Users phải được tạo qua API vì password cần được hash bởi ASP.NET Identity.';
PRINT 'Chạy các lệnh sau trong PowerShell (khi server đang chạy):';
PRINT '';
PRINT 'Invoke-RestMethod -Uri "https://localhost:7086/api/seed/users" -Method Post -SkipCertificateCheck';
PRINT '';
PRINT 'Hoặc sử dụng script seed-data.ps1';
PRINT '========================================';
GO

-- Kiểm tra Roles đã tạo
SELECT 
    Id,
    Name,
    NormalizedName
FROM AspNetRoles
ORDER BY Name;
GO

-- Kiểm tra Users hiện có
SELECT 
    Id,
    Email,
    UserName,
    FullName,
    UserLevel,
    Balance
FROM AspNetUsers
ORDER BY Email;
GO

-- Kiểm tra User Roles
SELECT 
    u.Email,
    u.UserName,
    r.Name AS RoleName
FROM AspNetUsers u
LEFT JOIN AspNetUserRoles ur ON u.Id = ur.UserId
LEFT JOIN AspNetRoles r ON ur.RoleId = r.Id
ORDER BY u.Email;
GO

PRINT '';
PRINT 'Hoàn thành!';
PRINT 'Nếu chưa có users, vui lòng chạy seed qua API.';
GO


