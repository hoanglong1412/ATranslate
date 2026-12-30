# ATranslate

Ứng dụng Windows nằm ở khay hệ thống, dịch chữ bạn gõ, chữ đang bôi đen trong app khác, hoặc chữ trên màn hình.

[English](README.md) · [Tài liệu cho developer](docs/README.vn.md)

![Popup đang hiển thị bản dịch](docs/images/popup.png)

## Mục lục

- [Cài đặt và chạy](#cài-đặt-và-chạy)
- [Phím tắt](#phím-tắt)
- [Dịch chữ tự gõ](#dịch-chữ-tự-gõ)
- [Dịch chữ đang bôi đen](#dịch-chữ-đang-bôi-đen)
- [Dịch chữ trên màn hình](#dịch-chữ-trên-màn-hình)
- [Cửa sổ popup](#cửa-sổ-popup)
- [Biểu tượng khay hệ thống](#biểu-tượng-khay-hệ-thống)
- [Cài đặt trong app](#cài-đặt-trong-app)
- [Xử lý lỗi](#xử-lý-lỗi)
- [Quyền riêng tư](#quyền-riêng-tư)

## Cài đặt và chạy

Cần có:

- Windows 10 (phiên bản 2004) trở lên
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- bộ nhận dạng chữ (OCR) tiếng Anh, nếu dùng dịch màn hình

```powershell
dotnet run --project src/ATranslate.Presentation
```

Nếu khi dịch màn hình app báo thiếu bộ nhận dạng, hãy thêm gói ngôn ngữ tiếng Anh trong Windows Settings, hoặc chạy lệnh sau trong PowerShell với quyền administrator:

```powershell
Add-WindowsCapability -Online -Name 'Language.OCR~~~en-US~0.0.1.0'
```

## Phím tắt

| Phím tắt | Chức năng |
|---|---|
| Alt+D | Dịch chữ đang bôi đen trong app bất kỳ |
| Alt+S | Kéo chọn một vùng màn hình và dịch chữ trong đó |
| Alt+Q | Bật hoặc tắt app |

Mặc định dịch từ tiếng Anh sang tiếng Việt.

## Dịch chữ tự gõ

1. Gõ hoặc dán vào ô trên.
2. Chọn ngôn ngữ nguồn và đích.
3. Bấm **Translate** hoặc Ctrl+Enter. Bản dịch hiện ở ô dưới.

Nút đảo (⇄) đổi chỗ hai ngôn ngữ, đưa bản dịch lên ô nhập và dịch ngay. Nút bị mờ khi nguồn là **Auto-detect**, khi đang dịch và khi app đang tắt.

![Gõ, dịch và đảo ngôn ngữ](docs/images/translate.gif)

## Dịch chữ đang bôi đen

1. Bôi đen chữ trong app khác.
2. Bấm **Alt+D**.

Popup hiện lên trước với đoạn chữ và bản dịch.

![Bôi đen chữ trong trình soạn thảo rồi dịch bằng phím tắt](docs/images/selection.gif)

Nếu app phải dùng tới clipboard, nội dung cũ sẽ được trả lại. Không đọc được chữ trong app chạy với quyền administrator.

## Dịch chữ trên màn hình

1. Bấm **Alt+S**, hoặc nút chọn vùng cạnh ô ngôn ngữ đích.
2. Màn hình đứng hình và tối đi. Kéo chuột qua đoạn chữ.
3. Thả chuột. App đọc chữ rồi dịch.

Bấm **Esc** hoặc chuột phải để huỷ.

![Kéo khung chọn vùng chữ trên màn hình](docs/images/region.gif)

- Chỉ nhận dạng được chữ tiếng Anh (chữ Latin).
- Alt+S không chụp được menu đang mở, vì phím Alt làm menu đóng lại. Nếu cần, hãy đổi sang phím tắt dạng Ctrl+Shift trong cài đặt.

## Cửa sổ popup

| Nút | Tác dụng |
|---|---|
| Công tắc Active | Bật hoặc tắt app, giống Alt+Q |
| Ghim | Giữ popup trên các cửa sổ khác cho tới khi thoát app |
| Mặt trời / mặt trăng | Đổi giao diện tối và sáng |
| Thanh trượt | Mở cài đặt |
| × | Ẩn popup xuống khay hệ thống; app vẫn chạy |
| Nút sao chép | Sao chép nội dung của ô đó |

Kéo thanh tiêu đề để di chuyển popup; lần sau nó mở lại đúng chỗ. Kéo cạnh để đổi kích thước.

![Giao diện sáng](docs/images/light.png)

Khi app đang tắt, chỉ còn Alt+Q hoạt động; nút Translate và nút chọn vùng bị mờ.

## Biểu tượng khay hệ thống

Biểu tượng là chữ "A" của ATranslate: có màu khi app bật, màu xám khi tắt, có bản riêng cho taskbar tối và sáng. Nhấp đúp để mở popup. Chuột phải để chọn **Show** hoặc **Exit**. Mở app thêm lần nữa cũng làm popup hiện ra.

## Cài đặt trong app

![Màn hình cài đặt](docs/images/settings.png)

- **Translation engine:** hiện chỉ Google Translate dùng được.
- **Hotkeys:** nhấp vào ô rồi bấm tổ hợp phím mới. Tổ hợp phải có Ctrl, Alt hoặc Win. Bấm Esc để huỷ.
- **Restore default hotkeys** khôi phục Alt+Q, Alt+D và Alt+S.

Cài đặt được lưu ở `%APPDATA%\ATranslate\settings.json`. Muốn dùng thư mục khác, chạy app với `--data-dir <thư mục>`.

## Xử lý lỗi

Lỗi hiện trong hộp đỏ phía trên ô bản dịch. **Try again** dịch lại nội dung ô nhập.

![Thông báo lỗi kèm nút Try again](docs/images/error.png)

| Thông báo hoặc hiện tượng | Cách xử lý |
|---|---|
| *Google refused the request* | Đợi một lúc rồi thử lại |
| *The translation service cannot be reached* hoặc *The request timed out* | Kiểm tra mạng; mỗi yêu cầu được chờ 10 giây |
| Báo văn bản quá dài | Mỗi lần dịch tối đa 5000 ký tự |
| *No selected text was found* | Bôi đen lại rồi bấm Alt+D |
| Phím tắt không chạy và có thông báo nêu tên phím | App khác đang giữ phím đó; đổi phím trong cài đặt |
| Phím tắt không chạy | Kiểm tra app đang bật và màn hình cài đặt đã đóng |

## Quyền riêng tư

Chữ bôi đen, chữ gõ và chữ nhận dạng được gửi tới Google Translate qua một địa chỉ không chính thức, có thể ngừng hoạt động bất cứ lúc nào. Ảnh chụp màn hình chỉ nằm trong bộ nhớ, không được gửi đi hay lưu lại.
