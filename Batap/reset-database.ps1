# Script reset database từ đầu
# Drop database, tạo lại, và seed dữ liệu

$ErrorActionPreference = "Stop"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "RESET DATABASE - TỪ ĐẦU" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Đọc connection string từ appsettings.json
$appSettingsPath = "appsettings.json"
if (-not (Test-Path $appSettingsPath)) {
    Write-Host "✗ Không tìm thấy appsettings.json!" -ForegroundColor Red
    exit 1
}

$appSettings = Get-Content $appSettingsPath | ConvertFrom-Json
$connectionString = $appSettings.ConnectionStrings.DefaultConnection

# Parse connection string
$server = ""
$database = ""
$uid = ""
$password = ""

if ($connectionString -match "Server=([^;]+)") {
    $server = $matches[1]
}
if ($connectionString -match "database=([^;]+)") {
    $database = $matches[1]
}
if ($connectionString -match "uid=([^;]+)") {
    $uid = $matches[1]
}
if ($connectionString -match "password=([^;]+)") {
    $password = $matches[1]
}

Write-Host "Thông tin kết nối:" -ForegroundColor Yellow
Write-Host "  Server: $server" -ForegroundColor White
Write-Host "  Database: $database" -ForegroundColor White
Write-Host "  User: $uid" -ForegroundColor White
Write-Host ""

# Bước 1: Drop database bằng Entity Framework
Write-Host "Bước 1: Đang drop database..." -ForegroundColor Yellow
try {
    # Sử dụng Entity Framework để drop database
    dotnet ef database drop --force
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ Database đã được drop!" -ForegroundColor Green
    } else {
        Write-Host "⚠ Database có thể không tồn tại hoặc đã được drop" -ForegroundColor Yellow
    }
} catch {
    Write-Host "⚠ Lỗi khi drop database (có thể database không tồn tại): $($_.Exception.Message)" -ForegroundColor Yellow
}

Write-Host ""

# Bước 2: Tạo lại database và chạy migrations
Write-Host "Bước 2: Đang tạo lại database và chạy migrations..." -ForegroundColor Yellow
try {
    # Kiểm tra xem có migrations không
    $migrationsExist = dotnet ef migrations list 2>&1
    if ($LASTEXITCODE -eq 0 -and $migrationsExist -match "No migrations") {
        Write-Host "⚠ Không có migrations. Đang tạo migration đầu tiên..." -ForegroundColor Yellow
        dotnet ef migrations add InitialCreate
    }
    
    # Update database
    dotnet ef database update
    if ($LASTEXITCODE -eq 0) {
        Write-Host "✓ Database đã được tạo và migrations đã chạy!" -ForegroundColor Green
    } else {
        Write-Host "✗ Lỗi khi update database!" -ForegroundColor Red
        exit 1
    }
} catch {
    Write-Host "✗ Lỗi khi tạo database: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "  Hãy đảm bảo đã cài đặt Entity Framework tools:" -ForegroundColor Yellow
    Write-Host "  dotnet tool install --global dotnet-ef" -ForegroundColor White
    exit 1
}

Write-Host ""

# Bước 3: Kiểm tra server có đang chạy không
Write-Host "Bước 3: Đang kiểm tra server..." -ForegroundColor Yellow
$apiUrl = "https://localhost:7086"
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

$serverReady = $false
$maxWait = 30
$waited = 0

while (-not $serverReady -and $waited -lt $maxWait) {
    try {
        $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/roles" -Method Get -ErrorAction Stop -TimeoutSec 2
        $serverReady = $true
        Write-Host "✓ Server đang chạy!" -ForegroundColor Green
    } catch {
        Start-Sleep -Seconds 2
        $waited += 2
        Write-Host "." -NoNewline -ForegroundColor Gray
    }
}

Write-Host ""

if (-not $serverReady) {
    Write-Host "⚠ Server chưa chạy. Vui lòng chạy server trong cửa sổ khác:" -ForegroundColor Yellow
    Write-Host "  dotnet run" -ForegroundColor White
    Write-Host ""
    Write-Host "Sau đó chạy script seed:" -ForegroundColor Yellow
    Write-Host "  .\seed-now.ps1" -ForegroundColor White
    exit 0
}

Write-Host ""

# Bước 4: Seed Roles
Write-Host "Bước 4: Đang seed Roles..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/roles" -Method Post -ErrorAction Stop
    Write-Host "✓ Roles đã được seed thành công!" -ForegroundColor Green
    Write-Host "  - Admin" -ForegroundColor White
    Write-Host "  - Manager" -ForegroundColor White
} catch {
    Write-Host "✗ Lỗi khi seed roles: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host ""

# Bước 5: Seed Users
Write-Host "Bước 5: Đang seed Users..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/users" -Method Post -ErrorAction Stop
    Write-Host "✓ Users đã được seed thành công!" -ForegroundColor Green
    Write-Host ""
    if ($response.users) {
        Write-Host "Danh sách users:" -ForegroundColor Cyan
        $response.users | ForEach-Object {
            Write-Host "  - Email: $($_.email)" -ForegroundColor White
            Write-Host "    Password: $($_.password)" -ForegroundColor Gray
            if ($_.level) {
                Write-Host "    Level: $($_.level)" -ForegroundColor Gray
            }
            Write-Host ""
        }
    }
} catch {
    Write-Host "✗ Lỗi khi seed users: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Chi tiết: $($_.Exception)" -ForegroundColor Red
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "HOÀN THÀNH!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Thông tin đăng nhập:" -ForegroundColor Cyan
Write-Host "  Admin: admin@like68.vn / admin123@" -ForegroundColor White
Write-Host "  Manager: demo@like68.vn / demo123@" -ForegroundColor White
Write-Host ""
Write-Host "Bạn có thể đăng nhập ngay bây giờ!" -ForegroundColor Green
Write-Host ""

