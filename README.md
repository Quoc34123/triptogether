# TripTogether

Nền tảng lập kế hoạch du lịch nhóm, cộng tác, bình chọn, lập lịch và chia chi phí theo người thực sự tham gia.

## Công nghệ dự kiến

- Frontend: Angular 22, TypeScript, Angular Material, SCSS.
- Backend: ASP.NET Core Web API, .NET 10 LTS, EF Core 10, SignalR.
- Database: PostgreSQL (schema theo module).
- Vận hành: Docker Compose, Nginx, GitHub Actions.
- Kiểm thử: xUnit, Testcontainers, Playwright.

## Cấu trúc dự án

```text
triptogether/
├── frontend/
│   └── src/app/
│       ├── core/
│       ├── shared/
│       └── features/
├── backend/
│   ├── src/
│   │   ├── TripTogether.Api/
│   │   ├── Modules/
│   │   │   ├── Identity/
│   │   │   ├── Catalog/
│   │   │   ├── Trips/
│   │   │   ├── Collaboration/
│   │   │   ├── Planning/
│   │   │   ├── Finance/
│   │   │   ├── Lodging/
│   │   │   └── Notifications/
│   │   └── Shared/
│   └── tests/
├── e2e/
├── infra/
├── docs/
├── scripts/
└── .github/workflows/
```

Mỗi module backend có `Contracts/`, `Domain/`, `Features/`, `Infrastructure/` và thư mục migrations riêng. Module không truy cập trực tiếp bảng thuộc module khác.

## Tài liệu

- [Mô tả dự án](docs/TripTogether_Mo_ta_du_an.md)
- [Thiết kế hệ thống và lộ trình 16 tuần](docs/TripTogether_Thiet_ke_he_thong_va_lo_trinh.md)
- [ADR 0001: Modular Monolith](docs/adr/0001-modular-monolith.md)

## Khởi động (Sprint 1 / nhánh dev)

Yêu cầu Docker Desktop và Docker Compose v2. Từ thư mục gốc:

```powershell
Copy-Item .env.example .env
docker compose up -d --build
```

Web: http://localhost:8080. API: /api/health/live, /api/health/ready và /api/system/modules.

Để code với hot reload, xem [Hướng dẫn chạy local](docs/runbooks/local-development.md).
CI: GitHub Actions build/test Angular và .NET, kiểm thử smoke qua Nginx và PostgreSQL.

## Trạng thái

Đã khởi tạo Angular 22, .NET 10 solution, API host và 8 module class libraries, cấu hình Compose/CI. Module chưa có tính năng nghiệp vụ hoặc migrations EF. Definition of Done của Sprint 1 cần kết quả CI và demo xác nhận.
MVP không có đặt vé/xe/tour và thanh toán thật; lưu trú chỉ nhập thủ công hoặc mô phỏng.

## Quy ước Git

- `main`: phiên bản ổn định.
- `dev`: tích hợp công việc phát triển.
- Tạo feature branch từ dev và gửi pull request về dev (ví dụ `feature/TT-12-identity-register`).
