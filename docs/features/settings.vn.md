# Cài đặt

[English](settings.md) · [Tất cả các trang](../README.vn.md)

Màn hình cài đặt dùng để chọn engine và phím tắt. Trang này cũng liệt kê những gì app ghi nhớ.

![Màn hình cài đặt](../images/settings.png)

## Quy tắc

### Màn hình

- Có hai phần: engine và phím tắt. Không có nút Save; mọi thay đổi có hiệu lực và được lưu ngay.
- Khi màn hình này đang mở, không dùng được popup và không bắt đầu dịch được.
- Dùng cùng theme với popup.

### Engine

- Liệt kê mọi mục trong `engines.json`. Mục không dùng được bị mờ và ghi **Not available yet**.
- Hiện chỉ chọn được Google Translate. GPT, Local AI và Gemini chỉ để giữ chỗ.
- Nếu engine đã lưu không tồn tại hoặc bị khóa, app dùng engine dùng được đầu tiên.

### Đổi phím tắt

- Nhấp vào ô rồi bấm tổ hợp phím mới. Có hiệu lực ngay.
- Trong lúc chờ, các phím tắt hiện tại được coi là phím nhập và không thực hiện chức năng nào.
- Bấm riêng Esc, hoặc rời khỏi cửa sổ, thì giữ phím tắt cũ.
- Tổ hợp không có Ctrl, Alt hoặc Win bị từ chối: "A hotkey must include Ctrl, Alt or Win."
- Tổ hợp đang dùng cho chức năng khác của ATranslate bị từ chối, và thông báo nêu tên chức năng đó.
- Sau khi bị từ chối, ô không chờ nữa. Nhấp lại để thử tiếp.
- Phím tắt dịch được đổi khi app đang tắt sẽ hoạt động khi app được bật.
- **Restore default hotkeys** khôi phục ngay cả ba [phím mặc định](hotkeys.vn.md#phím-tắt-mặc-định).

### Những gì được ghi nhớ

| Giữ lại sau khi khởi động lại | Không giữ |
|---|---|
| Engine, phím tắt, ngôn ngữ, theme, vị trí popup | Ghim, trạng thái bật/tắt, kích thước popup, chữ trong hai ô |

- Nếu file bị thiếu, bị hỏng hoặc thuộc phiên bản khác, app khởi động với mặc định.
- Nếu không ghi được thay đổi, app vẫn dùng nó nhưng không báo cho người dùng. Thay đổi mất khi thoát app.

[Cấu hình](../configuration.vn.md#settingsjson) mô tả file này.

## Dễ làm sai

- Khi giữ Alt, WPF báo `Key.System` và đặt phím thật trong `SystemKey`.
- `SettingsWindow` ngừng chờ phím khi mất focus hoặc khi đóng. Nếu không, các phím tắt sẽ bị nhả mãi.
- Chỉ đổi cài đặt qua `SettingsSession.Update`, vì hàm này lưu luôn thay đổi.

## Code và test

| Code | Test |
|---|---|
| `SettingsViewModel`, `SettingsWindow` | `SettingsViewModelTests`, `SettingsTests` |
| `SettingsSession`, `JsonSettingsStore` | `SettingsStoreTests`, `StateTests` |
| `EngineCatalog` | `CatalogTests` |
