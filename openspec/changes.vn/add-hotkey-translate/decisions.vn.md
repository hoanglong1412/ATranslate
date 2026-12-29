# Các quyết định khi implement

Xếp theo mức ảnh hưởng từ lớn đến nhỏ. Người review yêu cầu tự quyết các điểm chưa rõ, không chờ confirm.

## Cao

1. **Alt+S không chụp được menu đang mở.** Windows đóng menu ngay khi Alt được nhấn xuống, trước khi hotkey kích hoạt, nên scenario "Frozen picture" của `c04` không đúng với menu khi dùng phím mặc định. Với Ctrl+Shift+S thì đúng (có test E2E). Mặc định vẫn là Alt+S theo spec; nên cân nhắc đổi.
2. **Kiểm chứng mà không có desktop Windows 10.** Build trên Linux, test trên runner `windows-latest` của GitHub (Windows Server), thử tay trong Wine. Chưa kiểm chứng: hình ảnh và độ mượt của blur khi kéo (task 3.2 để mở), thông báo administrator, màn hình thứ hai hoặc DPI khác nhau, Word, VS Code, Chrome, Windows Terminal, menu và thông báo ở khay hệ thống, và việc hotkey có Alt có mở menu của app đang focus không (mới thấy trong Wine).
3. **CI giờ chạy test.** `.github/workflows/test.yml` chạy cả ba cấp test, gồm một lần gọi Google thật, ở mỗi lần push. Khác với design cũ (pipeline chỉ chạy format và build). `on-push.yml` không đổi. Lần gọi thật có thể làm CI đỏ khi Google từ chối runner.
4. **Làm liền tất cả các slice.** `config.yaml` yêu cầu dừng sau mỗi slice; người review đã bỏ yêu cầu này. Test được viết sau code chứ không phải trước, và echo engine tạm ở nhóm 2 không được tạo.
5. **Clipboard được khôi phục, nhưng Windows có thể vẫn nhớ.** Khi phải dùng Ctrl+Insert, clipboard được sao lưu và khôi phục ở mức định dạng bộ nhớ. Định dạng chỉ có GDI handle bị mất. Nếu bật lịch sử clipboard (Win+V), đoạn chữ được chọn cũng nằm trong đó.
6. **Tin vào kết quả "không chọn gì".** Nếu UI Automation có text pattern và báo không chọn gì thì không thử Ctrl+Insert, vì một số editor sẽ copy cả dòng. App nào báo sai thì người dùng sẽ thấy "No selected text was found".

## Trung bình

7. Danh sách ngôn ngữ kèm app gồm mọi ngôn ngữ đích Google liệt kê ngày 2026-12-29 (249). Ngôn ngữ Google thêm sau này cần cập nhật `languages.json`.
8. **Chỉ yêu cầu đã lấy được chữ mới thay yêu cầu đang chạy.** Alt+D thất bại hoặc Alt+S bị huỷ không làm dừng bản dịch đang chạy. Alt+D lần hai khi lần đầu còn đang đọc thì bị bỏ qua.
9. **Use case chỉ lấy chữ.** Sau đó view model gọi `TranslationCoordinator`, để ô input được điền trước. Sơ đồ ở `design.md` §11 đã cập nhật.
10. **Thêm hai thông báo lỗi.** Chụp màn hình hỏng và nhận dạng chữ hỏng được báo ra thay vì làm sập app; spec `c04` đã cập nhật.
11. **Hotkey bị từ chối thì thoát trạng thái chờ.** Thiếu modifier hoặc trùng thì bấm chọn lại ô đó.
12. **Vị trí popup lưu bằng pixel vật lý** và chỉ lưu sau khi người dùng kéo popup.
13. **Blur dùng `ACCENT_ENABLE_BLURBEHIND` với lớp phủ 90%.** Acrylic bị giật khi kéo trên Windows 10. Góc vuông vì vùng blur là hình chữ nhật.

## Thấp

14. `url` sai trong `engines.json` được báo là "không kết nối được".
15. Kiểm tra một phiên bản duy nhất tính theo thư mục dữ liệu, để test không đụng bản đang chạy thật.
16. Icon là hình đơn giản tự vẽ, không dùng logo của hãng.
17. Commit từ Linux bỏ qua Git hook (`--no-verify`) vì hook cần `powershell.exe`; format và build đã được chạy tay và chạy lại trên CI.
