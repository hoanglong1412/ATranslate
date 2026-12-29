# Spec Delta

## Purpose

Mô tả những gì người dùng thấy và thao tác: popup dịch, các điều khiển, theme, icon ở khay và việc chỉ chạy một instance.

## ADDED Requirements

### Requirement: Popup at startup

App SHALL hiện popup dịch khi khởi động, ô input và output để trống.

#### Scenario: First start
- **WHEN** người dùng mở app
- **THEN** popup hiện ra với hai ô trống, mỗi ô có chữ gợi ý (placeholder)
- **AND** không mở cửa sổ nào khác

### Requirement: Popup position

Popup SHALL mở ở chỗ người dùng để lần cuối, nếu chưa có thì ở góc dưới phải màn hình chính, không theo con trỏ chuột.

#### Scenario: Default position
- **WHEN** popup mở mà người dùng chưa từng di chuyển nó
- **THEN** nó nằm ở góc dưới phải màn hình chính, không che taskbar
- **AND** vị trí chuột không ảnh hưởng

#### Scenario: Moved popup keeps its place
- **WHEN** người dùng kéo popup đi, đóng lại rồi hiện lại
- **THEN** popup hiện đúng chỗ người dùng để

#### Scenario: Position after restart
- **WHEN** người dùng di chuyển popup, thoát app rồi mở lại
- **THEN** popup hiện đúng chỗ người dùng để


### Requirement: Editable text boxes

Người dùng SHALL gõ, bôi đen, copy và sửa được chữ ở cả ô input và output.

#### Scenario: Editing text
- **WHEN** người dùng gõ, dán hoặc sửa chữ trong một trong hai ô
- **THEN** ô hiển thị chữ đã sửa

#### Scenario: Long text
- **WHEN** chữ dài hơn ô
- **THEN** người dùng cuộn để đọc hết được

### Requirement: Translation controls

Popup SHALL có chọn ngôn ngữ nguồn, đích và nút Translate, nằm giữa hai ô.

#### Scenario: Controls are visible
- **WHEN** popup đang hiện
- **THEN** hai ô chọn ngôn ngữ và nút Translate nằm giữa input và output

#### Scenario: Manual translation
- **WHEN** app đang active, ô input có chữ và người dùng bấm Translate
- **THEN** chữ đó được dịch và kết quả hiện ở ô output

#### Scenario: Empty input
- **WHEN** ô input trống và người dùng bấm Translate
- **THEN** không dịch gì và không báo lỗi

#### Scenario: Inactive app
- **WHEN** app đang inactive
- **THEN** nút Translate bị disable

### Requirement: Popup shows on hotkey translation

Popup SHALL hiện ra khi một lần dịch được gọi bằng phím tắt.

#### Scenario: Popup is hidden
- **WHEN** popup đang ẩn và người dùng gọi dịch bằng phím tắt
- **THEN** popup hiện lên trên các cửa sổ khác, kèm kết quả hoặc lỗi

### Requirement: Progress indication

Popup SHALL hiện thanh tiến trình chạy liên tục trong lúc đang dịch.

#### Scenario: While translating
- **WHEN** đang dịch
- **THEN** thanh tiến trình chạy, không hiện chữ "Translating..."

#### Scenario: Translation ends
- **WHEN** dịch xong hoặc lỗi
- **THEN** thanh tiến trình biến mất

### Requirement: Error box

Popup SHALL hiện lỗi dịch trong hộp đỏ tại ô input.

#### Scenario: Error is shown
- **WHEN** dịch thất bại, ví dụ không nhận diện được chữ hoặc request timeout
- **THEN** hộp đỏ tại ô input cho biết lỗi gì

#### Scenario: Error is cleared
- **WHEN** một lần dịch mới bắt đầu
- **THEN** hộp lỗi cũ biến mất

### Requirement: Active state in the title bar

Thanh tiêu đề popup SHALL hiện trạng thái active hoặc inactive cạnh tên "ATranslate".

#### Scenario: State changes
- **WHEN** app chuyển giữa active và inactive
- **THEN** thanh tiêu đề đổi trạng thái ngay

### Requirement: Pin on top

Popup SHALL có nút ghim để luôn nằm trên các cửa sổ khác.

#### Scenario: Pinned
- **WHEN** người dùng bật ghim rồi click sang app khác
- **THEN** popup vẫn nằm trên app đó

#### Scenario: Unpinned
- **WHEN** người dùng tắt ghim rồi click sang app khác
- **THEN** app đó che được popup

#### Scenario: Pin after restart
- **WHEN** người dùng bật ghim, thoát rồi mở lại app
- **THEN** ghim đang tắt

### Requirement: Settings button

Popup SHALL có nút icon mở màn hình cài đặt.

#### Scenario: Open settings
- **WHEN** người dùng bấm nút cài đặt
- **THEN** màn hình cài đặt mở ra

### Requirement: Dark and light themes

Popup và màn hình cài đặt SHALL có theme dark và light, đều kiểu glass.

#### Scenario: Default theme
- **WHEN** người dùng mở app lần đầu tiên
- **THEN** app dùng theme dark

#### Scenario: Switch theme
- **WHEN** người dùng bấm nút đổi theme trên popup
- **THEN** popup đổi giữa dark và light ngay
- **AND** màn hình cài đặt mở ra cùng theme đó

#### Scenario: Readable in both themes
- **WHEN** dùng theme bất kỳ trên nền phía sau sáng hoặc tối
- **THEN** chữ, nút và hộp lỗi vẫn đọc được

### Requirement: Close hides to the tray

Đóng popup SHALL chỉ ẩn nó, app vẫn chạy ở khay hệ thống.

#### Scenario: Close button
- **WHEN** người dùng bấm nút đóng popup
- **THEN** popup ẩn, icon ở khay vẫn còn
- **AND** phím tắt vẫn dùng được khi app active

### Requirement: Tray icon

App SHALL có icon ở khay cho biết đang active hay inactive.

#### Scenario: State on the icon
- **WHEN** app chuyển giữa active và inactive
- **THEN** icon ở khay đổi theo trạng thái mới

#### Scenario: Show from the menu
- **WHEN** người dùng chọn Show trong menu khay
- **THEN** popup hiện lên trên các cửa sổ khác

#### Scenario: Exit from the menu
- **WHEN** người dùng chọn Exit trong menu khay
- **THEN** app thoát, icon biến mất và app khác dùng được các phím tắt đó

### Requirement: Single instance

App SHALL chỉ chạy một instance tại một thời điểm.

#### Scenario: Started twice
- **WHEN** app đang chạy và người dùng mở app lần nữa
- **THEN** popup đang có hiện lên trên các cửa sổ khác
- **AND** không xuất hiện icon khay thứ hai
