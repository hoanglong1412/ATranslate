# Popup, theme và khay hệ thống

[English](popup.md) · [Tất cả các trang](../README.vn.md)

Popup là cửa sổ chính, hiển thị chữ nguồn, bản dịch và mọi nút điều khiển. Icon ở khay hệ thống giúp mở lại app khi popup đang ẩn.

## Các phần

![Popup với các phần được đánh số](../images/popup-parts.png)

| Số | Phần | Tác dụng | Automation id |
|---|---|---|---|
| 1 | Thanh tiêu đề | Kéo để di chuyển popup | |
| 2 | Công tắc và trạng thái | Bật hoặc tắt app, giống Alt+Q | `ActiveSwitch`, `StateText` |
| 3 | Ghim | Giữ popup trên các cửa sổ khác | `PinButton` |
| 4 | Theme | Chuyển giữa tối và sáng | `ThemeButton` |
| 5 | Cài đặt | Mở [màn hình cài đặt](settings.vn.md) | `SettingsButton` |
| 6 | Đóng | Ẩn popup xuống khay hệ thống | `CloseButton` |
| 7 | Ô nhập | Chữ cần dịch | `InputBox` |
| 8 | Sao chép nguồn | Sao chép ô nhập | `CopySourceButton` |
| 9 | Ngôn ngữ nguồn | Ngôn ngữ bất kỳ, hoặc tự phát hiện | `SourceCombo` |
| 10 | Đảo | Đổi chỗ hai ngôn ngữ | `SwapButton` |
| 11 | Ngôn ngữ đích | Ngôn ngữ bất kỳ | `TargetCombo` |
| 12 | Chọn vùng | Bắt đầu [chọn vùng màn hình](screen-ocr.vn.md), giống Alt+S | `RegionButton` |
| 13 | Translate | Dịch ô nhập; hiện vòng xoay khi đang dịch | `TranslateButton` |
| 14 | Ô kết quả | Bản dịch; có thể sửa | `OutputBox` |
| 15 | Sao chép bản dịch | Sao chép ô kết quả | `CopyTranslationButton` |

Hộp lỗi (`ErrorText`, `RetryButton`) hiện phía trên ô kết quả:

![Thông báo lỗi kèm nút Try again](../images/error.png)

## Quy tắc

### Hiện, ẩn và vị trí

- Popup mở khi app khởi động, với hai ô trống. Mỗi ô trống hiện chữ gợi ý.
- Popup mở ở nơi người dùng để lần trước, nếu không thì ở góc dưới bên phải màn hình chính và không che taskbar. Vị trí chuột không bao giờ ảnh hưởng.
- Vị trí chỉ được lưu sau khi người dùng di chuyển popup, hoặc đổi kích thước bằng cạnh trên hay cạnh trái.
- Nếu không còn với tới được vị trí đã lưu, ví dụ vì đã tháo một màn hình, app dùng vị trí mặc định.
- Popup mở với kích thước 480 × 440 và không nhỏ hơn 440 × 360. Đây là kích thước phần nhìn thấy; cửa sổ thật lớn hơn 32 đơn vị vì có bóng đổ.
- Đóng chỉ ẩn popup. App và phím tắt vẫn chạy. Chỉ **Exit** trong menu khay mới tắt app.
- Khi bắt đầu dịch bằng phím tắt, popup hiện lên trước các cửa sổ khác cùng kết quả hoặc lỗi.

### Hai ô chữ

- Cả hai ô đều sửa, chọn, sao chép và cuộn được.
- Ctrl+Enter trong ô nhập có tác dụng như nút **Translate** và không xuống dòng. Enter thì xuống dòng.
- Dịch khi ô nhập trống không làm gì và không báo lỗi. Chỉ có khoảng trắng cũng tính là trống.
- Xóa hết ô nhập sẽ xóa luôn bản dịch và lỗi, đồng thời bỏ lần dịch đang chạy.
- Nút sao chép bị mờ khi ô của nó trống. Sau khi bấm, nút hiện **Copied** hoặc **Copy failed** trong 1,5 giây.

### Đảo ngôn ngữ

- Đổi chỗ hai ngôn ngữ. Nếu đang có bản dịch, bản dịch chuyển lên ô nhập và được dịch ngay.
- Nếu ô kết quả trống thì chỉ đổi ngôn ngữ, để không mất chữ đã gõ.
- Nút bị mờ khi nguồn là tự phát hiện, khi đang dịch và khi app đang tắt.

### Tiến trình và lỗi

- Khi đang dịch, nút Translate có vòng xoay và bản dịch cũ mờ đi. Không có chữ "Translating...".
- Lỗi hiện trong hộp đỏ và vẫn còn khi người dùng sửa ô nhập. Lỗi mất khi bắt đầu lần dịch tiếp theo hoặc khi ô nhập bị xóa hết.
- **Try again** dịch lại nội dung hiện có trong ô nhập. Nút chỉ xuất hiện khi thử lại có thể có ích: với lỗi dịch, trừ lỗi chữ quá dài. Lỗi khi lấy chữ bôi đen hoặc vùng màn hình không có nút này.

### Ghim, theme và trạng thái

- Ghim có hiệu lực tới khi thoát app. Lần khởi động nào cũng ở trạng thái không ghim.
- Mặc định là theme tối. Đổi theme có tác dụng ngay, kể cả với màn hình cài đặt, và được lưu lại.
- Thanh tiêu đề và icon khay đổi ngay khi app bật hoặc tắt. Khi app tắt, các nút Translate, chọn vùng, đảo và Try again bị mờ.

![Theme sáng](../images/light.png)

### Khay hệ thống

- Icon có màu khi app bật và xám khi tắt. Có một cặp cho taskbar tối và một cặp cho taskbar sáng, tự đổi theo Windows.
- Nhấp đúp hoặc chọn **Show** để đưa popup lên trước. **Exit** tắt app, xóa icon và nhả các phím tắt.

### Chỉ một bản chạy

- Mỗi thư mục dữ liệu chỉ có một bản chạy. Mở bản thứ hai sẽ hiện popup của bản đầu và không tạo thêm icon khay.

## Dễ làm sai

- **Gõ tìm trong danh sách ngôn ngữ khi bật UniKey.** Bộ gõ tiếng Việt sẽ biến "ger" thành "gẻ". Khi danh sách có focus, `TypeAheadKeys` nhận chữ cái trước bộ gõ. Nó chỉ cài keyboard hook trong lúc đó và chỉ xử lý phím gửi tới ATranslate.
- Danh sách cần `TextSearch.TextPath` vì dùng item template. Thiếu nó thì gõ tìm không ra gì.
- `Reveal` dùng `SetCurrentValue` cho `Topmost`. Gán trực tiếp sẽ làm mất binding với nút ghim.
- Trong lúc kéo, cửa sổ bị khóa đổi kích thước, nếu không Windows sẽ tự dán cạnh hoặc phóng to nó.

## Code và test

| Code | Test |
|---|---|
| `PopupViewModel`, `HeaderButton`, `PopupWindow`, `CopyButton` | `PopupViewModelTests`, `ControlTests`, `TranslationTests` |
| `PopupPlacement` trong `Screens.cs` | `GeometryTests`, `StateTests` |
| `TrayIcon`, `SingleInstance`, `ThemeService`, `TypeAheadKeys` | `StateTests` (mở lần hai); `ArchitectureTests` (key của theme). Khay hệ thống và hook gõ phím chưa có test tự động |
