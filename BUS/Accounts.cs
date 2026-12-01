using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace QuanLyVeSuKien.BUS;

internal sealed record AccountInfo(int Id, string Username, string DisplayName, Role Role, bool Active);
internal sealed record PasswordData(byte[] Hash, byte[] Salt, int Iterations)
{
    private const int WorkFactor = 600_000;

    public static PasswordData Create(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        return new PasswordData(Derive(password, salt, WorkFactor), salt, WorkFactor);
    }

    public bool Matches(string password) =>
        CryptographicOperations.FixedTimeEquals(Hash, Derive(password, Salt, Iterations));

    private static byte[] Derive(string password, byte[] salt, int iterations)
    {
        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
        return pbkdf2.GetBytes(32);
    }
}

internal sealed record LoginData(AccountInfo Account, PasswordData Password);

internal interface IAccountStore
{
    LoginData? FindLogin(string username);
    AccountInfo? Find(int id);
    IReadOnlyList<AccountInfo> List();
    void Create(string username, string displayName, Role role, PasswordData password);
    void Update(int id, string displayName, Role role, bool active, PasswordData? password);
}

internal sealed class AccountService
{
    private static readonly Regex ValidUsername = new(@"\A[a-z0-9._-]{3,50}\z");
    private readonly IAccountStore store;
    private int? currentId;

    public AccountService(IAccountStore store) => this.store = store;

    public AccountInfo? SignIn(string username, string password)
    {
        SignOut();
        username = Normalize(username);
        if (!ValidUsername.IsMatch(username) || password.Length is 0 or > 128) return null;

        var login = store.FindLogin(username);
        if (login is not { Account.Active: true } || !login.Password.Matches(password)) return null;
        currentId = login.Account.Id;
        return login.Account;
    }

    public void SignOut() => currentId = null;

    public bool IsCurrentAccount(int id) => currentId == id;

    public AccountInfo Require(Permission permission)
    {
        var account = currentId is int id ? store.Find(id) : null;
        if (account is not { Active: true } || !Access.Allows(account.Role, permission))
            throw new UnauthorizedAccessException("Tài khoản không có quyền thực hiện thao tác này.");
        return account;
    }

    public IReadOnlyList<AccountInfo> List()
    {
        Require(Permission.Accounts);
        return store.List();
    }

    public void Create(string username, string name, Role role, string password)
    {
        Require(Permission.Accounts);
        if (!Enum.IsDefined(role)) throw new ArgumentException("Hãy chọn vai trò.");
        store.Create(CheckUsername(username), CheckName(name), role, CheckPassword(password));
    }

    public void Update(int id, string name, Role role, bool active, string password)
    {
        var actor = Require(Permission.Accounts);
        if (id == actor.Id && (!active || role != Role.Admin))
            throw new InvalidOperationException("Bạn không thể khóa hoặc đổi vai trò của tài khoản đang dùng.");
        if (!Enum.IsDefined(role)) throw new ArgumentException("Hãy chọn vai trò.");
        store.Update(id, CheckName(name), role, active, password.Length == 0 ? null : CheckPassword(password));
    }

    private static string Normalize(string username) => username.Trim().ToLowerInvariant();

    private static string CheckUsername(string username)
    {
        username = Normalize(username);
        if (!ValidUsername.IsMatch(username))
            throw new ArgumentException("Tên đăng nhập dài 3–50 ký tự. Dùng chữ không dấu, số, dấu chấm, gạch dưới hoặc gạch ngang.");
        return username;
    }

    private static string CheckName(string name)
    {
        name = name.Trim();
        return name.Length is > 0 and <= 100 ? name : throw new ArgumentException("Họ tên phải có từ 1 đến 100 ký tự.");
    }

    private static PasswordData CheckPassword(string password) => password.Length is >= 12 and <= 128
        ? PasswordData.Create(password)
        : throw new ArgumentException("Mật khẩu phải có từ 12 đến 128 ký tự.");
}
