# Backend

ASP.NET Core Web API / .NET 10 LTS. Một API host, 8 module class libraries và Shared. Mỗi module giữ Contracts, Domain, Features, Infrastructure/Migrations; hiện mới có metadata, chưa có nghiệp vụ hoặc EF migrations.

Từ root:
```powershell
dotnet restore backend/TripTogether.slnx
dotnet build backend/TripTogether.slnx
dotnet test backend/TripTogether.slnx
dotnet run --project backend/src/TripTogether.Api
```

API tại http://127.0.0.1:5080; cấu hình PostgreSQL bằng .NET user-secrets hoặc biến môi trường `ConnectionStrings__Postgres` (không commit credential). `/api/health/live` kiểm tra host, `/api/health/ready` thực hiện SELECT 1 vào PostgreSQL. `/openapi/v1.json` chỉ có ở Development. Các project dùng phiên bản NuGet tập trung trong Directory.Packages.props.
