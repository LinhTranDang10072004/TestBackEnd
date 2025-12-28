# ✅ Deploy Status - Backend + Frontend

## 🎉 Trạng Thái Hiện Tại

### ✅ Containers Đang Chạy

```powershell
docker-compose ps
```

**Kết quả:**
```
NAME              STATUS          PORTS
batap-sqlserver   Up (healthy)    0.0.0.0:1433->1433/tcp
batap-api         Up              0.0.0.0:5000->80/tcp, 0.0.0.0:7086->80/tcp
batap-angular     Up              0.0.0.0:8080->80/tcp
```

---

## 🔧 Fix Frontend API URL

### ❌ Vấn Đề

Frontend đang gọi API ở port `7086` nhưng gặp lỗi `ERR_CONNECTION_REFUSED`.

**Lỗi:**
```
Failed to load resource: net::ERR_CONNECTION_REFUSED
:7086/api/services/categories
```

### ✅ Giải Pháp

**Option 1: Dùng Relative URL (Khuyến nghị)**

Cập nhật `src/environments/environment.prod.ts`:
```typescript
export const environment = {
  production: true,
  apiUrl: '/api'  // Relative URL - sẽ đi qua nginx proxy
};
```

Sau đó:
```bash
cd baitapfronend
ng build --configuration production
cd ..
docker-compose restart nginx
```

**Option 2: Dùng Port 7086**

API đã được expose ở port `7086`. Cập nhật Angular:
```typescript
export const environment = {
  production: true,
  apiUrl: 'http://localhost:7086/api'
};
```

Rebuild và restart nginx như trên.

---

## 🌐 Truy Cập Services

- **Frontend:** http://localhost:8080
- **API (Port 5000):** http://localhost:5000/api
- **API (Port 7086):** http://localhost:7086/api
- **API Proxy (Qua Nginx):** http://localhost:8080/api
- **Swagger:** http://localhost:5000/swagger

---

## 🗄️ Database Setup

### Tạo Database (Nếu Chưa Có)

```powershell
docker exec -it batap-sqlserver /opt/mssql-tools/bin/sqlcmd \
  -S localhost -U sa -P YourStrong@Password123 \
  -Q "CREATE DATABASE Like68DB"
```

### Chạy Migrations

```powershell
.\run-migrations.ps1
```

Hoặc thủ công:
```powershell
cd Batap
dotnet ef database update --connection "Server=localhost,1433;Database=Like68DB;User Id=sa;Password=YourStrong@Password123;TrustServerCertificate=True;"
```

---

## 📊 Kiểm Tra

### Test API

```powershell
# Test port 5000
curl http://localhost:5000/api/services

# Test port 7086
curl http://localhost:7086/api/services

# Test qua nginx proxy
curl http://localhost:8080/api/services
```

### Xem Logs

```powershell
# API logs
docker-compose logs -f api

# SQL Server logs
docker-compose logs -f sqlserver

# Nginx logs
docker-compose logs -f nginx
```

---

## 🔍 Troubleshooting

### API Trả Về 500 Error

**Nguyên nhân:** Database chưa được tạo hoặc migrations chưa chạy.

**Giải pháp:**
1. Tạo database (xem trên)
2. Chạy migrations (xem trên)
3. Restart API: `docker-compose restart api`

### Frontend Vẫn Gặp ERR_CONNECTION_REFUSED

**Giải pháp:**
1. Kiểm tra API đang chạy: `docker-compose ps`
2. Test API trực tiếp: `curl http://localhost:7086/api/services`
3. Cập nhật Angular environment và rebuild
4. Restart nginx: `docker-compose restart nginx`

---

## ✅ Checklist

- [x] SQL Server container đang chạy
- [x] API container đang chạy (port 5000 và 7086)
- [x] Nginx container đang chạy
- [ ] Database đã được tạo
- [ ] Migrations đã chạy
- [ ] Frontend environment đã cập nhật
- [ ] Frontend đã rebuild
- [ ] Frontend có thể gọi API thành công

---

## 🎯 Next Steps

1. **Tạo Database:** Chạy lệnh tạo database ở trên
2. **Chạy Migrations:** Chạy `.\run-migrations.ps1`
3. **Fix Frontend:** Cập nhật `environment.prod.ts` và rebuild
4. **Test:** Kiểm tra frontend có thể gọi API thành công


