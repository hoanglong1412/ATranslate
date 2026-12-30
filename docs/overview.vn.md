# Tổng quan

[English](overview.md) · [Tất cả các trang](README.vn.md)

ATranslate là app Windows nằm ở khay hệ thống, dành cho người đọc chữ nước ngoài cả ngày và không muốn rời app đang dùng. Chữ nằm ở đâu cũng dịch được bằng một phím tắt.

![Popup đang hiển thị bản dịch](images/popup.png)

## Ba cách dịch

| Nguồn chữ | Cách làm | Chi tiết |
|---|---|---|
| Tự gõ hoặc dán | Gõ vào popup, bấm **Translate** hoặc Ctrl+Enter | [Dịch](features/translation.vn.md) |
| Đang bôi đen trong app khác | Alt+D | [Chữ bôi đen](features/selection.vn.md) |
| Nhìn thấy trên màn hình, ví dụ trong ảnh | Alt+S rồi kéo một khung | [OCR màn hình](features/screen-ocr.vn.md) |

Cả ba đều hiện kết quả trong cùng một popup và dùng cùng một engine dịch.

## Công nghệ

| Phần | Lựa chọn |
|---|---|
| Nền tảng | .NET 8, C#, Windows 10 phiên bản 2004 (build 19041) trở lên |
| Giao diện | WPF với CommunityToolkit.Mvvm; WinForms chỉ dùng cho icon khay và danh sách màn hình |
| Kết nối các phần | Microsoft.Extensions.DependencyInjection |
| Đọc chữ | UI Automation, clipboard và Windows OCR |
| Dịch | Một endpoint không chính thức của Google Translate, không cần key |
| Test | xUnit và FlaUI |

Lý do chọn nằm ở trang [Quyết định](decisions.vn.md).

## Hiện chưa làm

- Engine khác ngoài Google. GPT, Local AI và Gemini có trong cài đặt nhưng bị khóa.
- Đọc chữ không thuộc hệ Latin trên màn hình.
- Giao diện bằng ngôn ngữ khác tiếng Anh.
- Plugin nạp khi app đang chạy.

## Giới hạn đã biết

- Endpoint của Google không chính thức. Nó có thể từ chối yêu cầu hoặc ngừng hoạt động bất cứ lúc nào.
- Với phím mặc định Alt+S, không chụp được menu đang mở: Windows đóng menu ngay khi phím Alt được nhấn. Phím tắt dạng Ctrl+Shift tránh được việc này.
- Chỉ đọc được chữ trong app chạy với quyền administrator khi ATranslate cũng chạy với quyền đó.
- Một số hành vi chưa từng được kiểm tra trên máy thật; xem [Kiểm thử: chưa kiểm chứng](testing.vn.md#chưa-kiểm-chứng).

## Quyền riêng tư

- Chữ gõ, chữ bôi đen và chữ nhận dạng được chỉ gửi tới engine đang chọn, không gửi đi đâu khác.
- Ảnh màn hình chỉ nằm trong bộ nhớ, không bao giờ được lưu hay gửi đi.
- Không ghi log hay lưu những dữ liệu này. App không có file log.

## Thuật ngữ

| Từ | Nghĩa |
|---|---|
| Popup | Cửa sổ chính, `PopupWindow` |
| Active / inactive | Trạng thái bật / tắt của app, đổi bằng Alt+Q |
| Selection | Chữ đang bôi đen trong app khác |
| Region | Khung người dùng kéo trên màn hình |
| Overlay | Cửa sổ làm tối, phủ lên một màn hình trong lúc chọn vùng |
| Capture | Việc lấy chữ từ selection hoặc region. Kết quả là `TextCapture`: có chữ, có lỗi hoặc đã hủy |
| Engine | Dịch vụ dịch nằm sau `ITranslationEngine` |
| Coordinator | `TranslationCoordinator`, chạy mỗi lúc một lần dịch |
| Port | Interface trong project Application, do project khác cài đặt |
| OCR | Nhận dạng chữ trong ảnh |
| Physical pixel | Pixel thật của màn hình, trước khi Windows phóng to giao diện |
