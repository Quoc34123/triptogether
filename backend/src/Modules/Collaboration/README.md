# Collaboration

Đề xuất, bình luận, nhiệm vụ, bình chọn (FR-04, FR-05).

- `Contracts/`: interface và DTO công khai.
- `Domain/`: nghiệp vụ thuần C#, không phụ thuộc EF/ASP.NET.
- `Features/`: vertical slices theo use case.
- `Infrastructure/`: persistence, adapter, DbContext và migration thuộc module.

Chỉ module sở hữu mới ghi bảng của module; giao tiếp module khác qua contract hoặc sự kiện.
