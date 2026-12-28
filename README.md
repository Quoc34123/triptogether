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

## Trạng thái

Repository này là bộ khung cây thư mục ban đầu; các thư mục trống được giữ bằng `.gitkeep`. Chưa có ứng dụng chạy được, solution .NET, package Angular, container hay CI hoạt động. Sprint 1 sẽ khởi tạo công cụ, health endpoint và kiểm chứng build.

MVP không có đặt vé/xe/tour và thanh toán thật; lưu trú chỉ nhập thủ công hoặc mô phỏng.
