# Luồng chạy

[English](flows.md) · [Tất cả các trang](README.vn.md)

Những gì diễn ra trong code khi người dùng thao tác. Quy tắc đằng sau từng luồng nằm trong `features/`.

## Khởi động

```mermaid
sequenceDiagram
    participant W as Windows
    participant App
    participant S as SingleInstance
    participant C as Composition
    participant H as HotkeyController
    participant P as PopupWindow
    W->>App: OnStartup(args)
    App->>S: đây có phải bản đầu tiên của thư mục dữ liệu?
    alt đã có bản khác đang chạy
        App->>S: AskFirstToShow
        Note over App: thoát, bản đầu tiên hiện popup của nó
    else bản đầu tiên
        App->>C: Create(thư mục dữ liệu)
        App->>App: áp dụng theme đã lưu, tạo icon khay
        App->>S: Listen: chờ các bản mở sau
        App->>H: Start: đăng ký phím tắt
        App->>P: Reveal
    end
```

Nếu có phím tắt không đăng ký được, khay hệ thống hiện thông báo và app vẫn khởi động tiếp.

## Dịch chữ tự gõ

```mermaid
sequenceDiagram
    actor U as Người dùng
    participant VM as PopupViewModel
    participant TC as TranslationCoordinator
    participant EC as EngineCatalog
    participant E as GoogleTranslateEngine
    U->>VM: Translate hoặc Ctrl+Enter
    Note over VM: ô nhập trống thì dừng ở đây
    VM->>VM: xóa lỗi, IsBusy = true
    VM->>TC: TranslateAsync(chữ, ngôn ngữ)
    TC->>TC: hủy yêu cầu đang chạy, kiểm tra độ dài
    TC->>EC: Current
    EC-->>TC: engine
    TC->>E: TranslateAsync(chữ, ngôn ngữ, token)
    E-->>TC: bản dịch hoặc AppError
    TC-->>VM: kết quả, hoặc null nếu bị thay thế
    VM-->>U: bản dịch hoặc hộp lỗi đỏ
```

`null` nghĩa là đã có yêu cầu mới hơn thay thế. Khi đó yêu cầu cũ không được thay đổi gì, kể cả `IsBusy`.

## Alt+D: dịch chữ bôi đen

```mermaid
sequenceDiagram
    actor U as Người dùng
    participant G as GlobalHotkeyService
    participant H as HotkeyController
    participant VM as PopupViewModel
    participant UC as TranslateSelectionUseCase
    participant R as SelectionReader
    participant App
    U->>G: Alt+D trong app khác
    G->>H: Pressed(TranslateSelection)
    Note over H: bỏ qua khi màn hình cài đặt đang mở
    H->>VM: TranslateSelectionRequested
    VM->>UC: ReadAsync
    UC->>R: ReadAsync
    alt app có focus chạy với quyền administrator
        R-->>VM: SourceAppIsAdministrator
    else UI Automation đọc được selection
        R-->>VM: chữ hoặc NoSelectedText
    else
        R->>R: lưu clipboard, gửi Ctrl+Insert, đọc, khôi phục
        R-->>VM: chữ hoặc lỗi
    end
    alt có chữ
        VM->>VM: điền ô nhập
        VM->>App: ShowRequested
        VM->>VM: dịch như chữ tự gõ
    else có lỗi
        VM->>VM: hiện lỗi, giữ nguyên hai ô
        VM->>App: ShowRequested
    end
```

Popup chỉ hiện sau khi đã đọc xong chữ. Hiện sớm hơn sẽ lấy mất focus của app đang có chữ bôi đen.

## Alt+S: dịch một vùng màn hình

```mermaid
sequenceDiagram
    actor U as Người dùng
    participant VM as PopupViewModel
    participant R as ScreenRegionReader
    participant O as RegionOverlayWindow (mỗi màn hình một cái)
    participant OCR as WindowsOcr
    U->>VM: Alt+S hoặc nút chọn vùng
    VM->>R: ReadAsync, qua TranslateRegionUseCase
    R->>R: ẩn popup, chụp mọi màn hình
    R->>O: mở với ảnh đã đóng băng
    U->>O: kéo một khung
    alt Esc, chuột phải, chỉ nhấp chuột hoặc app bị tắt
        O-->>R: null
        R->>R: hiện lại popup nếu trước đó đang hiện
        R-->>VM: Cancelled: không có gì thay đổi
    else có khung
        O-->>R: vùng tính bằng physical pixel
        R->>OCR: phần ảnh đã cắt
        OCR-->>VM: chữ hoặc lỗi
        Note over VM: tiếp tục như Alt+D
    end
```

Ảnh được chụp trước khi overlay mở, nên những gì người dùng thấy chính là những gì sẽ được đọc.

## Bật và tắt

```mermaid
stateDiagram-v2
    [*] --> Active: khởi động
    Active --> Inactive: Alt+Q hoặc công tắc
    Inactive --> Active: Alt+Q hoặc công tắc
    state Active {
        [*] --> Ready
        Ready --> SettingsOpen: mở cài đặt
        SettingsOpen --> Ready: đóng cài đặt
        SettingsOpen --> WaitingForKeys: nhấp vào ô phím tắt
        WaitingForKeys --> SettingsOpen: bấm phím, Esc hoặc mất focus
    }
```

| Trạng thái | Phím tắt được đăng ký | Phím tắt dịch |
|---|---|---|
| Ready (sẵn sàng) | Cả ba | Hoạt động |
| SettingsOpen (đang mở cài đặt) | Cả ba | Nhận nhưng bỏ qua |
| WaitingForKeys (chờ bấm phím) | Không có | Đi vào ô phím tắt |
| Inactive (đang tắt) | Chỉ phím bật/tắt | Đi tới app khác |

Cũng mở được cài đặt khi app đang tắt; khi đó chỉ phím bật/tắt được đăng ký.

## Hai yêu cầu cùng lúc

```mermaid
sequenceDiagram
    participant VM as PopupViewModel
    participant TC as TranslationCoordinator
    participant E as Engine
    VM->>TC: yêu cầu A
    TC->>E: A
    VM->>TC: yêu cầu B
    TC--xE: hủy A
    TC->>E: B
    TC-->>VM: A = null, bỏ qua
    E-->>TC: trả lời B
    TC-->>VM: B, được hiển thị
```

Một lần capture kết thúc mà không có chữ thì không phải là yêu cầu dịch, nên không ảnh hưởng tới lần dịch đang chạy.
