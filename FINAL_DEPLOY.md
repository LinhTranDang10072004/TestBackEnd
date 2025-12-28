# 🚀 Hướng Dẫn Deploy Cuối Cùng

## ✅ Trạng Thái Hiện Tại

**Tất cả đã sẵn sàng!** API và Nginx đang chạy tốt.

---

## 🎯 Chỉ Cần 2 Bước

### Bước 1: Cập Nhật Frontend Environment

Mở file: `baitapfronend/src/environments/environment.prod.ts`

**Thay đổi:**
```typescript
export const environment = {
  production: true,
  apiUrl: '/api'  // ← Dùng relative URL (khuyến nghị)
};
```

### Bước 2: Rebuild Frontend

**Cách 1: Dùng script tự động**
```powershell
.\rebuild-frontend.ps1
```

**Cách 2: Làm thủ công**
```powershell
cd baitapfronend
ng build --configuration production
cd ..
docker-compose restart nginx
```

---

## 🌐 Truy Cập

- **Frontend:** http://localhost:8081
- **API trực tiếp:** http://localhost:7086/api
- **API qua Nginx:** http://localhost:8081/api

---

## ✅ Test

Sau khi rebuild, mở browser và kiểm tra:
- ✅ Không còn lỗi `ERR_CONNECTION_REFUSED`
- ✅ Không còn lỗi `500 Internal Server Error`
- ✅ Services, Categories, Notifications load được

---

## 📝 Lưu Ý

- Port **8081** đang được dùng (8080 bị chiếm bởi container khác)
- Database `Like68DB` đang ở SQL Server local
- API đã kết nối thành công và hoạt động bình thường

---

## 🎉 Xong!

Sau 2 bước trên, hệ thống sẽ hoạt động hoàn toàn!

