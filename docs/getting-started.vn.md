# Bắt đầu

[English](getting-started.md) · [Tất cả các trang](README.vn.md)

## Cần có

- Windows 10 phiên bản 2004 (build 19041) trở lên. Chạy và test cần Windows; [build thì làm được cả trên Linux](#build-trên-linux).
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), bản 8.0.301 hoặc bản 8.0 mới hơn. `global.json` không chấp nhận .NET 9 trở lên.
- Git, và Windows PowerShell 5.1 có sẵn trong Windows.
- Visual Studio 2022, Rider hoặc VS Code. Editor nào cũng được.
- Để dùng Alt+S: bộ nhận dạng chữ (OCR) tiếng Anh. Cài trong PowerShell với quyền administrator:

```powershell
Add-WindowsCapability -Online -Name 'Language.OCR~~~en-US~0.0.1.0'
```

## Chạy lần đầu

Từ thư mục gốc của repo:

```powershell
dotnet build
dotnet run --project src/ATranslate.Presentation -- --data-dir C:\temp\atranslate-dev
```

1. Popup mở ở góc dưới bên phải màn hình chính, và chữ "A" xuất hiện ở khay hệ thống.
2. Gõ `Good morning` rồi bấm **Translate**. Bản tiếng Việt hiện ở dưới.
3. Bôi đen chữ trong trình duyệt rồi bấm Alt+D.
4. Bấm Alt+S rồi kéo qua một đoạn chữ tiếng Anh.
5. Muốn thoát, bấm chuột phải vào icon khay và chọn **Exit**. Nút × chỉ ẩn popup.

`--data-dir` tách cài đặt lúc phát triển khỏi cài đặt thật, và cho phép bản đang phát triển chạy song song với bản đã cài. Nếu không có, app dùng `%APPDATA%\ATranslate`. Hai bản chạy cùng lúc vẫn tranh nhau các phím tắt giống nhau.

Lần build đầu tiên cũng bật Git hook kiểm tra mỗi commit. Xem [Kiểm tra](development.vn.md#kiểm-tra).

## Debug

- Đặt `ATranslate.Presentation` làm startup project rồi bấm F5. Thêm `--data-dir <thư mục>` vào tham số debug.
- Chương trình bắt đầu ở `App.OnStartup` (`App.xaml.cs`). Trong mã nguồn không có `StartupUri` và cũng không có `Main`.
- Nên đặt breakpoint đầu tiên ở `PopupViewModel.TranslateAsync` cho mọi lần dịch, và `HotkeyController.OnPressed` cho phím tắt.
- Khi breakpoint dừng giữa Alt+D, debugger chiếm focus nên `SelectionReader` sẽ đọc nhầm cửa sổ. Hãy dừng sau khi `ReadAsync` trả về.
- Muốn thử các lỗi mà không cần Google, trỏ app tới server trên máy; xem [Cấu hình](configuration.vn.md#ví-dụ-dùng-server-trên-máy).

File chạy sau khi build là `src/ATranslate.Presentation/bin/Debug/net8.0-windows10.0.19041.0/ATranslate.exe`.

## Build trên Linux

```sh
dotnet build -p:EnableWindowsTargeting=true
```

Dùng SDK của Microsoft: bản của Ubuntu không có WPF. Git hook cần `powershell.exe` nên không chạy được; hãy tự kiểm tra định dạng bằng `dotnet format --verify-no-changes`. Có thể thử app ở mức hạn chế [bằng Wine](testing.vn.md#thử-app-bằng-wine).

## Lỗi hay gặp

| Hiện tượng | Nguyên nhân và cách xử lý |
|---|---|
| Build báo `ATranslate.exe` đang được dùng | App vẫn chạy ở khay hệ thống. Thoát từ menu của icon khay |
| Mở app chỉ thấy popup cũ hiện ra | Mỗi thư mục dữ liệu chỉ cho một bản chạy. Thoát bản đầu, hoặc dùng `--data-dir` khác |
| `dotnet` báo không có SDK phù hợp | Cài .NET 8 SDK, bản 8.0.301 trở lên |
| Script bị execution policy chặn | `Set-ExecutionPolicy -Scope CurrentUser RemoteSigned` |
| Có thông báo không đăng ký được phím tắt | Chương trình khác đang giữ phím đó, có thể là một ATranslate khác |
| Alt+S yêu cầu cài gói tiếng Anh | Cài bộ nhận dạng như ở trên |
| "Google refused the request" | Gửi quá nhiều yêu cầu. Đợi một lúc, hoặc dùng server trên máy |
| Build được, nhưng commit hoặc CI lỗi vì một cảnh báo | `dotnet build` chấp nhận cảnh báo, còn [các bước kiểm tra](development.vn.md#kiểm-tra) thì không |
