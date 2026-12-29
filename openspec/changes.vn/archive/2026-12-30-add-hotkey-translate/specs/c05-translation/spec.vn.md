# Spec Delta

## Purpose

Mô tả cách chữ được dịch giữa các ngôn ngữ người dùng chọn, và xử lý khi dịch lỗi.

## ADDED Requirements

### Requirement: Translate with Google Translate

App SHALL dịch bằng Google Translate, người dùng không cần API key, tài khoản hay cài đặt gì.

#### Scenario: Successful translation
- **WHEN** yêu cầu dịch "Good morning" từ tiếng Anh sang tiếng Việt
- **THEN** bản dịch tiếng Việt hiện ở ô output

#### Scenario: Several lines
- **WHEN** đoạn chữ có nhiều dòng hoặc nhiều đoạn
- **THEN** bản dịch giữ nguyên chỗ xuống dòng

### Requirement: Language choice

Người dùng SHALL chọn được mọi ngôn ngữ Google Translate hỗ trợ cho nguồn và đích.

#### Scenario: Choose languages
- **WHEN** người dùng chọn ngôn ngữ nguồn hoặc đích khác
- **THEN** lần dịch tiếp theo dùng cặp đó

#### Scenario: Default pair
- **WHEN** người dùng chưa từng chọn ngôn ngữ
- **THEN** nguồn là tiếng Anh, đích là tiếng Việt

### Requirement: Automatic source detection

Ô chọn nguồn SHALL có tự nhận diện ngôn ngữ; ô chọn đích MUST NOT có.

#### Scenario: Auto-detect
- **WHEN** nguồn để tự nhận diện và dịch một đoạn tiếng Pháp
- **THEN** đoạn đó được dịch từ tiếng Pháp sang ngôn ngữ đích

### Requirement: Latest translation wins

Lần dịch mới khi đang dịch dở SHALL thay thế lần cũ, dù gọi bằng phím tắt hay nút.

#### Scenario: Second request
- **WHEN** đang dịch dở thì người dùng gọi lần dịch khác
- **THEN** chỉ hiện kết quả hoặc lỗi của lần mới
- **AND** lần cũ không bao giờ ghi đè, kể cả khi trả về sau

### Requirement: Translation failure

Khi dịch lỗi, app SHALL báo lý do, giữ chữ ở ô input và xóa ô output.

#### Scenario: No network
- **WHEN** máy không có mạng
- **THEN** hộp lỗi báo không kết nối được dịch vụ dịch

#### Scenario: No answer in time
- **WHEN** dịch vụ không trả lời trong 10 giây
- **THEN** hộp lỗi báo request timeout

#### Scenario: Request refused
- **WHEN** Google từ chối request, ví dụ do gửi quá nhiều
- **THEN** hộp lỗi báo Google từ chối và bảo thử lại sau

#### Scenario: Retry
- **WHEN** người dùng bấm Translate lại sau khi lỗi
- **THEN** đúng đoạn chữ ở ô input được dịch lại

### Requirement: Text length limit

App SHALL nhận tối đa 5.000 ký tự cho một lần dịch.

#### Scenario: Text too long
- **WHEN** đoạn cần dịch dài hơn 5.000 ký tự
- **THEN** hộp lỗi nêu giới hạn và không gửi gì đi
- **AND** toàn bộ chữ vẫn ở ô input
