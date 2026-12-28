# Sprint 1 — Chạy dự án local

## Yêu cầu
- Git, Docker Desktop / Docker Compose v2
- Node.js 24.15+ (dùng 24.24.0 như .nvmrc)
- .NET SDK 10.0.405 (global.json)

## Cách 1: chạy toàn bộ bằng Docker

```powershell
git clone -b dev https://github.com/Quoc34123/triptogether.git
cd triptogether
Copy-Item .env.example .env
docker compose up -d --build
docker compose ps
```

Mở http://localhost:8080. Nếu port bận, chỉnh WEB_PORT trong .env.
- /api/health/live: HTTP 200 khi API chạy.
- /api/health/ready: HTTP 200 khi PostgreSQL trả SELECT 1; HTTP 503 nếu chưa kết nối.
- /api/system/modules: danh sách 8 module được đăng ký.
- Database chỉ mở trên localhost port POSTGRES_PORT.

## Cách 2: frontend + backend hot reload, PostgreSQL bằng Docker

PowerShell ở root:
```powershell
Copy-Item .env.example .env
docker compose up -d postgres
# Dùng mật khẩu local trong .env và sửa chuỗi nếu đã đổi cấu hình.
dotnet user-secrets set "ConnectionStrings:Postgres" "Host=127.0.0.1;Port=5432;Database=triptogether;Username=triptogether;Password=local_dev_only_change_me" --project backend/src/TripTogether.Api
dotnet watch --project backend/src/TripTogether.Api run
```
API development mặc định tại http://127.0.0.1:5080. OpenAPI JSON: /openapi/v1.json.
Ở terminal khác:
```powershell
cd frontend
npm ci
npm start
```
Mở http://localhost:4200. Angular dev proxy forward /api và /hubs sang API.

## Build và test

```powershell
dotnet build backend/TripTogether.slnx
dotnet test backend/TripTogether.slnx
cd frontend
npm ci
npm run build
npm run test:ci
```

CI chạy build và test hai phần, sau đó build Docker và gọi health qua Nginx để kiểm chứng kết nối DB.

Không commit .env, user-secrets hay mật khẩu thật. Không dùng docker compose down -v nếu cần giữ dữ liệu.
