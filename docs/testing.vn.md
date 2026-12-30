# Kiểm thử

[English](testing.md) · [Tất cả các trang](README.vn.md)

**CI không chạy test.** Hãy tự chạy trước khi push. Tất cả test đều cần Windows.

## Các mức

| Project | Kiểm tra | Cần | Chạy khi |
|---|---|---|---|
| `ATranslate.UnitTests` | Quy tắc, coordinator, view model, với các bản giả | Windows | Sau mỗi thay đổi |
| `ATranslate.IntegrationTests` | Câu trả lời của Google, file, clipboard, OCR, icon | Windows; test OCR được bỏ qua nếu thiếu bộ nhận dạng tiếng Anh | Sau khi sửa Infrastructure, icon hoặc `Composition.cs` |
| `ATranslate.E2ETests` | Chương trình thật, do FlaUI điều khiển | Một máy không có ai đang dùng | Sau khi sửa cửa sổ, phím tắt, chữ bôi đen hoặc vùng màn hình |

Chọn mức thấp nhất có thể phát hiện được lỗi của bạn.

## Chạy

```powershell
powershell -NoProfile -File scripts/checks/test.unit.ps1
powershell -NoProfile -File scripts/checks/test.integration.ps1
powershell -NoProfile -File scripts/checks/test.e2e.ps1
powershell -NoProfile -File scripts/checks/test.e2e.ps1 -Live   # gọi cả Google thật
```

> [!WARNING]
> Test end-to-end chiếm bàn phím, chuột và clipboard. Đừng dùng máy khi chúng đang chạy.

Chạy một test, hoặc một class:

```powershell
dotnet test --filter "FullyQualifiedName~SwapWithoutATranslationKeepsTheInput"
dotnet test tests/ATranslate.UnitTests --filter "FullyQualifiedName~HotkeyTests"
```

| Biến môi trường | Tác dụng |
|---|---|
| `ATRANSLATE_LIVE=1` | Chạy cả những test gọi Google. `-Live` đặt biến này cho script end-to-end |
| `ATRANSLATE_SHOTS=<thư mục>` | Nơi test ghi ảnh |

Kết quả được ghi vào `TestResults/` dưới dạng file `.trx`.

## Viết unit test

`Fakes.cs` có bản giả cho từng port. Class `Popup` trong đó dựng sẵn một popup view model hoàn chỉnh:

```csharp
[Fact]
public async Task SwapWithoutATranslationKeepsTheInput()
{
    var popup = new Popup();
    popup.ViewModel.InputText = "typed";

    await popup.ViewModel.SwapCommand.ExecuteAsync(null);

    Assert.Equal("typed", popup.ViewModel.InputText);
    Assert.Equal("vi", popup.ViewModel.SourceLanguage);
}
```

| Muốn giả lập | Dùng |
|---|---|
| Engine báo lỗi | `popup.Engine.Reply = _ => TranslationOutcome.Failure(AppError.Refused)` |
| Engine chậm | `popup.Engine.Reply = null`, sau đó `popup.Engine.Requests[0].Answer.SetResult(...)` |
| Bấm phím tắt | `popup.Keys.Press(HotkeyAction.TranslateSelection)` |
| Phím tắt bị app khác giữ | `popup.Keys.Held.Add(hotkey)` |
| Chữ bôi đen hoặc lỗi khi đọc | `popup.Selection.Result = TextCapture.Failed(...)` |

Đặt tên test theo hành vi, như một câu viết liền.

## Viết integration test

- Test engine bằng `HttpMessageHandler` giả, như `GoogleEngineTests`. Không gọi mạng.
- Code cần cửa sổ hoặc clipboard thì chạy trong `Support.OnUiThread`.

## Viết test end-to-end

- `AppSession` mở chương trình với thư mục dữ liệu riêng. `StubServer` thay cho Google: trả về `vi:` cộng với đoạn chữ, hoặc từ chối, hoặc trả lời chậm.
- Tìm control bằng `AutomationProperties.AutomationId`. Id của các phần trong popup nằm ở trang [Popup](features/popup.vn.md#các-phần).
- Chờ bằng `AppSession.Until` hoặc `WaitFor`, không chờ một khoảng thời gian cố định. Hai hàm này không bắt exception, nên điều kiện đọc file phải kiểm tra file có tồn tại trước.

## Thử app bằng Wine

Trên Linux có thể xem app ở mức hạn chế:

```sh
dotnet publish src/ATranslate.Presentation -c Release -r win-x64 --self-contained true \
  -p:EnableWindowsTargeting=true -o <out>
Xvfb :77 -screen 0 1280x800x24 &
env -i HOME="$HOME" PATH=/usr/bin:/bin DISPLAY=:77 WINEPREFIX=<prefix> \
  wine <out>/ATranslate.exe --data-dir 'Z:\path\to\data'
```

- `env -i` là cần thiết: với Wine 9.0 trên Ubuntu 24.04, môi trường kế thừa làm Wine bị crash.
- Điều khiển app bằng `xdotool`, chụp ảnh bằng `import -window root` của ImageMagick.
- Dùng [server trên máy](configuration.vn.md#ví-dụ-dùng-server-trên-máy) thay cho Google.
- Wine không có Windows OCR. Vẫn chọn được vùng, nhưng khi đọc sẽ báo lỗi.
- Luôn kiểm tra lại giao diện và phím tắt trên Windows thật.

## Chưa kiểm chứng

Những điều sau chưa được kiểm tra trên máy Windows thật. Kiểm tra xong mục nào thì xóa mục đó.

- Thông báo khi app kia chạy với quyền administrator.
- Màn hình thứ hai, và các màn hình có tỉ lệ khác nhau.
- Alt+D trong Word, VS Code, Chrome và Windows Terminal.
- Menu và thông báo ở khay hệ thống.
- Phím tắt có Alt có bao giờ mở thanh menu của app đang có focus không. Hiện tượng này mới chỉ thấy trên Wine.
