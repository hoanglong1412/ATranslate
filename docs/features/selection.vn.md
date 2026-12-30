# Dịch chữ đang bôi đen

[English](selection.md) · [Tất cả các trang](../README.vn.md)

Alt+D lấy chữ đang bôi đen trong app có focus rồi dịch, mà không làm ảnh hưởng app đó.

![Bôi đen chữ trong trình soạn thảo rồi dịch bằng phím tắt](../images/selection.gif)

## Quy tắc

- Chữ bôi đen thay nội dung ô nhập và được dịch ngay với ngôn ngữ đang chọn. Giữ nguyên các dòng.
- Tài liệu trong app kia không thay đổi, và chương trình đang chạy trong terminal vẫn chạy tiếp.
- Sau đó clipboard vẫn có nội dung như cũ: chữ, ảnh và file đã sao chép.
- Nếu không lấy được chữ, app báo lỗi, không dịch gì và giữ nguyên hai ô.
- Bấm Alt+D lần nữa khi lần trước còn đang đọc thì không có tác dụng.

## Cách đọc chữ

`SelectionReader` thử theo thứ tự:

1. **Kiểm tra quyền administrator.** Nếu app có focus có quyền này mà ATranslate không có, Windows chặn mọi bước dưới đây. Báo lỗi và dừng. Tiến trình không cho kiểm tra cũng được coi là administrator.
2. **UI Automation.** Hỏi control có focus về phần đang bôi đen, chờ tối đa 2 giây. Cách này không đụng tới bàn phím hay clipboard.
3. **Ctrl+Insert**, chỉ khi control không hỗ trợ bước 2 hoặc không trả lời:
   1. Chờ tối đa 1 giây để người dùng thả phím tắt, sau đó tự nhả các phím bổ trợ. Nếu không, app kia sẽ nhận Alt+Ctrl+Insert.
   2. Lưu clipboard.
   3. Gửi Ctrl+Insert và chờ tối đa 600 ms để clipboard thay đổi.
   4. Đọc chữ rồi khôi phục clipboard.

## Lỗi

| Thông báo | `AppError` | Khi nào |
|---|---|---|
| No selected text was found. | `NoSelectedText` | Không bôi đen gì, hoặc không sao chép được gì |
| That app runs as administrator. Exit ATranslate and start it again as administrator. | `SourceAppIsAdministrator` | Bước 1 |
| The selected text could not be read. | `SelectionUnreadable` | Clipboard bị khóa, hoặc app kia không hợp tác |

Không lỗi nào có nút **Try again**: hãy bôi đen lại rồi bấm phím tắt.

## Dễ làm sai

- **Không bao giờ gửi Ctrl+C.** Trong terminal, phím này dừng chương trình đang chạy.
- **Câu trả lời rỗng của UI Automation được tin là đúng.** Khi đó đừng chuyển sang Ctrl+Insert: một số trình soạn thảo sao chép cả dòng khi không bôi đen gì. Đổi lại, app nào báo sai là rỗng thì không đọc được.
- Clipboard được khôi phục dưới dạng các khối bộ nhớ. Định dạng chỉ tồn tại dưới dạng GDI handle, như metafile đơn thuần, sẽ mất.
- Nếu bật lịch sử clipboard của Windows (Win+V), chữ đọc qua bước 3 cũng xuất hiện ở đó.
- Đừng hiện popup trước khi đọc: nó sẽ lấy mất focus.

## Code và test

| Code | Test |
|---|---|
| `TranslateSelectionUseCase` | `PopupViewModelTests` |
| `SelectionReader`, `ElevationDetector` | `SelectionTests` |
| `ClipboardSnapshot` | `ClipboardTests`, `SelectionTests` |
