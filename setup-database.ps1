# 🗄️ Setup Database Script
# Tạo database và chạy migrations

Write-Host "🗄️  Setting up database..." -ForegroundColor Green

# Kiểm tra SQL Server đang chạy
$sqlRunning = docker ps --filter "name=batap-sqlserver" --format "{{.Names}}"
if (-not $sqlRunning) {
    Write-Host "❌ SQL Server container is not running. Please start it first: docker-compose up -d sqlserver" -ForegroundColor Red
    exit 1
}

Write-Host "`n📋 Creating database..." -ForegroundColor Yellow
$result = docker exec batap-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P YourStrong@Password123 -Q "IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'Like68DB') CREATE DATABASE Like68DB" 2>&1

if ($LASTEXITCODE -eq 0) {
    Write-Host "✅ Database created successfully!" -ForegroundColor Green
} else {
    Write-Host "⚠️  Database may already exist or error occurred" -ForegroundColor Yellow
    Write-Host $result -ForegroundColor Gray
}

Write-Host "`n📋 Running migrations..." -ForegroundColor Yellow
cd Batap
dotnet ef database update --connection "Server=localhost,1433;Database=Like68DB;User Id=sa;Password=YourStrong@Password123;TrustServerCertificate=True;Encrypt=True;"
cd ..

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n✅ Migrations completed!" -ForegroundColor Green
} else {
    Write-Host "`n⚠️  Migrations may have failed. Please check the error above." -ForegroundColor Yellow
}

Write-Host "`n🔄 Restarting API..." -ForegroundColor Yellow
docker-compose restart api

Write-Host "`n✅ Database setup completed!" -ForegroundColor Green
Write-Host "`n📝 Test API:" -ForegroundColor Cyan
Write-Host "   curl http://localhost:5000/api/services" -ForegroundColor White
Write-Host "   curl http://localhost:7086/api/services" -ForegroundColor White


