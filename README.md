# Bài 4: Hệ Thống Quản Lý Đăng Ký Khóa Học & Điểm

- **Công nghệ:** C# WinForms (.NET 8.0), Entity Framework Core 8 (**Code First & Migrations**), LINQ to Entities, SQL Server, ClosedXML.
- **Kiến trúc:** 3-Layer (`QLKhoaHoc.DTO`, `QLKhoaHoc.DAO`, `QLKhoaHoc.BUS`, `QLKhoaHoc.GUI`).

## Điểm kỹ thuật nổi bật
- Toàn bộ bảng, khóa chính (gồm khóa chính phức hợp `(MaHV, MaKH)`), khóa ngoại, `UNIQUE`, `CHECK`, `DEFAULT GETDATE()`, và `DeleteBehavior.Restrict` được cấu hình bằng **Fluent API** trong `OnModelCreating`.
- **2 Migrations** trong `QLKhoaHoc.DAO/Migrations`:
  1. `InitialCreate`: Khởi tạo 3 bảng + `HasData()` seeding 5 học viên, 6 khóa học, 5 đăng ký mẫu.
  2. `AddStudentClassesAndNotes`: Bổ sung cột `Lop` vào `HocVien` và `GhiChu` vào `DangKy` không mất dữ liệu cũ.
- **3 Tab chức năng:** Quản lý Học viên (kiểm tra Email hợp lệ & không trùng), Quản lý Khóa học (chặn xóa khóa đã có đăng ký), Đăng ký & Điểm (CheckBox chọn nhiều môn, chặn trùng môn & quá 20 tín chỉ, sửa điểm trực tiếp trên lưới, tự tính GPA có trọng số tín chỉ, xếp loại 5 mức, xuất bảng điểm Excel `.xlsx`).

## Hướng dẫn chạy
1. Mở `Bai4_QLKhoaHoc.sln` bằng Visual Studio 2022, đặt `QLKhoaHoc.GUI` làm Startup Project.
2. Mở **Package Manager Console** (Default project: `QLKhoaHoc.DAO`) và chạy:
   ```powershell
   Update-Database
   ```
   *(EF Core sẽ tự tạo CSDL `QLKhoaHoc_DB` và nạp dữ liệu mẫu — không cần tạo DB bằng tay.)*
3. Bấm **F5** để chạy ứng dụng.
