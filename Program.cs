using QuanLyVeSuKien.BUS;
using QuanLyVeSuKien.DAL;
using QuanLyVeSuKien.UI;

namespace QuanLyVeSuKien;

internal static class Program
{
    // Sửa Server và Database theo cấu hình SQL Server của bạn.
    private const string SqlConnectionString =
        @"Server=.\SQLEXPRESS;Database=QuanLyVeSuKien;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            var service = new AccountService(new SqlAccountStore(SqlConnectionString));

            while (true)
            {
                using var login = new LoginForm(service);
                if (login.ShowDialog() != DialogResult.OK || login.Account is not { } user) break;
                using var main = new MainForm(service, user);
                bool logout = main.ShowDialog() == DialogResult.Retry;
                service.SignOut();
                if (!logout) break;
            }
        }
        catch (Exception error) when (Screens.IsExpected(error))
        {
            MessageBox.Show(Screens.Message(error), "Quản lý vé sự kiện", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
