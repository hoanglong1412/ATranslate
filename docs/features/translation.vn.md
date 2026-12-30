# Dịch

[English](translation.md) · [Tất cả các trang](../README.vn.md)

Mọi đoạn chữ, dù lấy bằng cách nào, đều được dịch theo cùng một cách.

![Gõ, dịch và đảo ngôn ngữ](../images/translate.gif)

## Quy tắc

### Ngôn ngữ

- Người dùng chọn được bất kỳ ngôn ngữ nào trong 249 ngôn ngữ có sẵn trong app. Danh sách dùng được cả khi không có mạng.
- Mặc định dịch từ tiếng Anh sang tiếng Việt.
- Chỉ ngôn ngữ nguồn có **Auto-detect** (tự phát hiện).
- Ngôn ngữ mới chọn có hiệu lực từ lần dịch tiếp theo và được lưu lại.
- Mã ngôn ngữ đã lưu mà không có trong danh sách được thay bằng mặc định.

### Yêu cầu dịch

- Không cần API key, tài khoản hay thiết lập gì.
- Giữ nguyên các dòng.
- Tối đa **5000 ký tự** mỗi lần dịch. Đoạn dài hơn không được gửi đi và vẫn nằm trong ô nhập. Mỗi lần xuống dòng tính là một ký tự.
- Dịch vụ có **10 giây** để trả lời.
- Không tự thử lại.

### Yêu cầu mới nhất được dùng

- Lần dịch mới thay thế lần đang chạy, dù bắt đầu bằng nút hay phím tắt. Câu trả lời cũ không bao giờ ghi đè câu trả lời mới.
- Chỉ yêu cầu đã có chữ mới thay thế lần đang chạy. Alt+D thất bại hoặc Alt+S bị hủy thì lần đang chạy vẫn tiếp tục.

### Khi thất bại

- App hiện lý do, giữ ô nhập và xóa ô kết quả.

## Lỗi

| Thông báo | `AppError` | Khi nào | Try again |
|---|---|---|---|
| The translation service cannot be reached. | `ServiceUnreachable` | Không có mạng, `url` không dùng được, hoặc không có engine nào dùng được | Có |
| The request timed out. | `Timeout` | Không có câu trả lời kịp thời | Có |
| Google refused the request. Try again later. | `Refused` | HTTP 429 hoặc 403, hoặc nhận về trang HTML thay vì dữ liệu | Có |
| The translation service sent an answer that could not be read. | `InvalidResponse` | Mã lỗi khác, hoặc định dạng lạ | Có |
| The text is longer than the limit of 5000 characters. | `TextTooLong` | Kiểm tra trước khi gửi | Không |

## Engine Google

`GoogleTranslateEngine` gửi POST tới `url` trong `engines.json`:

```http
POST https://clients5.google.com/translate_a/t?client=dict-chrome-ex&sl=en&tl=vi
Content-Type: application/x-www-form-urlencoded

q=Good+morning
```

| `sl` | Câu trả lời |
|---|---|
| Một ngôn ngữ | `["Chào buổi sáng"]` |
| `auto` | `[["Chào buổi sáng","en"]]` |

Endpoint này không chính thức. Giá trị `client` rất quan trọng: ngày 2026-12-29, `gtx` bị từ chối với mã 429, còn `dict-chrome-ex` chạy được với 4.995 ký tự.

## Dễ làm sai

- `TranslateAsync` của coordinator trả `null` khi yêu cầu đã bị thay thế. Khi đó nơi gọi không được thay đổi gì.
- Engine phải trả lỗi dưới dạng `AppError`. Coordinator không bắt exception nào khác ngoài việc hủy.
- Timeout do coordinator quản lý. `HttpClient.Timeout` được tắt có chủ đích.
- Nếu một lần capture thất bại trong khi đang dịch, lỗi của nó vẫn nằm phía trên bản dịch đến sau.

## Code và test

| Code | Test |
|---|---|
| `TranslationCoordinator` | `CoordinatorTests`, `PopupViewModelTests` |
| `GoogleTranslateEngine` | `GoogleEngineTests` |
| `EngineCatalog`, `LanguageCatalog` | `CatalogTests` |
| Toàn bộ đường đi | `TranslationTests` |

Muốn thêm engine, làm theo [công thức](../development.vn.md#thêm-một-engine-dịch).
