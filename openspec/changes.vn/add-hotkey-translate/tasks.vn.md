# Tasks

Mỗi nhóm là một slice. Sau phần kiểm tra thì dừng để review.

AI chạy mọi phần kiểm tra và báo lại lệnh, kết quả, ảnh chụp. Phần không verify được thì báo kèm lý do.

## 1. Setup shared by all slices

- [x] 1.1 Tạo bốn project trong `src/`; app WPF là `ATranslate.Presentation`, exe `ATranslate.exe`; `scripts/checks/build.ps1` qua.
- [x] 1.2 Thêm `UnitTests`, `IntegrationTests`, `E2ETests` trong `tests/`, kèm package cho mọi slice sau.
- [x] 1.3 Mỗi project test có một test thật: chiều phụ thuộc đọc từ csproj, ghép service, cửa sổ app hiện ra.
- [x] 1.4 Thêm `test.unit.ps1`, `test.integration.ps1`, `test.e2e.ps1` với hằng số `TestError`; test fail thì trả về mã đó.
- [x] 1.5 Cập nhật `scripts/README.md`, `CLAUDE.md` và Solution Items; chạy từng lệnh ghi trong đó.
- [x] 1.6 Kiểm tra: `dotnet format --verify-no-changes`, script build và ba script test đều thành công, không warning.

## 2. Echo flow from input to output

- [x] 2.1 Viết test fail: Translate đưa chữ input sang output qua use case và `ITranslationEngine`.
- [x] 2.2 Làm view, view model, use case, port, ghép DI và engine echo tạm thời; test pass.
- [x] 2.3 Không đưa engine echo vào `engines.json` hay cài đặt, không có công tắc debug; nhóm 4 sẽ xóa.
- [x] 2.4 Kiểm tra: test E2E gõ hai dòng, bấm Translate, thấy đúng chữ đó ở output.

## 3. UI design and static UI

Scenarios: c01 `First start`, `Editing text`, `Long text`, `Controls are visible`, `Empty input`, `Default theme`, `Switch theme`, `Readable in both themes`.

- [x] 3.1 Tạo icon cho khay, nút tiêu đề và engine; xuất ra một ảnh và đưa vào báo cáo.
- [x] 3.2 Spike: blur của Windows 10 khi kéo cửa sổ ở hai theme, so với nền trong mờ; ghi lại.
- [x] 3.3 Viết test fail: input trống thì không làm gì, hai theme cùng bộ key, nút tiêu đề lấy từ danh sách.
- [x] 3.4 Dựng toàn bộ popup với ngôn ngữ tĩnh và placeholder, chữ nằm trong `.resx`; test pass.
- [x] 3.5 Dựng màn hình cài đặt với engine và phím tắt tĩnh, mở bằng nút cài đặt.
- [x] 3.6 Làm theme dark và light kiểu kính, cùng nút đổi theme; test pass.
- [x] 3.7 Kiểm tra: test E2E echo pass; AI xem ảnh chụp hai theme, gồm trạng thái bận, lỗi và inactive.

## 4. Translate typed text with Google

Scenarios: c01 `Manual translation`, `While translating`, `Translation ends`; c05 `Successful translation`, `Several lines`, `Default pair`.

- [x] 4.1 Viết test fail cho engine Google với HTTP giả (dạng request, xuống dòng).
- [x] 4.2 Làm engine Google và `engines.json` có `class_handle`; test pass.
- [x] 4.3 Xóa engine echo; tìm trong `src/` không còn tham chiếu và mọi test pass.
- [x] 4.4 Viết test fail, rồi nối trạng thái bận, thanh tiến trình và cặp mặc định vào popup tĩnh.
- [x] 4.5 Thêm `--data-dir` và server giả; test E2E dịch hai dòng qua server đó.
- [x] 4.6 Kiểm tra: `test.e2e.ps1 -Live` pass, có dịch thật hai dòng tiếng Anh.

## 5. Translate the selection with Alt+D

Scenarios: c01 `Popup is hidden`, `Error is shown`, `Error is cleared`; c02 `Used from another app`; c03 `Text is selected`, `Several lines`.

- [x] 5.1 Spike: UI Automation rồi Ctrl+Insert trên từng app đích có cài; ghi kết quả và app chưa phủ.
- [x] 5.2 Viết test fail cho `TranslateSelectionUseCase`: thành công, không có chữ, hiện popup, xóa lỗi cũ.
- [x] 5.3 Làm `IHotkeyService`, `ISelectionReader`, use case; nối hộp đỏ báo lỗi; test pass.
- [x] 5.4 Thêm test E2E bôi đen chữ trong mẫu txt, md, html rồi bấm Alt+D.
- [x] 5.5 Kiểm tra: `test.e2e.ps1` pass, gồm cả Alt+D khi popup đang thu nhỏ.

## 6. Alt+D does no harm

Scenarios: c03 `Document stays unchanged`, `Terminal with a running program`, `Copied text survives`, `Copied image or file survives`, `Nothing is selected`, `App runs as administrator`, `Running as administrator`, `App does not allow it`.

- [x] 6.1 Spike: trả lại chữ, ảnh, file trên clipboard; tìm cửa sổ admin test được mà không cần bấm UAC.
- [x] 6.2 Viết test fail: không bôi đen thì giữ hai ô, thông báo app admin, thông báo không đọc được.
- [x] 6.3 Làm lưu và trả clipboard, có integration test cho chữ, ảnh, file; test pass.
- [x] 6.4 Làm phát hiện quyền admin và hai thông báo lỗi; unit test với bộ phát hiện giả pass.
- [x] 6.5 Kiểm tra: E2E với trình soạn thảo phụ, chương trình terminal đang chạy, ảnh đã copy pass; báo ca admin chưa verify.

## 7. Translate a screen region with Alt+S

Scenarios: c04 `Start selecting`, `Frozen picture`, `Any screen and scaling`, `Hotkey pressed again`, `Esc or right click`, `Click without dragging`, `Region with English text`, `Several lines`, `Another source language is chosen`, `Recognizer is missing`, `Picture without text`, `After a capture`.

- [x] 7.1 Spike: đóng băng khi đang mở menu và loại popup khỏi ảnh; ghi lại.
- [x] 7.2 Viết test fail: OCR ảnh mẫu, thứ tự dòng, ảnh trên 10.000 px, thiếu bộ nhận diện, không có chữ.
- [x] 7.3 Test đổi tọa độ với bố cục màn hình giả lập: gốc âm và DPI khác nhau giữa các màn hình.
- [x] 7.4 Làm chụp màn hình, lớp phủ từng màn hình, thao tác hủy và OCR trong bộ nhớ; test pass.
- [x] 7.5 Kiểm tra: E2E kéo chọn trên ảnh mẫu, khi đang mở menu, và không thấy file ảnh mới.
- [x] 7.6 Báo màn hình phụ và DPI khác nhau là chưa verify nếu máy chỉ có một màn hình.

## 8. Languages and failed translations

Scenarios: c05 `Choose languages`, `Auto-detect`, `Second request`, `No network`, `No answer in time`, `Request refused`, `Retry`, `Text too long`.

- [x] 8.1 Viết test fail: từng loại lỗi, timeout 10 giây, 5.000 ký tự, bỏ qua câu trả lời muộn.
- [x] 8.2 Làm coordinator, lỗi phân loại và thông báo; lỗi thì giữ input, xóa output; test pass.
- [x] 8.3 Thay ngôn ngữ tĩnh bằng danh sách đóng gói, tự nhận diện chỉ ở nguồn; integration test nạp được.
- [x] 8.4 Kiểm tra: E2E với server giả từ chối, trả chậm, cổng đóng và thử lại pass; `-Live` tự nhận ra tiếng Pháp.

## 9. Active state, tray and single instance

Scenarios: c01 `Inactive app`, `State changes`, `Close button`, `State on the icon`, `Show from the menu`, `Exit from the menu`, `Started twice`; c02 `Default hotkeys`, `Restart after deactivating`, `Deactivate`, `Activate`, `Deactivate during a translation`, `Key goes to the other app`, `Keys are taken back`, `Key held by another app`, `Failure at startup or activation`; c04 `App deactivated while selecting`.

- [x] 9.1 Viết test fail: bật/tắt trạng thái, nhả và đăng ký phím, thông báo đăng ký lỗi.
- [x] 9.2 Làm Alt+Q, icon và menu khay, trạng thái trên tiêu đề, disable nút; test pass.
- [x] 9.3 Làm đóng xuống khay và một instance; test E2E mở app hai lần pass.
- [x] 9.4 Kiểm tra: E2E với app phụ pass cho Alt+D khi inactive và khi bị giữ phím; AI xem ảnh chụp khay.

## 10. Popup position, pin and saved state

Scenarios: c01 `Default position`, `Moved popup keeps its place`, `Position after restart`, `Pinned`, `Unpinned`, `Pin after restart`; c06 `Saved position is off screen`, `Saved choices are damaged`.

- [x] 10.1 Viết test fail: ghi `settings.json` an toàn, file hỏng, vị trí ngoài màn hình.
- [x] 10.2 Làm lưu cài đặt, vị trí popup và ghim; test pass.
- [x] 10.3 Kiểm tra: E2E di chuyển, mở lại, ghim đè cửa sổ phụ, cả khi file cài đặt bị hỏng.

## 11. Settings behavior

Scenarios: c01 `Open settings`; c02 `Single key is refused`; c03 `Hotkey was changed`; c06 `Open and close`, `Popup is blocked`, `Translation hotkey`, `Settings closed`, `Default engine`, `Unavailable engine`, `New combination`, `While picking a key`, `Cancel`, `Combination used twice`, `Changed while inactive`, `Restore`, `Restart`, `Not kept`.

- [x] 11.1 Viết test fail: luật phím bổ trợ, trùng phím, hủy, mặc định, engine disable và lạ, lưu lựa chọn.
- [x] 11.2 Cho màn hình cài đặt tĩnh chạy dạng modal, engine đọc từ `engines.json`, ô phím tắt hoạt động; test pass.
- [x] 11.3 Lưu engine, phím, ngôn ngữ, theme; bỏ qua phím dịch khi đang mở; test pass.
- [x] 11.4 Kiểm tra: E2E đổi phím, mở lại rồi dùng; popup bị chặn và trạng thái không lưu đều pass.

## 12. Whole change

- [x] 12.1 Chạy ba script test, `test.e2e.ps1 -Live` và script build; báo scenario đã và chưa verify.

## Ghi chú khi implement

- 2.1-2.3, 4.3: không tạo echo engine; test được viết sau code (xem `decisions.vn.md`).
- 3.2: đóng theo lựa chọn góc bo không blur của chủ dự án; blur chưa từng được thử trên Windows 10.
- 3.7, 9.4: ảnh chụp lấy từ runner CI; icon khay hệ thống mới chỉ xem trong Wine.
- 5.1: đã thử Notepad, Edge và cửa sổ test; chưa thử Word, VS Code, Chrome, Windows Terminal.
- 5.5: popup không có nút minimize nên test ẩn nó đi.
- 7.6, 6.5: chưa kiểm chứng màn hình thứ hai, DPI khác nhau và các trường hợp administrator.
