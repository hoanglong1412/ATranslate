# Proposal

## Why

- Muốn đọc chữ nước ngoài hiện phải copy, mở trình duyệt rồi dán vào trang dịch.
- Chữ nằm trong ảnh thì không copy được.
- ATranslate (đang là khung WPF trống) cần dịch chữ trên màn hình bằng một phím tắt.

## What Changes

**Khởi động và trạng thái**

1. App có icon ở khay hệ thống.
2. Mở app là hiện popup dịch, ô input và output để trống.
3. Chỉ chạy một instance; mở lần nữa thì hiện popup đang có.
4. **Alt+Q** bật/tắt active; app khởi động ở trạng thái active.
5. Khi inactive: nhả các phím tắt khác và disable nút Translate.
6. Icon ở khay và thanh tiêu đề popup hiển thị trạng thái.

**Dịch**

7. **Alt+D**: dịch đoạn chữ đang bôi đen ở bất kỳ app nào.
8. **Alt+S**: kéo chọn một vùng màn hình, OCR rồi dịch.
9. OCR tạm thời chỉ dùng bộ nhận diện tiếng Anh.
10. Chữ từ OCR dịch theo ngôn ngữ đã chọn, giống Alt+D.
11. Yêu cầu dịch mới thay thế yêu cầu đang chạy.
12. Dùng Google Translate, qua endpoint không cần API key.
13. Chọn được mọi ngôn ngữ Google hỗ trợ; nguồn có thể tự nhận diện.
14. Mặc định dịch từ tiếng Anh sang tiếng Việt.

**Popup**

15. Popup là cửa sổ rời; ô input và output sửa được.
16. Có chọn ngôn ngữ, nút Translate, vòng quay chờ và hộp đỏ báo lỗi.
17. Có nút ghim lên trên, nút đổi theme và nút mở cài đặt.
18. Popup mở ở góc dưới phải màn hình chính, không theo chuột; vị trí đã di chuyển được giữ.
19. Nút đóng ẩn popup xuống khay; menu khay có Show và Exit.
20. Popup và màn hình cài đặt có theme dark và light, kiểu khung phẳng.

**Cài đặt**

21. Có hai mục: engine dịch và phím tắt.
22. Chỉ Google Translate dùng được; GPT, Local AI, Gemini hiện nhưng disable.
23. Phím tắt phải có Ctrl, Alt hoặc Win.
24. Phím không đăng ký được: vẫn giữ phím đã chọn và báo lỗi.
25. Có nút đưa phím tắt về mặc định.
26. Lưu engine, phím tắt, cặp ngôn ngữ và theme; không lưu trạng thái ghim, active.

### Out of Scope

- Chưa làm engine GPT, Local AI và Gemini.
- Chưa hỗ trợ OCR ngôn ngữ khác tiếng Anh.
- Không dùng Google Cloud API trả phí, không lưu API key.
- Không có lịch sử dịch, đọc thành tiếng, tra từ điển.
- Không có bộ cài đặt, tự cập nhật, khởi động cùng Windows.
- Chỉ chạy trên Windows.

### Open Questions

None.

## Capabilities

### New Capabilities

- `c01-ui`: Popup dịch, điều khiển, theme, icon ở khay và một instance.
- `c02-hotkey-activation`: Phím tắt toàn cục và trạng thái active.
- `c03-selection-capture`: Lấy chữ đang bôi đen ở app khác.
- `c04-screen-ocr`: Chọn vùng màn hình và nhận diện chữ.
- `c05-translation`: Dịch chữ theo ngôn ngữ và engine đã chọn.
- `c06-settings`: Chọn engine, phím tắt và lưu lựa chọn.

### Modified Capabilities

None. `openspec/specs/` chưa có capability nào.

## Impact

- **Cấu trúc source:** mỗi tầng một project, test E2E viết bằng code; xem `design.md`.
- **Code:** thêm logic vào `src/ATranslate.Presentation/`; `MainWindow` không còn là cửa sổ khởi động.
- **Test:** thêm test project trong `tests/` và vào `ATranslate.sln`.
- **Nền tảng:** cần Windows OCR tiếng Anh; máy phát triển đã có.
- **Build:** đổi target framework và đường dẫn output trong `CLAUDE.md`.
- **Riêng tư:** chữ bôi đen, gõ vào hoặc OCR được gửi cho Google.
- **Rủi ro:** endpoint không chính thức, có thể bị giới hạn, thay đổi hoặc ngừng.
- **App khác:** khi active, ATranslate chiếm Alt+Q, Alt+D, Alt+S.
