using QuanLyVeSuKien.BUS;
using System.Globalization;

namespace QuanLyVeSuKien.UI;

internal sealed partial class MainForm : Form
{
    private readonly AccountService? service;
    private readonly string welcomeText = "Chọn một chức năng trong menu để bắt đầu.";
    private AccountsPage? accountsPage;
    private Button? selectedMenu;

    public MainForm() => InitializeComponent();

    public MainForm(AccountService service, AccountInfo user) : this()
    {
        this.service = service;
        identityLabel.Text = user.DisplayName;
        avatarLabel.Text = StringInfo.GetNextTextElement(user.DisplayName.Trim()).ToUpperInvariant();
        roleLabel.Text = Access.Name(user.Role);
        welcomeText = $"Xin chào, {user.DisplayName}.";
        welcomeLabel.Text = welcomeText;
        ControlAppearance.Round(avatarLabel, 10);
        ControlAppearance.StyleAction(logoutButton, primary: false);
        ControlAppearance.Round(homeLayout, 12);
        ControlAppearance.Round(homeHintLabel, 8);
        foreach (Button menuButton in menuPanel.Controls.OfType<Button>())
        {
            ControlAppearance.Round(menuButton, 7);
            menuButton.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 84, 103);
        }
        SelectMenu(homeButton);

        BindMenu(accountsButton, Permission.Accounts, user.Role);
        BindMenu(eventsButton, Permission.Events, user.Role);
        BindMenu(seatingButton, Permission.Seating, user.Role);
        BindMenu(salesPeriodsButton, Permission.SalesPeriods, user.Role);
        BindMenu(customersButton, Permission.Customers, user.Role);
        BindMenu(ordersButton, Permission.Orders, user.Role);
        BindMenu(paymentsButton, Permission.Payments, user.Role);
        BindMenu(ticketsButton, Permission.Tickets, user.Role);
        BindMenu(checkInButton, Permission.CheckIn, user.Role);
        BindMenu(refundsButton, Permission.Refunds, user.Role);
        BindMenu(ticketReportsButton, Permission.TicketReports, user.Role);
        BindMenu(revenueButton, Permission.Revenue, user.Role);
    }

    private void BindMenu(Button button, Permission permission, Role role)
    {
        var feature = Access.Features.Single(item => item.Permission == permission);
        button.Visible = Access.Allows(role, permission);
        button.Click += (_, _) => OpenFeature(button, feature);
    }

    private void HomeButton_Click(object? sender, EventArgs e)
    {
        CloseAccountsPage();
        homeLayout.Visible = true;
        homeTitleLabel.Text = "Tổng quan";
        welcomeLabel.Text = welcomeText;
        homeHintLabel.Visible = true;
        SelectMenu(homeButton);
    }

    private void LogoutButton_Click(object? sender, EventArgs e) => DialogResult = DialogResult.Retry;

    private void OpenFeature(Button button, Feature feature)
    {
        if (service is null) return;
        try
        {
            service.Require(feature.Permission);
            if (feature.Permission == Permission.Accounts)
            {
                if (accountsPage is not null) return;
                var page = new AccountsPage(service)
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    ShowInTaskbar = false,
                    Dock = DockStyle.Fill
                };
                homeLayout.Visible = false;
                contentPanel.Controls.Add(page);
                page.Show();
                accountsPage = page;
                SelectMenu(button);
                return;
            }

            CloseAccountsPage();
            homeTitleLabel.Text = feature.Title;
            welcomeLabel.Text = "Chức năng hiện chưa khả dụng.";
            homeHintLabel.Visible = false;
            homeLayout.Visible = true;
            SelectMenu(button);
        }
        catch (Exception error) when (Screens.IsExpected(error)) { Screens.Warn(this, error); }
    }

    private void SelectMenu(Button button)
    {
        if (selectedMenu is not null)
        {
            selectedMenu.BackColor = menuPanel.BackColor;
            selectedMenu.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 69, 88);
            selectedMenu.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 84, 103);
        }
        button.BackColor = Color.FromArgb(14, 104, 103);
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(11, 92, 90);
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(7, 69, 68);
        selectedMenu = button;
    }

    private void CloseAccountsPage()
    {
        accountsPage?.Dispose();
        accountsPage = null;
    }
}
