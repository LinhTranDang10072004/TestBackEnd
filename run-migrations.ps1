# 🗄️ Run Database Migrations
# This script runs EF Core migrations in the Docker container

Write-Host "🗄️  Running Database Migrations..." -ForegroundColor Green

# Check if API container is running
$apiRunning = docker ps --filter "name=batap-api" --format "{{.Names}}"
if (-not $apiRunning) {
    Write-Host "❌ API container is not running. Please start it first: docker-compose up -d" -ForegroundColor Red
    exit 1
}

Write-Host "`n📋 Running migrations..." -ForegroundColor Yellow

# Option 1: Run migrations inside container (if dotnet ef tools are installed)
Write-Host "`nMethod 1: Running migrations inside container..." -ForegroundColor Cyan
docker exec batap-api dotnet ef database update --project /app /app/Batap.dll

if ($LASTEXITCODE -ne 0) {
    Write-Host "⚠️  Method 1 failed. Trying Method 2..." -ForegroundColor Yellow
    
    # Option 2: Run migrations from host (requires .NET SDK)
    Write-Host "`nMethod 2: Running migrations from host..." -ForegroundColor Cyan
    $connectionString = "Server=localhost,1433;Database=Like68DB;User Id=sa;Password=YourStrong@Password123;TrustServerCertificate=True;Encrypt=True;"
    
    Push-Location ".\Batap"
    dotnet ef database update --connection $connectionString
    Pop-Location
}

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n✅ Migrations completed successfully!" -ForegroundColor Green
} else {
    Write-Host "`n❌ Migrations failed. Please check the error above." -ForegroundColor Red
    Write-Host "`n💡 Alternative: Run migrations manually:" -ForegroundColor Yellow
    Write-Host "   docker exec -it batap-api bash" -ForegroundColor White
    Write-Host "   dotnet ef database update" -ForegroundColor White
}


