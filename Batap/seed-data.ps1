# ============================================
# Script Seed Dữ liệu ban đầu
# ============================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Script Seed Dữ liệu ban đầu" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$apiUrl = "https://localhost:7086"

# Kiểm tra server có đang chạy không
Write-Host "Đang kiểm tra server..." -ForegroundColor Yellow
try {
    # Bỏ qua SSL certificate validation cho localhost
    [System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}
    $response = Invoke-WebRequest -Uri "$apiUrl/api/seed/roles" -Method Get -ErrorAction Stop -TimeoutSec 5 -SkipCertificateCheck
    Write-Host "✓ Server đang chạy!" -ForegroundColor Green
} catch {
    Write-Host "✗ Server không chạy hoặc không thể kết nối!" -ForegroundColor Red
    Write-Host "Vui lòng chạy server trước: dotnet run" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Hoặc chạy trong thư mục Batap:" -ForegroundColor Yellow
    Write-Host "  cd Batap" -ForegroundColor White
    Write-Host "  dotnet run" -ForegroundColor White
    exit 1
}

Write-Host ""

# Seed Roles
Write-Host "Đang seed Roles..." -ForegroundColor Yellow
try {
    # Bỏ qua SSL certificate validation cho localhost
    [System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}
    $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/roles" -Method Post -SkipCertificateCheck
    Write-Host "✓ Roles đã được seed thành công!" -ForegroundColor Green
    Write-Host "  - Admin" -ForegroundColor White
    Write-Host "  - Manager" -ForegroundColor White
} catch {
    if ($_.Exception.Response.StatusCode -eq 400) {
        Write-Host "⚠ Roles đã tồn tại, bỏ qua..." -ForegroundColor Yellow
    } else {
        Write-Host "✗ Lỗi khi seed roles: $($_.Exception.Message)" -ForegroundColor Red
    }
}

Write-Host ""

# Seed Users
Write-Host "Đang seed Users..." -ForegroundColor Yellow
try {
    # Bỏ qua SSL certificate validation cho localhost
    [System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}
    $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/users" -Method Post -SkipCertificateCheck
    Write-Host "✓ Users đã được seed thành công!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Danh sách users đã tạo:" -ForegroundColor Cyan
    $response.users | ForEach-Object {
        Write-Host "  - Email: $($_.email)" -ForegroundColor White
        Write-Host "    Password: $($_.password)" -ForegroundColor Gray
        Write-Host "    Role: $($_.role)" -ForegroundColor Gray
        Write-Host "    Level: $($_.level)" -ForegroundColor Gray
        Write-Host ""
    }
} catch {
    if ($_.Exception.Response.StatusCode -eq 400) {
        Write-Host "⚠ Users đã tồn tại, bỏ qua..." -ForegroundColor Yellow
        Write-Host ""
        Write-Host "Để tạo lại users, xóa database và chạy lại:" -ForegroundColor Yellow
        Write-Host "  dotnet ef database drop" -ForegroundColor White
        Write-Host "  dotnet ef database update" -ForegroundColor White
        Write-Host "  .\seed-data.ps1" -ForegroundColor White
    } else {
        Write-Host "✗ Lỗi khi seed users: $($_.Exception.Message)" -ForegroundColor Red
    }
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Hoàn thành!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Thông tin đăng nhập:" -ForegroundColor Cyan
Write-Host "  Admin: admin@like68.vn / 123456@" -ForegroundColor White
Write-Host "  Manager: demo@like68.vn / 123456@" -ForegroundColor White
Write-Host ""

