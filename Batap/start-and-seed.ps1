# ============================================
# Script tự động khởi động server và seed dữ liệu
# ============================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Khởi động Server và Seed Dữ liệu" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$apiUrl = "https://localhost:7086"

# Bỏ qua SSL certificate validation
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

# Kiểm tra xem server đã chạy chưa
Write-Host "Đang kiểm tra server..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "$apiUrl/api/seed/roles" -Method Get -ErrorAction Stop -TimeoutSec 2 -SkipCertificateCheck
    Write-Host "✓ Server đang chạy!" -ForegroundColor Green
    $serverRunning = $true
} catch {
    Write-Host "✗ Server chưa chạy, đang khởi động..." -ForegroundColor Yellow
    $serverRunning = $false
}

# Nếu server chưa chạy, khởi động server trong background
if (-not $serverRunning) {
    Write-Host ""
    Write-Host "Đang khởi động server..." -ForegroundColor Yellow
    Write-Host "Vui lòng đợi 10-15 giây để server khởi động hoàn toàn..." -ForegroundColor Yellow
    Write-Host ""
    
    # Khởi động server trong background
    $serverProcess = Start-Process -FilePath "dotnet" -ArgumentList "run" -WorkingDirectory (Get-Location) -PassThru -WindowStyle Hidden
    
    # Đợi server khởi động
    $maxWait = 30
    $waited = 0
    $serverReady = $false
    
    while ($waited -lt $maxWait -and -not $serverReady) {
        Start-Sleep -Seconds 2
        $waited += 2
        
        try {
            $response = Invoke-WebRequest -Uri "$apiUrl/api/seed/roles" -Method Get -ErrorAction Stop -TimeoutSec 2 -SkipCertificateCheck
            $serverReady = $true
            Write-Host "✓ Server đã sẵn sàng!" -ForegroundColor Green
        } catch {
            Write-Host "." -NoNewline -ForegroundColor Gray
        }
    }
    
    if (-not $serverReady) {
        Write-Host ""
        Write-Host "✗ Server không khởi động được sau $maxWait giây" -ForegroundColor Red
        Write-Host "Vui lòng khởi động thủ công: dotnet run" -ForegroundColor Yellow
        exit 1
    }
    
    Write-Host ""
}

# Seed Roles
Write-Host ""
Write-Host "Đang seed Roles..." -ForegroundColor Yellow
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
    }
}

# Seed Users
Write-Host ""
Write-Host "Đang seed Users..." -ForegroundColor Yellow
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
        Write-Host "Để tạo lại users, xóa database và chạy lại:" -ForegroundColor Yellow
        Write-Host "  dotnet ef database drop" -ForegroundColor White
        Write-Host "  dotnet ef database update" -ForegroundColor White
        Write-Host "  .\start-and-seed.ps1" -ForegroundColor White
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
Write-Host "Swagger: https://localhost:7086/swagger/index.html" -ForegroundColor Cyan
Write-Host ""

if ($serverProcess) {
    Write-Host "Lưu ý: Server đang chạy trong background (PID: $($serverProcess.Id))" -ForegroundColor Yellow
    Write-Host "Để dừng server, chạy: Stop-Process -Id $($serverProcess.Id)" -ForegroundColor Yellow
}


