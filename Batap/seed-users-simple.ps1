$apiUrl = "https://localhost:7086"
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

Write-Host "Seeding users..." -ForegroundColor Cyan

try {
    $response = Invoke-RestMethod -Uri "$apiUrl/api/seed/users" -Method Post -TimeoutSec 10
    Write-Host "SUCCESS! Users seeded!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Login credentials:" -ForegroundColor Cyan
    Write-Host "  Admin: admin@like68.vn / admin123@" -ForegroundColor White
    Write-Host "  Demo: demo@like68.vn / demo123@" -ForegroundColor White
} catch {
    $statusCode = $_.Exception.Response.StatusCode.value__
    if ($statusCode -eq 400) {
        Write-Host "Users already exist, password has been reset!" -ForegroundColor Yellow
        Write-Host ""
        Write-Host "Login credentials:" -ForegroundColor Cyan
        Write-Host "  Admin: admin@like68.vn / 123456@" -ForegroundColor White
        Write-Host "  Demo: demo@like68.vn / 123456@" -ForegroundColor White
    } else {
        Write-Host "ERROR: $($_.Exception.Message)" -ForegroundColor Red
        Write-Host ""
        Write-Host "Make sure the server is running:" -ForegroundColor Yellow
        Write-Host "  dotnet run" -ForegroundColor White
    }
}

