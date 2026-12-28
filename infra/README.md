# Infrastructure

Docker Compose chạy PostgreSQL 17, API .NET 10, Nginx + Angular.

Từ repo root, sao chép `.env.example` thành `.env`, dùng mật khẩu chỉ dành cho phát triển local (không chứa dấu chấm phẩy để dùng connection string), rồi chạy:
```bash
docker compose up -d --build
docker compose ps
docker compose logs -f
```

Web và API qua Nginx: http://localhost:8080, readiness: http://localhost:8080/api/health/ready. PostgreSQL chỉ bind localhost. Dữ liệu lưu trong named volume. `docker compose down` dừng mà không xóa dữ liệu; `down -v` chỉ dành cho database dùng một lần.

SQL init tạo 8 schema khi volume mới; chưa tạo bảng nghiệp vụ. Đây là cấu hình local/CI, chưa triển khai máy chủ. Trước production cần HTTPS, quản lý secrets, backup, migration có phiên bản, cấu hình phân quyền và kiểm tra khôi phục.
