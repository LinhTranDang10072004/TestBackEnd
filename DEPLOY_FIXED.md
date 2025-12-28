# ✅ Deploy Thành Công - Hướng Dẫn Hoàn Chỉnh

## 🎉 Trạng Thái Hiện Tại

- ✅ **API Backend:** Đang chạy ở port **7086**
- ✅ **Nginx Frontend:** Đang chạy ở port **8081**
- ✅ **Database:** Kết nối đến SQL Server local (`Like68DB`)
- ✅ **Tất cả API endpoints:** Hoạt động bình thường

---

## 📋 Các Port Đang Sử Dụng

| Service | Port | URL |
|---------|------|-----|
| API Backend | 7086 | http://localhost:7086/api |
| Frontend (Nginx) | 8081 | http://localhost:8081 |
| API qua Nginx | 8081 | http://localhost:8081/api |

---

## 🔧 Fix Frontend API URL

### Cách 1: Dùng Relative URL (Khuyến nghị)

Cập nhật `baitapfronend/src/environments/environment.prod.ts`:

```typescript
export const environment = {
  production: true,
  apiUrl: '/api'  // Relative URL - sẽ đi qua nginx proxy
};
```

**Lợi ích:**
- ✅ Không cần hardcode port
- ✅ Tự động đi qua nginx proxy
- ✅ CORS được xử lý tự động
- ✅ Dễ deploy production

### Cách 2: Dùng Port 8081

```typescript
export const environment = {
  production: true,
  apiUrl: 'http://localhost:8081/api'  // Port 8081
};
```

---

## 🚀 Rebuild và Deploy

### Bước 1: Rebuild Angular Frontend

```bash
cd baitapfronend
ng build --configuration production
cd ..
```

### Bước 2: Restart Nginx

```powershell
docker-compose restart nginx
```

### Bước 3: Test

Mở browser: http://localhost:8081

---

## 📝 API Endpoints Đã Test

| Endpoint | Method | Status |
|----------|--------|--------|
| `/api/services` | GET | ✅ 200 OK |
| `/api/services/categories` | GET | ✅ 200 OK |
| `/api/notifications?limit=5` | GET | ✅ 200 OK |

---

## 🔍 Troubleshooting

### Nếu Frontend vẫn báo lỗi 500:

1. **Kiểm tra API trực tiếp:**
   ```powershell
   curl http://localhost:7086/api/services
   ```

2. **Kiểm tra qua Nginx:**
   ```powershell
   curl http://localhost:8081/api/services
   ```

3. **Xem logs:**
   ```powershell
   docker-compose logs api --tail 50
   docker-compose logs nginx --tail 50
   ```

### Nếu Port bị conflict:

1. **Kiểm tra port đang dùng:**
   ```powershell
   Get-NetTCPConnection -LocalPort 8081
   ```

2. **Đổi port trong `docker-compose.yml`:**
   ```yaml
   ports:
     - "8082:80"  # Đổi sang port khác
   ```

3. **Restart:**
   ```powershell
   docker-compose down
   docker-compose up -d
   ```

---

## 🎯 Quick Commands

```powershell
# Xem trạng thái containers
docker-compose ps

# Xem logs API
docker-compose logs api --tail 50

# Xem logs Nginx
docker-compose logs nginx --tail 50

# Restart tất cả
docker-compose restart

# Stop tất cả
docker-compose down

# Start lại
docker-compose up -d
```

---

## ✅ Checklist Deploy

- [x] API container đang chạy
- [x] Nginx container đang chạy
- [x] Database kết nối thành công
- [x] API endpoints hoạt động
- [ ] Frontend đã rebuild với environment mới
- [ ] Frontend đã test và không còn lỗi

---

## 📞 Lưu Ý

- **Port 8080** đang bị container khác (`your-angular-app`) chiếm, nên đã đổi sang **8081**
- Database `Like68DB` đang ở SQL Server local, không phải trong Docker
- API đang kết nối qua `host.docker.internal` đến SQL Server local

---

## 🎉 Hoàn Thành!

Sau khi rebuild frontend và restart nginx, hệ thống sẽ hoạt động hoàn toàn!

