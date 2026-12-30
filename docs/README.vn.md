# Tài liệu ATranslate

[English](README.md)

Mọi thứ một developer cần để hiểu và sửa ATranslate. Các trang này là nguồn thông tin duy nhất về việc app phải hoạt động ra sao, được xây dựng thế nào và vì sao. Muốn biết cách *dùng* app, hãy đọc [hướng dẫn sử dụng](../README.vn.md).

## Đọc theo thứ tự này

| Bước | Trang | Bạn sẽ biết |
|---|---|---|
| 1 | [Tổng quan](overview.vn.md) | App làm gì, có giới hạn nào, dùng những thuật ngữ gì |
| 2 | [Bắt đầu](getting-started.vn.md) | Cách build, chạy và debug |
| 3 | [Kiến trúc](architecture.vn.md) | Code được chia thế nào, file nào phụ trách việc gì |
| 4 | [Luồng chạy](flows.vn.md) | Từng bước xảy ra khi người dùng thao tác |
| 5 | [Phát triển](development.vn.md) | Cách thực hiện một thay đổi và vượt qua các bước kiểm tra |

Các trang còn lại đọc khi cần.

## Tìm trang

| Tôi muốn... | Trang |
|---|---|
| Biết popup phải hoạt động thế nào | [features/popup](features/popup.vn.md) |
| Biết phím tắt và trạng thái bật/tắt hoạt động thế nào | [features/hotkeys](features/hotkeys.vn.md) |
| Biết app lấy chữ từ app khác thế nào | [features/selection](features/selection.vn.md) |
| Biết app đọc chữ trên màn hình thế nào | [features/screen-ocr](features/screen-ocr.vn.md) |
| Biết app dịch thế nào và khi lỗi thì sao | [features/translation](features/translation.vn.md) |
| Biết màn hình cài đặt làm gì và app lưu những gì | [features/settings](features/settings.vn.md) |
| Sửa `engines.json` hoặc `settings.json` | [Cấu hình](configuration.vn.md) |
| Thêm engine, phím tắt, cài đặt, lỗi, icon hoặc màu | [Phát triển: công thức](development.vn.md#công-thức) |
| Hiểu vì sao commit hoặc CI bị lỗi | [Phát triển: kiểm tra](development.vn.md#kiểm-tra) |
| Viết hoặc chạy test | [Kiểm thử](testing.vn.md) |
| Biết vì sao chọn cách làm này | [Quyết định](decisions.vn.md) |

## Quy tắc của bộ tài liệu

- **Mỗi thông tin chỉ nằm ở một chỗ.** Trang khác dẫn link tới đó, không chép lại.
- **`features/` mô tả hành vi mong muốn.** Nếu code khác với tài liệu thì một trong hai đang sai: sửa ngay trong cùng commit.
- **Sửa tài liệu cùng với code**, trong cùng một commit.
- **Tiếng Anh và tiếng Việt đi cùng nhau.** `page.md` là bản gốc, `page.vn.md` là bản dịch. Nếu hai bản khác nhau thì bản tiếng Anh đúng.
- **Sơ đồ dùng Mermaid** để có thể review như văn bản. Ảnh chỉ dùng cho giao diện, đặt trong `images/`, và không chứa thông tin nào mà phần chữ không có.
- Nhắc tới file và class bằng tên, không bằng số dòng.
