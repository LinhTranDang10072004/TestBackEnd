# Rebuild Angular Frontend và Restart Nginx

Write-Host "🔨 Rebuilding Angular Frontend..." -ForegroundColor Cyan

# Rebuild Angular
Set-Location baitapfronend
npm run build -- --configuration production
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Build failed!" -ForegroundColor Red
    Set-Location ..
    exit 1
}
Set-Location ..

Write-Host "✅ Build completed!" -ForegroundColor Green

# Restart Nginx
Write-Host "🔄 Restarting Nginx..." -ForegroundColor Cyan
docker-compose restart nginx

Write-Host "✅ Done! Frontend available at: http://localhost:8081" -ForegroundColor Green

