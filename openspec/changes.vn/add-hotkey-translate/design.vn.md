# Design

## Context

- App đang là template WPF trống trên .NET 8. Chưa có test nào.
- Build phải qua kiểm tra format, không warning ở cả Debug và Release.
- Máy phát triển: Windows 10 build 19045, đã cài bộ nhận diện OCR tiếng Anh.
- Lý do làm xem `proposal.md`, hành vi yêu cầu xem `specs/`.

### Spike result: Google endpoint (2026-12-29)

| Request | Kết quả |
|---|---|
| `client=gtx`, POST và GET | 429, trang "automated queries" |
| `client=dict-chrome-ex`, GET | 200 |
| `client=dict-chrome-ex`, POST, tự nhận diện, hai dòng | 200, giữ xuống dòng |
| `client=dict-chrome-ex`, POST, 4.995 ký tự | 200 |

Endpoint dùng được với `client=dict-chrome-ex`. Đây là endpoint không chính thức, có thể ngừng bất cứ lúc nào.

## Goals / Non-Goals

**Goals:**
- MVVM và Clean Architecture, ranh giới được compiler bảo đảm.
- Thêm engine, nút, theme hoặc ngôn ngữ giao diện mà không sửa code xử lý sẵn có.
- Có unit test, integration test và E2E test.

**Non-Goals:**
- Hệ thống plugin nạp DLL engine lúc chạy.
- Ngôn ngữ giao diện thứ hai hoặc theme thứ ba trong change này.

## Decisions

### 1. Four projects

```
src/
├── ATranslate.Domain/           ngôn ngữ, phím tắt, cài đặt, lỗi
├── ATranslate.Application/      use case và port (interface)
├── ATranslate.Infrastructure/   engine, OCR, phím tắt, clipboard, file JSON
└── ATranslate.Presentation/     app WPF, build ra ATranslate.exe
    ├── Views/
    ├── ViewModels/
    ├── Themes/
    ├── Resources/               chữ giao diện và icon
    └── Config/engines.json
tests/
├── ATranslate.UnitTests/
├── ATranslate.IntegrationTests/
└── ATranslate.E2ETests/
```

```
Presentation ──> Application ──> Domain
     │                ▲
     └──> Infrastructure      (chỉ dùng để ghép các phần)
```

- Domain và Application dùng `net8.0`, nên không gọi được Windows hay WPF.
- Các project còn lại dùng `net8.0-windows10.0.19041.0` để có Windows OCR. Đường dẫn output đổi theo.
- Loại: một project chia folder. Không có gì ngăn view model gọi thẳng Windows.

### 2. MVVM and wiring

- Dùng CommunityToolkit.Mvvm cho property và command. Loại: tự viết `INotifyPropertyChanged`.
- Dùng Microsoft.Extensions.DependencyInjection, ghép trong `App.OnStartup`. Loại: tạo service trong view model.
- View chỉ chứa hành vi cửa sổ. View model không tham chiếu view.

### 3. Translation engines

- Một port `ITranslationEngine`: nhận chữ và cặp ngôn ngữ, trả bản dịch hoặc lỗi có phân loại.
- `engines.json` đi kèm app, liệt kê từng engine:

| Trường | Ý nghĩa |
|---|---|
| `id` | Khóa cố định lưu trong cài đặt |
| `name` | Tên hiện trong cài đặt |
| `icon` | File icon |
| `class_handle` | Tên class engine xử lý nó |
| `enabled` | `false` thì hiện nhưng disable |
| `options` | Tham số cho class đó, ví dụ `url`, `client` |

- `class_handle` chỉ khớp với class đã đăng ký lúc khởi động. Tên lạ thì mục đó bị disable.
- Loại: tạo bất kỳ type nào ghi trong file, vì file config có thể chạy code tùy ý.
- Loại: dùng `enum` liệt kê engine, vì đổi tên hay bật engine phải sửa code.
- Thêm engine mới cần: một class, một dòng đăng ký, một mục JSON.

### 4. Google engine

- Gửi POST, chữ nằm trong body, `client` lấy từ `options`. Loại: GET, chữ dài làm URL quá dài.
- Trả về 429 hoặc HTML thì thành lỗi "bị từ chối". Không tự thử lại.
- Danh sách ngôn ngữ là file JSON nằm trong app. Loại: tải lúc khởi động, vì mất mạng là hỏng.
- Một coordinator hủy request cũ và bỏ qua câu trả lời đến muộn. Loại: xếp hàng đợi.

### 5. JSON configuration

| File | Vị trí | Ai ghi |
|---|---|---|
| `engines.json` | cạnh file exe | developer |
| `settings.json` | `%APPDATA%\ATranslate\` | app |

- `settings.json` chứa id engine, phím tắt, ngôn ngữ, theme, vị trí popup và phiên bản định dạng.
- Ghi ra file tạm rồi mới thay, nên app crash cũng không để lại file dở dang.
- Tham số `--data-dir` đổi chỗ tìm cả hai file, để test không đụng cài đặt thật.
- Loại: registry và .NET user settings, vì khó xem và sửa bằng tay.

### 6. UI that is easy to extend

- **Nút:** nút trên tiêu đề lấy từ danh sách trong view model: icon, khóa tooltip, command. Loại: nút cố định trong XAML.
- **Theme:** mỗi theme là một resource dictionary cùng bộ key. View dùng `DynamicResource`. Có test so bộ key.
- **Đa ngôn ngữ:** mọi chữ giao diện nằm trong `.resx`, đọc qua một service. Hiện chỉ có tiếng Anh.
- **Kính mờ:** nền bo góc gần đục (94%), có ánh sáng vẽ bên trong cửa sổ và bóng đổ; không blur. Windows 10 không blur được sau góc bo, và chủ dự án (dùng Windows 10) chọn góc bo. Loại: blur với cửa sổ vuông; backdrop của Windows 11, không có ở đây.

### 7. Hotkeys, tray and single instance

- Dùng `RegisterHotKey` trên một cửa sổ ẩn. Loại: keyboard hook, vì đọc mọi phím và dễ bị antivirus cảnh báo.
- Khi ô cài đặt đang chờ phím, tạm hủy đăng ký phím tắt để ô nhận được phím.
- Khi màn hình cài đặt đang mở, phím dịch vẫn đăng ký nhưng bị bỏ qua.
- Icon khay: `NotifyIcon` của WinForms. Loại: thư viện khay của bên thứ ba.
- Một instance: mutex có tên, kèm event có tên để bảo instance đầu hiện popup.

### 8. Reading the selection

1. App đang dùng chạy quyền admin mà ATranslate thì không: báo và dừng.
2. Hỏi UI Automation lấy chữ đang chọn. Cách này không đụng bàn phím hay clipboard.
3. Nếu không hỗ trợ: lưu clipboard, gửi Ctrl+Insert, đọc, rồi trả clipboard về như cũ.

- Loại: Ctrl+C, vì ngắt chương trình đang chạy trong terminal.

### 9. Screen region and OCR

- Chụp mọi màn hình trước, rồi mới hiện lớp phủ, để menu vẫn còn trong hình.
- Popup được loại khỏi ảnh chụp trong lúc đang ẩn. Loại: chờ nó biến mất rồi mới chụp.
- Mỗi màn hình một lớp phủ, nhận biết DPI riêng, dùng chung một vùng chọn theo pixel thật.
- Windows OCR tiếng Anh. Loại: Tesseract, vì thêm file native và dung lượng.
- Ảnh chỉ nằm trong bộ nhớ.

### 10. Tests

| Loại | Kiểm tra gì | Công cụ | Chạy khi |
|---|---|---|---|
| Unit | Domain, use case, view model với fake | xUnit | script test |
| Integration | File JSON, danh mục engine, engine Google với HTTP giả, OCR trên ảnh mẫu | xUnit | script test |
| E2E | App đã build, trên mẫu txt, md, html, ảnh | xUnit, FlaUI | script test |

- Các script trong `scripts/checks/`, chạy khi cần, theo quy định của `scripts/CLAUDE.md`:

| Script | Chạy gì |
|---|---|
| `test.unit.ps1` | unit test |
| `test.integration.ps1` | integration test |
| `test.e2e.ps1` | E2E; thêm `-Live` thì chạy cả smoke test gọi thật |

- Pipeline của hook và `on-push.yml` chỉ chạy format và build; `test.yml` chạy toàn bộ test ở mỗi lần push.
- E2E trỏ `url` của engine Google vào server giả trên máy qua `--data-dir`, nên kết quả ổn định.
- Một smoke test gọi Google thật. Nó và E2E chỉ chạy khi script tương ứng yêu cầu.
- Loại: mọi E2E gọi Google thật, vì Google có thể từ chối hoặc đổi cách dịch.
- Loại: WinAppDriver, cần server riêng và không còn được phát triển tích cực.
- Máy không có OCR tiếng Anh thì bỏ qua test OCR, có thông báo.

### 11. Sequence of one translation

Mũi tên liền là lời gọi. Mũi tên đứt là giá trị trả về và data binding.

```
User          IHotkey          Popup            Popup       TranslateSelection      ISelection         ITranslation       Google
              Service         Window          ViewModel           UseCase             Reader              Engine
  |              |               |                |                  |                   |                   |               |
  | 1. Alt+D     |               |                |                  |                   |                   |               |
  |------------->|               |                |                  |                   |                   |               |
  |              | 2. báo phím   |                |                  |                   |                   |               |
  |              |------------------------------->|                  |                   |                   |               |
  |              |               |                | 3. ExecuteAsync  |                   |                   |               |
  |              |               |                |----------------->|                   |                   |               |
  |              |               |                |                  | 4. ReadAsync      |                   |               |
  |              |               |                |                  |------------------>|                   |               |
  |              |               |                |                  | 5. chữ hoặc lỗi   |                   |               |
  |              |               |                |                  |< - - - - - - - - -|                   |               |
.. alt: không có chữ ...........................................................................................................
  |              |               |                |                  |                   |                   |               |
  |              |               |                | 6. lỗi           |                   |                   |               |
  |              |               |                |< - - - - - - - - |                   |                   |               |
  |              |               | 7. hộp đỏ      |                  |                   |                   |               |
  |              |               |< - - - - - - - |                  |                   |                   |               |
.. else: có chữ ................................................................................................................
  |              |               |                |                  |                   |                   |               |
  |              |               |                | 8. chữ đã chọn   |                   |                   |               |
  |              |               |                |< - - - - - - - - |                   |                   |               |
  |              |               | 9. input, bận  |                  |                   |                   |               |
  |              |               |< - - - - - - - |                  |                   |                   |               |
  |              |               |                |                  | 10. TranslateAsync|                   |               |
  |              |               |                |                  |-------------------------------------->|               |
  |              |               |                |                  |                   |                   | 11. POST      |
  |              |               |                |                  |                   |                   |-------------->|
  |              |               |                |                  |                   |                   | 12. trả lời   |
  |              |               |                |                  |                   |                   |< - - - - - - -|
  |              |               |                |                  | 13. bản dịch/lỗi  |                   |               |
  |              |               |                |                  |< - - - - - - - - - - - - - - - - - - -|               |
  |              |               |                | 14. kết quả      |                   |                   |               |
  |              |               |                |< - - - - - - - - |                   |                   |               |
  |              |               | 15. output     |                  |                   |                   |               |
  |              |               |< - - - - - - - |                  |                   |                   |               |
.. end .........................................................................................................................
  |              |               |                |                  |                   |                   |               |
```

- Popup hiện ra ở bước 7 hoặc bước 9. View model không bao giờ gọi view.
- **Alt+S:** bước 4-5 đổi thành: chụp màn hình, người dùng kéo vùng, OCR trả về chữ.
- **Nút Translate:** bắt đầu từ bước 3 với chữ trong ô input.
- **Khi implement:** use case trả về sau bước 8; sau đó view model gọi `TranslationCoordinator` để làm các bước 10-14.
- **Có yêu cầu mới trước bước 13:** yêu cầu cũ bị hủy, câu trả lời của nó bị bỏ qua.
- **Quá 10 giây không trả lời:** bước 13 trả về lỗi timeout, hiện trong hộp đỏ.

## Risks / Trade-offs

| Rủi ro | Cách giảm | Cách kiểm tra |
|---|---|---|
| Google chặn cả `dict-chrome-ex` | `client`, `url` nằm trong config; engine thay được | smoke test gọi thật |
| Có app không hỗ trợ cả UI Automation lẫn Ctrl+Insert | hộp lỗi; sau này thêm luật riêng từng app | spike: Notepad, Edge, Chrome, Word, Terminal, VS Code |
| Trả clipboard bị mất định dạng đặc biệt | dùng UI Automation trước, ít khi phải trả | spike với chữ, ảnh, file |
| Alt+D có thể không tới khi đang ở cửa sổ admin | xác minh trước khi làm thông báo | spike |
| Chữ phía sau lộ qua lớp kính | lớp phủ 94% | xem cả hai theme trên nền nhiều chữ |
| Chọn lệch vùng khi các màn hình khác DPI | tính theo pixel thật | unit test với bố cục màn hình giả lập |
| Chữ nhỏ đọc kém | phóng to vùng trước khi OCR | ảnh mẫu |
| Ảnh lớn hơn 10.000 px | thu nhỏ lại | unit test |

Mỗi spike chạy ở đầu slice cần nó. Kết quả được ghi vào đây trước khi làm slice đó.

### Spike result (2026-12-29)

Không có desktop Windows 10. Các spike chạy trên runner `windows-latest` của GitHub và trong Wine.

| Spike | Kết quả | Chưa kiểm chứng |
|---|---|---|
| 3.2 Blur | Không thử trên Windows 10: chủ dự án chọn góc bo không blur nên code blur đã bị xoá | Độ dễ đọc trên nền nhiều chữ ở desktop thật |
| 5.1 Selection | Notepad (txt, md), Edge (html) và editor WinForms đạt; cửa sổ không có text pattern đạt qua Ctrl+Insert | Word, VS Code, Chrome, Windows Terminal |
| 6.1 Clipboard | Text, ảnh và danh sách file còn nguyên sau khi sao lưu và khôi phục | Định dạng chỉ có GDI handle (ví dụ metafile đơn thuần) bị mất |
| 6.1 Administrator | Runner không tách UAC nên không tạo được cặp app thường và app admin | Thông báo administrator trên desktop thật |
| 7.1 Freeze | Chụp màn hình trước khi mở overlay; popup bị loại khỏi ảnh và ẩn trước | Menu đang mở thật khi bấm Alt+S |

## Migration Plan

- Đổi tên project `src/ATranslate` thành `src/ATranslate.Presentation`.
- `MainWindow` và `StartupUri` được thay bằng popup và `App.OnStartup`.
- `CLAUDE.md` cập nhật cấu trúc mới, đường dẫn output và lệnh test.
- `scripts/README.md` mô tả các script test.
- Rollback: revert nhánh. Chưa có dữ liệu người dùng nào.
