# 🚀 Deploy Script for Batap Backend + Frontend
# This script helps you deploy the entire stack with Docker Compose

Write-Host "🚀 Starting Deployment..." -ForegroundColor Green

# Check if Docker is running
Write-Host "`n📋 Checking Docker..." -ForegroundColor Yellow
try {
    docker ps | Out-Null
    Write-Host "✅ Docker is running" -ForegroundColor Green
} catch {
    Write-Host "❌ Docker is not running. Please start Docker Desktop." -ForegroundColor Red
    exit 1
}

# Check if Angular dist folder exists
Write-Host "`n📋 Checking Angular build..." -ForegroundColor Yellow
if (Test-Path ".\dist\baitapfronend\browser") {
    Write-Host "✅ Angular build found" -ForegroundColor Green
} else {
    Write-Host "⚠️  Angular build not found at .\dist\baitapfronend\browser" -ForegroundColor Yellow
    Write-Host "   Please build Angular first: ng build --configuration production" -ForegroundColor Yellow
    $continue = Read-Host "   Continue anyway? (y/n)"
    if ($continue -ne "y") {
        exit 1
    }
}

# Stop existing containers
Write-Host "`n🛑 Stopping existing containers..." -ForegroundColor Yellow
docker-compose down

# Build and start all services
Write-Host "`n🔨 Building and starting services..." -ForegroundColor Yellow
docker-compose up -d --build

# Wait for SQL Server to be ready
Write-Host "`n⏳ Waiting for SQL Server to be ready..." -ForegroundColor Yellow
$maxAttempts = 30
$attempt = 0
$sqlReady = $false

while ($attempt -lt $maxAttempts -and -not $sqlReady) {
    Start-Sleep -Seconds 2
    $attempt++
    $health = docker inspect --format='{{.State.Health.Status}}' batap-sqlserver 2>$null
    if ($health -eq "healthy") {
        $sqlReady = $true
        Write-Host "✅ SQL Server is ready!" -ForegroundColor Green
    } else {
        Write-Host "   Attempt $attempt/$maxAttempts..." -ForegroundColor Gray
    }
}

if (-not $sqlReady) {
    Write-Host "⚠️  SQL Server may not be ready yet. Please check logs: docker-compose logs sqlserver" -ForegroundColor Yellow
}

# Wait a bit more for API to start
Write-Host "`n⏳ Waiting for API to start..." -ForegroundColor Yellow
Start-Sleep -Seconds 10

# Check service status
Write-Host "`n📊 Service Status:" -ForegroundColor Yellow
docker-compose ps

# Show logs
Write-Host "`n📝 Recent logs:" -ForegroundColor Yellow
docker-compose logs --tail=20

Write-Host "`n✅ Deployment completed!" -ForegroundColor Green
Write-Host "`n🌐 Access your services:" -ForegroundColor Cyan
Write-Host "   - Frontend:    http://localhost:8080" -ForegroundColor White
Write-Host "   - API Swagger: http://localhost:5000/swagger" -ForegroundColor White
Write-Host "   - SQL Server:  localhost:1433" -ForegroundColor White

Write-Host "`n📋 Useful commands:" -ForegroundColor Cyan
Write-Host "   - View logs:    docker-compose logs -f" -ForegroundColor White
Write-Host "   - Stop all:     docker-compose down" -ForegroundColor White
Write-Host "   - Restart API:  docker-compose restart api" -ForegroundColor White

Write-Host "`n⚠️  Next steps:" -ForegroundColor Yellow
Write-Host "   1. Run database migrations (if needed)" -ForegroundColor White
Write-Host "   2. Seed initial data (if needed)" -ForegroundColor White
Write-Host "   3. Test API endpoints" -ForegroundColor White


