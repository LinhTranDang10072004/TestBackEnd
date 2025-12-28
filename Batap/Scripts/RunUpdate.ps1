# ============================================
# PowerShell Script để chạy Update Database
# ============================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Script Update Database - Services Data" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Kiểm tra xem có đang chạy trong thư mục project không
if (-not (Test-Path "Batap.csproj")) {
    Write-Host "Lỗi: Không tìm thấy file Batap.csproj" -ForegroundColor Red
    Write-Host "Vui lòng chạy script này trong thư mục gốc của project" -ForegroundColor Yellow
    exit 1
}

Write-Host "Đang kiểm tra kết nối database..." -ForegroundColor Yellow

# Option 1: Chạy qua API (Khuyến nghị)
Write-Host ""
Write-Host "Cách 1: Chạy qua API Endpoint" -ForegroundColor Green
Write-Host "1. Đảm bảo server đang chạy (dotnet run)" -ForegroundColor White
Write-Host "2. Mở browser hoặc Postman và gọi:" -ForegroundColor White
Write-Host "   POST http://localhost:5001/api/updatedata/update-services-slug" -ForegroundColor Cyan
Write-Host ""

# Option 2: Chạy SQL Script
Write-Host "Cách 2: Chạy SQL Script trực tiếp" -ForegroundColor Green
Write-Host "1. Mở SQL Server Management Studio" -ForegroundColor White
Write-Host "2. Connect đến database" -ForegroundColor White
Write-Host "3. Mở file: Scripts/UpdateServicesData.sql" -ForegroundColor White
Write-Host "4. Copy và chạy trong SSMS" -ForegroundColor White
Write-Host ""

# Option 3: Sử dụng sqlcmd (nếu có)
$sqlcmdPath = Get-Command sqlcmd -ErrorAction SilentlyContinue
if ($sqlcmdPath) {
    Write-Host "Cách 3: Chạy bằng sqlcmd (tự động)" -ForegroundColor Green
    
    $connectionString = Read-Host "Nhập connection string (ví dụ: Server=localhost;Database=BatapDb;Integrated Security=True)"
    
    if ($connectionString) {
        Write-Host "Đang chạy SQL script..." -ForegroundColor Yellow
        
        $scriptPath = Join-Path $PSScriptRoot "UpdateServicesData.sql"
        if (Test-Path $scriptPath) {
            sqlcmd -S $connectionString -i $scriptPath
            Write-Host "Đã chạy script thành công!" -ForegroundColor Green
        } else {
            Write-Host "Không tìm thấy file UpdateServicesData.sql" -ForegroundColor Red
        }
    }
} else {
    Write-Host "sqlcmd không được cài đặt. Sử dụng Cách 1 hoặc Cách 2." -ForegroundColor Yellow
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Hoàn thành!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan

