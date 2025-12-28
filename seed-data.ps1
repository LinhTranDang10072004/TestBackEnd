# 🌱 Seed Initial Data
# This script seeds initial data into the database

Write-Host "🌱 Seeding Initial Data..." -ForegroundColor Green

# Check if API container is running
$apiRunning = docker ps --filter "name=batap-api" --format "{{.Names}}"
if (-not $apiRunning) {
    Write-Host "❌ API container is not running. Please start it first: docker-compose up -d" -ForegroundColor Red
    exit 1
}

Write-Host "`n📋 Calling seed endpoint..." -ForegroundColor Yellow

# Call the seed endpoint (if available)
$response = Invoke-WebRequest -Uri "http://localhost:5000/api/seed/users" -Method POST -UseBasicParsing -ErrorAction SilentlyContinue

if ($response.StatusCode -eq 200) {
    Write-Host "✅ Data seeded successfully!" -ForegroundColor Green
    Write-Host $response.Content -ForegroundColor Gray
} else {
    Write-Host "⚠️  Seed endpoint not available or failed." -ForegroundColor Yellow
    Write-Host "`n💡 Alternative: Seed data manually through API:" -ForegroundColor Yellow
    Write-Host "   POST http://localhost:5000/api/seed/users" -ForegroundColor White
    Write-Host "   Or use Swagger: http://localhost:5000/swagger" -ForegroundColor White
}


