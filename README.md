# Cấu trúc mã nguồn WinForms

```text
QuanLyVeSuKien/
├── Program.cs
├── QuanLyVeSuKien.sln
├── QuanLyVeSuKien.csproj
├── UI/
│   ├── LoginForm.cs, LoginForm.Designer.cs, LoginForm.resx
│   ├── MainForm.cs, MainForm.Designer.cs, MainForm.resx
│   ├── AccountsPage.cs, AccountsPage.Designer.cs, AccountsPage.resx
│   ├── AccountEditor.cs, AccountEditor.Designer.cs, AccountEditor.resx
│   ├── ControlAppearance.cs
│   └── Screens.cs
├── BUS/
│   ├── Access.cs
│   └── Accounts.cs
├── DAL/
│   └── SqlAccountStore.cs
├── Database/
│   └── 01_TaiKhoan.sql
└── Assets/
    └── login-sunset.jpg
```

### Đặt file mới ở đâu

| Thư mục | Nội dung nên đặt ở đây |
| --- | --- |
| `UI/` | Tạo form, hộp thoại và màn hình của từng chức năng. File `.cs` nhận thao tác từ người dùng, gọi lớp nghiệp vụ rồi hiển thị kết quả. File `.Designer.cs` lưu bố cục kéo thả và `.resx` lưu tài nguyên của form. |
| `BUS/` | Tạo lớp xử lý nghiệp vụ như kiểm tra quyền, kiểm tra dữ liệu và áp dụng quy tắc đặt vé, thanh toán hoặc hoàn vé. Lớp này gọi DAL khi cần đọc hoặc ghi dữ liệu. |
| `DAL/` | Tạo lớp truy cập dữ liệu cho từng nhóm chức năng. Đặt câu lệnh SQL có tham số, phần đọc kết quả truy vấn và phần ghi dữ liệu vào đây. |
| `Database/` | Tạo script SQL có số thứ tự cho bảng mới, khóa, ràng buộc hoặc thay đổi cấu trúc cơ sở dữ liệu. |
| `Assets/` | Đặt ảnh, biểu tượng và tài nguyên cần đóng gói cùng ứng dụng. Ảnh đăng nhập hiện dùng [phong cảnh của Dzo trên Unsplash](https://unsplash.com/photos/PtzS6h6dk2E). |

### Các file dùng chung

| File | Tác dụng |
| --- | --- |
| [Program.cs](Program.cs) | Điểm khởi động. Khai báo chuỗi kết nối, tạo lớp xử lý tài khoản, mở form đăng nhập và điều hướng sau khi đăng nhập hoặc đăng xuất. |
| [QuanLyVeSuKien.sln](QuanLyVeSuKien.sln) | Solution để cả nhóm mở dự án trong Visual Studio. |
| [QuanLyVeSuKien.csproj](QuanLyVeSuKien.csproj) | Cấu hình .NET, WinForms, thư viện kết nối SQL Server và cách Visual Studio nhóm file Designer cùng tài nguyên. |
| [UI/MainForm.cs](UI/MainForm.cs) | Khung màn hình chính. Hiện menu theo vai trò và mở màn hình chức năng trong vùng nội dung. |
| [UI/ControlAppearance.cs](UI/ControlAppearance.cs) | Dùng chung kiểu bo góc, màu khi rê hoặc nhấn nút và viền ô nhập khi được chọn. |
| [UI/Screens.cs](UI/Screens.cs) | Nhận diện các lỗi dự kiến và chuyển chúng thành thông báo hiển thị trên form. |
| [BUS/Access.cs](BUS/Access.cs) | Khai báo vai trò, chức năng và quyền. Khi thêm mục menu, khai báo quyền tại đây và kiểm tra lại ở lớp xử lý trước khi thao tác. |
| [BUS/Accounts.cs](BUS/Accounts.cs) | Kiểm tra mật khẩu, giữ phiên đăng nhập và xử lý các thao tác quản lý tài khoản. File cũng định nghĩa dữ liệu tài khoản và giao diện `IAccountStore` để DAL triển khai. |
| [DAL/SqlAccountStore.cs](DAL/SqlAccountStore.cs) | Đọc tài khoản để xác thực, tải danh sách, thêm và cập nhật tài khoản trong SQL Server. |
| [Database/01_TaiKhoan.sql](Database/01_TaiKhoan.sql) | Định nghĩa bảng tài khoản và các ràng buộc như tên đăng nhập duy nhất. |

### Ví dụ thêm chức năng đặt vé

1. Tạo `BookingForm.cs` trong `UI/` bằng **Add → Windows Form** để Visual Studio tạo cả file Designer và tài nguyên. Form nhận dữ liệu và gọi lớp nghiệp vụ.
2. Tạo `BookingService.cs` trong `BUS/` để kiểm tra quyền đặt vé, dữ liệu nhập và điều kiện giữ ghế trước khi yêu cầu lưu.
3. Tạo `SqlBookingStore.cs` trong `DAL/` để truy vấn ghế và lưu đơn vào SQL Server. Nếu cần thay đổi bảng, thêm script tương ứng trong `Database/`.
4. Nối mục **Đặt vé và giữ chỗ** trong `UI/MainForm.cs` với form mới. Dùng lại quyền `Permission.Orders` trong `BUS/Access.cs`. Khi người dùng bấm lưu, dữ liệu đi từ **UI → BUS → DAL**, rồi kết quả được trả về form để hiển thị.
