# ✅ Hướng Dẫn Deploy - Final

## 🎉 Trạng Thái Hiện Tại

### ✅ Containers Đã Được Cấu Hình

- ✅ **SQL Server:** `localhost:1433`
- ✅ **.NET API:** `localhost:5000` và `localhost:7086`
- ✅ **Nginx Frontend:** `localhost:8080`

---

## 🔧 Fix Frontend API URL

### Vấn Đề

Frontend đang gọi API ở port `7086` nhưng gặp lỗi `ERR_CONNECTION_REFUSED`.

### ✅ Giải Pháp

**Cách 1: Cập nhật Angular Environment (Khuyến nghị)**

1. Mở file: `baitapfronend/src/environments/environment.prod.ts`

2. Cập nhật:
```typescript
export const environment = {
  production: true,
  apiUrl: '/api'  // Relative URL - sẽ đi qua nginx proxy
  // HOẶC
  // apiUrl: 'http://localhost:7086/api'  // Port 7086
};
```

3. Rebuild Angular:
```bash
cd baitapfronend
ng build --configuration production
cd ..
```

4. Restart nginx:
```powershell
docker-compose restart nginx
```

**Cách 2: API đã expose ở port 7086**

API đã được cấu hình để expose ở port `7086`. Chỉ cần đảm bảo Angular environment trỏ đúng:
```typescript
apiUrl: 'http://localhost:7086/api'
```

---

## 🗄️ Setup Database

### Bước 1: Đợi SQL Server Sẵn Sàng

```powershell
# Kiểm tra SQL Server logs
docker-compose logs sqlserver

# Đợi thấy dòng: "SQL Server is now ready for client connections"
```

### Bước 2: Tạo Database và Chạy Migrations

**Option A: Dùng Script (Nếu có .NET SDK trên host)**

```powershell
.\setup-database.ps1
```

**Option B: Chạy Thủ Công**

```powershell
cd Batap
dotnet ef database update --connection "Server=localhost,1433;Database=Like68DB;User Id=sa;Password=YourStrong@Password123;TrustServerCertificate=True;Encrypt=True;"
cd ..
```

**Option C: Dùng SQL Server Management Studio**

1. Connect đến: `localhost,1433`
2. Username: `sa`
3. Password: `YourStrong@Password123`
4. Tạo database: `Like68DB`
5. Chạy migrations từ Visual Studio hoặc command line

### Bước 3: Restart API

```powershell
docker-compose restart api
```

---

## 🌐 Truy Cập Services

- **Frontend:** http://localhost:8080
- **API (Port 5000):** http://localhost:5000/api
- **API (Port 7086):** http://localhost:7086/api
- **API Proxy:** http://localhost:8080/api
- **Swagger:** http://localhost:5000/swagger

---

## ✅ Checklist

- [x] Containers đã được cấu hình và start
- [x] API expose ở port 5000 và 7086
- [x] Nginx proxy đã cấu hình
- [ ] **Database đã được tạo** ← Cần làm
- [ ] **Migrations đã chạy** ← Cần làm
- [ ] **Frontend environment đã cập nhật** ← Cần làm
- [ ] **Frontend đã rebuild** ← Cần làm
- [ ] **Test thành công** ← Cần làm

---

## 🚀 Quick Commands

```powershell
# Xem status
docker-compose ps

# Xem logs
docker-compose logs -f api

# Restart services
docker-compose restart api
docker-compose restart nginx

# Stop tất cả
docker-compose down

# Start lại
docker-compose up -d
```

---

## 📝 Tóm Tắt Các Bước Cần Làm

1. ✅ **Containers đã start** - Done
2. ⏳ **Đợi SQL Server sẵn sàng** (khoảng 30-60 giây)
3. 🔧 **Tạo database và chạy migrations** - Cần làm
4. 🔧 **Cập nhật Angular environment** - Cần làm
5. 🔧 **Rebuild Angular** - Cần làm
6. ✅ **Test** - Sau khi làm xong các bước trên

---

## 🎯 Next Steps

1. Chạy `.\setup-database.ps1` để tạo database và migrations
2. Cập nhật Angular `environment.prod.ts` với `apiUrl: '/api'`
3. Rebuild Angular: `ng build --configuration production`
4. Restart nginx: `docker-compose restart nginx`
5. Test: Mở http://localhost:8080 và kiểm tra không còn lỗi


