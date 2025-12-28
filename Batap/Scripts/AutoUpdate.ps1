# ============================================
# Script tự động chạy Update Database
# ============================================

param(
    [string]$ApiUrl = "http://localhost:5001",
    [switch]$AllServices = $false
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Auto Update Database - Services Data" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Kiểm tra server có đang chạy không
Write-Host "Đang kiểm tra server..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "$ApiUrl/api/updatedata/check-services" -Method Get -ErrorAction Stop
    Write-Host "✓ Server đang chạy!" -ForegroundColor Green
} catch {
    Write-Host "✗ Server không chạy hoặc không thể kết nối!" -ForegroundColor Red
    Write-Host "Vui lòng chạy: dotnet run" -ForegroundColor Yellow
    exit 1
}

Write-Host ""
Write-Host "Đang kiểm tra dữ liệu hiện tại..." -ForegroundColor Yellow

# Kiểm tra services hiện tại
try {
    $checkResponse = Invoke-RestMethod -Uri "$ApiUrl/api/updatedata/check-services" -Method Get
    Write-Host "Tổng số services: $($checkResponse.totalServices)" -ForegroundColor White
    Write-Host "Services có Slug: $($checkResponse.withSlug)" -ForegroundColor White
    Write-Host "Services chưa có Slug: $($checkResponse.withoutSlug)" -ForegroundColor White
    Write-Host ""
} catch {
    Write-Host "Không thể kiểm tra dữ liệu" -ForegroundColor Red
}

# Chọn endpoint
if ($AllServices) {
    $endpoint = "$ApiUrl/api/updatedata/update-all-services-slug"
    Write-Host "Đang update TẤT CẢ services (37 dịch vụ)..." -ForegroundColor Yellow
} else {
    $endpoint = "$ApiUrl/api/updatedata/update-services-slug"
    Write-Host "Đang update Facebook services (13 dịch vụ)..." -ForegroundColor Yellow
}

# Chạy update
try {
    Write-Host ""
    $response = Invoke-RestMethod -Uri $endpoint -Method Post
    
    if ($response.success) {
        Write-Host "✓ Update thành công!" -ForegroundColor Green
        Write-Host "Đã cập nhật: $($response.updatedCount) dịch vụ" -ForegroundColor Green
        Write-Host ""
        Write-Host "Message: $($response.message)" -ForegroundColor Cyan
    } else {
        Write-Host "✗ Update thất bại!" -ForegroundColor Red
        Write-Host "Error: $($response.message)" -ForegroundColor Red
    }
} catch {
    Write-Host "✗ Lỗi khi update!" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Kiểm tra kết quả
Write-Host ""
Write-Host "Đang kiểm tra kết quả..." -ForegroundColor Yellow
try {
    $checkResponse = Invoke-RestMethod -Uri "$ApiUrl/api/updatedata/check-services" -Method Get
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host "Kết quả:" -ForegroundColor Cyan
    Write-Host "========================================" -ForegroundColor Cyan
    Write-Host "Tổng số services: $($checkResponse.totalServices)" -ForegroundColor White
    Write-Host "Services có Slug: $($checkResponse.withSlug)" -ForegroundColor Green
    Write-Host "Services chưa có Slug: $($checkResponse.withoutSlug)" -ForegroundColor Yellow
    Write-Host "Services có VideoUrl: $($checkResponse.withVideoUrl)" -ForegroundColor Green
    Write-Host ""
    
    # Hiển thị một số services đã update
    Write-Host "Một số services đã update:" -ForegroundColor Cyan
    $checkResponse.services | Where-Object { $_.slug -ne $null } | Select-Object -First 5 | ForEach-Object {
        Write-Host "  - ID $($_.id): $($_.name) -> Slug: $($_.slug)" -ForegroundColor White
    }
} catch {
    Write-Host "Không thể kiểm tra kết quả" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "Hoàn thành!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Test API:" -ForegroundColor Yellow
Write-Host "  GET $ApiUrl/api/servicedetail/auto-like" -ForegroundColor Cyan
Write-Host "  GET $ApiUrl/api/servicedetail/auto-share" -ForegroundColor Cyan
Write-Host "  GET $ApiUrl/api/servicedetail/auto-comment" -ForegroundColor Cyan

