# TripTogether — Danh mục API Endpoint và hợp đồng chức năng (MVP)

> **Trạng thái:** Tài liệu thiết kế API **đề xuất**, không phải danh sách endpoint đã được triển khai. Tập hợp các endpoint nêu trong tài liệu thiết kế gốc và các endpoint bổ sung để bao phủ luồng MVP. Cần đối chiếu OpenAPI/Swagger và repository khi bắt đầu code.
> **Công nghệ:** Angular + ASP.NET Core Modular Monolith + PostgreSQL + SignalR. **Base URL:** `/api/v1` cho REST, riêng `/hubs/trips` và `/health/*` không dùng prefix này.
> **Phạm vi:** MVP 8 Sprint; không đặt vé máy bay, xe, tour; không thanh toán/chuyển tiền thật; lưu trú mock/sandbox hoặc ghi nhận thủ công. AI assistant, cộng đồng, album công khai để sau MVP.

## 1. Quy ước chung

- **Xác thực:** Bearer access token đối với API riêng tư; refresh token nên đặt trong cookie HttpOnly, Secure, SameSite phù hợp. `Public` không cần token; `User` là người đăng nhập; `Trip member` là thành viên hợp lệ; `Owner/Editor` tùy quyền cụ thể; `Admin` là quản trị hệ thống.
- **Phân quyền:** kiểm tra ở server theo từng tài nguyên và trip; không tin `userId` do client gửi. Tài nguyên không thuộc quyền truy cập trả `403` hoặc `404` theo chính sách chống dò.
- **ID:** UUID trong triển khai; ID trong ví dụ chỉ minh họa. Timestamp dùng ISO-8601 kèm offset; ngày du lịch dùng `YYYY-MM-DD` và múi giờ IANA.
- **Tiền:** `amountMinor` là số nguyên đơn vị nhỏ nhất của currency (VND = đồng); không dùng float. Không tự cộng tiền đa tiền tệ khi chưa có tỷ giá được chốt.
- **Phân trang:** `?limit=20&cursor=...`, trả `items` và `nextCursor` (null khi hết). Giới hạn `limit` ở server.
- **Concurrency:** gửi `If-Match: "<version>"` khi chỉnh bản ghi có version; lỗi `412 Precondition Failed` khi version cũ. Các thao tác ghi tài chính/booking cần `Idempotency-Key` (UUID) để chống tạo trùng khi retry.
- **Mã HTTP:** `200` đọc/sửa, `201` tạo, `202` xử lý nền, `204` không body, `400` cú pháp sai, `401` chưa đăng nhập, `403` không có quyền, `404` không thấy, `409` xung đột trạng thái/trùng, `412` sai version, `422` vi phạm quy tắc nghiệp vụ, `429` quá giới hạn, `500` lỗi server.
- **Response lỗi chuẩn:**

```json
{
  "code": "ITINERARY_VERSION_CONFLICT",
  "message": "Lịch trình đã thay đổi, vui lòng tải lại",
  "fieldErrors": [{"field": "version", "message": "Phiên bản không còn mới"}],
  "correlationId": "req-example-123"
}
```

- **Quy tắc đặt tên:** đường dẫn là danh từ số nhiều, chữ thường, dấu gạch nối; các thao tác trạng thái dùng subresource/action rõ ràng.
- **Chính sách nguồn:** giá/giờ mở cửa/độ khả dụng bên thứ ba là dữ liệu có thời điểm; không tuyên bố dữ liệu luôn đúng.

## 2. Phân công module

| Owner | Phạm vi API | Frontend tích hợp |
|---|---|---|
| Member 2 — quoc070205@gmail.com | Identity, Trips, Collaboration, Notifications, shared API, deploy | Member 1 |
| Member 3 — kietlam3107.itdev@gmail.com | Catalog, Planning, Transportation, Finance, Lodging | Member 1 |
| Member 1 — quockhang0425@gmail.com | Không sở hữu backend endpoint; Angular API clients, UI, E2E | Toàn bộ |

**Lưu ý:** `Transportation` thuộc nghiệp vụ Planning do Member 3 sở hữu; khoản thực chi được Finance xử lý, không ghi chéo bảng.

## 3. Identity & Profile

**Owner:** Member 2 · **Sprint trọng tâm:** Sprint 1–2

| Method | Endpoint | Chức năng |
|---|---|---|
| `POST` | `/api/v1/auth/register` | Đăng ký tài khoản |
| `POST` | `/api/v1/auth/verify-email` | Xác minh email |
| `POST` | `/api/v1/auth/resend-verification` | Gửi lại email xác minh |
| `POST` | `/api/v1/auth/login` | Đăng nhập |
| `POST` | `/api/v1/auth/refresh` | Làm mới phiên |
| `POST` | `/api/v1/auth/logout` | Đăng xuất |
| `POST` | `/api/v1/auth/forgot-password` | Yêu cầu đặt lại mật khẩu |
| `POST` | `/api/v1/auth/reset-password` | Đặt lại mật khẩu |
| `POST` | `/api/v1/auth/change-password` | Đổi mật khẩu |
| `GET` | `/api/v1/me` | Xem hồ sơ cá nhân |
| `PATCH` | `/api/v1/me` | Cập nhật hồ sơ |
| `GET` | `/api/v1/me/preferences` | Xem sở thích du lịch |
| `PUT` | `/api/v1/me/preferences` | Lưu sở thích du lịch |
| `GET` | `/api/v1/me/sessions` | Xem phiên đăng nhập |
| `DELETE` | `/api/v1/me/sessions/{sessionId}` | Thu hồi phiên |
| `GET` | `/api/v1/me/favorites` | Danh sách địa điểm yêu thích |
| `PUT` | `/api/v1/me/favorites/{placeId}` | Lưu địa điểm yêu thích |
| `DELETE` | `/api/v1/me/favorites/{placeId}` | Bỏ yêu thích |

### Đặc tả từng endpoint

#### API-001 — `POST /api/v1/auth/register`

- **Mục đích:** Đăng ký tài khoản. Nhận email, password, displayName; kiểm tra email trùng và chính sách mật khẩu; tạo tài khoản chưa xác minh.
- **Quyền truy cập:** Public.
- **Kết quả thành công:** `201; userId, verificationRequired`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-002 — `POST /api/v1/auth/verify-email`

- **Mục đích:** Xác minh email. Đổi token xác minh dùng một lần lấy từ email thành trạng thái verified.
- **Quyền truy cập:** Public.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-003 — `POST /api/v1/auth/resend-verification`

- **Mục đích:** Gửi lại email xác minh. Tạo token mới có hạn và giới hạn tần suất gửi; không tiết lộ email tồn tại.
- **Quyền truy cập:** Public.
- **Kết quả thành công:** `202`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-004 — `POST /api/v1/auth/login`

- **Mục đích:** Đăng nhập. Xác thực thông tin; cấp access token và phiên refresh an toàn.
- **Quyền truy cập:** Public.
- **Kết quả thành công:** `200; accessToken, expiresIn; refresh cookie`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-005 — `POST /api/v1/auth/refresh`

- **Mục đích:** Làm mới phiên. Xoay vòng refresh token, vô hiệu hóa token cũ và phát hiện tái sử dụng.
- **Quyền truy cập:** Refresh cookie.
- **Kết quả thành công:** `200; accessToken`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-006 — `POST /api/v1/auth/logout`

- **Mục đích:** Đăng xuất. Thu hồi phiên refresh hiện tại, xóa cookie; access token ngắn hạn hết hạn tự nhiên.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-007 — `POST /api/v1/auth/forgot-password`

- **Mục đích:** Yêu cầu đặt lại mật khẩu. Gửi liên kết đặt lại nếu email hợp lệ, luôn phản hồi chung để tránh dò tài khoản.
- **Quyền truy cập:** Public.
- **Kết quả thành công:** `202`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-008 — `POST /api/v1/auth/reset-password`

- **Mục đích:** Đặt lại mật khẩu. Xác minh token một lần; thay password hash và thu hồi phiên cũ.
- **Quyền truy cập:** Public.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-009 — `POST /api/v1/auth/change-password`

- **Mục đích:** Đổi mật khẩu. Yêu cầu mật khẩu hiện tại và mới; kiểm tra chính sách, thu hồi phiên khác.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-010 — `GET /api/v1/me`

- **Mục đích:** Xem hồ sơ cá nhân. Trả về thông tin người dùng hiện tại, thiết lập locale/currency/timeZone.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `200; profile`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-011 — `PATCH /api/v1/me`

- **Mục đích:** Cập nhật hồ sơ. Chỉnh displayName, avatarUrl, locale, currency, timeZone; chỉ cập nhật trường cho phép.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `200; profile`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-012 — `GET /api/v1/me/preferences`

- **Mục đích:** Xem sở thích du lịch. Lấy danh mục sở thích, nhịp độ, nhu cầu và tùy chọn chia sẻ.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `200; preferences`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-013 — `PUT /api/v1/me/preferences`

- **Mục đích:** Lưu sở thích du lịch. Thay thế cấu hình sở thích; xác thực enum và quyền riêng tư.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `200; preferences`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-014 — `GET /api/v1/me/sessions`

- **Mục đích:** Xem phiên đăng nhập. Liệt kê thiết bị/phiên còn hiệu lực, không trả token.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `200; sessions`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-015 — `DELETE /api/v1/me/sessions/{sessionId}`

- **Mục đích:** Thu hồi phiên. Đăng xuất một thiết bị thuộc tài khoản hiện tại.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-016 — `GET /api/v1/me/favorites`

- **Mục đích:** Danh sách địa điểm yêu thích. Trả place đã lưu, phân trang cursor.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `200; items,nextCursor`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-017 — `PUT /api/v1/me/favorites/{placeId}`

- **Mục đích:** Lưu địa điểm yêu thích. Thêm place vào danh sách, idempotent.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-018 — `DELETE /api/v1/me/favorites/{placeId}`

- **Mục đích:** Bỏ yêu thích. Xóa place khỏi danh sách cá nhân.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

## 4. Catalog & Discovery

**Owner:** Member 3 · **Sprint trọng tâm:** Sprint 2, 7

| Method | Endpoint | Chức năng |
|---|---|---|
| `GET` | `/api/v1/destinations` | Tìm điểm đến |
| `GET` | `/api/v1/destinations/{destinationId}` | Chi tiết điểm đến |
| `GET` | `/api/v1/destinations/{destinationId}/places` | Địa điểm thuộc điểm đến |
| `GET` | `/api/v1/places/{placeId}` | Chi tiết địa điểm |
| `GET` | `/api/v1/places/nearby` | Tìm địa điểm gần tọa độ |
| `GET` | `/api/v1/places/search` | Tìm địa điểm toàn cục |
| `GET` | `/api/v1/admin/catalog/places` | Danh sách quản trị địa điểm |
| `POST` | `/api/v1/admin/catalog/places` | Tạo địa điểm |
| `PATCH` | `/api/v1/admin/catalog/places/{placeId}` | Chỉnh sửa địa điểm |
| `POST` | `/api/v1/admin/catalog/places/{placeId}/publish` | Công khai địa điểm |
| `POST` | `/api/v1/admin/catalog/imports` | Khởi tạo nhập dữ liệu |

### Đặc tả từng endpoint

#### API-019 — `GET /api/v1/destinations`

- **Mục đích:** Tìm điểm đến. Tìm theo q, country, cursor, limit; chỉ hiện destination công khai.
- **Quyền truy cập:** Public.
- **Kết quả thành công:** `200; items,nextCursor`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-020 — `GET /api/v1/destinations/{destinationId}`

- **Mục đích:** Chi tiết điểm đến. Trả mô tả, ảnh, tọa độ, múi giờ, danh mục hoạt động.
- **Quyền truy cập:** Public.
- **Kết quả thành công:** `200; destination`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-021 — `GET /api/v1/destinations/{destinationId}/places`

- **Mục đích:** Địa điểm thuộc điểm đến. Lọc category, priceLevel, tags, sort và phân trang.
- **Quyền truy cập:** Public.
- **Kết quả thành công:** `200; items,nextCursor`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-022 — `GET /api/v1/places/{placeId}`

- **Mục đích:** Chi tiết địa điểm. Thông tin địa chỉ, giờ tham khảo, vị trí, nguồn và thời điểm cập nhật.
- **Quyền truy cập:** Public.
- **Kết quả thành công:** `200; place`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-023 — `GET /api/v1/places/nearby`

- **Mục đích:** Tìm địa điểm gần tọa độ. Nhận lat,lng,radiusMeters,category; giới hạn bán kính và số kết quả.
- **Quyền truy cập:** Public.
- **Kết quả thành công:** `200; items`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-024 — `GET /api/v1/places/search`

- **Mục đích:** Tìm địa điểm toàn cục. Tìm theo q, destinationId, category, cursor.
- **Quyền truy cập:** Public.
- **Kết quả thành công:** `200; items,nextCursor`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-025 — `GET /api/v1/admin/catalog/places`

- **Mục đích:** Danh sách quản trị địa điểm. Lọc trạng thái bản ghi, nguồn, địa điểm và dữ liệu cần kiểm duyệt.
- **Quyền truy cập:** Admin.
- **Kết quả thành công:** `200; items`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-026 — `POST /api/v1/admin/catalog/places`

- **Mục đích:** Tạo địa điểm. Tạo place thủ công, kiểm tra tọa độ, danh mục, trùng lặp.
- **Quyền truy cập:** Admin.
- **Kết quả thành công:** `201; place`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-027 — `PATCH /api/v1/admin/catalog/places/{placeId}`

- **Mục đích:** Chỉnh sửa địa điểm. Sửa thông tin quản trị, kiểm tra version.
- **Quyền truy cập:** Admin.
- **Kết quả thành công:** `200; place`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-028 — `POST /api/v1/admin/catalog/places/{placeId}/publish`

- **Mục đích:** Công khai địa điểm. Chỉ publish khi dữ liệu bắt buộc và nguồn hợp lệ.
- **Quyền truy cập:** Admin.
- **Kết quả thành công:** `200; status`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-029 — `POST /api/v1/admin/catalog/imports`

- **Mục đích:** Khởi tạo nhập dữ liệu. Tạo job import từ nguồn đã cấu hình, chống nhập trùng provider/externalId.
- **Quyền truy cập:** Admin.
- **Kết quả thành công:** `202; jobId`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

## 5. Trips & Membership

**Owner:** Member 2 · **Sprint trọng tâm:** Sprint 1–3

| Method | Endpoint | Chức năng |
|---|---|---|
| `POST` | `/api/v1/trips` | Tạo chuyến đi |
| `GET` | `/api/v1/trips` | Danh sách chuyến của tôi |
| `GET` | `/api/v1/trips/{tripId}` | Xem workspace |
| `PATCH` | `/api/v1/trips/{tripId}` | Chỉnh thông tin chuyến |
| `POST` | `/api/v1/trips/{tripId}/status-transitions` | Chuyển trạng thái chuyến |
| `POST` | `/api/v1/trips/{tripId}/invitations` | Mời thành viên |
| `GET` | `/api/v1/trips/{tripId}/invitations` | Xem lời mời |
| `DELETE` | `/api/v1/trips/{tripId}/invitations/{invitationId}` | Thu hồi lời mời |
| `POST` | `/api/v1/invitations/{token}/accept` | Chấp nhận lời mời |
| `GET` | `/api/v1/trips/{tripId}/members` | Xem thành viên |
| `PATCH` | `/api/v1/trips/{tripId}/members/{memberId}` | Đổi quyền thành viên |
| `DELETE` | `/api/v1/trips/{tripId}/members/{memberId}` | Xóa thành viên |
| `POST` | `/api/v1/trips/{tripId}/leave` | Rời chuyến |
| `PUT` | `/api/v1/trips/{tripId}/members/me/preferences` | Sở thích riêng trong chuyến |

### Đặc tả từng endpoint

#### API-030 — `POST /api/v1/trips`

- **Mục đích:** Tạo chuyến đi. Nhận name, destinationIds, dates, timeZone, budget tùy chọn; tạo owner và workspace riêng tư.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `201; tripId,version`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-031 — `GET /api/v1/trips`

- **Mục đích:** Danh sách chuyến của tôi. Lọc status, upcoming, cursor; chỉ trả trip người dùng có quyền.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `200; items,nextCursor`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-032 — `GET /api/v1/trips/{tripId}`

- **Mục đích:** Xem workspace. Trả metadata, quyền hiện tại, trạng thái và version của chuyến.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; trip`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-033 — `PATCH /api/v1/trips/{tripId}`

- **Mục đích:** Chỉnh thông tin chuyến. Sửa tên, ngày, điểm đến, nhịp độ; kiểm tra If-Match và các phụ thuộc lịch trình.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `200; trip,version`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-034 — `POST /api/v1/trips/{tripId}/status-transitions`

- **Mục đích:** Chuyển trạng thái chuyến. Nhận targetStatus; kiểm tra chuyển trạng thái hợp lệ và tác động booking.
- **Quyền truy cập:** Owner.
- **Kết quả thành công:** `200; status`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-035 — `POST /api/v1/trips/{tripId}/invitations`

- **Mục đích:** Mời thành viên. Tạo invitation theo email hoặc link giới hạn thời gian/quyền; không tiết lộ token trong log.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `201; invitation`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-036 — `GET /api/v1/trips/{tripId}/invitations`

- **Mục đích:** Xem lời mời. Liệt kê lời mời còn hiệu lực/hết hạn; ẩn token nhạy cảm.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `200; items`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-037 — `DELETE /api/v1/trips/{tripId}/invitations/{invitationId}`

- **Mục đích:** Thu hồi lời mời. Vô hiệu hóa invitation chưa chấp nhận.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-038 — `POST /api/v1/invitations/{token}/accept`

- **Mục đích:** Chấp nhận lời mời. Kiểm tra token, hạn dùng, tài khoản và membership trùng.
- **Quyền truy cập:** User with token.
- **Kết quả thành công:** `200; tripId,membership`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-039 — `GET /api/v1/trips/{tripId}/members`

- **Mục đích:** Xem thành viên. Trả danh sách thành viên và vai trò trong trip.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; members`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-040 — `PATCH /api/v1/trips/{tripId}/members/{memberId}`

- **Mục đích:** Đổi quyền thành viên. Đổi vai trò theo chính sách; bảo vệ owner cuối cùng.
- **Quyền truy cập:** Owner.
- **Kết quả thành công:** `200; membership`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-041 — `DELETE /api/v1/trips/{tripId}/members/{memberId}`

- **Mục đích:** Xóa thành viên. Gỡ membership theo quyền, kiểm tra ràng buộc chi phí và lịch sử.
- **Quyền truy cập:** Owner.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-042 — `POST /api/v1/trips/{tripId}/leave`

- **Mục đích:** Rời chuyến. Thành viên rời nhóm; owner phải chuyển quyền trước.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-043 — `PUT /api/v1/trips/{tripId}/members/me/preferences`

- **Mục đích:** Sở thích riêng trong chuyến. Lưu budget cá nhân, nhịp độ, thời gian rảnh và mức chia sẻ trong trip.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; preferences`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

## 6. Collaboration & Voting

**Owner:** Member 2 · **Sprint trọng tâm:** Sprint 2, 7

| Method | Endpoint | Chức năng |
|---|---|---|
| `GET` | `/api/v1/trips/{tripId}/proposals` | Xem đề xuất |
| `POST` | `/api/v1/trips/{tripId}/proposals` | Tạo đề xuất |
| `PATCH` | `/api/v1/trips/{tripId}/proposals/{proposalId}` | Sửa đề xuất |
| `DELETE` | `/api/v1/trips/{tripId}/proposals/{proposalId}` | Rút đề xuất |
| `GET` | `/api/v1/trips/{tripId}/polls` | Danh sách bình chọn |
| `POST` | `/api/v1/trips/{tripId}/polls` | Tạo bình chọn |
| `GET` | `/api/v1/polls/{pollId}` | Chi tiết bình chọn |
| `PUT` | `/api/v1/polls/{pollId}/ballots/me` | Bỏ hoặc sửa phiếu |
| `DELETE` | `/api/v1/polls/{pollId}/ballots/me` | Rút phiếu |
| `POST` | `/api/v1/polls/{pollId}/close` | Đóng bình chọn |
| `GET` | `/api/v1/trips/{tripId}/activity-feed` | Nhật ký hoạt động |

### Đặc tả từng endpoint

#### API-044 — `GET /api/v1/trips/{tripId}/proposals`

- **Mục đích:** Xem đề xuất. Liệt kê đề xuất địa điểm/hoạt động, trạng thái, tác giả.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; items`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-045 — `POST /api/v1/trips/{tripId}/proposals`

- **Mục đích:** Tạo đề xuất. Nhận placeId hoặc nội dung thủ công, lý do và khoảng thời gian.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `201; proposal`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-046 — `PATCH /api/v1/trips/{tripId}/proposals/{proposalId}`

- **Mục đích:** Sửa đề xuất. Chỉnh nội dung khi chưa khóa và đúng quyền tác giả/editor.
- **Quyền truy cập:** Author/Editor.
- **Kết quả thành công:** `200; proposal`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-047 — `DELETE /api/v1/trips/{tripId}/proposals/{proposalId}`

- **Mục đích:** Rút đề xuất. Đánh dấu withdrawn, giữ audit trail.
- **Quyền truy cập:** Author/Editor.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-048 — `GET /api/v1/trips/{tripId}/polls`

- **Mục đích:** Danh sách bình chọn. Lấy poll, lựa chọn, thời hạn và trạng thái; kết quả tùy chính sách.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; items`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-049 — `POST /api/v1/trips/{tripId}/polls`

- **Mục đích:** Tạo bình chọn. Nhận question, choices, closesAt, votingRule; xác thực lựa chọn.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `201; poll`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-050 — `GET /api/v1/polls/{pollId}`

- **Mục đích:** Chi tiết bình chọn. Kiểm tra quyền theo trip, trả choices và kết quả được phép xem.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; poll`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-051 — `PUT /api/v1/polls/{pollId}/ballots/me`

- **Mục đích:** Bỏ hoặc sửa phiếu. Upsert duy nhất một ballot/member/poll; từ chối poll đã đóng.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; ballot`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-052 — `DELETE /api/v1/polls/{pollId}/ballots/me`

- **Mục đích:** Rút phiếu. Rút ballot trước khi poll đóng, nếu votingRule cho phép.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-053 — `POST /api/v1/polls/{pollId}/close`

- **Mục đích:** Đóng bình chọn. Khóa phiếu và tổng hợp kết quả theo quy tắc; không cho đóng lại sai trạng thái.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `200; results`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-054 — `GET /api/v1/trips/{tripId}/activity-feed`

- **Mục đích:** Nhật ký hoạt động. Feed thay đổi chuyến, đề xuất, phiếu, lịch, chi phí; cursor và quyền truy cập.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; items,nextCursor`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

## 7. Planning & Recommendation

**Owner:** Member 3 · **Sprint trọng tâm:** Sprint 3, 5

| Method | Endpoint | Chức năng |
|---|---|---|
| `GET` | `/api/v1/trips/{tripId}/recommendations` | Gợi ý địa điểm |
| `POST` | `/api/v1/trips/{tripId}/itineraries/generate` | Sinh lịch trình |
| `GET` | `/api/v1/trips/{tripId}/itineraries` | Các phiên bản lịch trình |
| `GET` | `/api/v1/trips/{tripId}/itineraries/current` | Lịch trình hiện hành |
| `GET` | `/api/v1/itineraries/{itineraryId}` | Chi tiết phiên bản |
| `POST` | `/api/v1/itineraries/{itineraryId}/activities` | Thêm hoạt động |
| `PATCH` | `/api/v1/itineraries/{itineraryId}/activities/{activityId}` | Sửa hoạt động |
| `DELETE` | `/api/v1/itineraries/{itineraryId}/activities/{activityId}` | Xóa hoạt động |
| `POST` | `/api/v1/itineraries/{itineraryId}/validate` | Kiểm tra lịch trình |
| `POST` | `/api/v1/itineraries/{itineraryId}/confirm` | Chốt lịch trình |
| `POST` | `/api/v1/trips/{tripId}/itineraries/replan` | Lập lại kế hoạch |
| `GET` | `/api/v1/jobs/{jobId}` | Theo dõi tác vụ nền |

### Đặc tả từng endpoint

#### API-055 — `GET /api/v1/trips/{tripId}/recommendations`

- **Mục đích:** Gợi ý địa điểm. Xếp hạng theo sở thích nhóm, ngân sách, thời gian và giải thích lý do; không cam kết AI sinh.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; recommendations,explanations`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-056 — `POST /api/v1/trips/{tripId}/itineraries/generate`

- **Mục đích:** Sinh lịch trình. Tạo job tối ưu dựa trên trip snapshot/version, ràng buộc giờ, khoảng cách và ngân sách.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `202; jobId`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-057 — `GET /api/v1/trips/{tripId}/itineraries`

- **Mục đích:** Các phiên bản lịch trình. Liệt kê bản nháp/đã xác nhận, version và tác giả.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; items`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-058 — `GET /api/v1/trips/{tripId}/itineraries/current`

- **Mục đích:** Lịch trình hiện hành. Lấy itinerary đã chọn hoặc bản nháp hiện hành, theo ngày và hoạt động.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; itinerary`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-059 — `GET /api/v1/itineraries/{itineraryId}`

- **Mục đích:** Chi tiết phiên bản. Lấy đầy đủ ngày, hoạt động, thời gian, phương tiện liên quan.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; itinerary`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-060 — `POST /api/v1/itineraries/{itineraryId}/activities`

- **Mục đích:** Thêm hoạt động. Tạo activity trong ngày, kiểm tra giờ và tính hợp lệ của place.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `201; activity`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-061 — `PATCH /api/v1/itineraries/{itineraryId}/activities/{activityId}`

- **Mục đích:** Sửa hoạt động. Đổi giờ, vị trí, ghi chú; kiểm tra If-Match, conflict và trạng thái bản kế hoạch.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `200; activity,version`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-062 — `DELETE /api/v1/itineraries/{itineraryId}/activities/{activityId}`

- **Mục đích:** Xóa hoạt động. Gỡ activity khỏi bản nháp, kiểm tra version.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-063 — `POST /api/v1/itineraries/{itineraryId}/validate`

- **Mục đích:** Kiểm tra lịch trình. Trả lỗi overlap, giờ mở cửa tham khảo, khoảng cách, thiếu thời gian di chuyển.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `200; valid,violations,warnings`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-064 — `POST /api/v1/itineraries/{itineraryId}/confirm`

- **Mục đích:** Chốt lịch trình. Kiểm tra quyền, version và validation; đánh dấu phiên bản được xác nhận.
- **Quyền truy cập:** Owner.
- **Kết quả thành công:** `200; confirmedVersion`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-065 — `POST /api/v1/trips/{tripId}/itineraries/replan`

- **Mục đích:** Lập lại kế hoạch. Tạo phiên bản mới từ snapshot; không ghi đè lịch trình đã xác nhận.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `202; jobId`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-066 — `GET /api/v1/jobs/{jobId}`

- **Mục đích:** Theo dõi tác vụ nền. Lấy status, progress, resultRef, errorCode; chỉ chủ thể được phép xem.
- **Quyền truy cập:** Authorized owner.
- **Kết quả thành công:** `200; job`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

## 8. Transportation

**Owner:** Member 3 · **Sprint trọng tâm:** Sprint 3–4

| Method | Endpoint | Chức năng |
|---|---|---|
| `GET` | `/api/v1/trips/{tripId}/transport-segments` | Danh sách chặng |
| `POST` | `/api/v1/trips/{tripId}/transport-segments` | Tạo chặng |
| `GET` | `/api/v1/trips/{tripId}/transport-segments/{segmentId}` | Chi tiết chặng |
| `PATCH` | `/api/v1/trips/{tripId}/transport-segments/{segmentId}` | Sửa chặng |
| `DELETE` | `/api/v1/trips/{tripId}/transport-segments/{segmentId}` | Xóa chặng |
| `POST` | `/api/v1/trips/{tripId}/transport-segments/{segmentId}/expenses` | Ghi thực chi di chuyển |

### Đặc tả từng endpoint

#### API-067 — `GET /api/v1/trips/{tripId}/transport-segments`

- **Mục đích:** Danh sách chặng. Liệt kê chặng, phương tiện, dự toán và tổng thực chi từ Finance.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; segments,totals`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-068 — `POST /api/v1/trips/{tripId}/transport-segments`

- **Mục đích:** Tạo chặng. Nhận origin,destination,mode,departure,arrival,participantIds,estimatedCost; không đặt vé.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `201; segment`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-069 — `GET /api/v1/trips/{tripId}/transport-segments/{segmentId}`

- **Mục đích:** Chi tiết chặng. Lấy thông tin chặng và các khoản chi liên quan.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; segment`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-070 — `PATCH /api/v1/trips/{tripId}/transport-segments/{segmentId}`

- **Mục đích:** Sửa chặng. Đổi phương tiện, giờ, người tham gia, dự toán; kiểm tra version và quyền.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `200; segment`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-071 — `DELETE /api/v1/trips/{tripId}/transport-segments/{segmentId}`

- **Mục đích:** Xóa chặng. Chỉ xóa khi không phá liên kết khoản chi; có thể archive thay vì xóa cứng.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-072 — `POST /api/v1/trips/{tripId}/transport-segments/{segmentId}/expenses`

- **Mục đích:** Ghi thực chi di chuyển. Chuyển request sang Finance để tạo expense liên kết segment; Idempotency-Key bắt buộc.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `201; expenseId`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

## 9. Finance & Settlement

**Owner:** Member 3 · **Sprint trọng tâm:** Sprint 4

| Method | Endpoint | Chức năng |
|---|---|---|
| `GET` | `/api/v1/trips/{tripId}/budget` | Xem ngân sách |
| `PUT` | `/api/v1/trips/{tripId}/budget` | Cập nhật ngân sách |
| `GET` | `/api/v1/trips/{tripId}/expenses` | Danh sách khoản chi |
| `POST` | `/api/v1/trips/{tripId}/expenses` | Tạo khoản chi |
| `GET` | `/api/v1/trips/{tripId}/expenses/{expenseId}` | Chi tiết khoản chi |
| `PATCH` | `/api/v1/trips/{tripId}/expenses/{expenseId}` | Điều chỉnh khoản chi |
| `POST` | `/api/v1/trips/{tripId}/expenses/{expenseId}/void` | Hủy khoản chi |
| `GET` | `/api/v1/trips/{tripId}/balances` | Xem số dư |
| `GET` | `/api/v1/trips/{tripId}/settlement-suggestions` | Gợi ý chuyển tiền |
| `GET` | `/api/v1/trips/{tripId}/settlements` | Lịch sử đối soát |
| `POST` | `/api/v1/trips/{tripId}/settlements` | Ghi nhận chuyển tiền ngoài hệ thống |
| `POST` | `/api/v1/settlements/{settlementId}/confirm` | Xác nhận đã nhận tiền |
| `POST` | `/api/v1/settlements/{settlementId}/reject` | Từ chối xác nhận |

### Đặc tả từng endpoint

#### API-073 — `GET /api/v1/trips/{tripId}/budget`

- **Mục đích:** Xem ngân sách. Trả tổng hạn mức, dự toán, thực chi, còn lại theo category/currency.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; budget`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-074 — `PUT /api/v1/trips/{tripId}/budget`

- **Mục đích:** Cập nhật ngân sách. Đặt hạn mức theo currency, category; If-Match để tránh ghi đè.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `200; budget,version`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-075 — `GET /api/v1/trips/{tripId}/expenses`

- **Mục đích:** Danh sách khoản chi. Lọc category, payer, dates, cursor; chỉ hiển thị trip được phép.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; items,nextCursor`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-076 — `POST /api/v1/trips/{tripId}/expenses`

- **Mục đích:** Tạo khoản chi. Nhận amountMinor,currency,payers,split; kiểm tra tổng payer và share, idempotency.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `201; expense`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-077 — `GET /api/v1/trips/{tripId}/expenses/{expenseId}`

- **Mục đích:** Chi tiết khoản chi. Trả người trả, người hưởng, phân bổ và lịch sử điều chỉnh.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; expense`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-078 — `PATCH /api/v1/trips/{tripId}/expenses/{expenseId}`

- **Mục đích:** Điều chỉnh khoản chi. Thay đổi nội dung/phân bổ qua bản ghi điều chỉnh có audit, kiểm tra version.
- **Quyền truy cập:** Author/Editor.
- **Kết quả thành công:** `200; expense`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-079 — `POST /api/v1/trips/{tripId}/expenses/{expenseId}/void`

- **Mục đích:** Hủy khoản chi. Đảo tác động bằng nghiệp vụ void, không xóa lịch sử tài chính.
- **Quyền truy cập:** Author/Editor.
- **Kết quả thành công:** `200; status`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-080 — `GET /api/v1/trips/{tripId}/balances`

- **Mục đích:** Xem số dư. Server tính net paid - owed theo từng member và currency.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; balances`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-081 — `GET /api/v1/trips/{tripId}/settlement-suggestions`

- **Mục đích:** Gợi ý chuyển tiền. Đề xuất các khoản ai chuyển cho ai dựa trên số dư, không tự chuyển tiền.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; suggestions`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-082 — `GET /api/v1/trips/{tripId}/settlements`

- **Mục đích:** Lịch sử đối soát. Xem các khoản đã khai báo, đang chờ và đã xác nhận.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; items`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-083 — `POST /api/v1/trips/{tripId}/settlements`

- **Mục đích:** Ghi nhận chuyển tiền ngoài hệ thống. Bên gửi khai báo amountMinor,currency,toMemberId,reference; chưa coi là đã xác nhận.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `201; settlement`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-084 — `POST /api/v1/settlements/{settlementId}/confirm`

- **Mục đích:** Xác nhận đã nhận tiền. Bên nhận xác nhận, cập nhật số dư một lần; chống double confirm.
- **Quyền truy cập:** Recipient.
- **Kết quả thành công:** `200; status`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-085 — `POST /api/v1/settlements/{settlementId}/reject`

- **Mục đích:** Từ chối xác nhận. Bên nhận từ chối nếu chưa nhận tiền, lưu lý do và audit.
- **Quyền truy cập:** Recipient.
- **Kết quả thành công:** `200; status`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

## 10. Lodging & Booking (mock/manual)

**Owner:** Member 3 · **Sprint trọng tâm:** Sprint 6

| Method | Endpoint | Chức năng |
|---|---|---|
| `GET` | `/api/v1/hotels/search` | Tìm nơi lưu trú |
| `GET` | `/api/v1/hotels/{hotelId}` | Chi tiết nơi lưu trú |
| `GET` | `/api/v1/offers/{offerId}` | Chi tiết offer |
| `POST` | `/api/v1/offers/{offerId}/revalidate` | Kiểm tra lại giá và tình trạng phòng |
| `POST` | `/api/v1/trips/{tripId}/bookings` | Tạo booking mock hoặc ghi nhận thủ công |
| `GET` | `/api/v1/trips/{tripId}/bookings` | Danh sách lưu trú |
| `GET` | `/api/v1/bookings/{bookingId}` | Chi tiết booking |
| `POST` | `/api/v1/bookings/{bookingId}/cancellation-requests` | Yêu cầu hủy booking |
| `GET` | `/api/v1/bookings/{bookingId}/cancellation-requests` | Theo dõi yêu cầu hủy |
| `POST` | `/api/v1/webhooks/{provider}` | Nhận sự kiện nhà cung cấp |

### Đặc tả từng endpoint

#### API-086 — `GET /api/v1/hotels/search`

- **Mục đích:** Tìm nơi lưu trú. Lọc destination,checkIn,checkOut,guests; trả offer mock/sandbox hoặc nguồn tích hợp hợp lệ.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `200; hotels,offers`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-087 — `GET /api/v1/hotels/{hotelId}`

- **Mục đích:** Chi tiết nơi lưu trú. Trả thông tin cơ sở, chính sách, nguồn và độ mới dữ liệu.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `200; hotel`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-088 — `GET /api/v1/offers/{offerId}`

- **Mục đích:** Chi tiết offer. Giá tham khảo, điều kiện phòng, cancellation policy, expiresAt.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `200; offer`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-089 — `POST /api/v1/offers/{offerId}/revalidate`

- **Mục đích:** Kiểm tra lại giá và tình trạng phòng. Xác minh giá/availability trước đặt; trả token snapshot có hạn.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `200; revalidationToken,price`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-090 — `POST /api/v1/trips/{tripId}/bookings`

- **Mục đích:** Tạo booking mock hoặc ghi nhận thủ công. Nhận offer snapshot hoặc manual lodging, guests, dates; Idempotency-Key và xử lý timeout.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `201/202; booking`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-091 — `GET /api/v1/trips/{tripId}/bookings`

- **Mục đích:** Danh sách lưu trú. Lấy booking theo trip, trạng thái, tổng chi phí; phân quyền.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; items`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-092 — `GET /api/v1/bookings/{bookingId}`

- **Mục đích:** Chi tiết booking. Trả status, lịch sử, giá đã xác minh, chính sách hủy và nguồn.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; booking`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-093 — `POST /api/v1/bookings/{bookingId}/cancellation-requests`

- **Mục đích:** Yêu cầu hủy booking. Tạo yêu cầu hủy, không tự khẳng định đã hủy hoặc đã hoàn tiền.
- **Quyền truy cập:** Owner/Editor.
- **Kết quả thành công:** `202; cancellationRequest`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-094 — `GET /api/v1/bookings/{bookingId}/cancellation-requests`

- **Mục đích:** Theo dõi yêu cầu hủy. Xem trạng thái hủy và số tiền hoàn theo nguồn xác nhận.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `200; items`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-095 — `POST /api/v1/webhooks/{provider}`

- **Mục đích:** Nhận sự kiện nhà cung cấp. Xác minh chữ ký, eventId chống lặp, xử lý bất đồng bộ; chỉ bật provider được cấu hình.
- **Quyền truy cập:** Signed provider.
- **Kết quả thành công:** `202`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

## 11. Notifications & Realtime

**Owner:** Member 2 · **Sprint trọng tâm:** Sprint 7

| Method | Endpoint | Chức năng |
|---|---|---|
| `GET` | `/api/v1/notifications` | Danh sách thông báo |
| `GET` | `/api/v1/notifications/unread-count` | Đếm chưa đọc |
| `PATCH` | `/api/v1/notifications/{notificationId}/read` | Đánh dấu đã đọc |
| `POST` | `/api/v1/notifications/read-all` | Đánh dấu tất cả đã đọc |
| `GET` | `/api/v1/notifications/preferences` | Cài đặt nhận thông báo |
| `PUT` | `/api/v1/notifications/preferences` | Cập nhật cài đặt thông báo |
| `GET` | `/hubs/trips` | Kết nối SignalR |

### Đặc tả từng endpoint

#### API-096 — `GET /api/v1/notifications`

- **Mục đích:** Danh sách thông báo. Trả inbox theo cursor, unreadOnly và phạm vi được phép.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `200; items,nextCursor`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-097 — `GET /api/v1/notifications/unread-count`

- **Mục đích:** Đếm chưa đọc. Số thông báo chưa đọc của tài khoản hiện tại.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `200; count`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-098 — `PATCH /api/v1/notifications/{notificationId}/read`

- **Mục đích:** Đánh dấu đã đọc. Chỉ sửa notification thuộc tài khoản hiện tại.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-099 — `POST /api/v1/notifications/read-all`

- **Mục đích:** Đánh dấu tất cả đã đọc. Đánh dấu theo snapshot/filter; thao tác idempotent.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `204`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-100 — `GET /api/v1/notifications/preferences`

- **Mục đích:** Cài đặt nhận thông báo. Lấy thiết lập in-app/email theo loại sự kiện.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `200; preferences`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-101 — `PUT /api/v1/notifications/preferences`

- **Mục đích:** Cập nhật cài đặt thông báo. Lưu tùy chọn nhận sự kiện, không vô hiệu thông báo bảo mật bắt buộc.
- **Quyền truy cập:** User.
- **Kết quả thành công:** `200; preferences`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-102 — `GET /hubs/trips`

- **Mục đích:** Kết nối SignalR. Handshake WebSocket/SignalR được xác thực; join group trip sau khi server kiểm quyền.
- **Quyền truy cập:** Trip member.
- **Kết quả thành công:** `SignalR events; không phải REST JSON`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

## 12. Operations

**Owner:** Member 2 · **Sprint trọng tâm:** Sprint 1, 8

| Method | Endpoint | Chức năng |
|---|---|---|
| `GET` | `/health/live` | Liveness |
| `GET` | `/health/ready` | Readiness |

### Đặc tả từng endpoint

#### API-103 — `GET /health/live`

- **Mục đích:** Liveness. Cho biết tiến trình API còn sống; không lộ cấu hình nội bộ.
- **Quyền truy cập:** Internal/monitor.
- **Kết quả thành công:** `200`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

#### API-104 — `GET /health/ready`

- **Mục đích:** Readiness. Kiểm tra phụ thuộc thiết yếu như PostgreSQL, không công bố bí mật.
- **Quyền truy cập:** Internal/monitor.
- **Kết quả thành công:** `200/503`.
- **Kiểm thử bắt buộc:** happy path; thiếu quyền/không tồn tại; payload không hợp lệ; trạng thái xung đột hoặc retry khi có thao tác ghi.

## Hợp đồng dữ liệu minh họa

### Tạo chuyến

```http
POST /api/v1/trips
Authorization: Bearer <access-token>
Content-Type: application/json
```

```json
{
  "name": "Đà Lạt cùng hội bạn",
  "destinationIds": ["<destination-uuid>"],
  "startDate": "2027-03-12",
  "endDate": "2027-03-15",
  "timeZone": "Asia/Ho_Chi_Minh",
  "budget": {"amountMinor": 16000000, "currency": "VND"},
  "travelPace": "BALANCED",
  "visibility": "PRIVATE"
}
```

### Tạo khoản chi chia đều

```http
POST /api/v1/trips/{tripId}/expenses
Idempotency-Key: <uuid>
Authorization: Bearer <access-token>
```

```json
{
  "description": "Bữa tối",
  "amountMinor": 600000,
  "currency": "VND",
  "category": "FOOD",
  "payers": [{"memberId": "<member-a-uuid>", "amountMinor": 600000}],
  "split": {"method": "EQUAL", "memberIds": ["<member-a-uuid>", "<member-b-uuid>", "<member-c-uuid>"]}
}
```

Server tính mỗi người chịu 200000 VND, lưu quy tắc làm tròn nếu tổng không chia hết. Không tin số dư do client tự tính.

### Tạo chặng di chuyển

```json
{
  "name": "Xe khách đến Đà Lạt",
  "origin": "TP. Hồ Chí Minh",
  "destination": "Đà Lạt",
  "mode": "COACH",
  "expectedDepartureAt": "2027-03-12T06:00:00+07:00",
  "expectedArrivalAt": "2027-03-12T14:00:00+07:00",
  "timeZone": "Asia/Ho_Chi_Minh",
  "participantIds": ["<member-a-uuid>", "<member-b-uuid>"],
  "estimatedCost": {"amountMinor": 900000, "currency": "VND"}
}
```

**Không có API đặt hoặc thanh toán vé phương tiện.** Chi phí thực tế do thành viên nhập qua endpoint expenses.

### Sinh lịch trình bất đồng bộ

```http
POST /api/v1/trips/{tripId}/itineraries/generate
If-Match: "7"
```

```json
{ "constraints": { "maxActivitiesPerDay": 5, "preferLowCost": true } }
```

```json
{ "jobId": "<job-uuid>", "status": "QUEUED" }
```

Client gọi `GET /api/v1/jobs/{jobId}` cho đến khi COMPLETED/FAILED; chỉ thay bản hiện hành qua thao tác xác nhận có kiểm tra version.

## SignalR — sự kiện realtime (không phải REST endpoint riêng)

- Hub `/hubs/trips` chỉ cho kết nối xác thực; server kiểm tra membership trước khi join group.
- Sự kiện **đề xuất**: `TripUpdated`, `MemberChanged`, `ProposalChanged`, `PollChanged`, `ItineraryChanged`, `ExpenseChanged`, `BookingChanged`, `NotificationCreated`.
- Payload tối thiểu: `eventId`, `tripId`, `entityId`, `version`, `occurredAt`, `type`; tránh phát thông tin nhạy cảm.
- Event chỉ là tín hiệu để tải lại dữ liệu từ REST, không phải nguồn sự thật. Khi reconnect phải đồng bộ snapshot/version.

## Ranh giới nghiệp vụ và bảo mật quan trọng

1. **Không cho phép** gọi endpoint trip bằng cách đoán UUID nếu không là thành viên.
2. **Không ghi trực tiếp** bảng của module khác; trao đổi bằng contract/event hoặc application service được công bố.
3. **Booking:** revalidate offer trước khi ghi nhận; timeout không đồng nghĩa thất bại; webhook phải xác minh chữ ký, chống replay và trùng event. Booking mock không tạo giao dịch thật.
4. **Finance:** tất cả payer/share cùng trip, tổng tiền cân bằng, ghi audit khi điều chỉnh, xác nhận settlement đúng người nhận, không coi khai báo là chuyển tiền thành công.
5. **Planning:** validate overlap và phiên bản trước confirm; replan tạo bản mới.
6. **Admin:** tách role admin hệ thống khỏi owner của trip; mọi thay đổi catalog có audit.
7. **Identity:** rate limit login/reset, hash mật khẩu phù hợp, không log token, bảo vệ cookie refresh và CSRF theo cách triển khai.
8. **Data privacy:** chỉ chia sẻ preferences được đồng ý; tránh tiết lộ email, thông tin cá nhân trong feed/realtime.

## Quy trình triển khai và nghiệm thu API

- Mỗi endpoint cần `operationId`, request/response DTO, validation, auth policy, OpenAPI examples, error codes và test.
- Viết contract trước để Member 1 mock Angular API client; hai Backend owners triển khai độc lập theo module.
- PR có unit/integration tests (PostgreSQL cho migration/transaction), test quyền và idempotency/concurrency nếu liên quan.
- Sau khi triển khai, dùng Swagger/OpenAPI được sinh từ code làm nguồn đối chiếu; đánh dấu `implemented`, `planned`, `deprecated` và version thay đổi.

## Phân kỳ MVP

| Sprint | Nhóm endpoint ưu tiên |
|---|---|
| 1 | Identity, tạo/xem trip, health |
| 2 | Catalog discovery, membership, proposals, polls |
| 3 | Planning itinerary, transportation |
| 4 | Finance budget, expenses, balances, settlements |
| 5 | Recommendations, generation, replan, jobs |
| 6 | Lodging mock/manual, booking cancellation |
| 7 | Notifications, SignalR, Admin Catalog |
| 8 | Hardening, permission, tests, observability, deployment |

## Nguồn và nguyên tắc phạm vi

Biên soạn dựa trên `TripTogether_Thiet_ke_he_thong_va_lo_trinh(2).md` (mục 9–14), `TripTogether_Mo_ta_du_an(2).md` (FR và business rules), `TripTogether_Sprint_Plan.csv` và `TripTogether_Huong_dan_import_Jira.md`. Những endpoint **bổ sung** so với bảng API gốc là đề xuất hoàn thiện hợp đồng, chưa phải quyết định đã được code hoặc phê duyệt.
