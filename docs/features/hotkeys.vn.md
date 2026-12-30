# Phím tắt và trạng thái bật/tắt

[English](hotkeys.md) · [Tất cả các trang](../README.vn.md)

Ba phím tắt toàn cục hoạt động ngay cả khi app khác đang có focus. Trạng thái bật/tắt quyết định ATranslate có nhận chúng hay không.

## Phím tắt mặc định

| Phím tắt | Chức năng | `HotkeyAction` |
|---|---|---|
| Alt+Q | Bật hoặc tắt app | `ToggleActive` |
| Alt+D | [Dịch chữ bôi đen](selection.vn.md) | `TranslateSelection` |
| Alt+S | [Dịch một vùng màn hình](screen-ocr.vn.md) | `SelectRegion` |

Người dùng có thể đổi trong [cài đặt](settings.vn.md).

## Quy tắc

- Khi ATranslate nhận một phím tắt, app kia không nhận được phím đó.
- Phím tắt phải có Ctrl, Alt hoặc Win, cộng với một phím không phải phím bổ trợ. F8 hoặc Shift+D bị từ chối.
- Giữ phím chỉ tính một lần.

### Bật và tắt

- App luôn ở trạng thái bật khi khởi động. Trạng thái không được lưu.
- Phím bật/tắt và công tắc trên thanh tiêu đề dùng được ở cả hai trạng thái.
- Khi tắt, chỉ phím bật/tắt còn được đăng ký. Hai phím kia được nhả ra để app khác dùng.
- Tắt app sẽ hủy việc chọn vùng màn hình. Lần dịch đang chạy vẫn hoàn tất và hiện kết quả.

### Màn hình cài đặt

- Khi màn hình cài đặt đang mở, các phím tắt dịch không làm gì.
- Khi một ô đang chờ bấm phím, mọi phím tắt được nhả ra để ô đó nhận được phím.

[Luồng chạy](../flows.vn.md#bật-và-tắt) có sơ đồ các trạng thái này.

### Phím tắt không đăng ký được

- Xảy ra khi app khác đang giữ phím đó: lúc khởi động, lúc bật app, hoặc sau khi đổi phím trong cài đặt.
- Khay hệ thống hiện thông báo nêu tên phím. App vẫn giữ phím đã chọn, và các phím khác vẫn hoạt động.
- App thử đăng ký lại khi được bật hoặc khi đổi một phím tắt.

## Dễ làm sai

- Windows đóng menu đang mở ngay khi phím Alt được nhấn, trước khi phím tắt tới. Vì vậy Alt+S không chụp được menu, còn Ctrl+Shift+S thì được.
- `HotkeyModifiers` có giá trị đúng bằng các cờ `MOD_*` của Win32, và `Hotkey.Key` là mã virtual-key của Win32. Không đánh số lại.
- `RegisterHotKey` gắn với thread gọi nó. Dùng `GlobalHotkeyService` trên UI thread.

## Code và test

| Code | Test |
|---|---|
| `Hotkey`, `DefaultHotkeys` trong `Hotkeys.cs` | `HotkeyTests` |
| `HotkeyController` | `HotkeyTests`, `SettingsViewModelTests` |
| `GlobalHotkeyService` | `StateTests` |
