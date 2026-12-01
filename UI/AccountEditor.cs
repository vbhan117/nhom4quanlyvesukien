using QuanLyVeSuKien.BUS;

namespace QuanLyVeSuKien.UI;

internal sealed partial class AccountEditor : Form
{
    private readonly AccountService? service;
    private readonly AccountInfo? existing;

    public AccountEditor() => InitializeComponent();

    public AccountEditor(AccountService service, AccountInfo? existing) : this()
    {
        this.service = service;
        this.existing = existing;
        ControlAppearance.StyleAction(saveButton, primary: true);
        ControlAppearance.StyleAction(cancelButton, primary: false);
        Text = existing is null ? "Thêm tài khoản" : "Chỉnh sửa tài khoản";
        titleLabel.Text = Text;

        usernameBox.Text = existing?.Username ?? "";
        usernameBox.ReadOnly = existing is not null;
        displayNameBox.Text = existing?.DisplayName ?? "";
        bool editingOwnAccount = existing is not null && service.IsCurrentAccount(existing.Id);
        var roles = Enum.GetValues<Role>().Select(role => new RoleOption(role, Access.Name(role))).ToArray();
        roleBox.DisplayMember = nameof(RoleOption.Name);
        roleBox.Items.AddRange(roles);
        var selectedRole = existing?.Role ?? Role.Seller;
        roleBox.SelectedIndex = Array.FindIndex(roles, option => option.Role == selectedRole);
        roleBox.Enabled = !editingOwnAccount;
        activeBox.Checked = existing?.Active ?? true;
        activeBox.Enabled = existing is not null && !editingOwnAccount;
        if (existing is not null)
            passwordLabel.Text = "Mật khẩu mới (để trống nếu giữ mật khẩu cũ)";
        passwordBox.AccessibleName = passwordLabel.Text;
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        if (service is null) return;
        try
        {
            if (roleBox.SelectedItem is not RoleOption option)
                throw new InvalidOperationException("Hãy chọn vai trò.");
            var role = option.Role;
            if (existing is null) service.Create(usernameBox.Text, displayNameBox.Text, role, passwordBox.Text);
            else service.Update(existing.Id, displayNameBox.Text, role, activeBox.Checked, passwordBox.Text);
            passwordBox.Clear();
            DialogResult = DialogResult.OK;
        }
        catch (Exception error) when (Screens.IsExpected(error))
        {
            feedbackLabel.Text = Screens.Message(error);
        }
    }

    private sealed record RoleOption(Role Role, string Name);
}
