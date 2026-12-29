# Spec Delta

## Purpose

Mô tả cách app lấy đoạn chữ đang bôi đen ở app khác khi người dùng muốn dịch.

## ADDED Requirements

### Requirement: Translate the selected text

Phím dịch chữ bôi đen SHALL lấy đoạn đang chọn ở app đang dùng và dịch.

#### Scenario: Text is selected
- **WHEN** app đang active, người dùng bôi đen chữ ở app khác và bấm Alt+D
- **THEN** đoạn chữ đó thay nội dung ô input
- **AND** được dịch luôn, người dùng không cần làm gì thêm

#### Scenario: Several lines
- **WHEN** đoạn bôi đen có nhiều dòng hoặc nhiều đoạn
- **THEN** ô input giữ nguyên chỗ xuống dòng

#### Scenario: Hotkey was changed
- **WHEN** người dùng đã đổi phím dịch chữ bôi đen và bấm phím mới
- **THEN** đoạn bôi đen được dịch y như vậy

### Requirement: Source app is not disturbed

Việc lấy chữ MUST NOT làm đổi nội dung app nguồn hoặc dừng thứ đang chạy trong đó.

#### Scenario: Document stays unchanged
- **WHEN** người dùng dịch đoạn bôi đen trong trình soạn thảo
- **THEN** tài liệu không bị thay đổi

#### Scenario: Terminal with a running program
- **WHEN** người dùng bấm Alt+D trong terminal đang chạy một chương trình
- **THEN** chương trình vẫn chạy tiếp, dù có bôi đen hay không

### Requirement: Clipboard is preserved

Nội dung clipboard người dùng đang có MUST giữ nguyên sau khi app lấy chữ.

#### Scenario: Copied text survives
- **WHEN** người dùng copy một thứ, rồi bôi đen chữ khác và bấm Alt+D
- **THEN** dán sau đó vẫn ra thứ người dùng đã copy

#### Scenario: Copied image or file survives
- **WHEN** clipboard đang chứa ảnh hoặc file và người dùng bấm Alt+D
- **THEN** ảnh hoặc file đó vẫn dán được

### Requirement: Selection cannot be obtained

Khi không lấy được chữ, app SHALL báo lỗi và không dịch gì.

#### Scenario: Nothing is selected
- **WHEN** người dùng bấm Alt+D khi không bôi đen gì
- **THEN** hộp lỗi báo không tìm thấy chữ đang chọn
- **AND** ô input và output giữ nguyên nội dung cũ

#### Scenario: App runs as administrator
- **WHEN** app đang dùng chạy quyền administrator, ATranslate thì không, và người dùng bấm Alt+D
- **THEN** hộp lỗi báo app đó đang chạy quyền administrator
- **AND** bảo người dùng Exit ATranslate rồi mở lại bằng quyền administrator
- **AND** app vẫn chạy

#### Scenario: Running as administrator
- **WHEN** ATranslate chạy quyền administrator và người dùng bấm Alt+D trong app chạy quyền administrator
- **THEN** đoạn bôi đen được dịch như với app thường

#### Scenario: App does not allow it
- **WHEN** app đang dùng không cho đọc đoạn đang chọn vì lý do khác
- **THEN** hộp lỗi báo không đọc được đoạn đang chọn
- **AND** app vẫn chạy
