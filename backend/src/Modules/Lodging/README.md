# Lodging

Lưu trú thủ công/mô phỏng, đối chiếu và hủy (FR-10, FR-12).

- `Contracts/`: interface và DTO công khai.
- `Domain/`: nghiệp vụ thuần C#, không phụ thuộc EF/ASP.NET.
- `Features/`: vertical slices theo use case.
- `Infrastructure/`: persistence, adapter, DbContext và migration thuộc module.

Chỉ module sở hữu mới ghi bảng của module; giao tiếp module khác qua contract hoặc sự kiện.
