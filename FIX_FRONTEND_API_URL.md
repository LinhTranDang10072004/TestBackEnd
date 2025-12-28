# 🔧 Fix Frontend API URL Configuration

## ❌ Vấn Đề

Frontend đang gọi API ở port `7086` nhưng trong Docker, API chạy ở port `5000` hoặc qua nginx proxy.

**Lỗi:**
```
Failed to load resource: net::ERR_CONNECTION_REFUSED
:7086/api/services/categories
```

---

## ✅ Giải Pháp

### Option 1: Sử dụng Nginx Proxy (Khuyến nghị)

Frontend nên gọi API qua **relative URL** để đi qua nginx proxy:

**Thay đổi trong Angular:**

1. **File:** `src/environments/environment.prod.ts`
```typescript
export const environment = {
  production: true,
  apiUrl: '/api'  // Relative URL - sẽ đi qua nginx proxy
};
```

2. **File:** `src/environments/environment.ts` (development)
```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5000/api'  // Hoặc port 7086 khi chạy local
};
```

3. **Rebuild Angular:**
```bash
cd baitapfronend
ng build --configuration production
cd ..
```

4. **Restart nginx:**
```powershell
docker-compose restart nginx
```

**Lợi ích:**
- ✅ Không cần hardcode port
- ✅ Tự động đi qua nginx proxy
- ✅ CORS được xử lý bởi nginx
- ✅ Dễ deploy production

---

### Option 2: Sử dụng Port 7086 (Đã cấu hình)

Docker-compose đã được cấu hình để expose API ở port `7086`:

**Cập nhật Angular environment:**

1. **File:** `src/environments/environment.prod.ts`
```typescript
export const environment = {
  production: true,
  apiUrl: 'http://localhost:7086/api'  // Port 7086
};
```

2. **Rebuild và restart:**
```bash
cd baitapfronend
ng build --configuration production
cd ..
docker-compose restart nginx
```

---

### Option 3: Sử dụng Port 5000

**Cập nhật Angular environment:**

1. **File:** `src/environments/environment.prod.ts`
```typescript
export const environment = {
  production: true,
  apiUrl: 'http://localhost:5000/api'  // Port 5000
};
```

2. **Rebuild và restart:**
```bash
cd baitapfronend
ng build --configuration production
cd ..
docker-compose restart nginx
```

---

## 🔍 Kiểm Tra

### 1. Kiểm tra API đang chạy ở port nào:

```powershell
# Port 5000
curl http://localhost:5000/api/services

# Port 7086
curl http://localhost:7086/api/services

# Qua nginx proxy
curl http://localhost:8080/api/services
```

### 2. Kiểm tra Frontend có thể gọi API:

Mở browser console và kiểm tra:
- ✅ Không có lỗi `ERR_CONNECTION_REFUSED`
- ✅ API calls thành công
- ✅ Response có data

---

## 📝 Tóm Tắt

**Cách tốt nhất:** Dùng **Option 1** (relative URL `/api`) vì:
- ✅ Không phụ thuộc vào port
- ✅ Tự động đi qua nginx
- ✅ Dễ maintain

**Quick fix:** Dùng **Option 2** (port 7086) nếu không muốn rebuild frontend ngay.

---

## 🚀 Sau Khi Fix

1. Rebuild Angular với environment mới
2. Restart nginx container
3. Test lại frontend
4. Kiểm tra không còn lỗi `ERR_CONNECTION_REFUSED`


