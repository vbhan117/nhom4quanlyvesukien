namespace QuanLyVeSuKien.UI
{
    partial class AccountEditor
    {
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label usernameLabel;
        private System.Windows.Forms.TextBox usernameBox;
        private System.Windows.Forms.Label displayNameLabel;
        private System.Windows.Forms.TextBox displayNameBox;
        private System.Windows.Forms.Label roleLabel;
        private System.Windows.Forms.ComboBox roleBox;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.TextBox passwordBox;
        private System.Windows.Forms.CheckBox activeBox;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Label feedbackLabel;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.titleLabel = new System.Windows.Forms.Label();
            this.usernameLabel = new System.Windows.Forms.Label();
            this.usernameBox = new System.Windows.Forms.TextBox();
            this.displayNameLabel = new System.Windows.Forms.Label();
            this.displayNameBox = new System.Windows.Forms.TextBox();
            this.roleLabel = new System.Windows.Forms.Label();
            this.roleBox = new System.Windows.Forms.ComboBox();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.passwordBox = new System.Windows.Forms.TextBox();
            this.activeBox = new System.Windows.Forms.CheckBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.feedbackLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();


            // titleLabel
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Location = new System.Drawing.Point(27, 25);
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 4);
            this.titleLabel.Text = "Thêm tài khoản";

            // usernameLabel
            this.usernameLabel.Name = "usernameLabel";
            this.usernameLabel.Location = new System.Drawing.Point(27, 70);
            this.usernameLabel.AutoSize = true;
            this.usernameLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.usernameLabel.ForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            this.usernameLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 4);
            this.usernameLabel.Text = "Tên đăng nhập";

            // usernameBox
            this.usernameBox.Name = "usernameBox";
            this.usernameBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.usernameBox.Size = new System.Drawing.Size(436, 25);
            this.usernameBox.Location = new System.Drawing.Point(27, 91);
            this.usernameBox.AccessibleName = "Tên đăng nhập";
            this.usernameBox.Margin = new System.Windows.Forms.Padding(3, 0, 3, 9);
            this.usernameBox.MaxLength = 50;
            this.usernameBox.TabIndex = 0;

            // displayNameLabel
            this.displayNameLabel.Name = "displayNameLabel";
            this.displayNameLabel.Location = new System.Drawing.Point(27, 123);
            this.displayNameLabel.AutoSize = true;
            this.displayNameLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.displayNameLabel.ForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            this.displayNameLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 4);
            this.displayNameLabel.Text = "Họ tên";

            // displayNameBox
            this.displayNameBox.Name = "displayNameBox";
            this.displayNameBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.displayNameBox.Size = new System.Drawing.Size(436, 25);
            this.displayNameBox.Location = new System.Drawing.Point(27, 144);
            this.displayNameBox.AccessibleName = "Họ tên";
            this.displayNameBox.Margin = new System.Windows.Forms.Padding(3, 0, 3, 9);
            this.displayNameBox.MaxLength = 100;
            this.displayNameBox.TabIndex = 1;

            // roleLabel
            this.roleLabel.Name = "roleLabel";
            this.roleLabel.Location = new System.Drawing.Point(27, 176);
            this.roleLabel.AutoSize = true;
            this.roleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.roleLabel.ForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            this.roleLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 4);
            this.roleLabel.Text = "Vai trò";

            // roleBox
            this.roleBox.Name = "roleBox";
            this.roleBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.roleBox.Size = new System.Drawing.Size(436, 25);
            this.roleBox.Location = new System.Drawing.Point(27, 197);
            this.roleBox.AccessibleName = "Vai trò";
            this.roleBox.Margin = new System.Windows.Forms.Padding(3, 0, 3, 9);
            this.roleBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.roleBox.TabIndex = 2;

            // passwordLabel
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Location = new System.Drawing.Point(27, 229);
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.passwordLabel.ForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            this.passwordLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 4);
            this.passwordLabel.Text = "Mật khẩu (ít nhất 12 ký tự)";

            // passwordBox
            this.passwordBox.Name = "passwordBox";
            this.passwordBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.passwordBox.Size = new System.Drawing.Size(436, 25);
            this.passwordBox.Location = new System.Drawing.Point(27, 250);
            this.passwordBox.AccessibleName = "Mật khẩu";
            this.passwordBox.Margin = new System.Windows.Forms.Padding(3, 0, 3, 9);
            this.passwordBox.MaxLength = 128;
            this.passwordBox.UseSystemPasswordChar = true;
            this.passwordBox.TabIndex = 3;

            // activeBox
            this.activeBox.Name = "activeBox";
            this.activeBox.Location = new System.Drawing.Point(27, 288);
            this.activeBox.Text = "Cho phép đăng nhập";
            this.activeBox.Checked = true;
            this.activeBox.AutoSize = true;
            this.activeBox.TabIndex = 4;


            // saveButton
            this.saveButton.Name = "saveButton";
            this.saveButton.TabIndex = 5;
            this.saveButton.Location = new System.Drawing.Point(27, 326);
            this.saveButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.saveButton.ForeColor = System.Drawing.Color.White;
            this.saveButton.BackColor = System.Drawing.Color.FromArgb(14, 104, 103);
            this.saveButton.FlatAppearance.BorderSize = 0;
            this.saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.saveButton.UseVisualStyleBackColor = false;
            this.saveButton.Size = new System.Drawing.Size(108, 38);
            this.saveButton.AutoSize = false;
            this.saveButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.saveButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.saveButton.Text = "Lưu";
            this.saveButton.Click += this.SaveButton_Click;

            // cancelButton
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.TabIndex = 6;
            this.cancelButton.Location = new System.Drawing.Point(145, 326);
            this.cancelButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.cancelButton.ForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            this.cancelButton.BackColor = System.Drawing.Color.FromArgb(221, 239, 233);
            this.cancelButton.FlatAppearance.BorderSize = 0;
            this.cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cancelButton.UseVisualStyleBackColor = false;
            this.cancelButton.Size = new System.Drawing.Size(98, 38);
            this.cancelButton.AutoSize = false;
            this.cancelButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.cancelButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cancelButton.Text = "Hủy";
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            // feedbackLabel
            this.feedbackLabel.Name = "feedbackLabel";
            this.feedbackLabel.AutoSize = false;
            this.feedbackLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.feedbackLabel.Size = new System.Drawing.Size(436, 70);
            this.feedbackLabel.Location = new System.Drawing.Point(27, 380);
            this.feedbackLabel.ForeColor = System.Drawing.Color.Firebrick;

            // AccountEditor
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AcceptButton = this.saveButton;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(490, 475);
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Thêm tài khoản";
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.usernameLabel);
            this.Controls.Add(this.usernameBox);
            this.Controls.Add(this.displayNameLabel);
            this.Controls.Add(this.displayNameBox);
            this.Controls.Add(this.roleLabel);
            this.Controls.Add(this.roleBox);
            this.Controls.Add(this.passwordLabel);
            this.Controls.Add(this.passwordBox);
            this.Controls.Add(this.activeBox);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.feedbackLabel);
            this.Name = "AccountEditor";
            this.ResumeLayout(false);
        }

        #endregion
    }
}
