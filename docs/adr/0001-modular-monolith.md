# ADR 0001: Modular Monolith

- Trạng thái: theo thiết kế đề xuất của dự án.
- Một backend API host và tác vụ nền trong cùng tiến trình cho MVP.
- Tám module sở hữu schema và dữ liệu riêng; không ghi trực tiếp dữ liệu của module khác.
- Domain không phụ thuộc ASP.NET Core hoặc EF Core.
- Giao tiếp liên module qua contract hoặc sự kiện.
- Chỉ tách worker hoặc thêm hạ tầng khi có số liệu chứng minh nhu cầu.

Nguồn: tài liệu thiết kế, mục 9.1–9.4.
