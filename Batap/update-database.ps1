# ============================================
# Script tự động cập nhật Database
# ============================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Script Update Database" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Kiểm tra xem có đang chạy trong thư mục project không
if (-not (Test-Path "Batap.csproj")) {
    Write-Host "Lỗi: Không tìm thấy file Batap.csproj" -ForegroundColor Red
    Write-Host "Vui lòng chạy script này trong thư mục Batap" -ForegroundColor Yellow
    exit 1
}

Write-Host "Đang kiểm tra migrations..." -ForegroundColor Yellow

# Kiểm tra Entity Framework tools
try {
    $migrations = dotnet ef migrations list 2>&1
    if ($LASTEXITCODE -ne 0) {
        Write-Host "Lỗi: Entity Framework tools chưa được cài đặt" -ForegroundColor Red
        Write-Host "Chạy lệnh: dotnet tool install --global dotnet-ef" -ForegroundColor Yellow
        exit 1
    }
    
    Write-Host "Danh sách migrations:" -ForegroundColor Green
    $migrations | ForEach-Object { Write-Host "  $_" -ForegroundColor White }
    Write-Host ""
} catch {
    Write-Host "Không thể kiểm tra migrations" -ForegroundColor Yellow
}

Write-Host "Đang cập nhật database..." -ForegroundColor Yellow
Write-Host ""

# Chạy database update
try {
    dotnet ef database update
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host ""
        Write-Host "✓ Database đã được cập nhật thành công!" -ForegroundColor Green
        Write-Host ""
        Write-Host "Bước tiếp theo:" -ForegroundColor Cyan
        Write-Host "1. Chạy server: dotnet run" -ForegroundColor White
        Write-Host "2. Seed roles: POST https://localhost:7086/api/seed/roles" -ForegroundColor White
        Write-Host "3. Seed users: POST https://localhost:7086/api/seed/users" -ForegroundColor White
    } else {
        Write-Host ""
        Write-Host "✗ Lỗi khi cập nhật database" -ForegroundColor Red
        Write-Host "Kiểm tra connection string trong appsettings.json" -ForegroundColor Yellow
        exit 1
    }
} catch {
    Write-Host ""
    Write-Host "✗ Lỗi: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Hoàn thành!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan

