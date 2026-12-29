# Spec Delta

## Purpose

Mô tả màn hình cài đặt engine và phím tắt, và những lựa chọn nào được giữ sau khi mở lại app.

## ADDED Requirements

### Requirement: Settings screen

Màn hình cài đặt SHALL có hai mục, engine dịch và phím tắt, và chặn popup khi đang mở.

#### Scenario: Open and close
- **WHEN** người dùng mở cài đặt rồi đóng lại
- **THEN** popup và phím tắt vẫn hoạt động

#### Scenario: Popup is blocked
- **WHEN** cài đặt đang mở và người dùng click vào popup
- **THEN** popup không phản ứng, cài đặt vẫn nằm trên popup
- **AND** đóng cài đặt rồi mới thao tác được popup

### Requirement: No translation while settings is open

App MUST NOT bắt đầu dịch khi màn hình cài đặt đang mở.

#### Scenario: Translation hotkey
- **WHEN** cài đặt đang mở và người dùng bấm Alt+D hoặc Alt+S
- **THEN** không dịch gì và không chọn được vùng màn hình

#### Scenario: Settings closed
- **WHEN** người dùng đóng cài đặt khi app đang active
- **THEN** Alt+D và Alt+S dịch lại được

### Requirement: Engine choice

Mục engine SHALL liệt kê Google Translate, GPT, Local AI và Gemini, chỉ Google Translate chọn được.

#### Scenario: Default engine
- **WHEN** người dùng mở cài đặt lần đầu
- **THEN** Google Translate đang được chọn

#### Scenario: Unavailable engine
- **WHEN** người dùng click GPT, Local AI hoặc Gemini
- **THEN** không có gì thay đổi vì chúng bị disable

### Requirement: Change a hotkey

Người dùng SHALL đổi được từng phím trong ba phím tắt bằng cách bấm tổ hợp mới.

#### Scenario: New combination
- **WHEN** người dùng chọn ô phím tắt và bấm Ctrl+Shift+T
- **THEN** ô hiện Ctrl+Shift+T và có hiệu lực ngay, không cần Save hay mở lại app

#### Scenario: While picking a key
- **WHEN** ô phím đang chờ và người dùng bấm một phím tắt hiện có
- **THEN** tổ hợp đó được ghi vào ô, không chạy hành động nào

#### Scenario: Cancel
- **WHEN** ô phím đang chờ và người dùng bấm Esc
- **THEN** giữ nguyên phím cũ

#### Scenario: Combination used twice
- **WHEN** người dùng bấm tổ hợp mà hành động khác của ATranslate đang dùng
- **THEN** không nhận, và màn hình báo hành động nào đang dùng

#### Scenario: Changed while inactive
- **WHEN** app đang inactive và người dùng đổi một phím dịch
- **THEN** phím mới được lưu và dùng được khi app active lại

### Requirement: Restore default hotkeys

Mục phím tắt SHALL có nút đưa về Alt+Q, Alt+D và Alt+S.

#### Scenario: Restore
- **WHEN** người dùng đã đổi phím và bấm nút về mặc định
- **THEN** cả ba ô hiện phím mặc định, có hiệu lực ngay

### Requirement: Choices are kept

App SHALL giữ engine, phím tắt, cặp ngôn ngữ, theme và vị trí popup sau khi mở lại.

#### Scenario: Restart
- **WHEN** người dùng đổi các lựa chọn đó, thoát rồi mở lại app
- **THEN** các lựa chọn đó vẫn được dùng

#### Scenario: Not kept
- **WHEN** người dùng thoát lúc đang ghim hoặc inactive rồi mở lại app
- **THEN** ghim đang tắt và app đang active

#### Scenario: Saved position is off screen
- **WHEN** vị trí đã lưu nằm trên màn hình không còn kết nối
- **THEN** popup mở ở góc dưới phải màn hình chính

#### Scenario: Saved choices are damaged
- **WHEN** lúc khởi động không đọc được các lựa chọn đã lưu
- **THEN** app dùng mặc định và vẫn chạy
