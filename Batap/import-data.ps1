# Script import du lieu tu dong
$apiUrl = "https://localhost:7086"
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "IMPORT DU LIEU VAO DATABASE" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Kiem tra server
Write-Host "Dang kiem tra server..." -ForegroundColor Yellow
$serverReady = $false
$maxWait = 60
$waited = 0

while ($waited -lt $maxWait -and -not $serverReady) {
    try {
        $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/roles" -Method Get -ErrorAction Stop -TimeoutSec 2
        $serverReady = $true
        Write-Host "Server da san sang!" -ForegroundColor Green
    } catch {
        if ($waited -eq 0) {
            Write-Host "Server chua chay. Dang cho server khoi dong..." -ForegroundColor Yellow
        }
        Start-Sleep -Seconds 3
        $waited += 3
        Write-Host "." -NoNewline -ForegroundColor Gray
    }
}

Write-Host ""

if (-not $serverReady) {
    Write-Host "`nServer khong khoi dong duoc sau $maxWait giay" -ForegroundColor Red
    Write-Host "Vui long khoi dong server thu cong:" -ForegroundColor Yellow
    Write-Host "  cd Batap" -ForegroundColor White
    Write-Host "  dotnet run" -ForegroundColor White
    Write-Host ""
    Write-Host "Sau do chay lai script nay hoac:" -ForegroundColor Yellow
    Write-Host "  .\quick-seed.ps1" -ForegroundColor White
    exit 1
}

Write-Host ""

# Seed Roles
Write-Host "Dang seed Roles..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/roles" -Method Post -ErrorAction Stop
    Write-Host "Roles da duoc seed thanh cong!" -ForegroundColor Green
    Write-Host "  - Admin" -ForegroundColor White
    Write-Host "  - Manager" -ForegroundColor White
} catch {
    $statusCode = $_.Exception.Response.StatusCode.value__
    if ($statusCode -eq 400) {
        Write-Host "Roles da ton tai, bo qua..." -ForegroundColor Yellow
    } else {
        Write-Host "Loi khi seed roles: $($_.Exception.Message)" -ForegroundColor Red
    }
}

Write-Host ""

# Seed Users
Write-Host "Dang seed Users..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/users" -Method Post -ErrorAction Stop
    Write-Host "Users da duoc seed thanh cong!" -ForegroundColor Green
    Write-Host ""
    if ($response.users) {
        Write-Host "Danh sach users:" -ForegroundColor Cyan
        $response.users | ForEach-Object {
            Write-Host "  - Email: $($_.email)" -ForegroundColor White
            Write-Host "    Password: $($_.password)" -ForegroundColor Gray
            if ($_.role) { Write-Host "    Role: $($_.role)" -ForegroundColor Gray }
            if ($_.level) { Write-Host "    Level: $($_.level)" -ForegroundColor Gray }
            Write-Host ""
        }
    }
} catch {
    $statusCode = $_.Exception.Response.StatusCode.value__
    if ($statusCode -eq 400) {
        Write-Host "Users da ton tai, password da duoc reset!" -ForegroundColor Yellow
    } else {
        Write-Host "Loi khi seed users: $($_.Exception.Message)" -ForegroundColor Red
        Write-Host "Chi tiet: $($_.Exception)" -ForegroundColor Red
    }
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "HOAN THANH!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Thong tin dang nhap:" -ForegroundColor Cyan
Write-Host "  Admin: admin@like68.vn / admin123@" -ForegroundColor White
Write-Host "  Manager: demo@like68.vn / demo123@" -ForegroundColor White
Write-Host ""
Write-Host "Ban co the dang nhap ngay bay gio!" -ForegroundColor Green
Write-Host ""

