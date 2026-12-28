# Spec Delta

## Purpose

Mô tả các phím tắt toàn cục và trạng thái active/inactive của app.

## ADDED Requirements

### Requirement: Global hotkeys

App SHALL có ba phím tắt toàn cục, dùng được khi đang ở app khác.

#### Scenario: Default hotkeys
- **WHEN** người dùng chưa đổi phím nào
- **THEN** Alt+Q bật/tắt, Alt+D dịch chữ bôi đen, Alt+S chọn vùng màn hình

#### Scenario: Used from another app
- **WHEN** app đang active và người dùng bấm phím tắt trong app khác
- **THEN** ATranslate thực hiện hành động đó
- **AND** app kia không nhận được tổ hợp phím

### Requirement: Active state at startup

App SHALL luôn khởi động ở trạng thái active.

#### Scenario: Restart after deactivating
- **WHEN** người dùng tắt active, thoát rồi mở lại app
- **THEN** app đang active

### Requirement: Toggle active state

Phím bật/tắt SHALL chuyển giữa active và inactive, dùng được ở cả hai trạng thái.

#### Scenario: Deactivate
- **WHEN** app đang active và người dùng bấm phím bật/tắt
- **THEN** app chuyển sang inactive

#### Scenario: Activate
- **WHEN** app đang inactive và người dùng bấm phím bật/tắt
- **THEN** app chuyển sang active

#### Scenario: Deactivate during a translation
- **WHEN** đang dịch dở thì người dùng tắt active
- **THEN** lần dịch đó vẫn chạy xong và hiện kết quả

### Requirement: Inactive state releases hotkeys

Khi inactive, app SHALL nhả các phím dịch để app khác dùng.

#### Scenario: Key goes to the other app
- **WHEN** app đang inactive và người dùng bấm Alt+D trong trình duyệt
- **THEN** trình duyệt xử lý phím đó, ATranslate không làm gì

#### Scenario: Keys are taken back
- **WHEN** app active trở lại
- **THEN** cả hai phím dịch dùng lại được

### Requirement: Modifier is required

Mọi phím tắt MUST có Ctrl, Alt hoặc Win.

#### Scenario: Single key is refused
- **WHEN** người dùng đặt phím không có Ctrl, Alt, Win, ví dụ F8 hoặc Shift+D
- **THEN** app không nhận phím đó, giữ phím cũ

### Requirement: Hotkey that cannot be registered

Khi phím không đăng ký được, app SHALL giữ phím đã chọn và báo phím nào lỗi.

#### Scenario: Key held by another app
- **WHEN** app khác đang giữ phím người dùng chọn
- **THEN** thông báo ở khay nêu tên phím không đăng ký được
- **AND** app giữ nguyên phím đó, các phím khác vẫn dùng được

#### Scenario: Failure at startup or activation
- **WHEN** phím không đăng ký được lúc khởi động hoặc lúc active lại
- **THEN** app vẫn chạy và hiện thông báo như trên
