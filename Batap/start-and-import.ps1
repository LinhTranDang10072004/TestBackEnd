# Script khoi dong server va import du lieu
$apiUrl = "https://localhost:7086"
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "KHOI DONG SERVER VA IMPORT DU LIEU" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Dung process cu neu co
Write-Host "Dang kiem tra va dung process cu..." -ForegroundColor Yellow
Get-Process -Name "Batap" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Get-Process -Name "dotnet" -ErrorAction SilentlyContinue | Where-Object { $_.Path -like "*Batap*" } | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2
Write-Host "Da dung process cu" -ForegroundColor Green
Write-Host ""

# Khoi dong server
Write-Host "Dang khoi dong server..." -ForegroundColor Yellow
$serverProcess = Start-Process -FilePath "dotnet" -ArgumentList "run" -WorkingDirectory (Get-Location) -PassThru -WindowStyle Normal
Write-Host "Server dang khoi dong (PID: $($serverProcess.Id))" -ForegroundColor Cyan
Write-Host "Vui long doi 15-20 giay de server khoi dong hoan toan..." -ForegroundColor Yellow
Write-Host ""

# Doi server san sang
$maxWait = 45
$waited = 0
$serverReady = $false

while ($waited -lt $maxWait -and -not $serverReady) {
    Start-Sleep -Seconds 3
    $waited += 3
    
    try {
        $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/roles" -Method Get -ErrorAction Stop -TimeoutSec 2
        $serverReady = $true
        Write-Host "`nServer da san sang!" -ForegroundColor Green
    } catch {
        Write-Host "." -NoNewline -ForegroundColor Gray
    }
}

Write-Host ""

if (-not $serverReady) {
    Write-Host "Server khong khoi dong duoc sau $maxWait giay" -ForegroundColor Red
    Write-Host "Vui long kiem tra loi trong cua so server" -ForegroundColor Yellow
    Write-Host "Hoac chay thu cong: dotnet run" -ForegroundColor Yellow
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
Write-Host "Server dang chay trong cua so rieng (PID: $($serverProcess.Id))" -ForegroundColor Yellow
Write-Host "De dung server, dong cua so hoac chay: Stop-Process -Id $($serverProcess.Id)" -ForegroundColor Yellow
Write-Host ""

