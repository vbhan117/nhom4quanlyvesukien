using System.Data.SqlClient;

namespace QuanLyVeSuKien.UI;

internal static class Screens
{
    public static bool IsExpected(Exception error) =>
        error is SqlException or InvalidOperationException or UnauthorizedAccessException or ArgumentException;

    public static string Message(Exception error) => error is SqlException
        ? "Không thực hiện được thao tác với SQL Server. Kiểm tra kết nối, quyền truy cập và việc tạo bảng TaiKhoan."
        : error.Message;

    public static void Warn(IWin32Window owner, Exception error) =>
        MessageBox.Show(owner, Message(error), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
