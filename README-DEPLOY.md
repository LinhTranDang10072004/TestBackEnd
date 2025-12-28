# 🚀 Hướng Dẫn Deploy Backend API với Docker

## 📋 Tổng Quan

Hướng dẫn này sẽ giúp bạn deploy **.NET API Backend** cùng với **SQL Server** và **Angular Frontend** bằng Docker Compose.

---

## ✅ Yêu Cầu

- ✅ Docker Desktop đã cài đặt và đang chạy
- ✅ Angular đã build thành công (`dist/baitapfronend/browser/`)
- ✅ Backend project nằm ở `./Batap/`

---

## 🔧 Bước 1: Chuẩn Bị

### 1.1. Build Angular Frontend

```powershell
cd baitapfronend
ng build --configuration production
cd ..
```

Đảm bảo build output nằm ở: `dist/baitapfronend/browser/`

### 1.2. Kiểm Tra Files

Đảm bảo có các files sau:
- ✅ `Dockerfile` (cho backend)
- ✅ `docker-compose.yml` (cho tất cả services)
- ✅ `nginx.conf` (cho Angular frontend)
- ✅ `.dockerignore` (loại bỏ files không cần thiết)

---

## 🚀 Bước 2: Deploy

### 2.1. Chạy Script Deploy (Khuyến nghị)

```powershell
.\deploy.ps1
```

Script này sẽ:
- ✅ Kiểm tra Docker đang chạy
- ✅ Kiểm tra Angular build
- ✅ Dừng containers cũ
- ✅ Build và start tất cả services
- ✅ Đợi SQL Server sẵn sàng
- ✅ Hiển thị status và logs

### 2.2. Hoặc Deploy Thủ Công

```powershell
# Dừng containers hiện tại
docker-compose down

# Build và start tất cả services
docker-compose up -d --build

# Xem logs
docker-compose logs -f
```

---

## 🗄️ Bước 3: Setup Database

### 3.1. Chạy Migrations

```powershell
.\run-migrations.ps1
```

Hoặc thủ công:
```powershell
# Vào container API
docker exec -it batap-api bash

# Chạy migrations
dotnet ef database update
```

### 3.2. Seed Initial Data

```powershell
.\seed-data.ps1
```

Hoặc qua API:
```powershell
# POST http://localhost:5000/api/seed/users
Invoke-WebRequest -Uri "http://localhost:5000/api/seed/users" -Method POST
```

---

## ✅ Bước 4: Kiểm Tra

### 4.1. Kiểm Tra Services

```powershell
docker-compose ps
```

**Kết quả mong đợi:**
```
NAME                STATUS          PORTS
batap-sqlserver     Up (healthy)    0.0.0.0:1433->1433/tcp
batap-api           Up              0.0.0.0:5000->80/tcp
batap-angular       Up              0.0.0.0:8080->80/tcp
```

### 4.2. Test API

```powershell
# Test Swagger
Start-Process "http://localhost:5000/swagger"

# Test API endpoint
curl http://localhost:5000/api/services
```

### 4.3. Test Frontend

```powershell
# Mở browser
Start-Process "http://localhost:8080"
```

---

## 🔍 Troubleshooting

### ❌ Lỗi: API không khởi động

**Nguyên nhân:** SQL Server chưa sẵn sàng

**Giải pháp:**
```powershell
# Kiểm tra SQL Server logs
docker-compose logs sqlserver

# Đợi SQL Server khởi động xong, sau đó restart API
docker-compose restart api
```

### ❌ Lỗi: Connection String không đúng

**Nguyên nhân:** Connection string dùng `localhost` thay vì `sqlserver`

**Giải pháp:**
- Trong `docker-compose.yml`, đảm bảo dùng `Server=sqlserver` (tên service)
- Không dùng `Server=localhost` vì mỗi container có network riêng

### ❌ Lỗi: Port đã được sử dụng

**Giải pháp:**
```powershell
# Kiểm tra port nào đang dùng
netstat -ano | findstr :5000
netstat -ano | findstr :1433
netstat -ano | findstr :8080

# Hoặc đổi port trong docker-compose.yml
```

### ❌ Lỗi: Database không tồn tại

**Giải pháp:**
```powershell
# Chạy migrations
.\run-migrations.ps1
```

### ❌ Lỗi: CORS Error

**Giải pháp:**
- Đảm bảo `Program.cs` đã cho phép `http://localhost:8080`
- Restart API: `docker-compose restart api`

---

## 📊 Commands Hữu Ích

```powershell
# Xem logs
docker-compose logs -f

# Xem logs của một service
docker-compose logs -f api
docker-compose logs -f sqlserver
docker-compose logs -f nginx

# Restart một service
docker-compose restart api

# Stop tất cả
docker-compose down

# Stop và xóa volumes (xóa database)
docker-compose down -v

# Rebuild một service
docker-compose up -d --build api

# Vào container
docker exec -it batap-api bash
docker exec -it batap-sqlserver bash
```

---

## ✅ Checklist

- [ ] Docker Desktop đang chạy
- [ ] Angular đã build (`dist/baitapfronend/browser/`)
- [ ] `docker-compose.yml` đã cấu hình đúng
- [ ] SQL Server container đang chạy và healthy
- [ ] API container đang chạy
- [ ] Nginx container đang chạy
- [ ] API Swagger accessible: `http://localhost:5000/swagger`
- [ ] Angular app accessible: `http://localhost:8080`
- [ ] Database migrations đã chạy
- [ ] Initial data đã seed (nếu cần)
- [ ] Frontend có thể gọi API (không có CORS error)

---

## 🎉 Hoàn Thành!

Nếu tất cả đều OK, bạn đã deploy thành công:
- ✅ **Backend API:** `http://localhost:5000`
- ✅ **SQL Server:** `localhost:1433`
- ✅ **Frontend:** `http://localhost:8080`

**Tiếp theo:**
- Test đầy đủ các chức năng
- Setup SSL/HTTPS (nếu cần)
- Deploy lên production server


