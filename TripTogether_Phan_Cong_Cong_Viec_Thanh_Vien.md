# TRIPTOGETHER — PHÂN CÔNG CÔNG VIỆC CHO TỪNG THÀNH VIÊN

> Phiên bản: 1.0 · Ngày lập: 28/12/2026 · Trạng thái: Kế hoạch phân công, không phải báo cáo hoàn thành.

## 1. Tổng quan dự án

TripTogether là nền tảng lập kế hoạch du lịch cho cá nhân và nhóm: khám phá địa điểm, tạo chuyến đi, mời thành viên, đề xuất/bình chọn, xây dựng lịch trình, lựa chọn phương tiện và nhập chi phí thực tế, quản lý ngân sách/chia tiền, gợi ý thông minh và quản lý lưu trú. MVP không đặt vé phương tiện, tour hay hoạt động; không xử lý thanh toán thật. Lưu trú ở MVP sử dụng nhập thủ công hoặc mock/sandbox.

**Công nghệ:** Angular (Frontend), ASP.NET Core/.NET (Backend), PostgreSQL (dữ liệu chính), REST API, SignalR (realtime), Nginx/HTTPS, Docker Compose, GitHub Actions, Jira Scrum. Kiến trúc backend: **Modular Monolith** với module có ranh giới sở hữu dữ liệu rõ ràng.

**Thời gian:** 8 Sprint × 2 tuần = 16 tuần, dự kiến 28/12/2026–18/04/2027. Demo cột mốc sau Sprint 4; nghiệm thu MVP cuối Sprint 8.

## 2. Danh sách thành viên và phạm vi sở hữu

| Thành viên | Tài khoản | Vai trò | Phạm vi chính |
|---|---|---|---|
| Member 1 | quockhang0425@gmail.com | Frontend Developer | Toàn bộ giao diện Angular, routing, state, API integration, UI testing, responsive |
| Member 2 | quoc070205@gmail.com | Backend Developer & Infrastructure Owner | Identity, Trips, Collaboration, Notifications; shared API, tích hợp hệ thống, CI/CD, deploy |
| Member 3 | kietlam3107.itdev@gmail.com | Backend Developer | Catalog, Planning, Finance, Lodging; dữ liệu, migration, domain/API tests thuộc các module này |

**Nguyên tắc sở hữu:** Mỗi module backend có một owner chính chịu trách nhiệm thiết kế, mã nguồn, database migration, kiểm thử và tài liệu API. Member 1 không tự ý sửa backend; Member 2 không sửa bảng nội bộ của Member 3 và ngược lại. Những thay đổi hợp đồng API liên module phải được thống nhất trước khi triển khai.

## 3. Member 1 — Frontend Developer (Angular)

### 3.1. Mục tiêu

Phát triển toàn bộ giao diện web TripTogether, đảm bảo người dùng hoàn thành các luồng nghiệp vụ bằng trình duyệt, giao diện responsive, tích hợp API chính xác và xử lý đầy đủ trạng thái loading/empty/error/permission/conflict.

### 3.2. Công việc chi tiết

1. **Khởi tạo frontend:** cấu trúc Angular theo feature, routing, layouts, shared UI components, cấu hình môi trường, HTTP client/interceptor, error handling, auth guard, lint/build/test.
2. **Xác thực và hồ sơ:** trang đăng ký, đăng nhập, đăng xuất, hồ sơ người dùng; trạng thái phiên và lỗi quyền truy cập; không lưu thông tin nhạy cảm tùy tiện.
3. **Quản lý chuyến đi:** dashboard, tạo/sửa chuyến đi, danh sách chuyến, chi tiết Trip Workspace, thành viên, quyền và lời mời.
4. **Khám phá điểm đến:** tìm kiếm, lọc, xem chi tiết địa điểm, phân loại ăn uống/vui chơi/tham quan; hiển thị danh sách và bản đồ nếu API hỗ trợ.
5. **Cộng tác nhóm:** giao diện đề xuất, bình chọn, kết quả bình chọn, trạng thái phiên bản và thông báo xung đột khi cập nhật.
6. **Lịch trình và di chuyển:** lịch theo ngày, thêm/sửa/xóa hoạt động, nhóm con, lựa chọn phương tiện theo chặng, nhập chi phí dự kiến/thực tế, cảnh báo trùng giờ và thông tin không hợp lệ.
7. **Ngân sách và chia tiền:** dashboard ngân sách, form ghi khoản chi, danh sách giao dịch, số dư từng thành viên, đối soát/ghi nhận hoàn trả bên ngoài hệ thống.
8. **Gợi ý thông minh:** hiển thị gợi ý địa điểm/lịch trình có giải thích, trạng thái tính toán, xem trước trước khi áp dụng; không tự động ghi đè lịch trình hiện hành.
9. **Lưu trú:** tìm/xem lựa chọn lưu trú được hỗ trợ, nhập thông tin đặt phòng thủ công hoặc sử dụng luồng mock/sandbox, hiển thị xác nhận/hủy/refund mô phỏng.
10. **Realtime và quản trị:** nhận cập nhật SignalR theo quyền, inbox thông báo, giao diện Admin Catalog theo API được cấp quyền.
11. **Chất lượng:** responsive desktop/tablet/mobile, accessibility cơ bản, validation form, unit/component tests và E2E các luồng chính; kiểm thử tích hợp với API thật.

### 3.3. Sản phẩm bàn giao

- Ứng dụng Angular build thành công, chạy được ở môi trường phát triển và production.
- Bộ trang/giao diện và thành phần dùng chung; kết nối API và realtime.
- Test UI/E2E cho luồng quan trọng; tài liệu cấu hình và chạy frontend.
- Pull request có ảnh/chứng cứ UI, mô tả kiểm thử và liên kết issue Jira.

### 3.4. Phối hợp

- Nhận OpenAPI/DTO/error codes từ Member 2 và Member 3 ngay đầu Sprint.
- Sử dụng mock API trong lúc backend chưa hoàn thiện; thay mock bằng API thật khi endpoint sẵn sàng.
- Báo lỗi hợp đồng API và các trạng thái bất thường; không sửa trực tiếp domain/backend của người khác.

## 4. Member 2 — Backend Developer & Infrastructure Owner

### 4.1. Mục tiêu

Xây dựng nền tảng backend an toàn, quản lý người dùng/chuyến đi/cộng tác/thông báo, đồng thời chịu trách nhiệm phần hạ tầng chung để hệ thống có thể build, kiểm thử và triển khai ổn định.

### 4.2. Công việc chi tiết

1. **Khởi tạo solution ASP.NET Core:** cấu trúc Modular Monolith, composition root, dependency injection, cấu hình, logging, xử lý lỗi chuẩn, API documentation, health checks.
2. **Identity:** đăng ký/đăng nhập, quản lý tài khoản/hồ sơ, xác thực, phân quyền, bảo vệ endpoint, xử lý phiên/token theo thiết kế được duyệt.
3. **Trips:** tạo/sửa/đóng chuyến đi, quyền sở hữu, danh sách chuyến, thành viên, lời mời và quy tắc truy cập Trip Workspace.
4. **Collaboration:** đề xuất địa điểm/hoạt động, bình chọn, chốt quyết định, kiểm soát quyền thao tác, xử lý cập nhật đồng thời/version conflict.
5. **Notifications:** thông báo sự kiện quan trọng, inbox, trạng thái đã đọc, SignalR theo người dùng/nhóm được phép; tái đồng bộ qua REST sau khi kết nối lại.
6. **Hạ tầng dữ liệu chung:** kết nối PostgreSQL, quy ước migration, transaction, cấu hình secrets và môi trường; sở hữu migration riêng của các module Identity/Trips/Collaboration/Notifications.
7. **Tích hợp backend:** shared contracts, DI/module registration, chuẩn REST/DTO, lỗi và validation; điều phối tích hợp giữa các module mà không truy cập trực tiếp bảng nội bộ của module khác.
8. **CI/CD và triển khai:** GitHub Actions, Docker/Docker Compose, Nginx, HTTPS, cấu hình production, kiểm tra health, log, backup/restore PostgreSQL và hướng dẫn vận hành.
9. **An toàn và kiểm thử:** test phân quyền/IDOR, kiểm tra input, integration tests, cấu hình bảo mật, kiểm tra lỗi realtime và lỗi tích hợp.

### 4.3. Sản phẩm bàn giao

- Backend chạy được với các module phụ trách và endpoint có tài liệu.
- Migration, unit/integration tests, quy tắc xác thực/phân quyền.
- CI xanh, cấu hình môi trường mẫu không chứa secrets, Docker Compose và hướng dẫn deploy/rollback/backup.
- Hệ thống staging/production có HTTPS và health checks ở Sprint 8.

### 4.4. Phối hợp

- Công bố cấu trúc solution và conventions từ Sprint 1.
- Thống nhất contracts với Member 3, không tự ý đổi API hoặc schema của module do Member 3 sở hữu.
- Hỗ trợ Member 1 các vấn đề authentication, CORS, realtime, error codes và môi trường tích hợp.

## 5. Member 3 — Backend Developer (Catalog, Planning, Finance, Lodging)

### 5.1. Mục tiêu

Xây dựng các nghiệp vụ khám phá điểm đến, lập lịch trình, quản lý chi phí/chia tiền, đề xuất thông minh và lưu trú; bảo đảm tính đúng đắn dữ liệu và các quy tắc nghiệp vụ.

### 5.2. Công việc chi tiết

1. **Catalog:** thiết kế dữ liệu điểm đến/địa điểm, phân loại ăn uống/tham quan/vui chơi, tìm kiếm/lọc, chi tiết địa điểm, dữ liệu mẫu và quản trị catalog có phân quyền.
2. **Planning:** lịch trình theo ngày, hoạt động/chặng di chuyển, nhóm con, sắp xếp thứ tự, kiểm tra trùng giờ, thời gian khả thi, cập nhật có version để tránh ghi đè.
3. **Transportation planning:** lưu loại phương tiện và chi phí người dùng tự nhập cho từng chặng; **không** tích hợp đặt vé phương tiện.
4. **Finance:** ngân sách cá nhân/nhóm, khoản chi dự kiến và thực tế, người trả tiền, người tham gia chia tiền, công thức phân bổ và số dư, ghi nhận hoàn trả ngoài hệ thống; xử lý làm tròn và ngăn ghi nhận trùng.
5. **Smart recommendation/planner:** đề xuất địa điểm và thứ tự lịch trình dựa trên thời gian, ngân sách, sở thích và ràng buộc; trả lý do gợi ý, kiểm tra tính khả thi, chỉ áp dụng sau xác nhận.
6. **Lodging:** quản lý lựa chọn lưu trú, thông tin đặt phòng thủ công hoặc mock/sandbox, trạng thái xác nhận/hủy/refund mô phỏng; xử lý timeout/idempotency theo thiết kế.
7. **Database:** tự sở hữu schema, migration, DbContext/repositories và tính nhất quán transaction cho Catalog/Planning/Finance/Lodging.
8. **API và kiểm thử:** REST endpoints, DTO/validation, tài liệu OpenAPI, unit/domain/integration tests, test tính tiền, version conflict và các trường hợp lỗi.

### 5.3. Sản phẩm bàn giao

- Bốn module backend chạy được, có API và migration riêng.
- Thuật toán/logic gợi ý và kiểm tra lịch trình với test minh chứng.
- Logic chia tiền, số dư, đối soát và các trường hợp biên được kiểm thử.
- Dữ liệu demo Đà Lạt và hướng dẫn sử dụng API nghiệp vụ.

### 5.4. Phối hợp

- Sử dụng contracts công khai để kiểm tra quyền chuyến đi và người dùng từ Member 2; không phụ thuộc trực tiếp entity/DbContext nội bộ module khác.
- Cung cấp API mẫu và dữ liệu mock cho Member 1 ngay khi bắt đầu Story.
- Phối hợp Member 2 trong DI, migrations, triển khai và test end-to-end.

## 6. Kế hoạch phân công theo 8 Sprint

| Sprint | Thời gian dự kiến | Member 1 — Frontend | Member 2 — Backend/Hạ tầng | Member 3 — Backend nghiệp vụ | Mục tiêu bàn giao |
|---|---|---|---|---|---|
| **01** | 28/12/2026–10/01/2027 | Angular setup, auth UI, tạo chuyến | Solution, CI, Identity, Trips nền tảng | Khởi tạo Catalog/data mẫu | Đăng ký/đăng nhập, tạo chuyến riêng tư, build sạch |
| **02** | 11/01–24/01 | Discovery UI, thành viên, đề xuất/bình chọn | Trips, Collaboration, lời mời/quyền | Catalog tìm kiếm, chi tiết địa điểm | Nhóm cùng khám phá, đề xuất và bình chọn |
| **03** | 25/01–07/02 | UI lịch trình và phương tiện | Contracts cộng tác/quyền hỗ trợ lịch trình | Planning, chặng di chuyển, kiểm tra xung đột | Lịch trình nhiều ngày và nhiều phương tiện |
| **04** | 08/02–21/02 | UI ngân sách, khoản chi, số dư | Tích hợp quyền/chuyến đi và hỗ trợ luồng nhóm | Finance, chia tiền, hoàn trả | Demo nhóm 4 người đi Đà Lạt, đối soát số dư |
| **05** | 22/02–07/03 | UI gợi ý, bản đồ, xem trước lịch | Hỗ trợ integration, contracts | Recommendation/planner, tính khả thi | Gợi ý có giải thích, không ghi đè phiên bản cũ |
| **06** | 08/03–21/03 | UI lưu trú và trạng thái đặt phòng | Hỗ trợ hạ tầng/luồng tích hợp | Lodging thủ công/mock, hủy/refund, timeout | Quản lý lưu trú mô phỏng |
| **07** | 22/03–04/04 | UI inbox, realtime, Admin Catalog, responsive | Notifications, SignalR, quyền truy cập | API Admin Catalog và dữ liệu quản trị | Realtime đúng quyền, inbox, quản trị catalog |
| **08** | 05/04–18/04 | E2E, sửa UI, tối ưu responsive | CI/CD, HTTPS, backup/restore, kiểm thử tích hợp | Domain/integration tests, sửa lỗi nghiệp vụ | MVP triển khai, kiểm thử, demo và nghiệm thu |

> Phân bổ trên là định hướng theo nhóm chức năng của Sprint Plan, không thay thế danh sách issue/assignee thực tế trong Jira. Ngày kết thúc Sprint là ngày cuối của khoảng 14 ngày, theo múi giờ Việt Nam. Story Points là ước lượng và cần được điều chỉnh theo velocity thực tế.

## 7. Quy trình phối hợp và quản lý Jira

### 7.1. Quy trình làm việc

1. **Sprint Planning:** thống nhất Sprint Goal, Acceptance Criteria, dependencies, API contracts và khối lượng khả thi.
2. **Daily Scrum (15 phút):** cập nhật việc đã làm, việc tiếp theo, blocker.
3. **Phát triển:** tạo branch theo issue key thực tế, ví dụ `feature/TT-123-trip-dashboard`; commit rõ nội dung.
4. **Pull Request:** mô tả issue, thay đổi, ảnh chụp/video khi là UI, cách kiểm thử; người khác review, CI pass trước khi merge vào `dev`.
5. **Kiểm thử tích hợp:** kiểm tra frontend với backend, phân quyền, dữ liệu, lỗi mạng, concurrency và các luồng nghiệp vụ.
6. **Sprint Review & Retrospective:** demo tính năng, ghi nhận phản hồi và điều chỉnh kế hoạch Sprint tiếp theo.

**Workflow đề xuất:** `To Do → In Progress → Code Review → Testing → Done` (cần cấu hình tương ứng trên Jira).

### 7.2. Quy tắc phối hợp API

- Mỗi API cần xác định endpoint, HTTP method, auth/role, request/response DTO, validation, mã lỗi và ví dụ dữ liệu.
- Không thay đổi API gây breaking change khi chưa thông báo và thống nhất với người sử dụng.
- Member 1 có thể phát triển trên mock API; Member 2/3 chịu trách nhiệm cung cấp API thật và dữ liệu test.
- Trường hợp cần sửa logic nhiều module, tạo issue tích hợp riêng và thống nhất owner.

### 7.3. Definition of Done (DoD)

Một Story/Task chỉ được coi là Done khi: Acceptance Criteria đạt; code review được chấp thuận; build và test liên quan pass; migration chạy sạch (nếu có); API docs cập nhật; kiểm tra phân quyền; UI có trạng thái lỗi/tải/rỗng phù hợp; đã kiểm thử tích hợp và có bằng chứng demo/kiểm thử trong Jira.

## 8. Ma trận trách nhiệm chính

| Hạng mục | Owner | Người phối hợp |
|---|---|---|
| Angular UI, UX, responsive, E2E UI | Member 1 | Member 2, Member 3 |
| Identity và bảo mật xác thực | Member 2 | Member 1 |
| Trips và Collaboration | Member 2 | Member 1, Member 3 |
| Notifications và SignalR | Member 2 | Member 1 |
| Solution/shared API, CI/CD, Docker, deploy | Member 2 | Member 1, Member 3 |
| Catalog và Admin Catalog API | Member 3 | Member 1, Member 2 |
| Planning và transportation planning | Member 3 | Member 1, Member 2 |
| Finance và expense splitting | Member 3 | Member 1, Member 2 |
| Smart recommendations | Member 3 | Member 1 |
| Lodging thủ công/mock | Member 3 | Member 1, Member 2 |
| Demo tích hợp, nghiệm thu MVP | Cả 3 | Cả 3 |

## 9. Mốc kiểm tra và rủi ro

- **Cuối Sprint 1:** xác nhận cấu trúc solution, conventions, môi trường chạy và API authentication.
- **Cuối Sprint 4:** demo nhóm 4 người lập chuyến Đà Lạt, cộng tác, ghi chi phí và chia tiền; rà soát tải công việc.
- **Cuối Sprint 8:** demo toàn bộ MVP qua HTTPS, test AC áp dụng, backup/restore và hướng dẫn vận hành.
- **Rủi ro tải công việc:** Member 2 có nhiều việc ở Sprint 1–2; Member 3 có nhiều việc ở Sprint 4 và 6. Nên giảm scope hoặc chuyển nguyên module nếu cần, tránh chia đôi quyền sở hữu module khi đang triển khai.
- **Ngoài phạm vi MVP:** trợ lý AI nâng cao, cộng đồng/album, chế độ du lịch nâng cao; không tích hợp đặt vé máy bay/xe/tour, không xử lý thanh toán thật.

## 10. Tài liệu tham chiếu

- `TripTogether_Mo_ta_du_an(2).md` — yêu cầu và phạm vi chức năng.
- `TripTogether_Thiet_ke_he_thong_va_lo_trinh(2).md` — kiến trúc và roadmap 16 tuần.
- `TripTogether_Sprint_Plan.csv` — Sprint Goal và ước lượng khối lượng từng thành viên.
- `TripTogether_Huong_dan_import_Jira.md` — quy ước issue, owner, workflow, DoD và phân công.

---

*Tài liệu này xác định trách nhiệm theo vai trò và Sprint. Chi tiết thứ tự thực hiện, Issue Key, Story Points và dependencies phải đối chiếu với backlog Jira hiện hành trước khi bắt đầu từng task.*
