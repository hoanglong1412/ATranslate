# Cấu hình

[English](configuration.md) · [Tất cả các trang](README.vn.md)

ATranslate có hai file JSON và một tham số dòng lệnh. App không có registry key hay biến môi trường riêng.

| File | Ai ghi | Ở đâu |
|---|---|---|
| `settings.json` | App | Thư mục dữ liệu |
| `engines.json` | Developer | Cạnh chương trình; bản đặt trong thư mục dữ liệu sẽ thay thế nó |

## Thư mục dữ liệu

Mặc định là `%APPDATA%\ATranslate`. `--data-dir <thư mục>` thay thế nó:

```powershell
ATranslate.exe --data-dir C:\temp\atranslate-dev
```

Mỗi thư mục dữ liệu có cài đặt riêng và một bản app riêng. Test dùng cách này để không đụng tới cài đặt thật.

## engines.json

File gốc là `src/ATranslate.Presentation/Config/engines.json`. App đọc file một lần, lúc khởi động.

| Trường | Ý nghĩa |
|---|---|
| `id` | Mã cố định, được lưu trong cài đặt. Không đổi về sau |
| `name` | Tên trên màn hình cài đặt |
| `icon` | Key của một hình trong `Resources/Icons.xaml` |
| `class_handle` | Tên mà class của engine được đăng ký trong `Composition.cs` |
| `enabled` | `false` thì mục này bị mờ |
| `options` | Các giá trị dạng chữ dành cho class của engine |

Google dùng hai option `url` và `client`.

- Mục có `class_handle` chưa được đăng ký sẽ bị khóa, kể cả khi `"enabled": true`. File này không bao giờ khiến app tạo được class khác.
- Nếu file bị thiếu hoặc hỏng, không engine nào dùng được và mọi lần dịch báo không kết nối được dịch vụ.
- Bản trong thư mục dữ liệu thay thế toàn bộ danh sách; hai file không được gộp lại.
- Cho phép có comment và dấu phẩy cuối.

### Ví dụ: dùng server trên máy

Đặt file `engines.json` này vào thư mục dữ liệu rồi mở lại app. Server phải trả lời theo định dạng ở trang [Dịch](features/translation.vn.md#engine-google).

```json
[
  {
    "id": "google",
    "name": "Local stub",
    "icon": "IconGoogle",
    "class_handle": "GoogleTranslateEngine",
    "enabled": true,
    "options": { "url": "http://localhost:5005/t", "client": "test" }
  }
]
```

## settings.json

App ghi lại toàn bộ file sau mỗi thay đổi. Hãy thoát app trước khi sửa file.

```json
{
  "Version": 1,
  "EngineId": "google",
  "ToggleHotkey": { "Modifiers": "Alt", "Key": 81 },
  "SelectionHotkey": { "Modifiers": "Alt", "Key": 68 },
  "RegionHotkey": { "Modifiers": "Control, Shift", "Key": 83 },
  "SourceLanguage": "en",
  "TargetLanguage": "vi",
  "Theme": "Dark",
  "PopupPosition": { "X": 1400, "Y": 560 }
}
```

| Trường | Giá trị |
|---|---|
| `Version` | Phiên bản định dạng của file, hiện là 1 |
| `EngineId` | Một `id` trong `engines.json` |
| `...Hotkey` | `Modifiers`: `Alt`, `Control`, `Shift`, `Win`, cách nhau bằng dấu phẩy. `Key`: mã virtual-key của Win32 |
| `SourceLanguage` | Một mã trong `languages.json`, hoặc `auto` |
| `TargetLanguage` | Một mã trong `languages.json` |
| `Theme` | `Dark` hoặc `Light` |
| `PopupPosition` | Góc trên bên trái tính bằng physical pixel, hoặc `null` để dùng vị trí mặc định |

### Khi file có vấn đề

| Vấn đề | Kết quả |
|---|---|
| Thiếu file, không phải JSON hợp lệ, hoặc có giá trị sai kiểu hay tên không tồn tại | Dùng mặc định toàn bộ |
| `Version` khác với app | Dùng mặc định toàn bộ |
| Thiếu một trường, hoặc phím tắt không hợp lệ | Chỉ trường đó dùng mặc định |
| Ngôn ngữ hoặc engine không tồn tại | Dùng giá trị mặc định hoặc engine dùng được |

App ghi vào `settings.json.tmp` rồi mới đổi tên, nên có bị tắt đột ngột cũng không để lại file dở dang.
