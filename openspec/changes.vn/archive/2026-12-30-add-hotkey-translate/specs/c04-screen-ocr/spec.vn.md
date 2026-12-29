# Spec Delta

## Purpose

Mô tả cách người dùng chọn một vùng màn hình và cách app đọc chữ trong đó để dịch.

## ADDED Requirements

### Requirement: Select a screen region

Phím chọn vùng SHALL cho người dùng kéo một khung chữ nhật ở bất kỳ màn hình nào.

#### Scenario: Start selecting
- **WHEN** app đang active và người dùng bấm Alt+S
- **THEN** màn hình tối mờ đi và người dùng kéo được khung chọn
- **AND** popup ẩn trong lúc chọn

#### Scenario: Frozen picture
- **WHEN** nội dung màn hình thay đổi hoặc menu sẽ đóng sau khi bấm Alt+S
- **THEN** người dùng vẫn chọn trên hình ảnh đúng lúc bấm phím

#### Scenario: Any screen and scaling
- **WHEN** người dùng kéo trên màn hình phụ hoặc màn hình có phóng to (scaling)
- **THEN** chữ được đọc đúng là chữ nằm trong khung

#### Scenario: Hotkey pressed again
- **WHEN** đang chọn mà người dùng bấm Alt+S lần nữa
- **THEN** vẫn chọn tiếp, không hiện thêm lớp phủ thứ hai

### Requirement: Cancel the selection

Người dùng SHALL thoát được chế độ chọn mà không dịch gì.

#### Scenario: Esc or right click
- **WHEN** người dùng bấm Esc hoặc click chuột phải khi đang chọn
- **THEN** màn hình trở lại bình thường
- **AND** popup như trước đó

#### Scenario: Click without dragging
- **WHEN** người dùng click mà không kéo khung
- **THEN** hủy chọn, không báo lỗi

#### Scenario: App deactivated while selecting
- **WHEN** đang chọn mà người dùng tắt active
- **THEN** hủy chọn

### Requirement: Read and translate the region

App SHALL nhận diện chữ trong vùng đã chọn và dịch theo ngôn ngữ đã chọn.

#### Scenario: Region with English text
- **WHEN** người dùng kéo lên ảnh có chữ tiếng Anh rồi thả chuột
- **THEN** popup hiện chữ nhận diện được ở ô input
- **AND** được dịch luôn, người dùng không cần làm gì thêm

#### Scenario: Several lines
- **WHEN** vùng chọn có nhiều dòng chữ
- **THEN** ô input hiện thành từng dòng, từ trên xuống

### Requirement: English recognizer

App SHALL nhận diện chữ bằng bộ nhận diện tiếng Anh, dù chọn ngôn ngữ nguồn nào.

#### Scenario: Another source language is chosen
- **WHEN** ngôn ngữ nguồn không phải tiếng Anh và người dùng chọn một vùng
- **THEN** ký tự vẫn được đọc bằng bộ nhận diện tiếng Anh
- **AND** chữ được dịch theo ngôn ngữ nguồn đã chọn

#### Scenario: Recognizer is missing
- **WHEN** Windows chưa cài bộ nhận diện tiếng Anh
- **THEN** hộp lỗi bảo người dùng cài gói ngôn ngữ tiếng Anh
- **AND** app vẫn chạy

### Requirement: No text found

Khi không nhận diện được chữ, app SHALL báo lỗi và không dịch gì.

#### Scenario: Picture without text
- **WHEN** vùng chọn không có chữ đọc được
- **THEN** hộp lỗi báo không nhận diện được chữ
- **AND** ô input và output giữ nguyên nội dung cũ

### Requirement: Reading failure

Khi không chụp được màn hình hoặc không đọc được ảnh, app SHALL báo lỗi và tiếp tục chạy.

#### Scenario: Capture or recognition fails
- **WHEN** Windows không chụp được màn hình hoặc không nhận dạng được ảnh
- **THEN** hộp lỗi cho biết bước nào bị hỏng
- **AND** ô input và output giữ nội dung cũ

### Requirement: Screen picture stays private

Ảnh chụp MUST NOT được lưu hay gửi đi đâu; chỉ chữ nhận diện được gửi đi dịch.

#### Scenario: After a capture
- **WHEN** đã đọc xong một vùng
- **THEN** không còn file ảnh nào trên máy
- **AND** chỉ chữ nhận diện được gửi cho engine dịch
