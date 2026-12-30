# Dịch một vùng màn hình

[English](screen-ocr.md) · [Tất cả các trang](../README.vn.md)

Alt+S, hoặc nút chọn vùng, làm các màn hình đứng hình. Người dùng kéo một khung, app nhận dạng chữ trong đó rồi dịch.

![Kéo khung chọn vùng chữ trên màn hình](../images/region.gif)

## Quy tắc

### Chọn vùng

- Mọi màn hình tối đi và hiển thị hình ảnh tại thời điểm bấm phím. Màn hình thay đổi sau đó không ảnh hưởng.
- Popup được ẩn trong lúc này và không bao giờ lọt vào ảnh.
- Khung có thể nằm trên màn hình bất kỳ hoặc trải qua nhiều màn hình, với tỉ lệ phóng to bất kỳ. App đọc đúng phần chữ nằm trong khung.
- Bấm Alt+S lần nữa khi đang chọn thì không có gì thay đổi.

### Hủy

- Esc, chuột phải, nhấp mà không kéo (dưới 4 pixel theo một trong hai chiều) và tắt app đều hủy việc chọn.
- Hủy thì không báo lỗi, và popup trở lại như trước.

### Đọc chữ

- Chữ nhận dạng được thay nội dung ô nhập và được dịch ngay. Các dòng xếp từ trên xuống dưới.
- Luôn dùng bộ nhận dạng **tiếng Anh** (`en-US`), dù chọn ngôn ngữ nguồn nào. Khi dịch thì vẫn dùng ngôn ngữ nguồn đã chọn.
- Khi có lỗi, hai ô giữ nguyên nội dung.

### Quyền riêng tư

- Ảnh chỉ nằm trong bộ nhớ, không bao giờ được ghi ra ổ đĩa hay gửi đi; chỉ chữ nhận dạng được mới gửi tới engine.

## Kích thước ảnh

Chữ nhỏ rất khó nhận dạng. Ảnh có cạnh dài dưới 1200 pixel được phóng to 3 lần. Ảnh lớn hơn mức Windows OCR chấp nhận thì được thu nhỏ.

## Lỗi

| Thông báo | `AppError` | Khi nào |
|---|---|---|
| Install the English language pack in Windows to read text from the screen. | `OcrRecognizerMissing` | Windows không có bộ nhận dạng `en-US` |
| No text was recognized. | `NoTextRecognized` | Trong vùng không có chữ đọc được |
| The screen could not be captured. | `ScreenCaptureFailed` | Windows từ chối việc chụp |
| Windows could not read the text in the picture. | `TextRecognitionFailed` | Bản thân OCR bị lỗi |

Không lỗi nào có nút **Try again**.

## Dễ làm sai

- Với phím mặc định Alt+S, menu đang mở sẽ đóng trước khi chụp; xem [Phím tắt](hotkeys.vn.md#dễ-làm-sai).
- Popup được loại khỏi ảnh chụp *trước khi* ẩn, nếu không hình đang mờ dần của nó có thể bị chụp lại.
- Chuột và vùng chọn tính bằng physical pixel. Chỉ đổi sang đơn vị WPF khi vẽ, bằng `ScreenMapping.ToScreenUnits`.
- Overlay được đặt vị trí hai lần khi mở, vì hiện nó trên màn hình có tỉ lệ khác có thể làm nó đổi kích thước.

## Code và test

| Code | Test |
|---|---|
| `TranslateRegionUseCase` | `PopupViewModelTests` |
| `ScreenRegionReader`, `RegionOverlayWindow` | `RegionTests`, `ControlTests` |
| `PixelRect`, `ScreenMapping` | `GeometryTests` |
| `WindowsOcr` | `OcrTests` |
