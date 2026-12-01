namespace QuanLyVeSuKien.UI
{
    partial class AccountsPage
    {
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button editButton;
        private System.Windows.Forms.Button reloadButton;
        private System.Windows.Forms.DataGridView accountsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn usernameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn displayNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn roleColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusColumn;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle bodyStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle alternateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.titleLabel = new System.Windows.Forms.Label();
            this.addButton = new System.Windows.Forms.Button();
            this.editButton = new System.Windows.Forms.Button();
            this.reloadButton = new System.Windows.Forms.Button();
            this.accountsGrid = new System.Windows.Forms.DataGridView();
            this.usernameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.displayNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.roleColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)this.accountsGrid).BeginInit();
            this.SuspendLayout();


            // titleLabel
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Location = new System.Drawing.Point(21, 19);
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            this.titleLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 4);
            this.titleLabel.Text = "Quản lý tài khoản";


            // addButton
            this.addButton.Name = "addButton";
            this.addButton.Location = new System.Drawing.Point(18, 61);
            this.addButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.addButton.ForeColor = System.Drawing.Color.White;
            this.addButton.BackColor = System.Drawing.Color.FromArgb(14, 104, 103);
            this.addButton.FlatAppearance.BorderSize = 0;
            this.addButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.addButton.UseVisualStyleBackColor = false;
            this.addButton.Size = new System.Drawing.Size(138, 36);
            this.addButton.AutoSize = false;
            this.addButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.addButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.addButton.Text = "Thêm tài khoản";
            this.addButton.TabIndex = 0;
            this.addButton.Click += this.AddButton_Click;

            // editButton
            this.editButton.Name = "editButton";
            this.editButton.Location = new System.Drawing.Point(166, 61);
            this.editButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.editButton.ForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            this.editButton.BackColor = System.Drawing.Color.FromArgb(221, 239, 233);
            this.editButton.FlatAppearance.BorderSize = 0;
            this.editButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.editButton.UseVisualStyleBackColor = false;
            this.editButton.Size = new System.Drawing.Size(100, 36);
            this.editButton.AutoSize = false;
            this.editButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.editButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.editButton.Text = "Chỉnh sửa";
            this.editButton.TabIndex = 1;
            this.editButton.Click += this.EditButton_Click;

            // reloadButton
            this.reloadButton.Name = "reloadButton";
            this.reloadButton.Location = new System.Drawing.Point(276, 61);
            this.reloadButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.reloadButton.ForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            this.reloadButton.BackColor = System.Drawing.Color.FromArgb(221, 239, 233);
            this.reloadButton.FlatAppearance.BorderSize = 0;
            this.reloadButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.reloadButton.UseVisualStyleBackColor = false;
            this.reloadButton.Size = new System.Drawing.Size(96, 36);
            this.reloadButton.AutoSize = false;
            this.reloadButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.reloadButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.reloadButton.Text = "Tải lại";
            this.reloadButton.TabIndex = 2;
            this.reloadButton.Click += this.ReloadButton_Click;

            // accountsGrid
            this.accountsGrid.Name = "accountsGrid";
            this.accountsGrid.ColumnHeadersHeight = 46;
            this.accountsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.accountsGrid.GridColor = System.Drawing.Color.FromArgb(222, 234, 229);
            this.accountsGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.accountsGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.accountsGrid.EnableHeadersVisualStyles = false;
            this.accountsGrid.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.accountsGrid.Size = new System.Drawing.Size(744, 414);
            this.accountsGrid.Location = new System.Drawing.Point(18, 108);
            this.accountsGrid.AccessibleName = "Danh sách tài khoản";
            this.accountsGrid.ReadOnly = true;
            this.accountsGrid.AllowUserToAddRows = false;
            this.accountsGrid.AllowUserToDeleteRows = false;
            this.accountsGrid.AutoGenerateColumns = false;
            this.accountsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.accountsGrid.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.accountsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.accountsGrid.MultiSelect = false;
            this.accountsGrid.RowHeadersVisible = false;
            this.accountsGrid.BackgroundColor = System.Drawing.Color.White;
            this.accountsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            bodyStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            bodyStyle.Padding = new System.Windows.Forms.Padding(7, 4, 7, 4);
            bodyStyle.ForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            bodyStyle.SelectionBackColor = System.Drawing.Color.FromArgb(221, 239, 233);
            bodyStyle.SelectionForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            this.accountsGrid.DefaultCellStyle = bodyStyle;
            alternateStyle.BackColor = System.Drawing.Color.FromArgb(247, 251, 249);
            this.accountsGrid.AlternatingRowsDefaultCellStyle = alternateStyle;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(221, 239, 233);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            headerStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            headerStyle.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            headerStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.accountsGrid.ColumnHeadersDefaultCellStyle = headerStyle;
            this.accountsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.usernameColumn, this.displayNameColumn, this.roleColumn, this.statusColumn });
            this.accountsGrid.SelectionChanged += this.AccountsGrid_SelectionChanged;
            this.accountsGrid.CellDoubleClick += this.AccountsGrid_CellDoubleClick;

            // usernameColumn
            this.usernameColumn.Name = "usernameColumn";
            this.usernameColumn.HeaderText = "Tên đăng nhập";
            this.usernameColumn.DataPropertyName = "Username";
            this.usernameColumn.FillWeight = 28F;
            this.usernameColumn.ReadOnly = true;

            // displayNameColumn
            this.displayNameColumn.Name = "displayNameColumn";
            this.displayNameColumn.HeaderText = "Họ tên";
            this.displayNameColumn.DataPropertyName = "Name";
            this.displayNameColumn.FillWeight = 26F;
            this.displayNameColumn.ReadOnly = true;

            // roleColumn
            this.roleColumn.Name = "roleColumn";
            this.roleColumn.HeaderText = "Vai trò";
            this.roleColumn.DataPropertyName = "RoleName";
            this.roleColumn.FillWeight = 24F;
            this.roleColumn.ReadOnly = true;

            // statusColumn
            this.statusColumn.Name = "statusColumn";
            this.statusColumn.HeaderText = "Trạng thái";
            this.statusColumn.DataPropertyName = "Status";
            this.statusColumn.FillWeight = 22F;
            this.statusColumn.ReadOnly = true;

            // AccountsPage
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ClientSize = new System.Drawing.Size(780, 540);
            this.BackColor = System.Drawing.Color.White;
            this.Text = "Quản lý tài khoản";
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.editButton);
            this.Controls.Add(this.reloadButton);
            this.Controls.Add(this.accountsGrid);
            this.Name = "AccountsPage";
            ((System.ComponentModel.ISupportInitialize)this.accountsGrid).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
