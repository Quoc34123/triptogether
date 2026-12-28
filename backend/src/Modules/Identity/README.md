# Identity

Tài khoản, hồ sơ và xác thực (FR-01).

- `Contracts/`: interface và DTO công khai.
- `Domain/`: nghiệp vụ thuần C#, không phụ thuộc EF/ASP.NET.
- `Features/`: vertical slices theo use case.
- `Infrastructure/`: persistence, adapter, DbContext và migration thuộc module.

Chỉ module sở hữu mới ghi bảng của module; giao tiếp module khác qua contract hoặc sự kiện.
