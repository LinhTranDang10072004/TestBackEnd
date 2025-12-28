# 🔧 Quick Fix: Frontend API URL Issue
# Script này giúp fix lỗi ERR_CONNECTION_REFUSED khi frontend gọi API

Write-Host "🔧 Fixing Frontend API URL Configuration..." -ForegroundColor Green

Write-Host "`n📋 Vấn đề:" -ForegroundColor Yellow
Write-Host "   Frontend đang gọi API ở port 7086 nhưng API chạy ở port 5000 hoặc qua nginx proxy" -ForegroundColor White

Write-Host "`n✅ Giải pháp:" -ForegroundColor Yellow
Write-Host "   1. API đã được expose ở port 7086 trong docker-compose.yml" -ForegroundColor White
Write-Host "   2. Nginx đã được cấu hình để proxy /api/ đến backend" -ForegroundColor White
Write-Host "   3. Frontend nên dùng relative URL '/api' hoặc 'http://localhost:7086/api'" -ForegroundColor White

Write-Host "`n🚀 Starting services..." -ForegroundColor Yellow

# Đợi SQL Server sẵn sàng
Write-Host "`n⏳ Waiting for SQL Server..." -ForegroundColor Yellow
Start-Sleep -Seconds 15

# Start tất cả services
docker-compose up -d

Write-Host "`n⏳ Waiting for services to be ready..." -ForegroundColor Yellow
Start-Sleep -Seconds 10

# Kiểm tra status
Write-Host "`n📊 Service Status:" -ForegroundColor Yellow
docker-compose ps

Write-Host "`n✅ Services started!" -ForegroundColor Green
Write-Host "`n🌐 Access URLs:" -ForegroundColor Cyan
Write-Host "   - Frontend:    http://localhost:8080" -ForegroundColor White
Write-Host "   - API (5000):  http://localhost:5000/api" -ForegroundColor White
Write-Host "   - API (7086):  http://localhost:7086/api" -ForegroundColor White
Write-Host "   - API Proxy:   http://localhost:8080/api" -ForegroundColor White
Write-Host "   - Swagger:     http://localhost:5000/swagger" -ForegroundColor White

Write-Host "`n📝 Next Steps:" -ForegroundColor Yellow
Write-Host "   1. Cập nhật Angular environment.prod.ts:" -ForegroundColor White
Write-Host "      apiUrl: '/api'  (relative URL - khuyến nghị)" -ForegroundColor Gray
Write-Host "      HOẶC" -ForegroundColor Gray
Write-Host "      apiUrl: 'http://localhost:7086/api'  (port 7086)" -ForegroundColor Gray
Write-Host "   2. Rebuild Angular: ng build --configuration production" -ForegroundColor White
Write-Host "   3. Restart nginx: docker-compose restart nginx" -ForegroundColor White

Write-Host "`n💡 Xem file FIX_FRONTEND_API_URL.md để biết chi tiết!" -ForegroundColor Cyan


