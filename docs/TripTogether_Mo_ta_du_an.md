# TripTogether • Mô tả dự án

TripTogether giúp một nhóm bạn cùng chọn điểm đến, thống nhất lịch trình và chia chi phí dựa trên người thực sự tham gia từng hoạt động. Một chuyến đi là một không gian riêng, nơi mọi người có thể xem quyết định của nhóm, việc cần làm và các khoản còn phải thanh toán.

**Tình huống điển hình.** Bốn người cùng đi Đà Lạt. Hai người muốn săn mây, hai người muốn đi cà phê. Cả nhóm gặp lại lúc 11 giờ. Hệ thống cho phép hai lịch trình song song, cảnh báo nếu một người bị xếp vào cả hai và chỉ chia tiền cà phê cho người đã tham gia.

## Phạm vi bản đầu tiên

| Giai đoạn | Người dùng làm được gì? |
|---|---|
| Trước chuyến đi | Tạo nhóm riêng, mời bạn, lưu địa điểm, bình chọn, xếp lịch và dự trù ngân sách |
| Trong chuyến đi | Xem lịch theo ngày, điều chỉnh khi trời mưa, ghi phương tiện và chi phí thực tế |
| Sau chuyến đi | Kiểm tra từng khoản, xem ai cần trả ai và xác nhận đã nhận tiền |

- FR-01–08 bản cơ bản (dùng rule-based ranking, planner baseline, collaboration có version).
- FR-09 và FR-11: chọn phương tiện nhiều chặng, nhập chi phí thực tế di chuyển/hoạt động, tích hợp Finance; không đặt vé hoặc dịch vụ. FR-10/12: chỉ đặt phòng mock/sandbox và nhập booking lưu trú thủ công.
- FR-13–14 hỗ trợ chia đều, số tiền cố định và đối soát thủ công được xác nhận.
- FR-17 thông báo in-app; FR-19 quản trị catalog tối thiểu.
- Không đặt cược vào khả năng có đối tác booking thật. Mock data phải ghi nhãn và tái tạo được.
- Một kịch bản demo bốn người đi Đà Lạt, có mưa, đổi giá, poll và chia chi phí.

**Giới hạn sản phẩm.** Người dùng tự thu xếp phương tiện và hoạt động. TripTogether không bán vé, đặt xe hoặc đặt tour. Riêng lưu trú cho phép nhập xác nhận bên ngoài hoặc chạy quy trình mô phỏng có nhãn rõ ràng. Đối soát chỉ ghi nhận việc các thành viên đã chuyển tiền cho nhau.

**Định hướng sau MVP.** Trợ lý AI (FR-15), chế độ du lịch nâng cao (FR-16), cộng đồng và album (FR-18) được mô tả để định hướng phát triển. Các chức năng này chưa thuộc tiêu chí bàn giao bản đầu.

## Mục lục

1. [Tổng quan và tầm nhìn sản phẩm](#1-tong-quan)
2. [Đối tượng sử dụng, vai trò và phân quyền](#2-vai-tro)
3. [Quy trình hoạt động tổng thể](#3-quy-trinh)
4. [Phạm vi và đặc tả chức năng](#4-chuc-nang)
5. [Hệ thống đề xuất và lịch trình thông minh](#5-thuat-toan)
6. [Quy tắc nghiệp vụ](#6-business-rules)
7. [Các kịch bản sử dụng và ngoại lệ](#7-use-cases)
8. [Thiết kế giao diện và trải nghiệm người dùng](#8-ui)
9. [Rủi ro và hướng phát triển](#9-rui-ro)

<a id="1-tong-quan"></a>

# 1. Tổng quan và tầm nhìn sản phẩm

## 1.1. Ý tưởng

TripTogether là nền tảng du lịch tất cả trong một (all-in-one travel platform), kết hợp khám phá điểm đến, lập lịch trình thông minh, cộng tác nhóm, quản lý di chuyển, tìm kiếm/đặt phòng lưu trú, quản lý ngân sách và chia sẻ kỷ niệm.

Ví dụ, một nhóm bốn sinh viên muốn đi Đà Lạt trong bốn ngày ba đêm. Thay vì mỗi người tìm địa điểm ở một ứng dụng khác nhau, nhắn tin trong nhóm chat, lập danh sách ở ứng dụng ghi chú rồi tính tiền bằng bảng tính, họ tạo một Trip Workspace (không gian làm việc chung của chuyến đi) trên TripTogether. Mỗi thành viên khai báo sở thích, thời gian và ngân sách cá nhân. Hệ thống gợi ý các địa điểm ăn uống, quán cà phê, khu tham quan, hoạt động vui chơi, khách sạn và phương án di chuyển. Nhóm bình chọn, chỉnh sửa lịch trình cùng nhau, thống nhất cách di chuyển theo từng chặng, tự nhập các khoản chi thực tế, quản lý đặt phòng và theo dõi chi phí phát sinh trong chuyến đi.

Sản phẩm cũng phục vụ khách đi một mình. Quy trình cá nhân dùng cùng mô hình chuyến đi nhưng bỏ qua các bước bình chọn nhiều người nếu không cần.

## 1.2. Vấn đề cần giải quyết

| Vấn đề thực tế | Giải pháp |
|---|---|
| Không biết điểm đến nào phù hợp | Khám phá điểm đến theo sở thích, thời gian và ngân sách |
| Tìm kiếm thông tin mất thời gian | Danh mục địa điểm được chuẩn hóa và bộ lọc theo nhóm nhu cầu |
| Mỗi người có ý kiến khác nhau | Đề xuất theo nhóm, bình chọn, phân công và thảo luận |
| Lịch trình không khả thi | Kiểm tra giờ mở cửa, thời gian di chuyển, thời lượng và xung đột |
| Thông tin rời rạc | Trip Workspace làm nguồn quản lý kế hoạch tập trung |
| Mỗi người di chuyển theo cách khác nhau | Lập các chặng, chọn phương tiện, ghi chi phí thực tế và phân bổ đúng người |
| Khó quản lý lưu trú | Tìm kiếm, so sánh và quản lý đặt phòng theo chuyến đi |
| Chi tiêu vượt dự kiến | Ngân sách theo nhóm, thành viên và danh mục |
| Khó chia tiền | Ghi nhận người trả, người hưởng lợi và số dư cần hoàn lại |
| Kế hoạch thay đổi | Gợi ý lịch trình thay thế có giải thích, bảo toàn booking đã xác nhận |
| Mất thông tin sau chuyến đi | Nhật ký, bộ sưu tập ảnh, tổng kết và xuất lịch trình |

## 1.3. Điểm khác biệt của sản phẩm

1. **Group-first:** Mọi thành viên có thể đóng góp, thay vì chỉ một người lập kế hoạch cho cả nhóm.
2. **Preference-aware:** Đề xuất dựa trên nhu cầu cá nhân và mức hài lòng của nhóm, không chỉ xếp hạng địa điểm phổ biến.
3. **Constraint-aware:** Lịch trình phải thỏa mãn ngân sách, giờ hoạt động, thời gian di chuyển, nhu cầu nghỉ ngơi và những booking cố định.
4. **Transport- and lodging-aware:** Chặng di chuyển và đặt phòng đã xác nhận trở thành ràng buộc của lịch trình. Phương tiện do nhóm lựa chọn và tự thanh toán bên ngoài; nền tảng không thực hiện đặt vé.
5. **Budget-aware:** Hiển thị chi phí dự kiến, khoản đã cam kết, khoản đã trả và phần chi phí của từng người.
6. **Adaptive:** Đề xuất điều chỉnh khi chuyến bay, giờ mở cửa, thời tiết hoặc thành viên thay đổi.
7. **Giải thích được:** Người dùng biết tại sao một địa điểm được đề xuất và vì sao hệ thống loại bỏ phương án khác.

## 1.4. Giá trị và mục tiêu đo lường

- Rút ngắn thời gian từ khi tạo chuyến đi đến khi thống nhất được lịch trình.
- Tăng tỷ lệ thành viên tham gia đóng góp.
- Giảm số xung đột lịch trình và các khoản chi vượt dự kiến.
- Tăng tỷ lệ người dùng quay lại sử dụng workspace trong chuyến đi.
- Đo tỷ lệ người dùng giữ lại đề xuất, sửa đề xuất và phản hồi mức độ phù hợp.

Các chỉ số trên là mục tiêu sản phẩm cần được kiểm chứng qua thử nghiệm người dùng; không giả định sẵn mức cải thiện.

<a id="2-vai-tro"></a>

# 2. Đối tượng sử dụng, vai trò và phân quyền

## 2.1. Nhóm người dùng mục tiêu

- Cá nhân yêu thích du lịch tự túc.
- Nhóm bạn bè, sinh viên, gia đình.
- Nhóm đồng nghiệp tổ chức team building.
- Người tổ chức chuyến đi hộ gia đình hoặc nhóm (vai trò trong chuyến đi, không mặc định là đại lý du lịch).
- Người đóng góp bài đánh giá, kinh nghiệm, lịch trình công khai.
- Nhà cung cấp lưu trú và người kiểm duyệt (giai đoạn mở rộng).

## 2.2. Vai trò hệ thống

| Vai trò | Trách nhiệm |
|---|---|
| Guest | Khám phá thông tin công khai, xem lịch trình được chia sẻ công khai |
| Registered User | Tạo hồ sơ, lưu địa điểm, tạo/tham gia chuyến đi |
| Trip Owner | Khởi tạo chuyến đi, quản lý quy tắc nhóm, chuyển quyền sở hữu, xác nhận kế hoạch theo chính sách |
| Co-organizer | Hỗ trợ điều phối, chỉnh sửa lịch trình, mở bình chọn, quản lý công việc |
| Trip Member | Đề xuất, bình chọn, chỉnh sửa nội dung được cấp quyền, ghi nhận chi phí |
| Viewer | Chỉ xem phần kế hoạch được chia sẻ |
| Moderator | Kiểm duyệt đánh giá, nội dung do cộng đồng đóng góp |
| Administrator | Quản lý danh mục, người dùng, dữ liệu, tích hợp và tình trạng vận hành |
| Service Provider | Quản lý cơ sở lưu trú thuộc quyền sở hữu, nếu mở rộng đối tác lưu trú |

Quyền toàn hệ thống và quyền trong một chuyến đi là hai khái niệm khác nhau. Một người có thể là Owner ở chuyến A nhưng chỉ có quyền Member ở chuyến B.

## 2.3. Ma trận quyền trong Trip Workspace (mặc định)

| Hành động | Owner | Co-organizer | Member | Viewer |
|---|---|---|---|---|
| Xem lịch trình chung | Có | Có | Có | Có, phạm vi được chia sẻ |
| Mời thành viên | Có | Có nếu được cấp | Không | Không |
| Tạo đề xuất, bình chọn | Có | Có | Có | Không |
| Chỉnh sửa lịch trình nháp | Có | Có | Có nếu bật cộng tác | Không |
| Xác nhận lịch trình | Theo chính sách nhóm | Theo quyền được cấp | Đồng thuận/bình chọn | Không |
| Đề xuất phương tiện/chặng di chuyển | Có | Có | Có | Không |
| Đề xuất đặt phòng | Có | Có | Có | Không |
| Xác nhận khoản chi của bản thân | Có | Có | Có | Không |
| Quản lý chi phí chung | Có | Có | Ghi nhận/sửa chi phí của mình theo quy tắc | Không |
| Xem thông tin khách lưu trú riêng tư | Chỉ khi được ủy quyền và cần thiết | Tương tự | Dữ liệu của bản thân | Không |
| Chuyển quyền sở hữu/xóa chuyến | Có, theo quy tắc | Không | Không | Không |

Việc một người có quyền quản lý chuyến đi không đồng nghĩa họ có quyền đọc dữ liệu khách lưu trú riêng tư, tự đặt phòng hoặc tự tạo nghĩa vụ tài chính cho thành viên khác.

<a id="3-quy-trinh"></a>

# 3. Quy trình hoạt động tổng thể

```mermaid
flowchart TD
    A[Khám phá hoặc chọn điểm đến] --> B[Tạo chuyến đi]
    B --> C[Mời và xác nhận thành viên]
    C --> D[Thu thập sở thích, ngân sách, ngày rảnh]
    D --> E[Gợi ý địa điểm]
    E --> F[Tạo lịch trình khả thi]
    F --> G[Thảo luận và bình chọn]
    G --> H{Kế hoạch được thống nhất?}
    H -->|Chưa| F
    H -->|Rồi| I[Xác nhận kế hoạch]
    I --> J[Chọn phương tiện, lưu chặng và đặt phòng]
    J --> K[Kiểm tra lại lịch trình theo chặng di chuyển và lưu trú]
    K --> L[Thực hiện chuyến đi]
    L --> M{Phát sinh thay đổi?}
    M -->|Có| N[Đề xuất phương án thay thế]
    N --> L
    M -->|Không| O[Tổng kết và chia chi phí]
    O --> P[Đánh giá, ảnh, lưu lịch trình]
```

Việc chọn phương tiện, tìm khách sạn và lập kế hoạch có thể diễn ra song song. Nhóm tự sắp xếp vé/xe bên ngoài nếu cần, nhập các chặng và thời gian đến/về, dự toán chi phí rồi bổ sung chi phí thực tế. Booking trong hệ thống chỉ áp dụng cho lưu trú.

## 3.1. Vòng đời chuyến đi

```mermaid
stateDiagram-v2
    [*] --> DRAFT
    DRAFT --> PLANNING
    DRAFT --> CANCELLED
    PLANNING --> CONFIRMED
    PLANNING --> CANCELLED
    CONFIRMED --> PLANNING: Cần lập lại kế hoạch
    CONFIRMED --> IN_PROGRESS
    CONFIRMED --> CANCELLED
    IN_PROGRESS --> COMPLETED
    IN_PROGRESS --> CANCELLED: Kết thúc sớm hoặc hủy phần còn lại
    COMPLETED --> ARCHIVED
    CANCELLED --> ARCHIVED
```

| Trạng thái | Ý nghĩa |
|---|---|
| DRAFT | Đang nhập thông tin ban đầu |
| PLANNING | Đang đề xuất, bình chọn, xây dựng lịch trình |
| CONFIRMED | Có phiên bản lịch trình được nhóm xác nhận |
| IN_PROGRESS | Chuyến đi đang diễn ra |
| COMPLETED | Chuyến đi đã kết thúc; có thể còn chi phí cần đối soát |
| CANCELLED | Chuyến đi hoặc phần hành trình còn lại bị hủy |
| ARCHIVED | Lưu trữ, hạn chế sửa nội dung nghiệp vụ |

Trạng thái chuyến đi độc lập với trạng thái booking, thanh toán và đối soát. Hủy chuyến chỉ tạo yêu cầu kiểm tra các booking liên quan; không có nghĩa nhà cung cấp đã chấp nhận hủy hoặc hoàn tiền.

<a id="4-chuc-nang"></a>

# 4. Phạm vi và đặc tả chức năng

Mỗi nhóm chức năng có mã FR để dùng khi tạo backlog, test case và giao nhiệm vụ cho Codex. Phạm vi phân kỳ được xác định ở Mục 14.

## 4.1. FR-01 — Tài khoản và hồ sơ du lịch (Identity & Travel Profile)

- Đăng ký, đăng nhập, xác minh email, quên/đổi mật khẩu, đăng xuất và quản lý phiên.
- Tùy chọn đăng nhập qua nhà cung cấp danh tính (OAuth/OIDC) ở giai đoạn sau.
- Hồ sơ cá nhân gồm tên hiển thị, avatar, ngôn ngữ, đơn vị tiền tệ, múi giờ.
- Hồ sơ sở thích du lịch: thiên nhiên, văn hóa, ẩm thực, cà phê, mua sắm, giải trí, mạo hiểm, nghỉ dưỡng.
- Phong cách du lịch: tiết kiệm, cân bằng, cao cấp; nhịp độ chậm, vừa phải hoặc nhiều hoạt động.
- Yêu cầu riêng: món ăn cần tránh, nhu cầu tiếp cận, thời gian nghỉ, loại phương tiện thích hợp.
- Danh sách địa điểm yêu thích, chuyến đi trước đây, lịch trình lưu mẫu.
- Quyền kiểm soát những thông tin hồ sơ nào được chia sẻ với nhóm.
- Xuất/xóa dữ liệu theo quy trình được thiết kế và chính sách lưu giữ dữ liệu.

## 4.2. FR-02 — Khám phá điểm đến (Destination Discovery)

Danh mục điểm đến có cấu trúc quốc gia → tỉnh/thành → khu vực du lịch. Một điểm đến có thể chứa nhiều địa điểm và hoạt động; cần tránh phụ thuộc cứng vào duy nhất một cấp hành chính.

Trang khám phá cho phép tìm theo địa danh, loại hình trải nghiệm, mức chi phí ước tính, thời gian, khoảng cách, đánh giá, nhu cầu tiếp cận và phong cách du lịch. Có chế độ danh sách và bản đồ.

Ví dụ, khi chọn Đà Lạt, hệ thống hiển thị các tab:

| Danh mục | Nội dung |
|---|---|
| Tham quan | Hồ, vườn hoa, thác nước, công trình, bảo tàng |
| Ăn uống | Món địa phương, nhà hàng, quán ăn, tiệm bánh |
| Cà phê | Quán ngắm cảnh, quán có không gian làm việc, quán check-in |
| Vui chơi | Công viên, hoạt động giải trí, trải nghiệm thiên nhiên |
| Mua sắm | Chợ, đặc sản, quà lưu niệm |
| Nghỉ dưỡng | Khách sạn, resort, homestay, villa |
| Sự kiện | Hoạt động theo ngày, nếu có dữ liệu hợp lệ |
| Di chuyển | Sân bay, bến xe, điểm giao thông và dịch vụ đưa đón |

Thông tin chi tiết mỗi địa điểm gồm tên, mô tả, ảnh, địa chỉ, tọa độ, phân loại, tags, giá tham khảo, thời lượng tham quan, giờ hoạt động theo ngày, ngày đóng cửa, tiện ích, đánh giá và thông tin nguồn. Dữ liệu chưa xác minh phải có nhãn; không hiển thị giá tham khảo như giá đã xác nhận.

Cho phép thêm địa điểm vào wishlist, đề xuất cho chuyến đi, so sánh, lưu yêu thích, xem địa điểm lân cận, đánh giá và báo cáo thông tin sai.

## 4.3. FR-03 — Tạo và quản lý chuyến đi (Trip Management)

- Tạo chuyến đi cá nhân/nhóm: tên, điểm xuất phát, một hoặc nhiều điểm đến, ngày đi/về, timezone, ngân sách, tiền tệ cơ sở, mục đích và ảnh bìa.
- Cho phép chưa biết ngày/khu vực chính xác, sau đó thống nhất thông qua bình chọn.
- Quản lý vòng đời; nhân bản lịch trình cũ thành một chuyến mới.
- Quản lý danh sách chuyến sắp tới, đang diễn ra, đã kết thúc và bản nháp.
- Thiết lập quy tắc nhóm: ai được chỉnh sửa, ai được duyệt, ngưỡng đồng thuận, hạn nộp ý kiến.
- Trip Workspace gồm tổng quan, thành viên, đề xuất, lịch trình, bản đồ, bình chọn, di chuyển, lưu trú, chi phí, công việc, thảo luận và ảnh.
- Chia sẻ lịch trình chỉ đọc, tùy chọn ẩn chi phí và thông tin riêng tư.
- Xuất PDF/Markdown hoặc lịch .ics ở giai đoạn mở rộng.

## 4.4. FR-04 — Thành viên và cộng tác nhóm (Group Collaboration)

- Mời bằng email, username hoặc token mời có hạn; chấp nhận, từ chối, thu hồi lời mời.
- Quản lý roles theo chuyến đi, chuyển quyền chủ sở hữu, rời nhóm.
- Mỗi thành viên đưa ra lịch rảnh, ngân sách cá nhân, sở thích và điều kiện bắt buộc.
- Thêm đề xuất địa điểm/hoạt động, ghi lý do, gợi ý khung giờ và chi phí.
- Bình luận, mention, phản hồi, ghi nhận đồng ý/không đồng ý.
- Chỉnh sửa lịch trình đồng thời, thông báo thay đổi và giải quyết xung đột phiên bản.
- Activity feed ghi lại ai đã thay đổi gì và khi nào.
- Checklist công việc: người phụ trách, hạn, ưu tiên, trạng thái, tài liệu.
- Group chat tùy chọn ở giai đoạn sau; bình luận theo đối tượng đủ cho MVP.
- Chia nhóm nhỏ cho hoạt động tùy chọn; mỗi người có lịch trình cá nhân chồng lên lịch trình chung.

## 4.5. FR-05 — Bình chọn và ra quyết định (Voting & Decision)

Mỗi poll có loại câu hỏi, danh sách phương án, tập thành viên đủ điều kiện, thời điểm mở/đóng, chính sách kết quả và trạng thái.

- Bình chọn điểm đến, ngày đi, phương tiện, chặng di chuyển, khách sạn, địa điểm ăn uống, hoạt động và ngân sách.
- Chọn một, nhiều lựa chọn, đồng ý/từ chối hoặc xếp hạng ưu tiên (mở rộng).
- Hỗ trợ ẩn danh ở giai đoạn nâng cao, tránh lộ danh tính qua API hoặc nhật ký thông thường.
- Hiển thị số phiếu, tỷ lệ tham gia, số người chưa bỏ phiếu và kết quả hòa.
- Sau khi đóng, tạo Decision ghi rõ phương án được chọn, chính sách áp dụng, người xác nhận và phiên bản lịch trình liên quan.
- Kết quả bình chọn không tự tạo booking hay nghĩa vụ thanh toán.

Ví dụ: nhóm 4 người muốn chọn khách sạn. Hai khách sạn có mức giá khác nhau, điều kiện hủy khác nhau. Người dùng có thể xem chi phí mỗi người, đánh dấu yêu cầu bắt buộc, bỏ phiếu, xác nhận lựa chọn rồi mới chuyển sang bước kiểm tra giá/đặt phòng.

## 4.6. FR-06 — Đề xuất thông minh (Smart Recommendation)

- Đề xuất điểm đến chưa biết hoặc đề xuất địa điểm trong khu vực đã chọn.
- Xếp hạng theo sở thích, ngân sách, thời gian, khoảng cách, chất lượng dữ liệu, nhu cầu nhóm.
- Tính độ phù hợp cho nhóm và giảm tình trạng một thành viên liên tục không được đáp ứng.
- Lọc điều kiện bắt buộc trước khi chấm điểm.

Mỗi đề xuất có lý do, ví dụ: “Phù hợp sở thích thiên nhiên của 3/4 thành viên; gần hoạt động buổi sáng; nằm trong ngân sách dự kiến”. Người dùng có thể đánh dấu không quan tâm, lưu, thêm vào danh sách hoặc yêu cầu gợi ý tương tự. Giải thích chi tiết thuật toán tại Mục 5.

## 4.7. FR-07 — Smart Itinerary Planner

- Lập lịch trình thủ công hoặc tự động theo yêu cầu.
- Timeline theo ngày và bản đồ liên kết với các hoạt động.
- Kéo thả, sắp xếp thứ tự, tạo khoảng trống, điền hoạt động tự do.
- Mỗi hoạt động có địa điểm, thời gian bắt đầu/kết thúc, thời lượng, chi phí ước tính, người tham gia, trạng thái, ghi chú và booking lưu trú hoặc chặng di chuyển liên quan (nếu có).
- Kiểm tra xung đột, giờ mở cửa, thời gian di chuyển, nghỉ ngơi và ngân sách.
- Khóa hoạt động cố định (ví dụ giờ khởi hành tự nhập đã chốt hoặc check-in khách sạn).
- Tách lịch trình thành các nhóm nhỏ và xem lịch riêng.
- Đề xuất nhiều phương án: tiết kiệm, cân bằng, trải nghiệm tối đa; giải thích trade-off.
- Lưu phiên bản nháp; xác nhận phiên bản đã thống nhất; phục hồi nội dung cũ thành bản nháp mới.
- Gợi ý thay đổi khi thời tiết, giá, giờ hoạt động hoặc booking bị thay đổi.
- Chỉ áp dụng phiên bản mới sau khi có quyền xác nhận đúng chính sách chuyến đi.

## 4.8. FR-08 — Bản đồ, tuyến đường và di chuyển

- Đánh dấu các địa điểm đã lưu, điểm đề xuất, sân bay, khách sạn và hoạt động theo ngày.
- Tính khoảng cách/thời gian di chuyển theo phương tiện được hỗ trợ bằng nguồn tuyến đường hợp lệ.
- Cho phép đi bộ, ô tô, xe máy hoặc phương tiện công cộng nếu nguồn dữ liệu hỗ trợ; không coi các phương thức này tương đương.
- Tìm địa điểm gần một điểm tham quan hoặc gần tuyến đường hiện tại.
- Gom các địa điểm theo cụm địa lý, tránh lịch trình đi tới đi lui không cần thiết.
- Hiển thị cảnh báo nếu thời gian thực tế có thể thay đổi.
- Lưu đường dẫn chỉ đường và tọa độ cần thiết theo điều khoản của nguồn dữ liệu.
- Nếu nguồn tuyến đường lỗi, hiển thị thời gian chưa xác minh hoặc ước tính có nhãn; không giả định khoảng cách đường chim bay là thời gian di chuyển thật.
- Chia sẻ vị trí trực tiếp chỉ là tính năng tùy chọn, bật có thời hạn theo đồng thuận; không theo dõi mặc định.

## 4.9. FR-09 — Lập kế hoạch phương tiện và ghi nhận chi phí di chuyển (Transportation Planning & Expense Management)

### Mục tiêu và phạm vi

Không cung cấp chức năng tìm offer/đặt vé, giữ chỗ, thanh toán, đổi/hủy hoặc hoàn vé phương tiện. Nhóm tự lựa chọn và sắp xếp phương tiện bên ngoài nền tảng. Hệ thống quản lý cách di chuyển, từng chặng, thời gian, những người sử dụng và chi phí do thành viên tự nhập, nhằm xây dựng lịch trình khả thi và tổng kết đầy đủ chi phí chuyến đi.

### Các loại phương tiện

- Máy bay: người dùng tự đặt bên ngoài nếu cần, chỉ nhập tuyến, thời gian và tiền đã chi.
- Xe khách, xe buýt, tàu hỏa, tàu thủy.
- Ô tô hoặc xe máy cá nhân; ô tô/xe máy thuê bên ngoài.
- Taxi, xe công nghệ, xe đưa đón tự sắp xếp.
- Đi bộ, xe đạp hoặc phương tiện khác.

Không bắt buộc toàn bộ chuyến đi dùng một phương tiện. Có thể chọn phương tiện chính để khởi tạo kế hoạch, sau đó chỉ định riêng cho từng chặng (chiều đi, di chuyển nội vùng, chuyển điểm đến, chiều về) và từng nhóm nhỏ.

### Thông tin chặng di chuyển (Transportation Segment)

| Trường | Nội dung |
|---|---|
| Tên chặng | Ví dụ: Chiều đi, từ khách sạn đến khu tham quan, chiều về |
| Điểm đi / điểm đến | Place hoặc địa chỉ do thành viên nhập; tọa độ khi có |
| Phương tiện | FLIGHT, COACH, BUS, TRAIN, CAR, MOTORBIKE, TAXI, BOAT, BICYCLE, WALK, OTHER |
| Thời gian | Ngày/giờ đi, đến; timezone; dự kiến hoặc thời gian thực tế nếu đã cập nhật |
| Người tham gia | Danh sách thành viên sử dụng phương tiện; có thể chia nhóm |
| Ngân sách dự kiến | Số tiền và loại tiền, có thể chưa có dự toán |
| Chi phí thực tế | Tổng hợp từ các khoản chi đã xác nhận do thành viên nhập, không lưu trùng sổ chi phí |
| Người trả tiền | Một hoặc nhiều người theo bản ghi chi phí |
| Cách chia | Chia đều, số tiền cố định, tỷ lệ theo các thành viên đồng ý chịu chi |
| Trạng thái | PLANNED, CONFIRMED (nhóm chốt), COMPLETED, CANCELLED; không phải trạng thái đặt vé |
| Ghi chú / chứng từ | Ghi chú giờ tập trung, hành lý, ảnh hóa đơn hoặc chứng từ tùy chọn |

Với xe cá nhân hoặc xe thuê, người dùng có thể ghi nhiều khoản: tiền thuê, xăng, phí cầu đường, phí đỗ xe. Một khoản phí có thể gắn với một chặng hay toàn chuyến (ví dụ thuê xe ba ngày); không bắt buộc phân bổ giả vào từng chặng. Phương tiện đi bộ hoặc được miễn phí có thể có chi phí 0; chưa nhập chi phí phải hiển thị "Chưa ghi nhận", không tự coi là 0.

### Quy trình vận hành

1. Tạo chuyến đi, thêm một hoặc nhiều chặng di chuyển.
2. Chọn phương tiện, người tham gia, giờ xuất phát/đến và dự toán tùy chọn. Nếu chưa quyết định, đưa phương án vào bảng đề xuất hoặc bình chọn.
3. Nhóm chốt phương án; thêm chặng vào timeline. Chặng có giờ đã chốt có thể khóa để planner giữ nguyên.
4. Thành viên tự mua vé, thuê xe hoặc sử dụng xe cá nhân bên ngoài nền tảng; không có giao dịch đặt phương tiện tại TripTogether.
5. Người thanh toán nhập số tiền thực tế, loại chi phí, tiền tệ, tập người chịu chi, cách chia và chứng từ nếu có.
6. Backend kiểm tra membership, quyền, số tiền, tổng phân bổ, idempotency và xác nhận cần thiết. Ghi một Expense có category TRANSPORT và liên kết chặng/nhóm chi phí; Finance là nguồn duy nhất của số thực chi.
7. Dashboard tự tính tổng chi phí phương tiện toàn chuyến, số chi của từng thành viên, chênh lệch dự toán/thực tế và công nợ.
8. Khi đổi phương tiện hoặc giờ đi/đến, kiểm tra lại lịch trình của những thành viên liên quan. Thay đổi kế hoạch không âm thầm xóa khoản chi đã phát sinh; điều chỉnh/hoàn tiền thực tế do người dùng ghi nhận nếu có.
9. Khi hoàn thành chuyến, cộng chi phí di chuyển với lưu trú, ăn uống, tham quan, vui chơi và các khoản khác để tổng kết và đối soát.

### Ví dụ minh họa: nhóm 4 người đi Đà Lạt

| Khoản chi | Phương tiện | Chi phí thực tế (VND) |
|---|---|---:|
| Chiều đi | Xe khách | 1.200.000 |
| Thuê xe tại điểm đến | Xe máy | 900.000 |
| Xăng | Xe máy | 200.000 |
| Đi lại bổ sung | Taxi | 250.000 |
| Chiều về | Xe khách | 1.200.000 |
| **Tổng** | | **3.750.000** |

Nếu bốn người đồng ý chia đều mọi khoản, mỗi người chịu 937.500 VND. Nếu hai người tự đi taxi và tự chịu khoản 250.000 VND, khoản đó chỉ chia cho hai người. Dữ liệu hoàn toàn giả lập, không phải giá thị trường.

### Liên kết lịch trình, ngân sách và nhóm

- Chặng do người dùng nhập hoặc thời gian di chuyển từ RouteProvider (nếu được hỗ trợ), không lấy ETA chưa kiểm chứng làm dữ liệu chắc chắn.
- Planner kiểm tra thời gian có đủ cho chặng, điểm bắt đầu/kết thúc và các hoạt động tiếp theo; xác định xung đột riêng cho từng thành viên.
- Các chi phí dự toán chỉ tham gia forecast, thực chi chỉ tổng hợp Expense đã xác nhận; không cộng dự toán và thực chi cho cùng khoản.
- Lưu một chặng không tự tạo nghĩa vụ thanh toán. Bình chọn phương tiện không tự xác nhận khoản chi.
- Chi phí cá nhân/chung, chia nhóm và điều chỉnh phải sử dụng quy tắc tài chính của FR-13/14.

## 4.10. FR-10 — Tìm kiếm và đặt phòng khách sạn

- Tìm theo điểm đến, ngày check-in/check-out, số người lớn/trẻ em, số phòng.
- Lọc loại lưu trú, khu vực, giá, tiện nghi, chính sách hủy, bữa sáng, nhu cầu tiếp cận.
- So sánh khách sạn trên bản đồ và khoảng cách đến các cụm hoạt động.
- Hiển thị loại phòng, sức chứa, giường, giá trọn kỳ lưu trú, thuế/phí và điều kiện nếu nguồn cung cấp.
- Cho phép nhóm chọn chung một khách sạn hoặc đặt nhiều khách sạn.
- Room allocation: chia người vào phòng theo sức chứa, loại giường và mong muốn riêng tư.
- Lưu các phương án, bình chọn, kiểm tra lại inventory và giá trước khi đặt.
- Tạo booking, nhận xác nhận, lưu mã đặt phòng, giờ check-in/out và chính sách hủy.
- Thêm hoạt động check-in/out vào lịch trình và đánh dấu booking cố định.
- Hỗ trợ nhập đặt phòng bên ngoài, đính kèm xác nhận, đánh dấu nguồn thủ công.

Ví dụ: nhóm bốn người có thể so sánh hai phòng đôi và một phòng gia đình; hệ thống kiểm tra sức chứa và tổng giá, đồng thời hiển thị cách chia tiền từng phương án. Giá chỉ là ước tính cho đến khi được xác nhận.

## 4.11. FR-11 — Ghi nhận hoạt động và chi phí du lịch tự túc

Đã loại bỏ tính năng đặt dịch vụ du lịch: không đặt tour, vé tham quan, trải nghiệm, thuê phương tiện, xe đưa đón, vé xe hoặc đăng ký nhà hàng trực tuyến qua hệ thống. Không xây dựng inventory, offer, checkout, voucher, hủy hay hoàn tiền trực tiếp cho các loại dịch vụ này.

- Giữ Discovery, Recommendation và Itinerary để người dùng khám phá địa điểm ăn uống, cà phê, tham quan, vui chơi và hoạt động.
- Thêm hoạt động vào lịch trình, ghi người tham gia, giờ, chi phí dự kiến; đánh dấu hoạt động đã chốt nếu tự sắp xếp bên ngoài.
- Sau khi sử dụng, ghi chi phí thực tế do người dùng nhập (vé mua tại chỗ, ăn uống, trải nghiệm, thuê đồ, mua sắm...), chứng từ nếu có, người trả và người chịu chi.
- Chi phí được lưu trong Finance thông qua Expense, liên kết hoạt động nếu cần; không tạo booking hoặc trạng thái giao dịch giả.
- Nếu có khoản được hoàn bên ngoài, người dùng ghi điều chỉnh thực tế theo quy tắc đối soát. Nền tảng không đứng ra hoàn tiền.

Ví dụ: A trả 600.000 VND tiền vé vào khu vui chơi cho A, B, C; D không tham gia. Sau xác nhận chi phí chia đều, mỗi người trong A/B/C chịu 200.000 VND, D không chịu chi phí đó. Hệ thống chỉ ghi nhận khoản chi, không bán vé.

## 4.12. FR-12 — Quản lý đặt phòng, thanh toán và hủy lưu trú

- Tổng hợp booking lưu trú của một chuyến đi, cả đặt phòng qua hệ thống và nhập tay/redirect. Không có booking phương tiện hoặc dịch vụ du lịch khác.
- Theo dõi ai là người đặt, ai lưu trú, ai trả, số tiền, đối tác và trạng thái.
- Lưu xác nhận đặt phòng, hóa đơn và chính sách tại thời điểm booking qua snapshot.
- Đánh dấu khác biệt giữa trạng thái đặt phòng, thanh toán và hoàn tiền.
- Xác nhận khoản chi trước thao tác có tác động tài chính.
- Theo dõi hạn offer và lịch thanh toán còn lại.
- Xử lý timeout, giao dịch trùng, thanh toán thành công nhưng booking chờ xác nhận.
- Yêu cầu hủy theo chính sách; hiển thị phí ước tính và trạng thái phản hồi.
- Cho phép hoàn một phần theo kết quả từ nhà cung cấp; không báo đã hoàn khi chỉ gửi yêu cầu.
- Liên kết booking hoàn/từ chối với ngân sách và lịch trình.

### Ba mô hình tích hợp thực tế

| Mô hình | Cách hoạt động | Phạm vi |
|---|---|---|
| Mock/Sandbox | Dữ liệu giả lập, luồng đặt/hủy/hoàn tiền thử nghiệm | Khuyến nghị triển khai ban đầu |
| Referral/Deep link | Tìm kiếm hoặc hiển thị dữ liệu được phép, chuyển người dùng sang đơn vị đặt phòng | Khi có nguồn hợp lệ; không tự nhận đã booking thành công |
| Direct API Booking | Đặt/hủy/đổi phòng thông qua API đối tác, đồng bộ trạng thái | Chỉ khi có quyền truy cập, hợp đồng và quy trình vận hành |

Ba mô hình đi qua cùng các cổng tích hợp (ports) để có thể đổi adapter. Không giả định API công khai nào chắc chắn có quyền đặt phòng hoặc cấp dữ liệu miễn phí. Thông tin tính năng, giấy phép, giới hạn lưu dữ liệu và điều khoản của từng nhà cung cấp cần được kiểm tra trước khi tích hợp thực tế.

### Vòng đời booking

```mermaid
stateDiagram-v2
    [*] --> DRAFT
    DRAFT --> PRICE_CHECKED
    PRICE_CHECKED --> EXPIRED
    PRICE_CHECKED --> PENDING_CONFIRMATION
    PENDING_CONFIRMATION --> CONFIRMED
    PENDING_CONFIRMATION --> FAILED
    PENDING_CONFIRMATION --> UNKNOWN
    UNKNOWN --> CONFIRMED: Reconciliation
    UNKNOWN --> FAILED: Reconciliation
    CONFIRMED --> CANCELLATION_REQUESTED
    CANCELLATION_REQUESTED --> CANCELLED
    CANCELLATION_REQUESTED --> CONFIRMED: Yêu cầu bị từ chối
    CONFIRMED --> COMPLETED
```

Booking có thể cần trạng thái PARTIALLY_CONFIRMED/PARTIALLY_CANCELLED cho nhiều khách lưu trú hoặc phòng. Với MVP, tạo đơn nhỏ độc lập nếu provider không hỗ trợ giao dịch chung. Payment có vòng đời riêng: NOT_REQUIRED, PENDING, AUTHORIZED, CAPTURED, FAILED, REFUND_PENDING, PARTIALLY_REFUNDED, REFUNDED; không suy ra booking CONFIRMED chỉ từ trạng thái CAPTURED.

## 4.13. FR-13 — Ngân sách (Budget Management)

- Tạo ngân sách tổng và ngân sách tối đa mỗi người.
- Phân bổ hạn mức theo nhóm: đi lại, lưu trú, ăn uống, vui chơi, mua sắm, dự phòng.
- Hiển thị dự báo mỗi ngày, mỗi người và từng hoạt động.
- Tách số dự kiến, số cam kết (booking chưa chi hết), số đã chi và số được hoàn.
- Cảnh báo khoản vượt dự toán; ngân sách cứng cần duyệt lại trước cam kết mới. Khoản thực chi đã phát sinh bên ngoài vẫn được ghi nhận trung thực sau xác minh/xác nhận phân bổ, kể cả vượt dự toán; hiện cảnh báo chứ không làm mất chi phí.
- Cho phép nhiều tiền tệ, lưu tỷ giá và thời điểm áp dụng; tỷ giá ước tính có nhãn.
- Tự động nối chi phí đã xác nhận từ booking lưu trú. Chi phí di chuyển và hoạt động do thành viên tự nhập một lần qua Finance. Kiểm soát nhập trùng; tổng thực chi = thực chi lưu trú + di chuyển + ăn uống + tham quan/vui chơi + các danh mục khác, đã trừ điều chỉnh/hoàn tiền hợp lệ.
- So sánh kế hoạch với số thực tế sau chuyến đi.

Ví dụ minh họa: chuyến đi nhóm 4 người, 16.000.000 VND. Giả định các khoản sau, không phải dự báo giá thị trường Đà Lạt.

| Danh mục | Dự toán |
|---|---:|
| Di chuyển | 4.800.000 |
| Lưu trú | 3.600.000 |
| Ăn uống | 3.000.000 |
| Tham quan và giải trí | 2.200.000 |
| Mua sắm | 800.000 |
| Dự phòng | 1.600.000 |
| Tổng | 16.000.000 |

## 4.14. FR-14 — Chia chi phí và đối soát (Expense Splitting)

Mỗi khoản chi có số tiền, loại tiền, người trả, tập thành viên hưởng lợi, cách chia, chứng từ và liên kết booking lưu trú, chặng di chuyển hoặc hoạt động (nếu có).

- Chia đều.
- Chia theo số tiền cố định.
- Chia theo tỷ lệ phần trăm.
- Chia theo trọng số hoặc số lượng sử dụng.
- Không bắt buộc tất cả thành viên chịu tất cả khoản chi.
- Hỗ trợ nhiều người trả cho cùng một khoản chi (giai đoạn sau).
- Tính số dư ròng: số tiền đã trả thay trừ phần nghĩa vụ của chính mình.
- Gợi ý giao dịch hoàn trả giữa người nợ và người được nhận.
- Người dùng ghi nhận đã chuyển tiền, bên nhận xác nhận; không mặc định hệ thống chuyển tiền thật.
- Điều chỉnh, hủy hoặc hoàn tiền qua bản ghi điều chỉnh thay vì âm thầm sửa lịch sử đã chốt.

### Ví dụ chia tiền

Bốn người A, B, C, D chia đều 4.000.000 VND. A trả 3.000.000, B trả 1.000.000, C và D chưa trả.

| Người | Đã trả | Phần phải chịu | Số dư |
|---|---:|---:|---:|
| A | 3.000.000 | 1.000.000 | +2.000.000 |
| B | 1.000.000 | 1.000.000 | 0 |
| C | 0 | 1.000.000 | -1.000.000 |
| D | 0 | 1.000.000 | -1.000.000 |

Hệ thống đề xuất C trả A 1.000.000 và D trả A 1.000.000. Tổng số dư luôn bằng 0 theo đồng tiền đối soát, sau khi xử lý làm tròn nhất quán.

## 4.15. FR-15 — Trợ lý du lịch thông minh (AI Assistant)

Người dùng có thể yêu cầu bằng ngôn ngữ tự nhiên, ví dụ:

- “Lập chuyến đi Đà Lạt bốn ngày cho bốn người, ưu tiên thiên nhiên và quán ăn.”
- “Thay hoạt động ngoài trời chiều mai bằng hoạt động trong nhà.”
- “Tìm lựa chọn tiết kiệm hơn nhưng giữ nguyên giờ khởi hành đã chốt.”
- “Tại sao lịch trình mới lại bỏ địa điểm này?”
- “Tóm tắt những lựa chọn nhóm đang chưa thống nhất.”

LLM (mô hình ngôn ngữ lớn) nếu tích hợp chỉ hỗ trợ phân tích yêu cầu, giải thích, tóm tắt và gọi các chức năng được cấp quyền. Dữ liệu địa điểm, báo giá, giờ hoạt động và kiểm tra ràng buộc phải đến từ nguồn đã xác định hoặc thuật toán kiểm chứng, không phải do AI tự bịa. Đề xuất AI là bản nháp và không trực tiếp thực hiện booking, thay đổi giao dịch hoặc áp dụng kế hoạch khi chưa có xác nhận. Người dùng có thể sử dụng đầy đủ chức năng lập kế hoạch ngay cả khi không có AI.

## 4.16. FR-16 — Chế độ đang đi du lịch (Travel Mode)

- Màn hình ưu tiên hoạt động hiện tại và hoạt động tiếp theo.
- Xem giờ khởi hành, bản đồ, ghi chú, thông tin đặt phòng và mã xác nhận lưu trú được phép hiển thị.
- Check-in hoạt động thủ công, đánh dấu bỏ qua/dời lịch.
- Nhắc thời gian đến sân bay/nhận phòng/tập trung nhóm.
- Ghi nhanh chi phí kèm ảnh hóa đơn.
- Gợi ý địa điểm ăn uống hoặc hoạt động gần điểm đến khi có dữ liệu đáng tin cậy.
- Hỗ trợ chế độ đọc offline đối với lịch trình đã lưu và thông tin cho phép lưu; đồng bộ khi có mạng.
- Phát hiện sự cố hoặc thay đổi; đề xuất lịch trình thay thế để nhóm duyệt.

## 4.17. FR-17 — Thông báo

- Lời mời, lời nhắc bình chọn, nhiệm vụ đến hạn.
- Thay đổi lịch trình đã xác nhận.
- Giá offer hết hạn hoặc thay đổi (nếu hỗ trợ theo dõi).
- Booking được xác nhận, hủy, lỗi hoặc cần bổ sung thông tin.
- Cảnh báo chi phí vượt dự kiến; yêu cầu xác nhận đối soát.
- Nhắc khởi hành và check-in.
- Trung tâm thông báo in-app, email, web push tùy giai đoạn.
- Cho phép chọn loại thông báo, tránh gửi lặp; không đưa thông tin khách lưu trú nhạy cảm vào nội dung thông báo.

## 4.18. FR-18 — Đánh giá, cộng đồng và kỷ niệm

- Album ảnh chung, nhật ký theo ngày, bình luận.
- Review địa điểm, đánh giá trải nghiệm, báo cáo nội dung sai.
- Chia sẻ lịch trình công khai dưới dạng mẫu đã ẩn dữ liệu nhạy cảm.
- Nhân bản lịch trình mẫu thành chuyến mới: giữ cấu trúc, không sao chép booking, khoản thực chi hoặc số dư của chuyến cũ; dự toán cần tính lại.
- Báo cáo số chuyến, địa điểm đã đến, tổng chi, danh mục yêu thích.
- Bộ sưu tập địa điểm đã khám phá, huy hiệu tùy chọn; không dùng trò chơi hóa làm thay đổi độ tin cậy của đánh giá.

## 4.19. FR-19 — Quản trị hệ thống

- Quản lý người dùng, quyền, báo cáo vi phạm.
- Quản lý destination, place, taxonomy, tags, dữ liệu nguồn, ảnh và thông tin cập nhật.
- Kiểm duyệt địa điểm do người dùng đóng góp, review và lịch trình công khai.
- Quản lý adapter, cấu hình giới hạn gọi API, health check và lịch đồng bộ.
- Theo dõi booking bất thường, webhook lỗi, yêu cầu đối soát; không tự sửa trạng thái ngoài quy trình.
- Dashboard vận hành, audit và báo cáo lỗi; không hiển thị dữ liệu hành khách không cần thiết.
- Quản lý cơ sở lưu trú, đối tác lưu trú và danh mục phòng nếu mở rộng.

<a id="5-thuat-toan"></a>

# 5. Hệ thống đề xuất và lịch trình thông minh

## 5.1. Recommendation Pipeline

```mermaid
flowchart LR
    A[Hồ sơ cá nhân và nhóm] --> C[Tạo tập ứng viên]
    B[Điểm đến, địa điểm, dữ liệu nguồn] --> C
    C --> D[Lọc điều kiện bắt buộc]
    D --> E[Chấm điểm cho từng thành viên]
    E --> F[Tổng hợp điểm nhóm và độ đa dạng]
    F --> G[Xếp hạng, giải thích]
    G --> H[Người dùng lưu, từ chối, phản hồi]
    H --> A
```

Đề xuất địa điểm và xây dựng lịch trình là hai nhiệm vụ khác nhau. Recommendation trả lời “nên đến đâu”; Planner trả lời “đến khi nào, theo thứ tự nào và có khả thi không”. Một địa điểm điểm số cao vẫn có thể không được xếp vào lịch trình vì thiếu thời gian.

### Giai đoạn 1: lọc ứng viên

- Địa điểm thuộc vùng tìm kiếm phù hợp.
- Trạng thái hoạt động và thông tin nguồn có chất lượng đủ dùng.
- Không thuộc danh mục người dùng loại trừ.
- Đáp ứng nhu cầu bắt buộc đã khai báo, chẳng hạn tiếp cận hoặc yêu cầu ăn uống. Nếu thông tin chưa xác minh, không tự coi là đáp ứng.
- Phù hợp giới hạn chi phí cứng nếu đã biết đủ chi phí; trường hợp chưa biết cần cảnh báo và xác nhận.

### Giai đoạn 2: chấm điểm

Chuẩn hóa các biến thành [0, 1]. Công thức gợi ý cho phiên bản đầu:

`score = 0.35 * preference + 0.20 * budgetFit + 0.15 * distanceFit + 0.15 * quality + 0.15 * groupFit`

Trong đó:

- preference: mức độ trùng khớp giữa tags của địa điểm với hồ sơ người dùng.
- budgetFit: phù hợp khoản ngân sách còn lại.
- distanceFit: độ thuận tiện dựa trên địa điểm đã định hoặc tuyến đường dự kiến.
- quality: đánh giá có xét số lượng/lịch sử, độ tin cậy nguồn và độ mới dữ liệu; tránh ưu tiên tuyệt đối địa điểm có ít đánh giá.
- groupFit: mức độ phù hợp với tập thành viên có liên quan.

Không sử dụng giá giả, hoặc quy đổi đánh giá bên ngoài thành chất lượng thật khi chưa xác định thang đo. Những biến không có dữ liệu có thể áp dụng giá trị trung tính đã công bố hoặc loại bỏ ứng viên tùy ràng buộc; không biến giá trị thiếu thành đánh giá tốt.

### Giai đoạn 3: công bằng trong nhóm

Tính utility(u, p) cho từng thành viên u tại địa điểm p. Có thể dùng score nhóm gồm trung bình utility và utility nhỏ nhất:

`groupFit = 0.7 * average(utility) + 0.3 * minimum(utility)`

Đây là giả thiết thiết kế để giảm tình trạng người có sở thích thiểu số bị bỏ qua. Trong lịch trình nhiều ngày, có thể phân phối hoạt động ưu tiên theo từng thành viên, đa dạng danh mục và cung cấp lựa chọn tách nhóm. Không công bố sở thích riêng tư hoặc giải thích dựa trên dữ liệu nhạy cảm nếu chưa được chia sẻ.

### Giai đoạn 4: cá nhân hóa nâng cao

- Content-based filtering: so sánh tags, khoảng giá, thời lượng và yêu cầu người dùng.
- Collaborative filtering: đề xuất từ hành vi của người có sở thích tương đồng, chỉ khi đủ dữ liệu và có cơ sở cho phép sử dụng.
- Context-aware: thời gian, thời tiết, nguồn cung, vị trí.
- Hybrid: kết hợp các phương pháp và đánh giá ngoại tuyến.
- Cold start: dựa vào sở thích khai báo, danh mục và địa điểm phổ biến có bằng chứng, thay vì cố dự đoán từ dữ liệu chưa có.

### Ví dụ

Nhóm thích thiên nhiên, ẩm thực, cà phê, check-in. Các loại địa điểm dưới đây là dữ liệu giả lập.

| Ứng viên | Phù hợp nhóm | Gần lịch trình | Trong ngân sách | Kết quả |
|---|---:|---|---|---|
| Quán cà phê ngắm cảnh | 94/100 | Có | Có | Đề xuất cao |
| Khu du lịch sinh thái | 87/100 | Có | Có | Đề xuất |
| Chợ đêm | 80/100 | Có | Có | Đề xuất |
| Hoạt động trekking dài | 65/100 | Xa | Có | Có thể đi nhóm nhỏ |
| Địa điểm đóng cửa đúng ngày | 95/100 | Có | Có | Loại do điều kiện bắt buộc |

## 5.2. Itinerary Optimization

### Dữ liệu đầu vào

- Khoảng thời gian chuyến đi, timezone từng địa điểm.
- Điểm bắt đầu/kết thúc mỗi ngày (khách sạn, sân bay, ga/bến xe).
- Danh sách địa điểm, thời lượng và cửa sổ thời gian khả dụng.
- Ma trận thời gian/khoảng cách theo phương tiện.
- Chi phí ước tính từng người và nhóm.
- Điểm ưu tiên, tập thành viên tham gia mỗi hoạt động.
- Hoạt động bắt buộc, chặng di chuyển đã chốt, đặt phòng cố định, thời gian nghỉ/ăn uống.
- Ngân sách cứng hoặc mềm; mức linh hoạt và hành trình không được thay đổi.

### Mục tiêu

Tối đa hóa tổng mức độ phù hợp và độ bao phủ sở thích nhóm, đồng thời giảm thời gian di chuyển, các khoảng trống không mong muốn, chi phí vượt dự kiến và sự bất công giữa thành viên.

Hard constraints là điều kiện không được vi phạm: hoạt động cố định không bị thay đổi, không trùng giờ đối với cùng thành viên, đủ thời gian di chuyển, không vi phạm ngân sách cứng đã xác minh. Soft constraints là điều kiện ưu tiên: đừng thức dậy quá sớm, tránh lịch dày, giảm tổng quãng đường, ưu tiên quán cà phê có cảnh đẹp.

### Bản MVP có thể triển khai

1. Lấy các địa điểm đã chọn hoặc ứng viên có điểm cao, cùng các chặng di chuyển do nhóm khai báo.
2. Gom khu vực gần nhau thành cụm để giảm lượng tuyến tính toán.
3. Chèn các chặng di chuyển đã chốt, hoạt động và lưu trú cố định vào từng ngày.
4. Chia các khoảng thời gian rảnh còn lại, bao gồm di chuyển và nghỉ.
5. Thử chèn địa điểm theo tỷ lệ giá trị/thời gian, giữ các điều kiện bắt buộc.
6. Kiểm tra chi phí, giờ hoạt động, thời lượng, vùng giờ và thành viên.
7. Thử hoán đổi hoặc chuyển ngày các hoạt động linh hoạt để giảm di chuyển.
8. Trả về phương án hợp lệ tốt tìm được, các địa điểm bị bỏ và lý do.

Greedy (tham lam) và Local Search (tìm kiếm cục bộ) đủ để có một planner đầu tiên kiểm thử được. Không tuyên bố tối ưu toàn cục nếu sử dụng heuristic.

### Giai đoạn nâng cao

| Kỹ thuật | Bài toán |
|---|---|
| TSP | Sắp xếp thứ tự thăm một tập địa điểm |
| VRP with Time Windows | Tổ chức nhiều tuyến/ngày, có giới hạn thời gian |
| Orienteering | Chọn một tập địa điểm giá trị cao trong quỹ thời gian |
| Knapsack | Chọn tổ hợp hoạt động trong ngân sách |
| Constraint solving | Kết hợp các ràng buộc cứng/mềm |

Có thể nghiên cứu bộ giải như OR-Tools hoặc Timefold, nhưng chọn phiên bản và giấy phép sau khi kiểm chứng môi trường dự án. Bộ giải có deadline, có khả năng trả phương án khả thi tốt nhất đã tìm được. Nếu không tồn tại lời giải, chỉ ra ràng buộc xung đột và yêu cầu người dùng nới một điều kiện, không tự bỏ điều kiện bắt buộc.

### Lịch trình minh họa

Ngày thứ hai của chuyến Đà Lạt bốn ngày ba đêm, giờ dự kiến giả lập:

| Thời gian | Hoạt động | Loại |
|---|---|---|
| 07:30–08:30 | Ăn sáng ở khu trung tâm | Ăn uống |
| 08:30–09:15 | Di chuyển | Di chuyển |
| 09:15–11:00 | Khu sinh thái | Tham quan |
| 11:00–12:30 | Di chuyển và ăn trưa | Ăn uống |
| 12:30–14:00 | Nghỉ tại khách sạn | Nghỉ ngơi |
| 14:00–17:00 | Di chuyển, cà phê và chụp ảnh | Trải nghiệm |
| 17:00–18:30 | Thời gian linh hoạt | Dự phòng |
| 18:30–20:30 | Ăn tối, đi dạo | Ăn uống/giải trí |

### Tối ưu lại khi phát sinh

Khi nhận cập nhật về thời tiết, booking hoặc giờ hoạt động, hệ thống đánh dấu ảnh hưởng, xác định hoạt động có thể thay đổi, chạy planner với các chặng đã chốt, booking lưu trú cố định và phiên bản kế hoạch mới nhất. Phải hiển thị bản so sánh trước/sau, chi phí phát sinh, rủi ro/xung đột và yêu cầu xác nhận. Nếu booking thay đổi phía nhà cung cấp khiến một hoạt động cố định không còn khả thi, hiển thị sự cố thay vì cố gắng giữ nguyên lịch vô điều kiện.

## 5.3. Thuật toán chia chi phí

1. Chuẩn hóa số tiền sang đơn vị nhỏ nhất của tiền tệ; đối với nhiều đồng tiền, ghi nhận tỷ giá đã chốt hoặc đối soát riêng.
2. Phân bổ phần phải chịu theo đúng tập người hưởng lợi và tỷ lệ.
3. Xử lý phần dư làm tròn theo quy tắc xác định, có thể tái tạo (ví dụ largest remainder với thứ tự tie-break ổn định).
4. Tính số dư theo từng thành viên: đã trả − nghĩa vụ − khoản nhận từ đối soát đã xác nhận + khoản trả qua đối soát đã xác nhận.
5. Bên có số dư âm cần trả cho bên có số dư dương.
6. Tìm cặp nợ/có, đề xuất số tiền nhỏ hơn của hai phần còn lại, cập nhật số dư và tiếp tục.
7. Gợi ý chuyển tiền tối đa gọn trong trường hợp thường gặp, không tuyên bố số giao dịch tối thiểu tuyệt đối.
8. Khi có điều chỉnh/hủy/hoàn tiền, áp dụng bản ghi điều chỉnh và tính lại.

Ví dụ 10.000 VND chia đều cho 3 người: 3.334 + 3.333 + 3.333 = 10.000. Thứ tự phân bổ đồng lẻ phải ổn định, minh bạch, không được làm thất thoát hoặc tạo thêm tiền.

<a id="6-business-rules"></a>

# 6. Danh mục quy tắc nghiệp vụ (Business Rules)

Quy tắc là các điều kiện bắt buộc phải được kiểm tra ở Backend, không chỉ ở UI. Mã BR giúp truy vết giữa yêu cầu, code và test.

## 6.1. Chuyến đi và thành viên

| Mã | Quy tắc |
|---|---|
| BR-TR-01 | Ngày kết thúc không trước ngày bắt đầu; các khoảng thời gian phải hợp lệ theo timezone. |
| BR-TR-02 | Chỉ thành viên đã chấp nhận mới được thao tác trên workspace riêng tư. |
| BR-TR-03 | Mỗi chuyến có đúng một Owner đang hoạt động; cần chuyển quyền trước khi Owner rời nhóm. |
| BR-TR-04 | Một user không có hai membership đang hoạt động trong cùng chuyến đi. |
| BR-TR-05 | Token lời mời có hạn, có thể thu hồi, không cho phép người không đủ quyền tự nâng role. |
| BR-TR-06 | Ai rời chuyến vẫn có lịch sử chi phí/booking liên quan; không xóa nghĩa vụ đã xác nhận. |
| BR-TR-07 | Hủy chuyến không tự động hủy booking hoặc hoàn tiền. |
| BR-TR-08 | Khi thay đổi ngày/điểm đến sau xác nhận, đánh giá tác động lên hoạt động cố định và booking trước khi áp dụng. |
| BR-TR-09 | Chia sẻ công khai không bao gồm dữ liệu khách lưu trú, mã booking, hóa đơn hoặc tài chính riêng tư theo mặc định. |
| BR-TR-10 | Người quản trị không mặc định được truy cập mọi nội dung riêng tư ngoài nhiệm vụ đã cấp quyền. |

## 6.2. Bình chọn và cộng tác

| Mã | Quy tắc |
|---|---|
| BR-CO-01 | Chỉ thành viên thuộc electorate đã xác định mới được bỏ phiếu. |
| BR-CO-02 | Bình chọn đơn lựa chọn có tối đa một ballot cho mỗi poll và người dùng. |
| BR-CO-03 | Phiếu chỉ được tạo/sửa trước thời điểm đóng theo thời gian server. |
| BR-CO-04 | Không thay đổi phương án, ngưỡng và tập người có quyền bỏ phiếu giữa chừng; thay đổi quan trọng cần mở poll mới. |
| BR-CO-05 | Kết quả được tính một cách xác định theo loại poll, chính sách quorum và hòa phiếu. |
| BR-CO-06 | Không đạt quorum thì chưa có quyết định, dù một phương án đang dẫn trước. |
| BR-CO-07 | Kết quả bỏ phiếu không thay thế xác nhận chi phí cá nhân. |
| BR-CO-08 | Phiên bản lịch trình đã xác nhận không bị ghi đè âm thầm; sửa qua bản nháp/phiên bản mới. |
| BR-CO-09 | Lệnh chỉnh sửa cũ bị từ chối hoặc merge bằng quy tắc xác định, không mất dữ liệu mà không báo. |
| BR-CO-10 | Thông báo thời gian thực chỉ gửi cho thành viên còn quyền; kết nối mất quyền phải bị thu hồi. |

Ví dụ chính sách mặc định đề xuất: bình chọn đơn lựa chọn cần trên 50% số thành viên có quyền tham gia để đạt quorum. Khi đóng, lựa chọn cần trên 50% tổng phiếu hợp lệ để thắng; nếu không đạt hoặc hòa, không tự chốt. Chủ nhóm có thể chọn chính sách khác trước khi mở poll. Với khoản chi chung, cần sự chấp thuận của mọi người bị phân bổ chi phí, không chỉ người đã bỏ phiếu.

## 6.3. Lịch trình và đề xuất

| Mã | Quy tắc |
|---|---|
| BR-IT-01 | Thời gian kết thúc hoạt động sau thời gian bắt đầu. |
| BR-IT-02 | Không có xung đột thời gian và di chuyển giữa hoạt động có cùng người tham gia. |
| BR-IT-03 | Xung đột của hai nhóm nhỏ độc lập được phép nếu không chung thành viên/tài nguyên bắt buộc. |
| BR-IT-04 | Không xếp địa điểm ngoài cửa sổ hoạt động đã biết. |
| BR-IT-05 | Thời gian di chuyển thiếu dữ liệu phải đánh dấu chưa xác minh. |
| BR-IT-06 | Không tự xóa hoặc dời booking lưu trú và chặng di chuyển đã khóa. |
| BR-IT-07 | Các nhu cầu bắt buộc được lọc trước bước xếp hạng. |
| BR-IT-08 | Lịch trình không khả thi phải kèm lý do, không được gắn nhãn hợp lệ. |
| BR-IT-09 | Kết quả planner chậm chỉ có thể áp dụng nếu input version còn phù hợp. |
| BR-IT-10 | Mỗi đề xuất phải cho biết lý do cơ bản và nguồn dữ liệu cần thiết. |
| BR-IT-11 | Lịch trình được cập nhật khi booking đổi ở bên ngoài nhưng phải yêu cầu xử lý các xung đột. |

## 6.4. Booking lưu trú, thanh toán và hoàn tiền

| Mã | Quy tắc |
|---|---|
| BR-BO-01 | Offer có provider, mã tham chiếu, tiền tệ, thời điểm lấy giá và hạn hiệu lực nếu có. |
| BR-BO-02 | Kiểm tra lại giá/tính khả dụng trước lệnh tạo booking. |
| BR-BO-03 | Giá hoặc điều kiện quan trọng thay đổi thì cần xác nhận lại. |
| BR-BO-04 | Một ý định đặt chỉ tạo một booking có hiệu lực; yêu cầu lặp được nhận dạng bằng idempotency key gắn với nội dung. |
| BR-BO-05 | Không giả định mọi nhà cung cấp hỗ trợ giữ chỗ. |
| BR-BO-06 | Sức chứa phòng phải đáp ứng phân bổ người và chính sách của offer. |
| BR-BO-07 | Booking nhóm có thể có nhiều đơn con độc lập và phải hiển thị rõ nếu xác nhận một phần. |
| BR-BO-08 | Chỉ nguồn đáng tin được phép xác nhận đặt phòng. |
| BR-BO-09 | Thành công thanh toán không tự động đồng nghĩa với thành công đặt chỗ. |
| BR-BO-10 | Timeout có kết quả không xác định thì chuyển UNKNOWN và đối soát trước khi retry. |
| BR-BO-11 | Webhook cần xác minh chữ ký, chống xử lý lặp và chuyển trạng thái hợp lệ. |
| BR-BO-12 | Không nhận thông tin thẻ thanh toán thô trong app; dùng trang/SDK thanh toán được hỗ trợ nếu triển khai thật. |
| BR-BO-13 | Tính phí hủy theo chính sách và báo giá còn hiệu lực; không tự hứa hoàn tiền. |
| BR-BO-14 | Tổng hoàn tiền không vượt số tiền đã thu có thể hoàn, theo đúng tiền tệ. |
| BR-BO-15 | Booking nhập thủ công/redirect phải hiển thị nguồn và trạng thái xác minh. |
| BR-BO-16 | Khách lưu trú và người trả tiền phải được xác định; chỉ thu thập dữ liệu cần thiết. |

## 6.5. Ngân sách và chi phí

| Mã | Quy tắc |
|---|---|
| BR-EX-01 | Mọi số tiền có currency và được xử lý chính xác bằng số nguyên đơn vị nhỏ nhất hoặc BigDecimal theo quy tắc. |
| BR-EX-02 | Tổng số tiền chia phải đúng bằng khoản chi được phân bổ, bao gồm xử lý làm tròn. |
| BR-EX-03 | Chỉ phân bổ cho người hưởng lợi đã được xác nhận; không tự bắt người không đi hoạt động chịu tiền. |
| BR-EX-04 | Không tính đúp khoản đã được tạo từ booking lưu trú, chặng di chuyển/hoạt động và khoản nhập tay; Expense là nguồn thực chi duy nhất. |
| BR-EX-05 | Ngân sách cứng phải được kiểm tra trong transaction hoặc tạo bước duyệt đối với cam kết chi mới; không chỉ kiểm tra ở UI. Thực chi đã phát sinh bên ngoài không bị loại bỏ vì vượt ngân sách, mà cần ghi nhận, xác nhận và cảnh báo. |
| BR-EX-06 | Khoản dự toán, cam kết, thực chi và hoàn tiền là các loại khác nhau, tổng hợp không chồng lấp. |
| BR-EX-07 | Chênh lệch do tỷ giá được ghi rõ; không quy đổi lại tỷ giá cũ một cách âm thầm. |
| BR-EX-08 | Chỉnh/hủy khoản đã đối soát bằng bản ghi điều chỉnh, giữ dấu vết. |
| BR-EX-09 | Một đề xuất trả nợ chưa phải khoản đã thanh toán. |
| BR-EX-10 | Tổng số dư phải cân bằng trong phạm vi đồng tiền đối soát. |
| BR-EX-11 | Thành viên rời nhóm vẫn phải xử lý các khoản đã cam kết hợp lệ; việc loại khỏi khoản chưa cam kết theo chính sách nhóm. |
| BR-EX-12 | Khi hoàn tiền, hoàn/điều chỉnh nghĩa vụ từng người theo đúng phần được hưởng, không coi tiền hoàn là khoản thu mới tùy ý. |

## 6.6. Phương tiện và chi phí di chuyển/hoạt động tự túc

| Mã | Quy tắc |
|---|---|
| BR-TP-01 | Chuyến đi có thể có nhiều chặng và nhiều phương tiện; mỗi chặng có đúng phương tiện đã chọn hoặc chưa xác định khi nháp. |
| BR-TP-02 | Các thành viên của chặng phải thuộc chuyến đi; chỉ người có quyền mới chỉnh sửa hoặc xác nhận. |
| BR-TP-03 | Chặng đã chốt phải có thời gian hợp lệ, tính theo timezone; không trùng hoặc thiếu thời gian di chuyển với lịch của cùng người. |
| BR-TP-04 | Không cung cấp đặt vé, giữ chỗ, checkout, hủy/hoàn trực tiếp phương tiện hoặc hoạt động du lịch. |
| BR-TP-05 | Dự toán và thực chi tách biệt. Chưa ghi chi phí khác với 0; giá trị âm không hợp lệ cho khoản chi gốc. |
| BR-TP-06 | Một chặng có thể liên kết nhiều Expense; một khoản chi có thể thuộc toàn chuyến nếu không phù hợp với một chặng. |
| BR-TP-07 | Tập người sử dụng và tập người chịu chi có thể khác nhau khi đã đồng ý; không mặc định chia cho toàn nhóm. |
| BR-TP-08 | Số thực chi hiển thị ở Transportation/Activity là projection từ Finance; không tạo sổ chi phí độc lập hoặc tính đúp. |
| BR-TP-09 | Khi chỉnh/hủy chặng, kiểm tra lại lịch; không xóa khoản chi đã xác nhận; ghi điều chỉnh nếu thực tế thay đổi. |
| BR-TP-10 | Yêu cầu nhập chi phí lặp chỉ tạo một Expense cho cùng idempotency key và payload; xác minh nguồn, quyền và phân bổ. |
| BR-TP-11 | Lịch trình tự túc có thể lưu hoạt động và chi phí nhưng không có mã đặt vé/booking hay xác nhận giao dịch do hệ thống tạo. |

## 6.7. Dữ liệu du lịch và nội dung

| Mã | Quy tắc |
|---|---|
| BR-DI-01 | Địa điểm nhập từ ngoài có nguồn và mã tham chiếu riêng để chống trùng, có quy trình merge. |
| BR-DI-02 | Phân biệt giờ mở cửa định kỳ với ngoại lệ ngày cụ thể. |
| BR-DI-03 | Giá và giờ hoạt động có dấu thời gian cập nhật, nhãn nếu dữ liệu không đáng tin hoặc hết hạn. |
| BR-DI-04 | Việc lưu ảnh/dữ liệu nguồn phải tuân theo quyền sử dụng và điều khoản của nguồn. |
| BR-DI-05 | Xóa/ẩn địa điểm công khai không làm biến mất lịch sử chuyến đã hoàn thành; giữ snapshot tối thiểu được phép. |
| BR-DI-06 | Review vi phạm được ẩn/kiểm duyệt, quyền đóng góp không cho phép sửa tùy ý dữ liệu đã xác minh. |

<a id="7-use-cases"></a>

# 7. Kịch bản sử dụng và ngoại lệ

## 7.1. UC-01 — Tổ chức chuyến du lịch Đà Lạt theo nhóm

Actor chính: Trip Owner, Member. Tiền điều kiện: tài khoản hợp lệ.

1. Quốc tạo chuyến đi bốn ngày ba đêm cho bốn người.
2. Mời ba người bạn, mỗi người chấp nhận và khai báo sở thích.
3. Cả nhóm thống nhất ngân sách dự kiến 4 triệu VND/người.
4. Hệ thống gợi ý các khu tham quan thiên nhiên, địa điểm ăn uống, cà phê và hoạt động buổi tối.
5. Thành viên lưu đề xuất; hệ thống tính độ phù hợp với nhóm.
6. Nhóm mở poll cho các lựa chọn chưa thống nhất.
7. Chọn nhiều chặng phương tiện, khai báo giờ đi/đến, dự toán; tìm và so sánh khách sạn, giá và điều kiện.
8. Planner xây dựng lịch trình phù hợp giờ đến/về, vị trí lưu trú và chi phí dự kiến.
9. Nhóm xem bản đồ, sửa lịch trình, xác nhận bản kế hoạch.
10. Những người chịu chi xác nhận đặt phòng; hệ thống lưu kết quả đã xác minh hoặc booking lưu trú nhập bên ngoài. Phương tiện và trải nghiệm tự sắp xếp, không đặt trên web.
11. Khi đi, thành viên ghi chi phí thực tế di chuyển và các hoạt động, check-in hoạt động và nhận thông báo thay đổi.
12. Kết thúc, hệ thống tổng hợp chi phí và đề xuất thanh toán giữa thành viên.

Hậu điều kiện: kế hoạch có phiên bản xác nhận, booking được theo dõi độc lập, chi phí có người chịu rõ ràng.

## 7.2. UC-02 — Hai người sửa lịch trình cùng lúc

- A và B đang xem version 12.
- A dời hoạt động X và gửi expectedVersion=12; thành công, version tăng thành 13.
- B xóa hoạt động X với expectedVersion=12.
- Server trả HTTP 409 hoặc 412 theo quy ước API và phiên bản hiện tại.
- UI thông báo xung đột, tải thay đổi của A và cho B quyết định thao tác lại.
- Nếu B sửa một mục độc lập, giai đoạn nâng cao có thể merge ở cấp hoạt động nhưng vẫn kiểm tra ràng buộc tổng thể.
- Không dùng WebSocket như cơ chế duy nhất bảo đảm tính nhất quán; database là nguồn cuối cùng.

## 7.3. UC-03 — Giá phòng thay đổi sau bình chọn

- Nhóm bình chọn một offer lưu trú giá minh họa 1.200.000 VND/phòng.
- Khi đặt, provider báo giá mới 1.500.000 VND/phòng.
- Booking chưa được tạo/thu tiền theo giá mới.
- Hiển thị tổng chênh lệch 600.000 VND nếu nhóm đặt hai phòng, điều kiện mới, tác động ngân sách.
- Các bên chịu chi xác nhận lại hoặc chọn offer khác.
- Hệ thống lưu snapshot báo giá đã chấp thuận.

## 7.4. UC-04 — Timeout sau khi gửi yêu cầu đặt phòng

- Booking chuyển PENDING_CONFIRMATION, lưu correlation ID.
- Tích hợp trả timeout; không biết provider đã tạo booking hay chưa.
- Chuyển UNKNOWN, khóa thao tác tạo lại cùng ý định.
- Job đối soát truy vấn bằng mã tham chiếu/idempotency key nếu provider hỗ trợ.
- Nếu thấy booking đã thành công, ghi CONFIRMED đúng một lần.
- Nếu xác định chắc chắn thất bại, chuyển FAILED, xử lý khoản thanh toán đã thu theo quy trình.
- Nếu provider không cho đối soát tự động, đưa vào hàng cần kiểm tra thủ công và thông báo người dùng.

## 7.5. UC-05 — Mưa ảnh hưởng đến kế hoạch

- Nguồn thời tiết cập nhật và phát hiện khả năng ảnh hưởng tới hoạt động ngoài trời.
- Hệ thống không hứa dự báo chắc chắn; đánh dấu mức độ bất định.
- Giữ nguyên chặng di chuyển và lưu trú đã khóa, nếu có sự cố thì đưa vào nhóm cần xử lý.
- Gợi ý hoạt động trong nhà, tính ảnh hưởng thời gian và chi phí.
- Nhóm chấp nhận bản kế hoạch mới sau khi thấy khác biệt.
- Phiên bản cũ còn trong lịch sử.

## 7.6. UC-06 — Thành viên không tham gia một hoạt động

- Bốn người cùng đi nhưng D không tham gia hoạt động vui chơi.
- Hoạt động vui chơi chỉ có A, B, C; lịch riêng cho D được phép trùng thời gian.
- Chỉ A, B, C được chia chi phí vui chơi nếu đã đồng ý.
- D không bị tự động cộng tiền vì thuộc nhóm chung.

## 7.7. UC-07 — Hủy một phần booking

- Nhóm có hai phòng hoặc booking độc lập.
- Một thành viên không thể tham gia.
- Người đặt xem điều kiện hủy và tác động đến các thành viên cùng phòng.
- Gửi yêu cầu hủy cho phần được phép; không xác nhận hoàn tiền trước kết quả.
- Sau kết quả từ provider, cập nhật booking con, lịch trình, ngân sách, chi phí và số dư.
- Nếu chính sách lưu trú không cho hủy riêng, hiển thị phương án thay thế chứ không hứa hủy được.

## 7.8. UC-08 — Nhóm sử dụng nhiều phương tiện và ghi chi phí

- Ba người đi xe khách và một người tự đi xe máy; tạo hai chặng có participant khác nhau, dù cùng thời gian.
- Cả nhóm hội tụ tại nơi lưu trú. Planner chỉ báo xung đột khi lịch của một người không khả thi.
- A trả 900.000 VND cho xe khách của A/B/C; D ghi 200.000 VND tiền xăng cá nhân.
- Finance ghi hai khoản thực chi tổng 1.100.000 VND, không tự chia đều 275.000 cho cả nhóm.
- Chi phí được tổng hợp theo đúng phân bổ A/B/C mỗi người 300.000 và D 200.000.
- Nếu A gửi form lại sau lỗi mạng với cùng idempotency key, tổng vẫn 1.100.000.
- Khi thay đổi phương tiện chiều về, hệ thống kiểm tra lại giờ về và thời gian check-out; khoản thực chi cũ không bị xóa.

<a id="8-ui"></a>

# 8. Thiết kế giao diện và trải nghiệm người dùng

## 8.1. Định hướng

Giao diện thân thiện, hiện đại, nhiều ảnh điểm đến nhưng giữ thông tin chức năng rõ ràng. Thiết kế responsive: desktop dùng workspace nhiều cột, mobile tập trung vào thao tác đang cần trong chuyến đi. Không tạo bản sao giao diện thương mại của một nền tảng cụ thể.

## 8.2. Sitemap và màn hình

| Trang | Thành phần/chức năng |
|---|---|
| Trang chủ | Search điểm đến, bộ lọc nhanh, chuyến đi nổi bật/mẫu, tạo chuyến |
| Explore | Danh mục điểm đến, bộ lọc, map/list, thẻ địa điểm |
| Destination Detail | Tổng quan, tab ăn uống/tham quan/vui chơi/cà phê/lưu trú, lịch trình mẫu |
| Place Detail | Ảnh, địa chỉ, giờ, chi phí nguồn, đánh giá, map, thêm vào trip |
| My Trips | Bản nháp, đang lập, sắp tới, đang đi, hoàn thành |
| Create Trip | Wizard nhập điểm đến, ngày, thành viên, ngân sách, sở thích |
| Trip Overview | Ảnh bìa, tiến độ, thành viên, lịch, việc cần làm, di chuyển, lưu trú, chi phí |
| Group Preferences | Hồ sơ sở thích, ngân sách, lịch rảnh được phép chia sẻ |
| Ideas Board | Đề xuất, wishlist theo nhóm, bình luận, thêm vào itinerary |
| Voting Center | Poll đang mở, kết quả, hạn và quyết định |
| Itinerary Planner | Timeline kéo thả, map, khóa hoạt động, đề xuất, xung đột, version |
| Transportation | Các chặng đi/về/nội vùng, phương tiện, người tham gia, giờ, dự toán và nhập chi phí thực tế |
| Hotel Search | Ngày, người/phòng, danh sách/bản đồ, loại phòng, phân bổ người |
| Hotel Checkout | Review offer lưu trú, thông tin khách, đồng ý chi phí, trạng thái |
| Lodging Hub | Danh sách đặt phòng, trạng thái, yêu cầu hủy/đổi và hồ sơ |
| Budget | Tổng dự toán, cam kết, thực chi, danh mục, mức chi từng người |
| Expenses | Tạo khoản chi, upload chứng từ, split, số dư, đối soát |
| Tasks/Discussion | Phân công, bình luận, nhật ký hoạt động |
| Travel Mode | Hoạt động tiếp theo, thông tin booking, check-in, chi nhanh |
| Trip Memories | Album, recap, đánh giá, xuất/chia sẻ mẫu |
| Profile | Cài đặt, quyền riêng tư, yêu thích, thông báo |
| Admin | Quản trị catalog, moderation, tích hợp, tác vụ và audit |


## 8.3. Bố cục không gian chuyến đi

Trên máy tính, đặt danh sách ngày bên trái, lịch hoạt động ở giữa và bản đồ bên phải. Khi chọn một chặng, hiển thị người đi, giờ dự kiến, phương tiện và các khoản đã ghi. Trên điện thoại, mở lịch của ngày đang chọn trước và cho phép chuyển sang bản đồ. Nút ghi chi phí giữ sẵn ngữ cảnh hoạt động để tránh chọn nhầm nhóm.

<a id="9-rui-ro"></a>

# 9. Rủi ro, định hướng kinh doanh và kết luận

## 9.1. Rủi ro và giảm thiểu

| Rủi ro | Ảnh hưởng | Cách giảm thiểu |
|---|---|---|
| Không được API booking thật | Không thể đặt trực tiếp | Mock/redirect, adapter và hợp đồng phù hợp |
| Dữ liệu địa điểm thay đổi | Lịch trình không khả thi | Nguồn, fetched_at, cập nhật, cảnh báo và phản hồi |
| Giá offer thay đổi | Thiếu minh bạch tài chính | Reprice trước xác nhận, snapshot |
| External API timeout | Đặt trùng/không rõ trạng thái | Idempotency, UNKNOWN, reconciliation |
| Lịch trình tối ưu không có lời giải | Trải nghiệm kém | Hiển thị lý do, đề nghị nới điều kiện, chỉnh tay |
| Xung đột sở thích nhóm | Khó quyết định | Voting, group fairness, hoạt động tùy chọn |
| Lộ thông tin khách lưu trú/chi phí | Rủi ro riêng tư | Data minimization, access control, log redaction |
| AI đưa thông tin sai | Người dùng dựa vào dữ liệu giả | Grounding bằng nguồn, kiểm tra planner, nhãn chưa xác minh |
| Chi phí API tăng | Khó vận hành | Quota, caching hợp lệ, đo chi phí/trip, fallback |
| Phạm vi quá lớn | Không hoàn thành sản phẩm | MVP theo mốc, ưu tiên group planning và demo end-to-end |

## 9.2. Mô hình kinh doanh có thể nghiên cứu

- Freemium: lập kế hoạch nhóm cơ bản miễn phí; trả phí cho bộ giải nâng cao, xuất tài liệu, tính năng cao cấp.
- Affiliate/referral: hoa hồng từ đối tác khi có chương trình và điều khoản cho phép.
- Gói cho nhóm tổ chức/team building hoặc đối tác du lịch.
- Gói cung cấp dữ liệu/công cụ quản lý lưu trú cho đối tác khách sạn nếu cần.
- Quảng cáo/tài trợ minh bạch; không âm thầm đẩy địa điểm tài trợ lên trên các điều kiện bắt buộc hoặc giả làm đề xuất trung lập.

Không cần xây thanh toán thật hoặc kinh doanh ngay để chứng minh giá trị kỹ thuật của dự án.
