using System.Data;
using System.Data.SqlClient;
using QuanLyVeSuKien.BUS;

namespace QuanLyVeSuKien.DAL;

internal sealed class SqlAccountStore : IAccountStore
{
    private const string Fields = "Id, TenDangNhap, HoTen, VaiTro, HoatDong";
    private readonly string connectionString;

    public SqlAccountStore(string connectionString)
    {
        var settings = new SqlConnectionStringBuilder(connectionString)
        {
            Encrypt = true,
            PersistSecurityInfo = false
        };
        if (string.IsNullOrWhiteSpace(settings.InitialCatalog) ||
            new[] { "master", "model", "msdb", "tempdb" }.Contains(settings.InitialCatalog, StringComparer.OrdinalIgnoreCase))
            throw new ArgumentException("Hãy chỉ định tên cơ sở dữ liệu của ứng dụng trong chuỗi kết nối.");
        this.connectionString = settings.ConnectionString;
    }

    private SqlConnection Open()
    {
        var db = new SqlConnection(connectionString);
        try { db.Open(); return db; }
        catch { db.Dispose(); throw; }
    }

    public LoginData? FindLogin(string username)
    {
        using var db = Open();
        using var cmd = new SqlCommand(
            $"SELECT {Fields}, MatKhauHash, MatKhauSalt, SoVongBam FROM dbo.TaiKhoan WHERE TenDangNhap = @Username", db);
        cmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = username;
        using var reader = cmd.ExecuteReader();
        return reader.Read()
            ? new LoginData(ReadAccount(reader), new PasswordData(reader.GetFieldValue<byte[]>(5),
                reader.GetFieldValue<byte[]>(6), reader.GetInt32(7)))
            : null;
    }

    public AccountInfo? Find(int id)
    {
        using var db = Open();
        using var cmd = new SqlCommand($"SELECT {Fields} FROM dbo.TaiKhoan WHERE Id = @Id", db);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? ReadAccount(reader) : null;
    }

    public IReadOnlyList<AccountInfo> List()
    {
        using var db = Open();
        using var cmd = new SqlCommand($"SELECT {Fields} FROM dbo.TaiKhoan ORDER BY TenDangNhap", db);
        using var reader = cmd.ExecuteReader();
        var results = new List<AccountInfo>();
        while (reader.Read()) results.Add(ReadAccount(reader));
        return results;
    }

    public void Create(string username, string displayName, Role role, PasswordData password)
    {
        using var db = Open();
        Insert(db, null, username, displayName, role, password);
    }

    public void Update(int id, string displayName, Role role, bool active, PasswordData? password)
    {
        using var db = Open();
        using var transaction = db.BeginTransaction(IsolationLevel.Serializable);
        if (!active || role != Role.Admin)
        {
            const string checkSql = @"SELECT COUNT(*) FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK)
                                     WHERE VaiTro = 1 AND HoatDong = 1 AND Id <> @Id";
            using var check = new SqlCommand(checkSql, db, transaction);
            check.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            if ((int)check.ExecuteScalar()! == 0)
                throw new InvalidOperationException("Hệ thống phải còn ít nhất một Admin đang hoạt động.");
        }

        const string sql = @"UPDATE dbo.TaiKhoan SET HoTen = @Name, VaiTro = @Role, HoatDong = @Active,
                             MatKhauHash = COALESCE(@Hash, MatKhauHash),
                             MatKhauSalt = COALESCE(@Salt, MatKhauSalt),
                             SoVongBam = COALESCE(@Iterations, SoVongBam) WHERE Id = @Id";
        using var cmd = new SqlCommand(sql, db, transaction);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = displayName;
        cmd.Parameters.Add("@Role", SqlDbType.TinyInt).Value = (byte)role;
        cmd.Parameters.Add("@Active", SqlDbType.Bit).Value = active;
        SetPassword(cmd, password);
        if (cmd.ExecuteNonQuery() != 1) throw new InvalidOperationException("Tài khoản này không còn tồn tại.");
        transaction.Commit();
    }

    private static void Insert(SqlConnection db, SqlTransaction? transaction, string username,
        string name, Role role, PasswordData password)
    {
        const string sql = @"INSERT INTO dbo.TaiKhoan
            (TenDangNhap, HoTen, VaiTro, MatKhauHash, MatKhauSalt, SoVongBam)
            VALUES (@Username, @Name, @Role, @Hash, @Salt, @Iterations)";
        using var cmd = new SqlCommand(sql, db, transaction);
        cmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = username;
        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
        cmd.Parameters.Add("@Role", SqlDbType.TinyInt).Value = (byte)role;
        SetPassword(cmd, password);
        try { cmd.ExecuteNonQuery(); }
        catch (SqlException e) when (e.Number is 2601 or 2627)
        {
            throw new InvalidOperationException("Tên đăng nhập đã được sử dụng.", e);
        }
    }

    private static void SetPassword(SqlCommand cmd, PasswordData? password)
    {
        cmd.Parameters.Add("@Hash", SqlDbType.Binary, 32).Value = (object?)password?.Hash ?? DBNull.Value;
        cmd.Parameters.Add("@Salt", SqlDbType.Binary, 16).Value = (object?)password?.Salt ?? DBNull.Value;
        cmd.Parameters.Add("@Iterations", SqlDbType.Int).Value = (object?)password?.Iterations ?? DBNull.Value;
    }

    private static AccountInfo ReadAccount(SqlDataReader reader) =>
        new(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), (Role)reader.GetByte(3), reader.GetBoolean(4));
}
