$apiUrl = "https://localhost:7086"
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

Write-Host "Dang seed du lieu..." -ForegroundColor Cyan

# Seed Roles
Write-Host "Dang seed Roles..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/roles" -Method Post -ErrorAction Stop
    Write-Host "Roles da duoc seed thanh cong!" -ForegroundColor Green
} catch {
    $statusCode = $_.Exception.Response.StatusCode.value__
    if ($statusCode -eq 400) {
        Write-Host "Roles da ton tai" -ForegroundColor Yellow
    } else {
        Write-Host "Loi khi seed roles: $($_.Exception.Message)" -ForegroundColor Red
    }
}

# Seed Users
Write-Host "Dang seed Users..." -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/users" -Method Post -ErrorAction Stop
    Write-Host "Users da duoc seed thanh cong!" -ForegroundColor Green
    if ($response.users) {
        Write-Host "Danh sach users:" -ForegroundColor Cyan
        $response.users | ForEach-Object {
            Write-Host "  Email: $($_.email) / Password: $($_.password)" -ForegroundColor White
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
Write-Host "Thong tin dang nhap:" -ForegroundColor Cyan
Write-Host "  Admin: admin@like68.vn / admin123@" -ForegroundColor White
Write-Host "  Manager: demo@like68.vn / demo123@" -ForegroundColor White

