using QuanLyVeSuKien.BUS;

namespace QuanLyVeSuKien.UI;

internal sealed partial class AccountsPage : Form
{
    private readonly AccountService? service;

    public AccountsPage() => InitializeComponent();

    public AccountsPage(AccountService service) : this()
    {
        this.service = service;
        ControlAppearance.StyleAction(addButton, primary: true);
        ControlAppearance.StyleAction(editButton, primary: false);
        ControlAppearance.StyleAction(reloadButton, primary: false);
        Reload();
    }

    private void Reload()
    {
        if (service is null) return;
        accountsGrid.DataSource = service.List().Select(account => new AccountRow(account)).ToList();
        UpdateEditButton();
    }

    private void AddButton_Click(object? sender, EventArgs e) => Edit(null);
    private void EditButton_Click(object? sender, EventArgs e) => EditSelected();
    private void ReloadButton_Click(object? sender, EventArgs e) => Run(Reload);
    private void AccountsGrid_SelectionChanged(object? sender, EventArgs e) => UpdateEditButton();

    private void AccountsGrid_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) EditSelected();
    }

    private void UpdateEditButton() => editButton.Enabled = accountsGrid.CurrentRow?.DataBoundItem is AccountRow;

    private void EditSelected()
    {
        if (accountsGrid.CurrentRow?.DataBoundItem is AccountRow row) Edit(row.Account);
    }

    private void Edit(AccountInfo? account)
    {
        if (service is null) return;
        Run(() =>
        {
            service.Require(Permission.Accounts);
            using var editor = new AccountEditor(service, account);
            if (editor.ShowDialog(this) == DialogResult.OK) Reload();
        });
    }

    private void Run(Action action)
    {
        try { action(); }
        catch (Exception error) when (Screens.IsExpected(error)) { Screens.Warn(this, error); }
    }

    private sealed record AccountRow(AccountInfo Account)
    {
        public string Username => Account.Username;
        public string Name => Account.DisplayName;
        public string RoleName => Access.Name(Account.Role);
        public string Status => Account.Active ? "Đang hoạt động" : "Đã khóa";
    }
}
