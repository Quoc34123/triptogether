# TripTogether • Thiết kế hệ thống và lộ trình phát triển

**Mục tiêu bàn giao** là một ứng dụng Angular và ASP.NET Core có thể triển khai trên một máy chủ. Bản demo tuần 8 kiểm chứng cộng tác và chia tiền. Mục tiêu tuần 16 là hoàn thiện MVP với lập lịch, lưu trú mô phỏng và vận hành thử. Đây là thiết kế đề xuất, các chỉ số và mốc thời gian cần được kiểm chứng khi triển khai.

Mã FR, BR và AC liên kết yêu cầu, quy tắc nghiệp vụ và tiêu chí nghiệm thu. Số chương 9–14 giữ theo đặc tả gốc để thuận tiện tra cứu.

- [9. Kiến trúc và công nghệ](#9-kien-truc)
- [10. Dữ liệu và ERD](#10-du-lieu)
- [11. API và tích hợp](#11-api)
- [12. Bảo mật và vận hành](#12-bao-mat)
- [13. Kiểm thử](#13-kiem-thu)
- [14. Lộ trình 16 tuần](#14-roadmap)

<a id="9-kien-truc"></a>

# 9. Kiến trúc và công nghệ

## 9.1. Mô hình triển khai

Chọn Modular Monolith với tám module nghiệp vụ. API và tác vụ nền dùng chung một tiến trình ở MVP. Mỗi module quản lý schema PostgreSQL riêng. Một lần triển khai cập nhật toàn bộ backend, giảm chi phí vận hành khi nhóm nhỏ. Đổi lại, một tác vụ xếp lịch nặng có thể ảnh hưởng API. Giới hạn số job đồng thời và tách Worker khi số liệu độ trễ cho thấy cần thiết.

```mermaid
flowchart TD
  U["Trình duyệt"] --> N["Nginx · HTTPS"]
  N --> A["Tệp Angular"]
  N --> B["ASP.NET Core · REST và SignalR"]
  B --> M["Các module nghiệp vụ"]
  M --> D[("PostgreSQL")]
  B --> W["BackgroundService"]
  W --> D
  W --> X["Bộ kết nối bên ngoài"]
  M --> X
  X --> R["Tuyến đường"]
  X --> L["Lưu trú mô phỏng"]
```

Nginx phục vụ ứng dụng một trang và chuyển tiếp /api cùng /hubs đến backend. Angular gọi REST qua cùng tên miền. SignalR báo thay đổi sau khi giao dịch hoàn tất. Khi kết nối lại, client tải phiên bản hiện hành từ REST.

## 9.2. Công nghệ đề xuất

| Thành phần | Lựa chọn | Vai trò |
|---|---|---|
| Web | Angular 22, TypeScript, Router | Standalone component, tải theo route |
| Dữ liệu UI | Signals, RxJS, HttpClient | Signals giữ ngày và nhóm đang chọn. switchMap hủy tìm kiếm cũ |
| Giao diện | Angular Material, CDK DragDrop, Reactive Forms, SCSS | Kéo thả lịch, nhập phần chia, hỗ trợ bàn phím |
| Backend | C#, ASP.NET Core Web API, .NET 10 LTS | Controller mỏng, OpenAPI, ProblemDetails |
| Tài khoản | ASP.NET Core Identity | Cookie HttpOnly, Secure, chống CSRF, kiểm tra quyền theo tài nguyên |
| Lưu trữ | PostgreSQL, EF Core 10, Npgsql | DbContext theo module, migration có phiên bản, transaction |
| Cập nhật nhóm | SignalR, BackgroundService | Phát sự kiện, xử lý job và thử lại |
| Bản đồ | Leaflet, nguồn bản đồ được cấp quyền | Vẽ điểm, tuyến. IRouteProvider cung cấp thời lượng di chuyển |
| Kiểm thử | xUnit, Testcontainers, Playwright | Quy tắc, PostgreSQL thật trong container, luồng nhiều trình duyệt |
| Vận hành | Docker Compose, GitHub Actions, Nginx | CI, reverse proxy, triển khai một máy chủ |

Khóa SDK bằng global.json và dependency web bằng package-lock.json. Kiểm tra [tương thích Angular](https://angular.dev/reference/versions) và [vòng đời .NET](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core) khi khởi tạo. Chỉ thêm PostGIS khi cần tìm kiếm không gian phức tạp, Redis khi có nhu cầu cache hoặc chạy nhiều máy chủ SignalR.

## 9.3. Ranh giới module

| Module | FR | Trách nhiệm và hợp đồng |
|---|---|---|
| Identity | 01 | Quản lý tài khoản, hồ sơ. Cung cấp ID người dùng đã xác thực |
| Catalog | 02, 19 | Quản trị địa điểm, giờ mở cửa, nguồn dữ liệu. Trả chi tiết địa điểm |
| Trips | 03–04 | Chuyến đi, lời mời, quyền thành viên. Cung cấp ITripAccess |
| Collaboration | 04–05 | Đề xuất, bình luận, nhiệm vụ, bình chọn. Công bố kết quả đã chốt |
| Planning | 06–09, 11 | Lịch, nhóm con, chặng, đề xuất. Trả bản chụp người tham gia |
| Finance | 09, 11, 13–14 | Ngân sách, khoản chi, phân bổ và đối soát. Tính số dư chính thức |
| Lodging | 10, 12 | Giá phòng, đặt thủ công hoặc mô phỏng, hủy và đối chiếu |
| Notifications | 17 | Hộp thư, trạng thái đọc, phát thông báo đúng người |

Trong chương 10, Discovery thuộc Catalog, Itinerary và Recommendation thuộc Planning, Booking thuộc Lodging. Integration và Shared infrastructure là hạ tầng dùng chung. Media phục vụ phần mở rộng. Các bảng cho thanh toán dùng dữ liệu mô phỏng trong MVP.

Module chỉ ghi bảng mà mình sở hữu. Các module khác gọi Contracts hoặc nhận sự kiện có ID và phiên bản. Không truyền thực thể EF giữa hai module. Ví dụ khi ghi tiền xe, Finance hỏi Trips về quyền, lấy thông tin chặng từ Planning rồi lưu phần chia độc lập để việc đổi lịch sau này không sửa lịch sử nợ.

## 9.4. Tổ chức mã nguồn

| Đường dẫn | Nội dung |
|---|---|
| frontend/src/app/core/ | Phiên đăng nhập, HTTP interceptor, SignalR |
| frontend/src/app/features/ | trips, places, polls, itinerary, expenses, lodging, inbox, admin |
| frontend/src/app/shared/ | Ô tiền VND, chọn thành viên, hộp thoại xác nhận |
| backend/src/TripTogether.Api/ | Khởi động, đăng ký dependency, middleware, hub và hosted service |
| backend/src/Modules/Finance/Contracts/ | Interface và DTO công khai |
| backend/src/Modules/Finance/Domain/ | Expense, Share, Settlement và quy tắc tính tiền thuần C# |
| backend/src/Modules/Finance/Features/AddExpense/ | Endpoint, request, validator, handler, response của một nghiệp vụ |
| backend/src/Modules/Finance/Infrastructure/ | FinanceDbContext, cấu hình bảng, migration và outbox |
| backend/tests/ | DomainTests, IntegrationTests, ArchitectureTests |
| e2e/, infra/, docs/ | Playwright, Compose, Nginx, quyết định kiến trúc và hướng dẫn khôi phục |

Áp dụng Clean Architecture ở chiều phụ thuộc. Domain không tham chiếu ASP.NET hay EF. Features gọi Domain và các interface. Infrastructure thực thi interface. API kết nối các thành phần qua dependency injection. Vertical Slice gom mã của mỗi trường hợp sử dụng vào cùng thư mục. Khởi đầu bằng handler C# trực tiếp.

## 9.5. Luồng xử lý quan trọng

### Ghi tiền từ một chặng

1. Angular lưu mã yêu cầu cho lần nhập hiện tại. Khi mạng gián đoạn, gửi lại cùng mã. Mỗi khoản xăng mới có mã riêng.
2. API xác thực, kiểm tra chuyến và chặng, đối chiếu người trả và người chịu chi. Lưu bản chụp danh sách đã xác nhận.
3. Finance mở giao dịch, kiểm tra khóa duy nhất theo chuyến, người tạo và mã yêu cầu. Nếu đã xử lý, trả kết quả đã lưu. Cùng mã khác nội dung trả 409.
4. Khóa dòng ngân sách, kiểm tra hạn mức, giải phóng cam kết tương ứng. Lưu khoản chi, người trả, phần chia, kết quả yêu cầu và outbox trong một giao dịch.
5. Worker đọc outbox sau commit. Bên nhận loại sự kiện lặp theo eventId. SignalR thông báo cho thành viên còn quyền và Angular tải số dư mới.

### Sửa lịch và chạy planner

Mỗi lệnh sửa gửi phiên bản đã đọc. Cập nhật có điều kiện theo ID và phiên bản trong cùng transaction. Nếu không có dòng phù hợp, trả 409 và phiên bản mới. UI giữ bản nháp để người dùng so sánh. Job lưu phiên bản đầu vào và mã lần nhận việc. Khi ghi kết quả, kiểm tra cả hai để worker cũ không thể ghi đè.

Planner giữ các mục khóa, lọc theo người tham gia, giờ mở cửa, thời gian đi và ngân sách. Sau khi xếp hạng, thử chèn từng điểm vào khoảng trống, tính cả hành trình trước và sau. Trả nguyên nhân loại điểm và yêu cầu duyệt trước khi áp dụng. Khi thiếu tuyến, đánh dấu chưa xác minh.

### Đặt phòng mô phỏng

Lưu yêu cầu và giá đã duyệt trước khi gọi bộ mô phỏng. Nếu giá đổi thì dừng để xác nhận lại. Nếu hết thời gian chờ thì chuyển UNKNOWN và tra cứu theo mã cũ. Chỉ ghi thực chi khi có bằng chứng đã trả. Một webhook hoàn tiền lặp lại chỉ tạo một điều chỉnh.

<a id="10-du-lieu"></a>

# 10. Thiết kế dữ liệu

Đây là mô hình logic đề xuất, chưa phải migration SQL hoàn chỉnh. Dùng UUID cho định danh nội bộ, thời điểm UTC kèm timezone cho lịch trình địa phương, khóa ngoại/unique/check constraint tại nơi phù hợp. Giá tiền không dùng floating point.

## 10.1. Bảng chính

| Nhóm | Bảng | Các trường và vai trò trọng tâm |
|---|---|---|
| Identity | users | id, email, password_hash, status, created_at |
| Identity | travel_profiles | user_id, locale, base_currency, travel_pace |
| Identity | user_preferences | user_id, tag_id, weight, visibility |
| Discovery | destinations | id, parent_id, name, region, geometry |
| Discovery | places | id, destination_id, name, location, status, estimated_duration |
| Discovery | place_categories, place_tags | taxonomy và liên kết tags |
| Discovery | place_sources | place_id, provider, external_id, retrieved_at, provenance |
| Discovery | opening_hours, opening_exceptions | lịch mở cửa định kỳ và ngày ngoại lệ |
| Discovery | place_price_estimates, reviews | mức giá tham khảo, độ mới, đánh giá |
| Trip | trips | id, owner_id, name, start_date, end_date, status, policy, version |
| Trip | trip_destinations | trip_id, destination_id, order |
| Trip | trip_members | trip_id, user_id, role, status, joined_at |
| Trip | trip_invitations | trip_id, token_hash, invitee, expires_at, status |
| Trip | trip_member_preferences | trip_member_id, constraints, budget, visibility |
| Collaboration | proposals | trip_id, place_id/subject_ref, proposer, status |
| Collaboration | polls | trip_id, type, policy_snapshot, opened_at, closes_at, status |
| Collaboration | poll_options, poll_electorate | phương án và tập người đủ điều kiện |
| Collaboration | ballots, ballot_choices | cặp poll/member, lựa chọn hợp lệ |
| Collaboration | decisions | poll_id, result, policy_snapshot, finalized_at |
| Collaboration | comments, tasks | nội dung/đối tượng, người phụ trách, due_at |
| Itinerary | itinerary_versions | trip_id, revision, parent_revision, status, source_input_version |
| Itinerary | itinerary_days | version_id, local_date, timezone |
| Itinerary | activities | day_id, place_id, start_at, end_at, lock_reason, booking_id |
| Itinerary | activity_participants | activity_id, member_id, participant_status |
| Itinerary | route_legs | from_activity_id, to_activity_id, mode, duration, source, observed_at |
| Itinerary | transport_segments | id, trip_id, origin_ref, destination_ref, mode, departure_at, arrival_at, timezone, estimate_amount_minor, estimate_currency, status, version |
| Itinerary | transport_segment_participants | segment_id, member_id; người dùng phương tiện |
| Itinerary | activity_transport_links | activity_id, segment_id; neo thời gian cho phiên bản lịch trình |
| Recommendation | recommendation_runs, recommendation_feedback | input version, model/rule version, lý do, phản hồi |
| Booking | booking_offers | provider, external_offer_ref, price, currency, expires_at |
| Booking | bookings | trip_id, offer_snapshot_ref, provider, status, external_ref, requester_id |
| Booking | booking_guests | booking_id, member_ref, secure guest data reference |
| Booking | lodging_stays, room_assignments | booking_id, property ref, stay dates, room, assigned member |
| Booking | booking_cancellations | booking_id, request ref, policy snapshot, status |
| Finance | budgets, budget_allocations | trip_id, currency, category, limit, policy |
| Finance | expenses | trip_id, category, currency, amount, source, source_ref, transport_segment_ref (nullable), activity_ref (nullable), status |
| Finance | expense_payers, expense_shares | expense_id, member_id, amount |
| Finance | expense_adjustments | expense_id, reason, amount, related_ref |
| Finance | payments, refunds | booking ref, provider ref, currency, amount, status |
| Finance | settlements | trip_id, from_member, to_member, amount, currency, status |
| Integration | provider_events | provider, event_id, payload hash, process status |
| Notification | notifications, delivery_attempts | recipient, type, related_ref, delivery state |
| Media | media_assets, trip_media_links | storage key, type, owner, visibility |
| Shared infrastructure | outbox_events, job_runs, audit_logs | durable event, retry state, actor/action/change metadata |

Cần đặt bảng trong schema/module rõ ràng hoặc quy ước ownership tương đương. Bảng booking chứa dữ liệu chuyến; bảng finance chứa tài chính. Không sao chép hàng loạt dữ liệu nhạy cảm sang audit hoặc event.

## 10.2. ERD logic rút gọn

```mermaid
erDiagram
    USER ||--o{ TRIP_MEMBER : joins
    TRIP ||--o{ TRIP_MEMBER : has
    TRIP ||--o{ TRIP_DESTINATION : visits
    DESTINATION ||--o{ TRIP_DESTINATION : referenced
    DESTINATION ||--o{ PLACE : contains
    TRIP ||--o{ PROPOSAL : collects
    PLACE o|--o{ PROPOSAL : suggested
    TRIP ||--o{ POLL : conducts
    POLL ||--o{ POLL_OPTION : offers
    POLL ||--o{ BALLOT : receives
    TRIP_MEMBER ||--o{ BALLOT : casts
    TRIP ||--o{ ITINERARY_VERSION : versions
    ITINERARY_VERSION ||--o{ ITINERARY_DAY : includes
    ITINERARY_DAY ||--o{ ACTIVITY : schedules
    ACTIVITY ||--o{ ACTIVITY_PARTICIPANT : assigns
    TRIP_MEMBER ||--o{ ACTIVITY_PARTICIPANT : attends
    PLACE o|--o{ ACTIVITY : location
    TRIP ||--o{ TRANSPORT_SEGMENT : plans
    TRANSPORT_SEGMENT ||--o{ TRANSPORT_SEGMENT_PARTICIPANT : assigns
    TRIP_MEMBER ||--o{ TRANSPORT_SEGMENT_PARTICIPANT : travels
    TRANSPORT_SEGMENT o|--o{ EXPENSE : links
    ACTIVITY o|--o{ EXPENSE : links
    TRIP ||--o{ BOOKING : lodging
    BOOKING o|--o{ ACTIVITY : anchors
    BOOKING ||--o{ PAYMENT : receives
    PAYMENT ||--o{ REFUND : returns
    TRIP ||--o{ EXPENSE : records
    EXPENSE ||--o{ EXPENSE_SHARE : splits
    EXPENSE ||--o{ EXPENSE_PAYER : pays
    TRIP_MEMBER ||--o{ EXPENSE_SHARE : owes
    TRIP_MEMBER ||--o{ EXPENSE_PAYER : contributes
    TRIP ||--o{ SETTLEMENT : settles
```

## 10.3. Constraints và indexes

- Unique users.email đã chuẩn hóa theo chính sách identity.
- Unique trip membership theo (trip_id, user_id); lịch sử trạng thái lưu riêng nếu cần.
- Partial unique một owner đang hoạt động mỗi trip, đồng thời kiểm tra owner trong transaction.
- Unique (poll_id, member_id) cho ballot; choices không trùng phương án.
- Unique (provider, external_id) theo loại đối tượng thích hợp để chống nhập trùng.
- Unique (actor/scope, idempotency_key) kèm request hash và lưu kết quả.
- Unique (provider, event_id) cho webhook đã tiếp nhận.
- Unique (source_type, source_ref, expense_kind) cho khoản tự sinh từ booking lưu trú trong phạm vi phù hợp; với khoản thủ công dùng Expense ID và idempotency key, không đặt unique theo segment vì mỗi chặng có thể nhiều khoản. Kiểm tra cùng trip cho mọi expense, segment và participant.
- Check start/end, nonnegative amount theo loại bản ghi; bản ghi điều chỉnh cho phép signed amount có ngữ nghĩa rõ.
- Index places theo destination, category, trạng thái và geospatial index khi dùng PostGIS.
- Index bookings theo trip/status, jobs theo status/run_after; phân trang keyset cho feed lớn.
- Kiểm tra tổng shares/payers, overlap, ngân sách và trạng thái tại transaction boundary vì các điều kiện nhiều hàng không thể chỉ dựa vào check constraint đơn giản.

<a id="11-api"></a>

# 11. API, sự kiện và chiến lược tích hợp

## 11.1. REST API đề xuất

Prefix `/api/v1`; phân trang, lỗi chuẩn (code, message, field errors, correlationId), kiểm tra quyền theo trip/object. HTTP 401 khi chưa xác thực, 403 khi không đủ quyền (hoặc 404 nếu cần tránh lộ tài nguyên), 409/412 với xung đột phù hợp, 422 cho yêu cầu nghiệp vụ không hợp lệ theo quy ước thống nhất.

| Method / Path | Chức năng |
|---|---|
| POST /auth/register | Đăng ký |
| POST /auth/login | Đăng nhập |
| GET /me | Hồ sơ người dùng |
| PUT /me/preferences | Sở thích |
| GET /destinations | Tìm điểm đến |
| GET /destinations/{id}/places | Địa điểm theo danh mục, filter |
| GET /places/{id} | Chi tiết place |
| GET /places/nearby | Tìm theo tọa độ trong phạm vi hợp lệ |
| POST /trips | Tạo chuyến |
| GET /trips/{id} | Xem workspace |
| PATCH /trips/{id} | Chỉnh thông tin, version check |
| POST /trips/{id}/invitations | Mời |
| POST /invitations/{token}/accept | Chấp nhận lời mời |
| GET /trips/{id}/members | Thành viên được phép xem |
| PUT /trips/{id}/members/me/preferences | Nhu cầu thành viên |
| POST /trips/{id}/proposals | Đề xuất |
| POST /trips/{id}/polls | Tạo poll |
| PUT /polls/{id}/ballots/me | Bỏ phiếu/cập nhật phiếu |
| POST /polls/{id}/close | Đóng poll theo chính sách |
| GET /trips/{id}/recommendations | Gợi ý theo nhóm/điểm đến |
| POST /trips/{id}/itineraries/generate | Tạo job tối ưu, trả jobId nếu chạy nền |
| GET /trips/{id}/itineraries/current | Phiên bản hiện hành |
| PATCH /itineraries/{id}/activities/{activityId} | Chỉnh hoạt động, kiểm tra version |
| POST /itineraries/{id}/validate | Kiểm tra ràng buộc |
| POST /itineraries/{id}/confirm | Chốt kế hoạch theo quyền |
| POST /trips/{id}/itineraries/replan | Tạo phương án thay thế |
| GET /jobs/{id} | Theo dõi job của đối tượng có quyền |
| POST /trips/{id}/transport-segments | Tạo chặng di chuyển, phương tiện và dự toán |
| GET /trips/{id}/transport-segments | Danh sách chặng và tổng thực chi từ Finance |
| PATCH /trips/{id}/transport-segments/{segmentId} | Đổi phương tiện/giờ/người tham gia, version check |
| POST /trips/{id}/transport-segments/{segmentId}/expenses | Nhập chi phí di chuyển thực tế qua Finance (idempotency) |
| GET /hotels/search | Tìm offer phòng |
| POST /offers/{id}/revalidate | Xác minh lại giá và availability |
| POST /trips/{id}/bookings | Đặt/ghi nhận phòng lưu trú với idempotency key |
| GET /trips/{id}/bookings | Danh sách đặt phòng |
| POST /bookings/{id}/cancellation-requests | Yêu cầu hủy |
| POST /webhooks/{provider} | Nhận event được xác thực |
| GET /trips/{id}/budget | Tổng quan ngân sách |
| PUT /trips/{id}/budget | Cập nhật hạn mức, version check |
| POST /trips/{id}/expenses | Tạo khoản chi + phân bổ |
| GET /trips/{id}/balances | Số dư |
| GET /trips/{id}/settlement-suggestions | Gợi ý đối soát |
| POST /trips/{id}/settlements | Ghi nhận khoản chuyển |
| POST /settlements/{id}/confirm | Bên nhận xác nhận |
| GET /trips/{id}/activity-feed | Lịch sử hoạt động |
| GET /notifications | Thông báo |

Đây là danh sách contract khởi đầu; OpenAPI thực tế phải mô tả payload/validation/auth, lỗi, pagination, operationId, idempotency và version.

## 11.2. Ví dụ request

Tạo chuyến đi (giá trị giả lập):

```json
{
  "name": "Đà Lạt cùng hội bạn",
  "destinationIds": ["demo-dalat-id"],
  "startDate": "2027-03-12",
  "endDate": "2027-03-15",
  "timeZone": "Asia/Ho_Chi_Minh",
  "budget": {"amountMinor": 16000000, "currency": "VND"},
  "travelPace": "BALANCED",
  "visibility": "PRIVATE"
}
```

ID trong ví dụ là placeholder; hệ thống thật sử dụng ID hợp lệ do catalog cung cấp.

Tạo khoản chi minh họa:

```json
{
  "description": "Bữa tối",
  "amountMinor": 600000,
  "currency": "VND",
  "category": "FOOD",
  "payers": [{"memberId": "member-a", "amountMinor": 600000}],
  "split": {
    "method": "EQUAL",
    "memberIds": ["member-a", "member-b", "member-c"]
  }
}
```

Server tính nghĩa vụ và xác nhận tổng bằng 600.000; Frontend không tự quyết định số dư nguồn.

Tạo chặng di chuyển (POST /trips/{id}/transport-segments, ID minh họa):

```json
{
  "name": "Chiều đi bằng xe khách",
  "origin": "Điểm xuất phát của nhóm",
  "destination": "Đà Lạt",
  "mode": "COACH",
  "expectedDepartureAt": "2027-03-12T06:00:00+07:00",
  "expectedArrivalAt": "2027-03-12T14:00:00+07:00",
  "timeZone": "Asia/Ho_Chi_Minh",
  "participantIds": ["member-a", "member-b", "member-c"],
  "estimatedCost": {"amountMinor": 900000, "currency": "VND"}
}
```

Ghi thực chi (POST /trips/{id}/transport-segments/{segmentId}/expenses, header Idempotency-Key):

```json
{
  "description": "Tiền xe khách đã trả bên ngoài",
  "category": "TRANSPORT",
  "amountMinor": 900000,
  "currency": "VND",
  "payers": [{"memberId": "member-a", "amountMinor": 900000}],
  "split": {
    "method": "EQUAL",
    "memberIds": ["member-a", "member-b", "member-c"]
  }
}
```

Backend gọi contract Finance để tạo Expense và liên kết đúng chặng, trả Expense ID và trạng thái xác nhận. Thực chi được tổng hợp từ Expense đã xác nhận; dự toán 900.000 không phải một khoản thực chi thứ hai. Không có API tìm vé, tạo ticket hoặc thanh toán phương tiện.

## 11.3. Event-driven và realtime

Các domain/application event đề xuất: TripMemberJoined, TripPreferencesUpdated, ProposalAdded, PollClosed, ItineraryRevisionConfirmed, TransportSegmentChanged, TransportExpenseRecorded, BookingConfirmationReceived, BookingCancellationConfirmed, ExpenseRecorded, ExpenseAdjusted, SettlementConfirmed.

- Sự kiện tác động sang module hoặc external side effect cần lưu outbox cùng transaction đổi trạng thái rồi được relay xử lý.
- Worker xử lý at-least-once; consumer idempotent.
- SignalR phát delta/version cho client có quyền; khi reconnect, client tải trạng thái từ API.
- Không dùng event như nguồn chứa thông tin khách lưu trú đầy đủ.
- Nếu nhận sự kiện sai thứ tự, kiểm tra entity version hoặc nguồn trạng thái; không đưa trạng thái lùi không hợp lệ.
- Notification failure không rollback booking đã xác nhận.

## 11.4. Tích hợp bên ngoài

| Nguồn | Dữ liệu/chức năng | Lưu ý |
|---|---|---|
| Place data | Địa điểm, tọa độ, giờ, thông tin nguồn | Quyền lưu dữ liệu/ảnh, attribution, duplicate |
| Routing & geocoding | Tọa độ, tuyến đường, thời gian di chuyển | Mode được hỗ trợ, quota, độ mới |
| Weather | Dự báo/cảnh báo theo thời gian | Bất định, dữ liệu lỗi/thiếu |
| Hotel | Hotel search, rate, room inventory, booking | Sức chứa, thuế/phí, thời hạn và hủy |
| Payment (chỉ lưu trú) | Checkout, callback, refund sandbox | Không coi callback chưa xác minh là thành công |
| Email/Push | Thông báo | Retry và opt-in |
| AI | Phân tích yêu cầu, giải thích | Grounding, authorization, không tự thực hiện giao dịch |

Provider adapters chuẩn hóa dữ liệu, giữ tham chiếu gốc và khả năng của provider. Thiết kế interfaces như PlaceProvider, RouteProvider, HotelProvider, PaymentGateway (chỉ lưu trú); từng capability được phát hiện rõ (search-only, redirect, booking-enabled). Có stub/mock xác định được cho test và demo offline.

<a id="12-bao-mat"></a>

# 12. Bảo mật, độ tin cậy và yêu cầu phi chức năng

## 12.1. Tính nhất quán, xử lý đồng thời

- PostgreSQL là nguồn đúng của membership, phiên bản lịch trình, booking intent, financial records.
- Optimistic locking bằng version cho chỉnh sửa lịch trình và ngân sách; sử dụng transaction và constraint cho invariants.
- Pessimistic locking hoặc cập nhật atomic khi cần kiểm soát chuyển trạng thái booking/poll/chi phí có tranh chấp; chọn theo bài toán, đo contention.
- Redis không là nguồn quyền truy cập, số dư hoặc booking cuối cùng. Lock Redis nếu có chỉ là hỗ trợ, database/provider vẫn kiểm tra điều kiện đúng đắn.
- Không giữ transaction database qua cuộc gọi mạng kéo dài. Với booking: lưu intent trong transaction, gọi provider ngoài transaction, cập nhật kết quả idempotent và đối soát.
- Sử dụng timeout, retry có backoff và jitter cho thao tác an toàn; trạng thái UNKNOWN phải đối soát trước hành động có thể phát sinh lần thứ hai.
- Worker jobs có lease, attempts, not_before, idempotency và fencing/version để job cũ không ghi đè kết quả mới.
- Dịch vụ tìm kiếm/recommendation có thể cache, nhưng offer phải được revalidate ở bước đặt.

## 12.2. Bảo mật và quyền riêng tư

- Mật khẩu hash bằng thuật toán chuyên dụng được thư viện bảo mật hỗ trợ; không lưu plaintext.
- HTTPS, session/token có thời hạn, cơ chế logout/revocation phù hợp.
- Kiểm tra object-level authorization cho từng trip, booking, expense, poll, file và realtime channel; không chỉ kiểm tra user đăng nhập.
- Bảo vệ CSRF nếu dùng cookie, CORS theo allowlist, chống XSS và injection bằng encode, validate và truy vấn tham số.
- Rate limiting cho đăng nhập, mời nhóm, bình chọn, upload, search external API.
- Secrets do backend quản lý qua env/secret store; không hardcode và không trả token đối tác cho client.
- Kiểm tra file type/size, object storage private mặc định, link tạm thời, metadata ảnh được xử lý phù hợp; không cho upload tùy ý nội dung thực thi.
- Giảm tối đa thu thập giấy tờ khách lưu trú, mã booking, ảnh hóa đơn và vị trí; mã hóa khi phù hợp, access log đúng phạm vi, retention rõ.
- Không đưa dữ liệu nhạy cảm vào log, chat AI, telemetry hoặc URL chia sẻ nếu không cần.
- Xác minh webhook, chống replay. Không lưu thông tin thẻ thô.
- Đối với dữ liệu do nguồn bên ngoài cung cấp (kể cả mô tả place đưa vào AI), coi đó là dữ liệu không đáng tin, không thực thi như lệnh.
- Đối với vị trí cá nhân, có opt-in, chỉ chia sẻ trong chuyến và dừng khi hết hạn/thu hồi.
- Điều kiện pháp lý, vai trò thương mại và trách nhiệm nhà cung cấp khi triển khai thật cần được kiểm chứng theo thị trường hoạt động; tài liệu này không thay thế đánh giá pháp lý.

## 12.3. Mục tiêu phi chức năng ban đầu

| Nhóm | Mục tiêu kiểm chứng đề xuất |
|---|---|
| Hiệu năng | API đọc nội bộ thông thường p95 ≤ 500 ms trong môi trường test có mô tả tải; không gộp độ trễ API đối tác |
| Realtime | Cập nhật được gửi đến các client đang online sau khi commit, mục tiêu p95 ≤ 2 giây trong test |
| Planner | Deadline cấu hình, ví dụ 10 giây cho bài toán demo 4 ngày/30–50 ứng viên; trả phương án khả thi hoặc lý do thất bại |
| Độ tin cậy | Không tạo booking/chi phí lặp khi test retry và webhook trùng |
| Tính đúng | Tổng shares bằng amount, tổng balance bằng 0, version không bị lost update |
| Dữ liệu | Backup và kiểm tra phục hồi; xác định RPO/RTO sau khi chọn môi trường |
| Khả năng sử dụng | Responsive, keyboard navigation, loading/error/empty states, thông báo có lý do |
| Quan sát hệ thống | Metrics request, provider errors/latency, queue age, job failures, UNKNOWN bookings, audit |
| Chi phí | Quota, cache được phép, giới hạn số truy vấn bản đồ/AI, budget và cảnh báo |

Các con số là mục tiêu thiết kế, chưa phải kết quả đo. Khi nghiệm thu phải ghi cấu hình, dataset, tải đồng thời, kịch bản benchmark và kết quả thực tế.

## 12.4. Vận hành

Môi trường dev: Docker Compose, PostgreSQL, Redis nếu cần, object storage mock/local, email test và mock booking providers. Môi trường staging: secrets riêng, dữ liệu không nhạy cảm, sandbox, health check. Môi trường thật: chỉ nâng cấp khi có quyền truy cập provider, bảo mật, backup/restore, giám sát, quy trình hỗ trợ và đối soát.

CI: build/lint/test, migration kiểm tra, build Docker image và scan phù hợp. Không deploy production tự động khi chưa có kiểm soát secrets và chính sách release.

<a id="13-kiem-thu"></a>

# 13. Kiểm thử và tiêu chí nghiệm thu

## 13.1. Test strategy

- Unit test: state transition, recommendation score, thời gian, chia tiền, quy tắc quyền.
- Integration test: transaction thật, migration, repository, unique constraint, query quyền, webhook dedup, outbox.
- Contract test: adapter mapping, provider mock, timeout, payload thiếu trường, đổi giá.
- End-to-end: tạo chuyến, mời bạn, đề xuất, poll, plan, booking sandbox, chia tiền.
- Concurrency test: sửa lịch trình, bỏ phiếu, đóng poll, tạo booking, cam kết ngân sách.
- Security test: IDOR (truy cập đối tượng không thuộc quyền), session revocation, webhook giả, link chia sẻ, file permissions.
- Load test: search, timeline, realtime, planner và job queue; tránh gọi API thật khi test tải.

## 13.2. Acceptance criteria bắt buộc

| Mã | Tình huống | Kết quả mong muốn |
|---|---|---|
| AC-01 | User ngoài nhóm đoán được trip ID | Không đọc/sửa được workspace riêng tư |
| AC-02 | Owner rời nhóm mà chưa chuyển quyền | Server từ chối |
| AC-03 | Hai người gửi chỉnh sửa version cũ | Không mất cập nhật; một request xung đột hoặc merge an toàn |
| AC-04 | Hai request bỏ phiếu đồng thời từ một người | Chỉ tồn tại một ballot hợp lệ |
| AC-05 | Poll đóng trong lúc client bỏ phiếu | Chỉ các phiếu trước deadline hợp lệ, kết quả nhất quán |
| AC-06 | Địa điểm mở cửa không khớp thời gian | Không tạo plan được đánh dấu hợp lệ |
| AC-07 | Một hoạt động lưu trú/chặng di chuyển đã khóa | Planner không tự dời/xóa hoạt động |
| AC-08 | A và B tách nhóm, hoạt động cùng giờ | Chấp nhận nếu không xung đột participant/tài nguyên |
| AC-09 | Giá offer tăng khi đặt | Yêu cầu xác nhận lại; không thu theo giá mới tự động |
| AC-10 | Người dùng gửi lệnh đặt phòng lặp | Một intent/booking hữu hiệu, replay trả kết quả phù hợp |
| AC-11 | Booking timeout không rõ kết quả | UNKNOWN và đối soát, không đặt mới mù quáng |
| AC-12 | Webhook hoàn tiền gửi nhiều lần | Chỉ một bản ghi điều chỉnh có hiệu lực |
| AC-13 | 10.000 VND chia ba người | Shares cộng đúng 10.000 VND |
| AC-14 | Thành viên không tham gia hoạt động | Không bị chia khoản chi nếu chưa đồng ý |
| AC-15 | Hủy chuyến có booking xác nhận | Không tự báo hoàn tiền thành công |
| AC-16 | Lời mời hết hạn hoặc bị thu hồi | Không tham gia được |
| AC-17 | Kết quả planner dựa trên version cũ | Không ghi đè bản kế hoạch mới |
| AC-18 | Nguồn route lỗi | Cảnh báo thiếu xác minh, không bịa ETA |
| AC-19 | Chia sẻ template công khai | Không lộ booking/ref, giấy tờ, hóa đơn riêng tư |
| AC-20 | Provider search không có quyền booking | UI dẫn sang quy trình được hỗ trợ, không hiển thị xác nhận giả |
| AC-21 | Người dùng bị loại khỏi nhóm khi đang kết nối realtime | Không nhận event mới và quyền truy cập bị thu hồi |
| AC-22 | Chi phí sinh từ đặt phòng hoặc nhập qua chặng di chuyển bị gửi lặp | Phát hiện/không ghi nhận đúp |
| AC-23 | Hai khoản cam kết chi đồng thời vượt ngân sách cứng | Transaction/approval kiểm soát, không vượt âm thầm |
| AC-24 | Chuyển tiền được đề xuất nhưng chưa xác nhận | Số dư lịch sử không thay đổi cho đến bước xác nhận |
| AC-25 | Worker retry job cũ khi plan đã đổi | Không ghi đè version mới |
| AC-26 | Một trip có nhiều phương tiện, hai nhóm đi cùng giờ | Lưu đúng participant và không báo trùng sai |
| AC-27 | Chặng đi bộ có chi phí 0, chặng khác chưa nhập | Phân biệt 0 với chưa ghi nhận |
| AC-28 | Ghi 900.000 tiền xe + 200.000 tiền xăng | Tổng thực chi di chuyển là 1.100.000, không cộng dự toán |
| AC-29 | Đổi phương tiện khiến giờ đến xung đột với lịch | Cảnh báo và yêu cầu xử lý; không xóa chi phí đã chốt |
| AC-30 | Thành viên nhập 600.000 tiền vui chơi cho 3/4 người | Chia đúng ba người; không phát sinh booking/ticket |
| AC-31 | Kiểm tra route và API cho phương tiện/hoạt động | Không có endpoint tìm/đặt vé, tour, thuê xe hoặc checkout dịch vụ ngoài lưu trú |

## 13.3. Definition of Done

Một feature hoàn thành khi có mã yêu cầu/quy tắc liên quan, API có contract và kiểm tra quyền, migration tái tạo được, test thành công, UI xử lý loading/error/empty/conflict, nhật ký lỗi phù hợp, tài liệu cấu hình và bằng chứng chạy demo. Không coi tính năng đặt phòng thật là hoàn thành khi chỉ thao tác trên mock.


<a id="14-roadmap"></a>

# 14. Lộ trình phát triển 16 tuần

Giả định một người đã biết lập trình web, làm khoảng 20 giờ mỗi tuần, tổng cộng 320 giờ. Ưu tiên VND, dữ liệu Đà Lạt và dịch vụ mô phỏng. Cuối tuần 2 đo lại tốc độ thực tế. Mỗi tuần bao gồm giao diện, API, migration và kiểm thử tương ứng.

| Tuần | Công việc | Bằng chứng hoàn thành |
|---|---|---|
| 1 | Tạo solution, Angular, PostgreSQL, Compose, CI và health endpoint | Máy mới build được, web gọi API thành công |
| 2 | Identity, hồ sơ, tạo chuyến riêng, chính sách quyền | Hai tài khoản không đọc được chuyến riêng của nhau |
| 3 | Catalog, dữ liệu mẫu, lưu điểm, lời mời và vai trò | Bốn tài khoản tham gia, từ chối mã hết hạn |
| 4 | Đề xuất, thảo luận, nhiệm vụ, bình chọn | Hai request cùng người chỉ tạo một phiếu hợp lệ |
| 5 | Timeline theo ngày, kéo thả, khóa hoạt động và version | Hai trình duyệt sửa cùng bản, một bên thấy xung đột |
| 6 | Chặng, phương tiện, nhóm con, dự toán | Tách nhóm cùng giờ hợp lệ, cảnh báo khi trùng người |
| 7 | Ngân sách, cam kết, thực chi, chia đều và cố định | Gửi lại yêu cầu không tạo khoản trùng, tổng phần chia chính xác |
| 8 | Số dư, đề xuất trả tiền, xác nhận và nhật ký | Demo bốn người theo bảng dưới, số dư về 0 |
| 9 | Leaflet, tuyến mẫu và xếp hạng theo sở thích nhóm | Giải thích thứ hạng, hiển thị lỗi thiếu tuyến |
| 10 | Planner nền, khóa lịch, phương án khi mưa | Kết quả cũ bị từ chối, giữ nguyên mục khóa |
| 11 | Nhập phòng thủ công, tìm phòng mô phỏng và xác minh giá | Giá tăng buộc xác nhận lại |
| 12 | Hủy phòng, hoàn tiền giả lập, đối chiếu timeout | Webhook lặp chỉ tạo một điều chỉnh |
| 13 | Outbox, SignalR, hộp thư và kết nối lại | Người bị loại không nhận dữ liệu mới |
| 14 | Admin catalog, truy vết, giao diện di động | Admin sửa giờ mở cửa, planner dùng dữ liệu mới |
| 15 | E2E, kiểm thử tải, phân quyền, phục hồi dữ liệu | Có báo cáo lỗi, số đo và biên bản khôi phục |
| 16 | Triển khai HTTPS, kiểm tra sau triển khai, tài liệu demo | Chạy lại chuyến Đà Lạt trên môi trường sạch |

## 14.1. Bộ số liệu nghiệm thu tuần 8

A trả xe 900.000 đồng, B trả xăng 200.000 đồng cho bốn người. C trả vui chơi 600.000 đồng cho A, B và C. Dự toán xe 1.000.000 đồng chỉ dùng để so sánh.

| Người | Đã trả | Phải chịu | Số dư VND |
|---|---:|---:|---:|
| A | 900.000 | 475.000 | +425.000 |
| B | 200.000 | 475.000 | −275.000 |
| C | 600.000 | 475.000 | +125.000 |
| D | 0 | 275.000 | −275.000 |
| Tổng | 1.700.000 | 1.700.000 | 0 |

B trả A 275.000 đồng. D trả A 150.000 đồng và C 125.000 đồng. Sau khi người nhận xác nhận cả ba lần, mọi số dư bằng 0. Tổng chi vẫn là 1.700.000 đồng.

## 14.2. Điều kiện phát hành

- Tuần 8 kiểm tra AC-01–05, 08, 13–14, 16, 22–24 và 26–31 với các luồng đã có. Tuần 16 chạy lại toàn bộ AC thuộc MVP, gồm cả đặt phòng và job nền. AC-19 chỉ áp dụng khi mở chia sẻ mẫu công khai.
- CI chạy npm ci, build Angular, dotnet build, dotnet test, migration trên DB trống và Playwright. Lưu báo cáo test theo commit.
- Sao lưu trước migration, chạy migration bằng một tiến trình, triển khai API và web, kiểm tra đăng nhập, tạo chuyến và ghi chi. Nếu lỗi, quay về bản tương thích schema. Kiểm thử khôi phục trên DB riêng trước khi quyết định phục hồi dữ liệu.
- Nếu tiến độ chậm, giữ mốc demo chia tiền và điều chỉnh ngày MVP. Sau MVP mới đánh giá dữ liệu tuyến thật, đối tác lưu trú, FR-15, FR-16 và FR-18.
