# Phát triển

[English](development.md) · [Tất cả các trang](README.vn.md)

## Thực hiện một thay đổi

1. Tạo branch.
2. Đọc trang trong `features/` về hành vi bạn sắp sửa. Nếu là hành vi mới hoặc khác đi, hãy sửa trang đó trước: người review sẽ đối chiếu code với nó.
3. Sửa code. Phần [công thức](#công-thức) liệt kê mọi chỗ cần sửa cho các thay đổi thường gặp.
4. Thêm hoặc sửa test. Xem [Kiểm thử](testing.vn.md).
5. Cập nhật tài liệu không còn đúng, cả tiếng Anh và tiếng Việt. Ghi lựa chọn mà người khác có thể thắc mắc vào [Quyết định](decisions.vn.md).
6. Tự chạy test, vì [CI không chạy](testing.vn.md).
7. Commit. Hook sẽ kiểm tra định dạng và build. Message bắt đầu bằng loại thay đổi, như `feat: add a clear button`; các loại đang dùng là `feat` và `chore`.
8. Push, rồi xem kết quả của workflow `on-push`.

## Code style

Quy tắc nằm trong `.editorconfig` và được kiểm tra khi build. `dotnet format` sửa được phần lớn sai lệch.

- Namespace dạng file-scoped, luôn dùng ngoặc nhọn, không để `using` thừa.
- Private field viết `_camelCase`; hằng số, kiểu và thành viên viết `PascalCase`; interface bắt đầu bằng `I`.
- File `.cs` và `.xaml` là UTF-8 có BOM và CRLF. `.githooks/*` và `*.sh` dùng LF.
- Viết comment bằng tiếng Anh.
- **Không dùng mã số trần.** Khai báo hằng số có tên và comment ý nghĩa, ví dụ `private const int HotkeyMessage = 0x0312;  // WM_HOTKEY`.
- Mọi chữ người dùng nhìn thấy nằm trong `Strings.resx`.

## Kiểm tra

Các bước giống nhau chạy ở ba thời điểm:

| Thời điểm | Được gọi từ | Pipeline trong `scripts/pipeline/` | Các bước |
|---|---|---|---|
| Mỗi commit | `.githooks/pre-commit` | `git-pre-commit.json` | format, stop-app, build |
| Mỗi lần push, trên GitHub | `.github/workflows/on-push.yml` | `github-on-push.json` | format, build |
| Claude Code kết thúc lượt khi có file nguồn thay đổi | `.claude/settings.json` | `claude-stop.json` | format, stop-app, build |

- **format** so code với `.editorconfig` và không sửa gì.
- **stop-app** đóng ATranslate được mở từ repo này, vì chương trình đang chạy khóa các file mà build cần ghi. Các bản khác không bị đụng tới.
- **build** build cả Debug và Release. Có một cảnh báo là lỗi.

Lần build đầu tiên tự bật Git hook. Muốn bật bằng tay: `git config core.hooksPath .githooks`.

Chạy các bước kiểm tra mà không commit:

```powershell
powershell -NoProfile -File scripts/lib/pipeline-runner.ps1 -Config scripts/pipeline/git-pre-commit.json
```

### Khi một bước bị lỗi

Runner trả về exit code của bước lỗi đầu tiên. Các mã được định nghĩa trong `scripts/lib/constants.ps1`.

| Mã | Tên | Ý nghĩa | Cách xử lý |
|---|---|---|---|
| 0 | `Ok` | Thành công | |
| 1 | `BuildError` | Build có lỗi | Sửa lỗi |
| 2 | `BuildWarning` | Build có cảnh báo | Sửa; đừng tắt cảnh báo |
| 3 | `SetupError` | Không chạy được bước kiểm tra | `dotnet` đã có trong PATH chưa? |
| 4 | `FormatError` | Sai định dạng | `dotnet format` |
| 5 | `PipelineError` | File pipeline bị thiếu hoặc không hợp lệ | Kiểm tra file JSON |
| 6 | `TestError` | Có test hỏng; chỉ do script test trả về | Sửa lỗi |

Hook của Claude Code đổi mọi lỗi thành 2, để Claude tiếp tục làm việc.

Lần chạy bị lỗi ghi báo cáo vào `scripts/report/`. Trên GitHub, đó là artifact `pipeline-report` của lần chạy. Báo cáo không được commit; tự xóa các báo cáo cũ.

### File pipeline

```jsonc
// Được phép có dòng comment riêng.
{
  "name": "git-pre-commit",
  "settings": { "export_report": "failure_only" },
  "steps": [
    { "id": "format", "script": "scripts/checks/format.ps1", "on_failure": "stop" },
    { "id": "build", "script": "scripts/checks/build.ps1", "on_failure": "retry,2" }
  ]
}
```

| Trường | Giá trị |
|---|---|
| `name` | Chữ cái, chữ số, `-` và `_`. Dùng trong tên file báo cáo |
| `export_report` | `failure_only` (mặc định), `yes` hoặc `no` |
| `id` | Không trùng trong file |
| `script` | File `.ps1`, tính từ thư mục gốc của repo |
| `on_failure` | `stop`: không chạy các bước sau. `continue`: vẫn chạy tiếp. `skip`: không chạy bước này. `retry,<số lần>`: thử lại, sau đó như `stop` |

Pipeline bị coi là lỗi khi có bất kỳ bước nào đã chạy bị lỗi, kể cả bước dùng `continue`.

### Sửa script

- Viết cho Windows PowerShell 5.1: không dùng `&&`, `||`, `?:` hay `??`. Giữ file `.ps1` ở dạng ASCII, vì 5.1 đọc file không có BOM theo ANSI.
- Kiểm tra `$LASTEXITCODE` sau mỗi lệnh native, và kết thúc bằng `exit` rõ ràng.
- Thêm một bước kiểm tra: viết `scripts/checks/<name>.ps1`, thêm exit code nếu cần, thêm bước vào các pipeline, và thêm file vào `ATranslate.sln`.
- Script không có test. Hãy chạy pipeline với code sạch, rồi với một file `.cs` sai định dạng.
- `scripts/ci-report.ps1` đăng kết quả test lên GitHub, nhưng hiện không workflow nào gọi nó.

## Công thức

### Thêm một engine dịch

Ví dụ: bật mục GPT đã có sẵn trong `engines.json`.

1. Tạo class trong `Infrastructure/Engines/`:

```csharp
namespace ATranslate.Infrastructure.Engines;

public sealed class GptEngine(HttpClient http, string url) : ITranslationEngine
{
    public const string ClassHandle = nameof(GptEngine);

    public const string UrlOption = "url";

    public async Task<TranslationOutcome> TranslateAsync(
        string text, LanguagePair languages, CancellationToken cancellationToken)
    {
        // Send the request with cancellationToken.
        // Return TranslationOutcome.Success(...) or TranslationOutcome.Failure(AppError...).
        // Let only OperationCanceledException escape.
    }
}
```

2. Đăng ký vào dictionary trong `Composition.cs`:

```csharp
[GptEngine.ClassHandle] = definition => new GptEngine(
    provider.GetRequiredService<HttpClient>(),
    definition.Options.GetValueOrDefault(GptEngine.UrlOption, "")),
```

3. Trong `Config/engines.json`, đặt `"enabled": true` và thêm `options`.
4. Test bằng `HttpMessageHandler` giả, như `GoogleEngineTests`. `CatalogTests` đang mong đợi chỉ Google được bật; sửa cả test đó.
5. Kiểm tra những chỗ đang ngầm hiểu là Google: ngôn ngữ nguồn `auto`, mã ngôn ngữ, và thông báo `ErrorRefused` có ghi tên Google.
6. Cập nhật [Dịch](features/translation.vn.md), [Cài đặt](features/settings.vn.md) và [Tổng quan](overview.vn.md).

App chưa có nơi an toàn để lưu API key. `engines.json` được commit, nên không bao giờ đặt key vào đó; hãy quyết định cách lưu trước.

Timeout, giới hạn độ dài và việc thay thế yêu cầu cũ đã có trong coordinator. Đừng làm lại trong engine.

### Thêm một chức năng phím tắt

1. Thêm giá trị vào `HotkeyAction` và phím mặc định vào `DefaultHotkeys`.
2. Trong `AppSettings`, thêm property và mở rộng `HotkeyFor` và `WithHotkey`.
3. Trong `HotkeyController`, thêm event và mở rộng `OnPressed`: hiện mọi chức năng ngoài hai cái đầu đều được coi là chọn vùng.
4. Xử lý event trong `PopupViewModel`.
5. Đặt tên trong `Strings.ActionName` và `Strings.resx`.

Màn hình cài đặt lấy danh sách chức năng từ enum. Một số test mong đợi đúng ba phím tắt.

### Thêm một cài đặt được lưu

1. Thêm property có giá trị mặc định vào `AppSettings`.
2. Nếu file bị sửa tay có thể làm giá trị không dùng được, thêm giá trị thay thế trong `JsonSettingsStore.Repair`.
3. Mô tả nó ở trang [Cấu hình](configuration.vn.md#settingsjson).

Chỉ tăng `CurrentVersion` khi định dạng không còn tương thích: khi đó người dùng mất các lựa chọn đã lưu.

### Thêm một lỗi

1. Thêm giá trị vào `AppError`.
2. Thêm `Error<Tên>` vào `Strings.resx`.
3. Quyết định trong `PopupViewModel.TranslateAsync` xem **Try again** có ích không. Lỗi khi capture không bao giờ có nút này.
4. Thêm vào bảng lỗi của trang tính năng tương ứng.

### Thêm một đoạn chữ

Thêm vào `Strings.resx`. Dùng `{s:Str Key}` trong XAML và `Strings.Get("Key")` trong C#.

### Thêm một icon

Thêm một geometry vào `Resources/Icons.xaml`, và tăng số lượng mà `IconTests` mong đợi.

### Thêm một màu của theme

Thêm cùng một key vào `Dark.xaml` và `Light.xaml`; có unit test so sánh hai file. Dùng nó với `DynamicResource`, nếu không thì đổi theme sẽ không có tác dụng.

### Thêm một control

Đặt `AutomationProperties.AutomationId` để test end-to-end tìm được. Nút trên thanh tiêu đề thì thêm vào `PopupViewModel.HeaderButtons`.

## Cạm bẫy

- Bên trong `namespace ATranslate...`, `Application` là project. Viết `System.Windows.Application` cho class của WPF.
- Presentation bỏ `using` tự động của `System.Drawing` và `System.Windows.Forms`, vì tên của chúng trùng với WPF. Dùng alias `Drawing.` và `Forms.`.
- Phím tắt, chữ bôi đen và clipboard thuộc về [UI thread](architecture.vn.md#thread).
- Không ghi log hay lưu chữ hoặc ảnh của người dùng; xem [Quyền riêng tư](overview.vn.md#quyền-riêng-tư).

Mỗi trang tính năng có danh sách riêng ở mục "Dễ làm sai".
