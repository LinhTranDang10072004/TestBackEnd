# Script seed dữ liệu ngay lập tức
$apiUrl = "https://localhost:7086"

# Bỏ qua SSL certificate validation
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Đang seed dữ liệu..." -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Kiểm tra server
Write-Host "Đang kiểm tra server..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/roles" -Method Get -ErrorAction Stop -TimeoutSec 5
    Write-Host "✓ Server đang chạy!" -ForegroundColor Green
} catch {
    Write-Host "✗ Server không chạy! Vui lòng chạy server trước:" -ForegroundColor Red
    Write-Host "  dotnet run" -ForegroundColor Yellow
    exit 1
}

Write-Host ""

# Seed Roles
Write-Host "Đang seed Roles..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/roles" -Method Post -ErrorAction Stop
    Write-Host "✓ Roles đã được seed thành công!" -ForegroundColor Green
    Write-Host "  - Admin" -ForegroundColor White
    Write-Host "  - Manager" -ForegroundColor White
} catch {
    $statusCode = $_.Exception.Response.StatusCode.value__
    if ($statusCode -eq 400) {
        Write-Host "⚠ Roles đã tồn tại, bỏ qua..." -ForegroundColor Yellow
    } else {
        Write-Host "✗ Lỗi khi seed roles: $($_.Exception.Message)" -ForegroundColor Red
    }
}

Write-Host ""

# Seed Users
Write-Host "Đang seed Users..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/users" -Method Post -ErrorAction Stop
    Write-Host "✓ Users đã được seed thành công!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Danh sách users:" -ForegroundColor Cyan
    if ($response.users) {
        $response.users | ForEach-Object {
            Write-Host "  - Email: $($_.email)" -ForegroundColor White
            Write-Host "    Password: $($_.password)" -ForegroundColor Gray
            if ($_.role) {
                Write-Host "    Role: $($_.role)" -ForegroundColor Gray
            }
            if ($_.level) {
                Write-Host "    Level: $($_.level)" -ForegroundColor Gray
            }
            Write-Host ""
        }
    }
} catch {
    $statusCode = $_.Exception.Response.StatusCode.value__
    if ($statusCode -eq 400) {
        Write-Host "⚠ Users đã tồn tại, nhưng password đã được reset!" -ForegroundColor Yellow
        Write-Host ""
        Write-Host "Thông tin đăng nhập:" -ForegroundColor Cyan
        Write-Host "  Admin: admin@like68.vn / admin123@" -ForegroundColor White
        Write-Host "  Manager: demo@like68.vn / demo123@" -ForegroundColor White
    } else {
        Write-Host "✗ Lỗi khi seed users: $($_.Exception.Message)" -ForegroundColor Red
        Write-Host "Chi tiết: $($_.Exception)" -ForegroundColor Red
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

