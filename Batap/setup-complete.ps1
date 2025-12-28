# ============================================
# Script Setup Hoàn Chỉnh - Từ A đến Z
# ============================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "SETUP DATABASE TỪ A ĐẾN Z" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$projectPath = "C:\Users\letha\OneDrive\Documents\HongQuan\Batap\Batap"
$apiUrl = "https://localhost:7086"

# Bỏ qua SSL certificate validation
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

# Bước 1: Kiểm tra và chạy migrations
Write-Host "BƯỚC 1: Kiểm tra và chạy Migrations..." -ForegroundColor Yellow
Write-Host ""

Set-Location $projectPath

# Kiểm tra migrations
Write-Host "Đang kiểm tra migrations..." -ForegroundColor White
$migrations = dotnet ef migrations list 2>&1
Write-Host "Migrations có sẵn:" -ForegroundColor Cyan
$migrations | Select-String "^\d" | ForEach-Object { Write-Host "  - $_" -ForegroundColor Gray }

Write-Host ""
Write-Host "Đang apply migrations vào database..." -ForegroundColor Yellow
$updateResult = dotnet ef database update 2>&1

if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ Migrations đã được apply thành công!" -ForegroundColor Green
} else {
    Write-Host "✗ Lỗi khi apply migrations" -ForegroundColor Red
    Write-Host $updateResult -ForegroundColor Red
    exit 1
}

Write-Host ""

# Bước 2: Kiểm tra server
Write-Host "BƯỚC 2: Kiểm tra và khởi động Server..." -ForegroundColor Yellow
Write-Host ""

$serverRunning = $false
try {
    $response = Invoke-WebRequest -Uri "$apiUrl/api/seed/roles" -Method Get -ErrorAction Stop -TimeoutSec 2 -SkipCertificateCheck
    Write-Host "✓ Server đang chạy!" -ForegroundColor Green
    $serverRunning = $true
} catch {
    Write-Host "✗ Server chưa chạy" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "VUI LÒNG KHỞI ĐỘNG SERVER TRƯỚC:" -ForegroundColor Red
    Write-Host "  1. Mở terminal mới" -ForegroundColor White
    Write-Host "  2. Chạy: cd `"$projectPath`"" -ForegroundColor White
    Write-Host "  3. Chạy: dotnet run" -ForegroundColor White
    Write-Host ""
    Write-Host "Sau đó chạy lại script này hoặc chạy:" -ForegroundColor Yellow
    Write-Host "  .\seed-data.ps1" -ForegroundColor White
    Write-Host ""
    
    $continue = Read-Host "Bạn có muốn tiếp tục seed dữ liệu không? (y/n)"
    if ($continue -ne "y" -and $continue -ne "Y") {
        exit 0
    }
    
    # Thử đợi server khởi động
    Write-Host ""
    Write-Host "Đang đợi server khởi động (30 giây)..." -ForegroundColor Yellow
    $maxWait = 30
    $waited = 0
    
    while ($waited -lt $maxWait -and -not $serverRunning) {
        Start-Sleep -Seconds 2
        $waited += 2
        
        try {
            $response = Invoke-WebRequest -Uri "$apiUrl/api/seed/roles" -Method Get -ErrorAction Stop -TimeoutSec 2 -SkipCertificateCheck
            $serverRunning = $true
            Write-Host "✓ Server đã sẵn sàng!" -ForegroundColor Green
        } catch {
            Write-Host "." -NoNewline -ForegroundColor Gray
        }
    }
    
    if (-not $serverRunning) {
        Write-Host ""
        Write-Host "✗ Không thể kết nối đến server sau $maxWait giây" -ForegroundColor Red
        Write-Host "Vui lòng khởi động server thủ công và chạy lại script seed" -ForegroundColor Yellow
        exit 1
    }
}

Write-Host ""

# Bước 3: Seed Roles
Write-Host "BƯỚC 3: Seed Roles..." -ForegroundColor Yellow
Write-Host ""

try {
    $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/roles" -Method Post -SkipCertificateCheck
    Write-Host "✓ Roles đã được seed thành công!" -ForegroundColor Green
    Write-Host "  - Admin" -ForegroundColor White
    Write-Host "  - Manager" -ForegroundColor White
} catch {
    if ($_.Exception.Response.StatusCode -eq 400) {
        Write-Host "⚠ Roles đã tồn tại, bỏ qua..." -ForegroundColor Yellow
    } else {
        Write-Host "✗ Lỗi khi seed roles: $($_.Exception.Message)" -ForegroundColor Red
        Write-Host "Chi tiết: $($_.Exception)" -ForegroundColor Red
    }
}

Write-Host ""

# Bước 4: Seed Users
Write-Host "BƯỚC 4: Seed Users..." -ForegroundColor Yellow
Write-Host ""

try {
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
        Write-Host "Nếu muốn tạo lại, xóa database và chạy lại:" -ForegroundColor Yellow
        Write-Host "  dotnet ef database drop" -ForegroundColor White
        Write-Host "  dotnet ef database update" -ForegroundColor White
        Write-Host "  .\setup-complete.ps1" -ForegroundColor White
    } else {
        Write-Host "✗ Lỗi khi seed users: $($_.Exception.Message)" -ForegroundColor Red
        Write-Host "Chi tiết: $($_.Exception)" -ForegroundColor Red
    }
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "HOÀN THÀNH!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Thông tin đăng nhập:" -ForegroundColor Cyan
Write-Host "  Admin: admin@like68.vn / 123456@" -ForegroundColor White
Write-Host "  Manager: demo@like68.vn / 123456@" -ForegroundColor White
Write-Host ""
Write-Host "Swagger: https://localhost:7086/swagger/index.html" -ForegroundColor Cyan
Write-Host ""
Write-Host "Kiểm tra trong SSMS:" -ForegroundColor Cyan
Write-Host "  SELECT * FROM AspNetRoles;" -ForegroundColor White
Write-Host "  SELECT * FROM AspNetUsers;" -ForegroundColor White
Write-Host ""


