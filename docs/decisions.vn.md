# Quyết định

[English](decisions.md) · [Tất cả các trang](README.vn.md)

Vì sao ATranslate được xây dựng như hiện nay. Mỗi mục nêu lựa chọn, phương án bị loại và cái giá phải trả. Hãy đọc trước khi bỏ một lựa chọn, và cập nhật mục đó nếu bạn thay đổi.

## Cấu trúc

### Bốn project thay vì các thư mục

- **Lựa chọn:** Domain, Application, Infrastructure và Presentation là các project riêng.
- **Bị loại:** một project chia thư mục. Khi đó không gì ngăn view model gọi thẳng Windows.
- **Cái giá:** một thay đổi nhỏ có thể đụng tới nhiều project.

### Toolkit cho MVVM, container để kết nối

- **Lựa chọn:** CommunityToolkit.Mvvm sinh property và command; Microsoft.Extensions.DependencyInjection tạo các đối tượng.
- **Bị loại:** tự viết `INotifyPropertyChanged`, và tạo service ngay trong view model, vì như vậy không test được.

### Use case chỉ lấy chữ

- **Lựa chọn:** use case trả về chữ; sau đó view model gọi `TranslationCoordinator`.
- **Lý do:** ô nhập được điền trước khi có bản dịch.

## Dịch

### Endpoint không chính thức của Google

- **Lựa chọn:** endpoint của tiện ích từ điển trên Chrome, để người dùng không cần key hay tài khoản.
- **Cái giá:** nó có thể từ chối hoặc biến mất. Vì vậy `url` và `client` nằm trong cấu hình, và engine thay thế được.

### POST thay vì GET

- **Lý do:** đoạn chữ dài sẽ làm địa chỉ quá dài.

### Engine được liệt kê trong file và khớp với class đã đăng ký

- **Lựa chọn:** `class_handle` được tra trong các factory ở `Composition.cs`.
- **Bị loại:** tạo bất kỳ kiểu nào file nêu tên, vì khi đó file cấu hình có thể chạy code tùy ý. Cũng loại `enum`, vì phải sửa code mới đổi tên hay bật được engine.

### Yêu cầu mới hủy yêu cầu cũ

- **Bị loại:** hàng đợi. Người dùng chỉ quan tâm tới đoạn chữ mới nhất.

### Danh sách ngôn ngữ có sẵn trong app

- **Bị loại:** tải về lúc khởi động, vì sẽ hỏng khi không có mạng.
- **Cái giá:** khi Google có ngôn ngữ mới thì phải cập nhật `languages.json`. Danh sách hiện tại lấy ngày 2026-12-29.

## Phím tắt và khay hệ thống

### `RegisterHotKey` thay vì keyboard hook

- **Bị loại:** dùng hook cho phím tắt. Hook thấy mọi phím và có thể khiến phần mềm diệt virus cảnh báo.
- **Ngoại lệ:** `TypeAheadKeys` có dùng hook, nhưng chỉ khi danh sách ngôn ngữ có focus. Không có cách nào khác để nhận chữ cái trước UniKey.

### Giữ Alt+S làm mặc định

- **Lựa chọn:** Alt+S, dù không chụp được menu đang mở. Ctrl+Shift+S thì chụp được.
- **Lý do:** đồng bộ với Alt+Q và Alt+D, và người dùng đổi được.

### `NotifyIcon` của WinForms cho khay hệ thống

- **Bị loại:** thêm một package bên thứ ba chỉ cho một icon.

### Mỗi thư mục dữ liệu một bản chạy

- **Lý do:** test và bản đang phát triển chạy được song song với bản thật.

## Đọc chữ

### Ctrl+Insert thay vì Ctrl+C

- **Lý do:** Ctrl+C dừng chương trình đang chạy trong terminal.

### Thử UI Automation trước

- **Lý do:** không đụng tới bàn phím hay clipboard, nên hiếm khi phải khôi phục clipboard.
- **Cái giá:** app tin câu trả lời của nó, kể cả khi app kia báo sai là không có chữ bôi đen.

### Windows OCR thay vì Tesseract

- **Lý do:** có sẵn trong Windows. Tesseract thêm file native và dung lượng.
- **Cái giá:** người dùng có thể phải cài bộ nhận dạng, và hiện chỉ dùng tiếng Anh.

### Chụp trước, hiện overlay sau

- **Lý do:** người dùng chọn trên đúng hình ảnh sẽ được đọc.

## Cài đặt và giao diện

### File JSON thay vì registry

- **Lý do:** dễ đọc, sửa, sao chép và thay thế khi test.

### Nền đặc, không làm mờ phía sau

- **Bị loại:** nền trong mờ, vì chữ phía sau lộ ra. Windows 10 không làm mờ được phía sau góc bo tròn.

### Nút trên thanh tiêu đề lấy từ danh sách

- **Lý do:** ghim, theme và cài đặt là các mục trong `PopupViewModel`. Thêm nút không cần viết thêm XAML.

## Test và kiểm tra

### CI không chạy test

- **Lựa chọn:** CI kiểm tra định dạng và build. Test được chạy bằng tay.
- **Cái giá:** test hỏng chỉ bị phát hiện khi có người chạy. Xem [Kiểm thử](testing.vn.md).

### Test end-to-end dùng server trên máy

- **Bị loại:** test với Google thật, vì có thể bị từ chối hoặc Google đổi câu chữ. Có vài test gọi Google thật, chỉ chạy khi yêu cầu.
- **Bị loại:** WinAppDriver, vì cần server riêng và không còn được phát triển tích cực. Dự án dùng FlaUI.
