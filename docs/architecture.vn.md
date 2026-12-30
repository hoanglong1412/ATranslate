# Kiến trúc

[English](architecture.md) · [Tất cả các trang](README.vn.md)

ATranslate theo Clean Architecture: các quy tắc của app không biết gì về Windows, WPF hay Google. Trình biên dịch bảo đảm điều đó, vì mỗi tầng là một project.

## Các project

```mermaid
flowchart TD
    P["<b>Presentation</b><br/>cửa sổ WPF, view model, khay<br/>tạo ra ATranslate.exe"]
    I["<b>Infrastructure</b><br/>Google, OCR, phím tắt,<br/>clipboard, file"]
    A["<b>Application</b><br/>use case và port"]
    D["<b>Domain</b><br/>dữ liệu và quy tắc thuần"]
    P --> A
    P --> D
    P -->|"chỉ để kết nối các phần"| I
    I --> A
    I --> D
    A --> D
```

Mũi tên nghĩa là "tham chiếu tới". `ArchitectureTests` sẽ báo lỗi nếu một project có thêm tham chiếu khác.

| Project | Target | Đặt ở đây |
|---|---|---|
| `ATranslate.Domain` | `net8.0` | Dữ liệu và quy tắc không cần gì khác: phím tắt, ngôn ngữ, cài đặt, lỗi, tọa độ màn hình |
| `ATranslate.Application` | `net8.0` | Những việc app làm, và các interface (port) cần cho việc đó |
| `ATranslate.Infrastructure` | Windows | Mọi thứ giao tiếp với Windows, mạng hoặc ổ đĩa |
| `ATranslate.Presentation` | Windows | Mọi thứ người dùng nhìn thấy |

`net8.0` không có API của Windows, nên Domain và Application không thể vô tình dùng tới. Nhờ vậy unit test cũng thay được mọi port bằng bản giả.

## Các port

Tất cả nằm trong `Application/Ports.cs`.

| Port | Class cài đặt | Nhiệm vụ |
|---|---|---|
| `ITranslationEngine` | `GoogleTranslateEngine` | Dịch một đoạn chữ |
| `ITranslationEngineSource` | `EngineCatalog` | Cho biết engine đang dùng |
| `ITranslationEngineList` | `EngineCatalog` | Liệt kê engine cho màn hình cài đặt |
| `ISelectionReader` | `SelectionReader` | Đọc chữ đang bôi đen trong app có focus |
| `IScreenTextReader` | `ScreenRegionReader` | Cho người dùng chọn vùng rồi đọc chữ trong đó |
| `IOcrEngine` | `WindowsOcr` | Đọc chữ trong ảnh |
| `ISettingsStore` | `JsonSettingsStore` | Đọc và lưu cài đặt |
| `IHotkeyService` | `GlobalHotkeyService` | Đăng ký phím tắt toàn cục |

`ScreenRegionReader` nằm ở Presentation chứ không ở Infrastructure, vì nó mở cửa sổ. `IElevationDetector` chỉ phục vụ cách Infrastructure đọc chữ bôi đen, nên được khai báo ngay tại đó.

## File nào ở đâu

Đường dẫn tính từ `src/`.

### Domain

| File | Chứa |
|---|---|
| `Errors.cs` | `AppError`, `TextCapture`, `TranslationOutcome` |
| `Hotkeys.cs` | `Hotkey`, `HotkeyAction`, `DefaultHotkeys` |
| `Languages.cs` | `Language`, `LanguagePair` |
| `Settings.cs` | `AppSettings`, `AppTheme` |
| `Screens.cs` | `PixelRect`, quy đổi tỉ lệ cho overlay, vị trí popup |

### Application

| File | Chứa |
|---|---|
| `HotkeyController.cs` | Trạng thái bật/tắt, và phím tắt nào đang được đăng ký |
| `TranslationCoordinator.cs` | Mỗi lúc một lần dịch, timeout và giới hạn độ dài |
| `UseCases.cs` | Lấy chữ từ selection hoặc region. Các use case này không dịch |
| `SettingsSession.cs` | Cài đặt trong bộ nhớ; mỗi thay đổi được lưu ngay |

### Infrastructure

| File | Chứa |
|---|---|
| `Engines/EngineCatalog.cs` | Đọc `engines.json` và tạo engine đang chọn |
| `Engines/GoogleTranslateEngine.cs` | Gửi HTTP request và đọc câu trả lời |
| `Engines/LanguageCatalog.cs`, `languages.json` | Danh sách ngôn ngữ, đóng gói trong chương trình |
| `Ocr/WindowsOcr.cs` | Windows OCR |
| `Windows/SelectionReader.cs` | UI Automation, sau đó Ctrl+Insert |
| `Windows/ClipboardSnapshot.cs` | Lưu và khôi phục clipboard |
| `Windows/ElevationDetector.cs` | Xác định app có focus có chạy với quyền administrator không |
| `Windows/GlobalHotkeyService.cs` | `RegisterHotKey` của Win32 |
| `JsonSettingsStore.cs` | `settings.json` |

### Presentation

| File | Chứa |
|---|---|
| `App.xaml.cs` | Khởi động, thoát, và liên kết giữa khay, popup và cài đặt |
| `Composition.cs` | Toàn bộ dependency injection |
| `ViewModels/` | Trạng thái và command của popup và màn hình cài đặt |
| `Views/` | Cửa sổ: bố cục, vị trí, kéo thả, bắt phím |
| `Services/ScreenRegionReader.cs` | Chụp màn hình và các overlay |
| `Services/TrayIcon.cs` | Icon khay, menu và thông báo |
| `Services/TypeAheadKeys.cs` | Không cho UniKey can thiệp vào danh sách ngôn ngữ |
| `Services/SingleInstance.cs` | Mỗi thư mục dữ liệu chỉ một bản chạy |
| `Services/ThemeService.cs`, `Themes/` | Hai theme và style của các control |
| `Services/Strings.cs`, `Resources/Strings.resx` | Mọi chữ người dùng nhìn thấy |
| `Resources/Icons.xaml`, `Resources/AppIcons/` | Icon nét; icon chương trình và icon khay |
| `Config/engines.json` | Danh sách engine, được chép ra cạnh chương trình |

## Các phần kết nối với nhau thế nào

- **`Composition.cs` là nơi duy nhất nối port với class cài đặt.** Muốn thay cách cài đặt, sửa dòng tương ứng ở đó.
- Hầu hết đều là singleton. `SettingsWindow` và `SettingsViewModel` là transient: mỗi lần mở tạo mới.
- **MVVM:** view bind vào view model. View model không bao giờ tham chiếu tới view; nó phát event như `ShowRequested`, và `App` hiện cửa sổ.
- **Lỗi là giá trị.** Code có thể thất bại theo cách đoán trước được sẽ trả `AppError` trong `TextCapture` hoặc `TranslationOutcome`. Exception được bắt ngay tại nơi phát sinh, trong Infrastructure hoặc `ScreenRegionReader`. Chỉ việc hủy mới ném exception.

## Thread

- `GlobalHotkeyService`, `SelectionReader`, clipboard và mọi cửa sổ thuộc về UI thread.
- Lời gọi UI Automation chạy ở thread nền, vì nó phải chờ app kia trả lời.
- `SingleInstance` gọi lại trên thread của pool, nên `App` quay về UI thread qua `Dispatcher`.
- Không có lock: `HotkeyController`, `TranslationCoordinator` và các view model chỉ được dùng từ UI thread.

## Tọa độ

Vị trí trên màn hình tính bằng **physical pixel** của toàn bộ desktop, và có thể âm nếu màn hình nằm bên trái hoặc phía trên màn hình chính. WPF dùng đơn vị 1/96 inch. Chỉ quy đổi ở khâu cuối cùng, bằng `ScreenMapping`.
