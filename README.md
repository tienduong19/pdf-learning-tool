# PDF Learning Tool - HSK 5

Một công cụ học tập hiệu quả để học HSK 5 với file PDF.

## Tính năng

✅ Mở và xem file PDF  
✅ Điều hướng qua các trang (Trang trước/Sau)  
✅ Ghi chú theo từng trang  
✅ Xóa ghi chú  
✅ Lưu tiến độ học tập  
✅ Database SQLite tự động lưu trữ  

## Yêu cầu hệ thống

- Windows 10 trở lên
- .NET 6.0 Runtime trở lên
- Visual Studio 2022 (để build)

## Cài đặt & Chạy

### Clone repository
```bash
git clone https://github.com/tienduong19/pdf-learning-tool.git
cd pdf-learning-tool
```

### Mở trong Visual Studio
1. Mở Visual Studio 2022
2. File > Open > Folder
3. Chọn folder `PDFLearningTool`
4. Visual Studio sẽ tự động load project

### Build & Run
1. Nhấp Ctrl + B để build
2. Nhấp F5 để chạy
3. Ứng dụng sẽ khởi động

## Cách sử dụng

1. **Mở PDF**: Nhấn nút "📂 Mở PDF" và chọn file PDF
2. **Điều hướng**: Dùng nút "◀ Trang trước" hoặc "Trang sau ▶" để chuyển trang
3. **Ghi chú**: Viết ghi chú trong khung bên phải và nhấn "➕ Thêm Ghi Chú"
4. **Lưu tiến độ**: Nhấn "💾 Lưu tiến độ" để lưu trang hiện tại
5. **Xóa ghi chú**: Nhấn nút "🗑️" ở mỗi ghi chú

## Thư mục lưu trữ

- `learning_data.db` - Database SQLite chứa toàn bộ ghi chú và tiến độ

## Công nghệ sử dụng

- **WPF** - Windows Presentation Foundation
- **PdfSharp** - Thư viện xử lý PDF
- **SQLite** - Database
- **Dapper** - ORM
- **.NET 6.0** - Framework

## License

MIT
