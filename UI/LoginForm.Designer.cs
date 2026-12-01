namespace QuanLyVeSuKien.UI
{
    partial class LoginForm
    {
        private System.Windows.Forms.Label brandLabel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label modeLabel;
        private System.Windows.Forms.Label usernameLabel;
        private System.Windows.Forms.Panel usernamePanel;
        private System.Windows.Forms.TextBox usernameBox;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.Panel passwordPanel;
        private System.Windows.Forms.TextBox passwordBox;
        private System.Windows.Forms.CheckBox showPasswordBox;
        private System.Windows.Forms.Button loginButton;
        private System.Windows.Forms.Label feedbackLabel;
        private System.Windows.Forms.PictureBox landscapePicture;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            this.brandLabel = new System.Windows.Forms.Label();
            this.titleLabel = new System.Windows.Forms.Label();
            this.modeLabel = new System.Windows.Forms.Label();
            this.usernameLabel = new System.Windows.Forms.Label();
            this.usernamePanel = new System.Windows.Forms.Panel();
            this.usernameBox = new System.Windows.Forms.TextBox();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.passwordPanel = new System.Windows.Forms.Panel();
            this.passwordBox = new System.Windows.Forms.TextBox();
            this.showPasswordBox = new System.Windows.Forms.CheckBox();
            this.loginButton = new System.Windows.Forms.Button();
            this.feedbackLabel = new System.Windows.Forms.Label();
            this.landscapePicture = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)this.landscapePicture).BeginInit();
            this.usernamePanel.SuspendLayout();
            this.passwordPanel.SuspendLayout();
            this.SuspendLayout();

            // brandLabel
            this.brandLabel.Name = "brandLabel";
            this.brandLabel.AutoSize = true;
            this.brandLabel.Location = new System.Drawing.Point(62, 59);
            this.brandLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.brandLabel.ForeColor = System.Drawing.Color.FromArgb(14, 104, 103);
            this.brandLabel.Text = "QUẢN LÝ VÉ SỰ KIỆN";

            // titleLabel
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.AutoSize = true;
            this.titleLabel.Location = new System.Drawing.Point(59, 89);
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            this.titleLabel.Text = "Đăng nhập";

            // modeLabel
            this.modeLabel.Name = "modeLabel";
            this.modeLabel.Location = new System.Drawing.Point(62, 153);
            this.modeLabel.Size = new System.Drawing.Size(350, 36);
            this.modeLabel.ForeColor = System.Drawing.Color.FromArgb(74, 88, 94);
            this.modeLabel.Text = "Dùng tài khoản được cấp để vào hệ thống.";

            // usernameLabel
            this.usernameLabel.Name = "usernameLabel";
            this.usernameLabel.AutoSize = true;
            this.usernameLabel.Location = new System.Drawing.Point(62, 200);
            this.usernameLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.usernameLabel.Text = "Tên đăng nhập";

            // usernamePanel
            this.usernamePanel.Name = "usernamePanel";
            this.usernamePanel.Location = new System.Drawing.Point(62, 224);
            this.usernamePanel.Size = new System.Drawing.Size(350, 43);
            this.usernamePanel.BackColor = System.Drawing.Color.White;
            this.usernamePanel.TabIndex = 0;
            this.usernamePanel.Controls.Add(this.usernameBox);

            // usernameBox
            this.usernameBox.Name = "usernameBox";
            this.usernameBox.AccessibleName = "Tên đăng nhập";
            this.usernameBox.Location = new System.Drawing.Point(13, 10);
            this.usernameBox.Size = new System.Drawing.Size(324, 24);
            this.usernameBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.usernameBox.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.usernameBox.MaxLength = 50;
            this.usernameBox.PlaceholderText = "Nhập tên đăng nhập";
            this.usernameBox.TabIndex = 0;

            // passwordLabel
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Location = new System.Drawing.Point(62, 282);
            this.passwordLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.passwordLabel.Text = "Mật khẩu";

            // passwordPanel
            this.passwordPanel.Name = "passwordPanel";
            this.passwordPanel.Location = new System.Drawing.Point(62, 306);
            this.passwordPanel.Size = new System.Drawing.Size(350, 43);
            this.passwordPanel.BackColor = System.Drawing.Color.White;
            this.passwordPanel.TabIndex = 1;
            this.passwordPanel.Controls.Add(this.passwordBox);

            // passwordBox
            this.passwordBox.Name = "passwordBox";
            this.passwordBox.AccessibleName = "Mật khẩu";
            this.passwordBox.Location = new System.Drawing.Point(13, 10);
            this.passwordBox.Size = new System.Drawing.Size(324, 24);
            this.passwordBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.passwordBox.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.passwordBox.MaxLength = 128;
            this.passwordBox.UseSystemPasswordChar = true;
            this.passwordBox.TabIndex = 0;

            // showPasswordBox
            this.showPasswordBox.Name = "showPasswordBox";
            this.showPasswordBox.AutoSize = true;
            this.showPasswordBox.Location = new System.Drawing.Point(62, 360);
            this.showPasswordBox.Text = "Hiện mật khẩu";
            this.showPasswordBox.TabIndex = 2;
            this.showPasswordBox.CheckedChanged += this.ShowPasswordBox_CheckedChanged;

            // loginButton
            this.loginButton.Name = "loginButton";
            this.loginButton.Location = new System.Drawing.Point(62, 397);
            this.loginButton.Size = new System.Drawing.Size(350, 44);
            this.loginButton.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.loginButton.ForeColor = System.Drawing.Color.White;
            this.loginButton.BackColor = System.Drawing.Color.FromArgb(14, 104, 103);
            this.loginButton.FlatAppearance.BorderSize = 0;
            this.loginButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(9, 85, 83);
            this.loginButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loginButton.UseVisualStyleBackColor = false;
            this.loginButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.loginButton.Text = "Đăng nhập";
            this.loginButton.TabIndex = 3;
            this.loginButton.Click += this.LoginButton_Click;

            // feedbackLabel
            this.feedbackLabel.Name = "feedbackLabel";
            this.feedbackLabel.Location = new System.Drawing.Point(62, 449);
            this.feedbackLabel.Size = new System.Drawing.Size(350, 38);
            this.feedbackLabel.ForeColor = System.Drawing.Color.FromArgb(164, 35, 52);

            // landscapePicture
            this.landscapePicture.Name = "landscapePicture";
            this.landscapePicture.Location = new System.Drawing.Point(480, 20);
            this.landscapePicture.Size = new System.Drawing.Size(422, 526);
            this.landscapePicture.BackColor = System.Drawing.Color.FromArgb(218, 229, 224);
            this.landscapePicture.Image = (System.Drawing.Image)resources.GetObject("landscapePicture.Image");
            this.landscapePicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.landscapePicture.TabStop = false;

            // LoginForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            this.BackColor = System.Drawing.Color.FromArgb(246, 244, 235);
            this.ClientSize = new System.Drawing.Size(922, 566);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập • Quản lý vé sự kiện";
            this.AcceptButton = this.loginButton;
            this.Controls.Add(this.brandLabel);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.modeLabel);
            this.Controls.Add(this.usernameLabel);
            this.Controls.Add(this.usernamePanel);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.passwordPanel);
            this.Controls.Add(this.showPasswordBox);
            this.Controls.Add(this.loginButton);
            this.Controls.Add(this.feedbackLabel);
            this.Controls.Add(this.landscapePicture);
            this.Name = "LoginForm";
            this.Shown += this.LoginForm_Shown;
            ((System.ComponentModel.ISupportInitialize)this.landscapePicture).EndInit();
            this.usernamePanel.ResumeLayout(false);
            this.usernamePanel.PerformLayout();
            this.passwordPanel.ResumeLayout(false);
            this.passwordPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
