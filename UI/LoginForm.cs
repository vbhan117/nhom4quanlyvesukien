using QuanLyVeSuKien.BUS;

namespace QuanLyVeSuKien.UI;

internal sealed partial class LoginForm : Form
{
    private readonly AccountService? service;
    public AccountInfo? Account { get; private set; }

    public LoginForm() => InitializeComponent();

    public LoginForm(AccountService service) : this()
    {
        this.service = service;
        ControlAppearance.Round(landscapePicture, 20);
        ControlAppearance.StyleInput(usernamePanel, usernameBox);
        ControlAppearance.StyleInput(passwordPanel, passwordBox);
        ControlAppearance.StyleAction(loginButton, primary: true);
        usernameBox.TextChanged += (_, _) => feedbackLabel.Text = "";
        passwordBox.TextChanged += (_, _) => feedbackLabel.Text = "";
    }

    private void LoginForm_Shown(object? sender, EventArgs e) => usernameBox.Focus();

    private void ShowPasswordBox_CheckedChanged(object? sender, EventArgs e) =>
        passwordBox.UseSystemPasswordChar = !showPasswordBox.Checked;

    private void LoginButton_Click(object? sender, EventArgs e)
    {
        if (service is null) return;
        if (string.IsNullOrWhiteSpace(usernameBox.Text) || passwordBox.Text.Length == 0)
        {
            feedbackLabel.Text = "Nhập tên đăng nhập và mật khẩu.";
            (string.IsNullOrWhiteSpace(usernameBox.Text) ? usernameBox : passwordBox).Focus();
            return;
        }

        try
        {
            Account = service.SignIn(usernameBox.Text, passwordBox.Text);
            if (Account is null)
            {
                feedbackLabel.Text = "Kiểm tra tên đăng nhập và mật khẩu. Nếu vẫn không vào được, liên hệ Admin.";
                passwordBox.SelectAll();
                passwordBox.Focus();
                return;
            }
            passwordBox.Clear();
            DialogResult = DialogResult.OK;
        }
        catch (Exception error) when (Screens.IsExpected(error))
        {
            feedbackLabel.Text = Screens.Message(error);
        }
    }
}
