namespace QuanLyVeSuKien.UI
{
    partial class MainForm
    {
        private System.Windows.Forms.Panel headerLayout;
        private System.Windows.Forms.Panel profilePanel;
        private System.Windows.Forms.Label avatarLabel;
        private System.Windows.Forms.Label identityLabel;
        private System.Windows.Forms.Label roleLabel;
        private System.Windows.Forms.Label navigationTitleLabel;
        private System.Windows.Forms.Button logoutButton;
        private System.Windows.Forms.FlowLayoutPanel menuPanel;
        private System.Windows.Forms.Button homeButton;
        private System.Windows.Forms.Button accountsButton;
        private System.Windows.Forms.Button eventsButton;
        private System.Windows.Forms.Button seatingButton;
        private System.Windows.Forms.Button salesPeriodsButton;
        private System.Windows.Forms.Button customersButton;
        private System.Windows.Forms.Button ordersButton;
        private System.Windows.Forms.Button paymentsButton;
        private System.Windows.Forms.Button ticketsButton;
        private System.Windows.Forms.Button checkInButton;
        private System.Windows.Forms.Button refundsButton;
        private System.Windows.Forms.Button ticketReportsButton;
        private System.Windows.Forms.Button revenueButton;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel homeLayout;
        private System.Windows.Forms.Label homeTitleLabel;
        private System.Windows.Forms.Label welcomeLabel;
        private System.Windows.Forms.Label homeHintLabel;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.headerLayout = new System.Windows.Forms.Panel();
            this.profilePanel = new System.Windows.Forms.Panel();
            this.avatarLabel = new System.Windows.Forms.Label();
            this.identityLabel = new System.Windows.Forms.Label();
            this.roleLabel = new System.Windows.Forms.Label();
            this.navigationTitleLabel = new System.Windows.Forms.Label();
            this.logoutButton = new System.Windows.Forms.Button();
            this.menuPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.homeButton = new System.Windows.Forms.Button();
            this.accountsButton = new System.Windows.Forms.Button();
            this.eventsButton = new System.Windows.Forms.Button();
            this.seatingButton = new System.Windows.Forms.Button();
            this.salesPeriodsButton = new System.Windows.Forms.Button();
            this.customersButton = new System.Windows.Forms.Button();
            this.ordersButton = new System.Windows.Forms.Button();
            this.paymentsButton = new System.Windows.Forms.Button();
            this.ticketsButton = new System.Windows.Forms.Button();
            this.checkInButton = new System.Windows.Forms.Button();
            this.refundsButton = new System.Windows.Forms.Button();
            this.ticketReportsButton = new System.Windows.Forms.Button();
            this.revenueButton = new System.Windows.Forms.Button();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.homeLayout = new System.Windows.Forms.Panel();
            this.homeTitleLabel = new System.Windows.Forms.Label();
            this.welcomeLabel = new System.Windows.Forms.Label();
            this.homeHintLabel = new System.Windows.Forms.Label();
            this.headerLayout.SuspendLayout();
            this.profilePanel.SuspendLayout();
            this.menuPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.homeLayout.SuspendLayout();
            this.SuspendLayout();


            // headerLayout
            this.headerLayout.Name = "headerLayout";
            this.headerLayout.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.headerLayout.Size = new System.Drawing.Size(824, 77);
            this.headerLayout.Location = new System.Drawing.Point(226, 0);
            this.headerLayout.BackColor = System.Drawing.Color.White;
            this.headerLayout.Margin = System.Windows.Forms.Padding.Empty;
            this.headerLayout.Controls.Add(this.navigationTitleLabel);
            this.headerLayout.Controls.Add(this.logoutButton);

            // profilePanel
            this.profilePanel.Name = "profilePanel";
            this.profilePanel.Location = new System.Drawing.Point(0, 0);
            this.profilePanel.Size = new System.Drawing.Size(226, 77);
            this.profilePanel.BackColor = System.Drawing.Color.FromArgb(32, 55, 72);
            this.profilePanel.Controls.Add(this.avatarLabel);
            this.profilePanel.Controls.Add(this.identityLabel);
            this.profilePanel.Controls.Add(this.roleLabel);

            // avatarLabel
            this.avatarLabel.Name = "avatarLabel";
            this.avatarLabel.Location = new System.Drawing.Point(16, 18);
            this.avatarLabel.Size = new System.Drawing.Size(38, 38);
            this.avatarLabel.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.avatarLabel.ForeColor = System.Drawing.Color.White;
            this.avatarLabel.BackColor = System.Drawing.Color.FromArgb(14, 104, 103);
            this.avatarLabel.Text = "N";
            this.avatarLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // identityLabel
            this.identityLabel.Name = "identityLabel";
            this.identityLabel.Size = new System.Drawing.Size(148, 22);
            this.identityLabel.Location = new System.Drawing.Point(63, 15);
            this.identityLabel.AutoSize = false;
            this.identityLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.identityLabel.ForeColor = System.Drawing.Color.White;
            this.identityLabel.Text = "Người dùng";
            this.identityLabel.AutoEllipsis = true;
            this.identityLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // roleLabel
            this.roleLabel.Name = "roleLabel";
            this.roleLabel.Location = new System.Drawing.Point(63, 38);
            this.roleLabel.Size = new System.Drawing.Size(148, 24);
            this.roleLabel.ForeColor = System.Drawing.Color.FromArgb(194, 221, 219);
            this.roleLabel.AutoEllipsis = true;
            this.roleLabel.Text = "Vai trò";

            // navigationTitleLabel
            this.navigationTitleLabel.Name = "navigationTitleLabel";
            this.navigationTitleLabel.Location = new System.Drawing.Point(22, 19);
            this.navigationTitleLabel.Size = new System.Drawing.Size(653, 38);
            this.navigationTitleLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.navigationTitleLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.navigationTitleLabel.ForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            this.navigationTitleLabel.AutoEllipsis = true;
            this.navigationTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.navigationTitleLabel.Text = "Quản lý vé sự kiện";

            // logoutButton
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Location = new System.Drawing.Point(698, 20);
            this.logoutButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.logoutButton.ForeColor = System.Drawing.Color.FromArgb(22, 70, 66);
            this.logoutButton.BackColor = System.Drawing.Color.FromArgb(221, 239, 233);
            this.logoutButton.FlatAppearance.BorderSize = 0;
            this.logoutButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.logoutButton.UseVisualStyleBackColor = false;
            this.logoutButton.Size = new System.Drawing.Size(106, 36);
            this.logoutButton.AutoSize = false;
            this.logoutButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.logoutButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.logoutButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.logoutButton.Text = "Đăng xuất";
            this.logoutButton.Click += this.LogoutButton_Click;

            // menuPanel
            this.menuPanel.Name = "menuPanel";
            this.menuPanel.BackColor = System.Drawing.Color.FromArgb(24, 43, 62);
            this.menuPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.menuPanel.Size = new System.Drawing.Size(226, 573);
            this.menuPanel.Location = new System.Drawing.Point(0, 77);
            this.menuPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.menuPanel.WrapContents = false;
            this.menuPanel.AutoScroll = true;
            this.menuPanel.Padding = new System.Windows.Forms.Padding(12, 16, 12, 12);
            this.menuPanel.Margin = System.Windows.Forms.Padding.Empty;
            this.menuPanel.Controls.AddRange(new System.Windows.Forms.Control[] { this.homeButton, this.accountsButton, this.eventsButton, this.seatingButton, this.salesPeriodsButton, this.customersButton, this.ordersButton, this.paymentsButton, this.ticketsButton, this.checkInButton, this.refundsButton, this.ticketReportsButton, this.revenueButton });

            // homeButton
            this.homeButton.Name = "homeButton";
            this.homeButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 69, 88);
            this.homeButton.Padding = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.homeButton.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.homeButton.Size = new System.Drawing.Size(195, 34);
            this.homeButton.BackColor = System.Drawing.Color.FromArgb(14, 104, 103);
            this.homeButton.AutoSize = false;
            this.homeButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.homeButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.homeButton.Text = "Tổng quan";
            this.homeButton.UseVisualStyleBackColor = false;
            this.homeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.homeButton.FlatAppearance.BorderSize = 0;
            this.homeButton.ForeColor = System.Drawing.Color.White;
            this.homeButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.homeButton.TabIndex = 0;
            this.homeButton.Click += this.HomeButton_Click;

            // accountsButton
            this.accountsButton.Name = "accountsButton";
            this.accountsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 69, 88);
            this.accountsButton.Padding = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.accountsButton.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.accountsButton.Size = new System.Drawing.Size(195, 34);
            this.accountsButton.BackColor = System.Drawing.Color.FromArgb(24, 43, 62);
            this.accountsButton.AutoSize = false;
            this.accountsButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.accountsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.accountsButton.Text = "Quản lý tài khoản";
            this.accountsButton.UseVisualStyleBackColor = false;
            this.accountsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.accountsButton.FlatAppearance.BorderSize = 0;
            this.accountsButton.ForeColor = System.Drawing.Color.White;
            this.accountsButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.accountsButton.TabIndex = 1;

            // eventsButton
            this.eventsButton.Name = "eventsButton";
            this.eventsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 69, 88);
            this.eventsButton.Padding = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.eventsButton.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.eventsButton.Size = new System.Drawing.Size(195, 34);
            this.eventsButton.BackColor = System.Drawing.Color.FromArgb(24, 43, 62);
            this.eventsButton.AutoSize = false;
            this.eventsButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.eventsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.eventsButton.Text = "Sự kiện";
            this.eventsButton.UseVisualStyleBackColor = false;
            this.eventsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.eventsButton.FlatAppearance.BorderSize = 0;
            this.eventsButton.ForeColor = System.Drawing.Color.White;
            this.eventsButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.eventsButton.TabIndex = 2;

            // seatingButton
            this.seatingButton.Name = "seatingButton";
            this.seatingButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 69, 88);
            this.seatingButton.Padding = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.seatingButton.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.seatingButton.Size = new System.Drawing.Size(195, 34);
            this.seatingButton.BackColor = System.Drawing.Color.FromArgb(24, 43, 62);
            this.seatingButton.AutoSize = false;
            this.seatingButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.seatingButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.seatingButton.Text = "Khu vực ghế và hạng vé";
            this.seatingButton.UseVisualStyleBackColor = false;
            this.seatingButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.seatingButton.FlatAppearance.BorderSize = 0;
            this.seatingButton.ForeColor = System.Drawing.Color.White;
            this.seatingButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.seatingButton.TabIndex = 3;

            // salesPeriodsButton
            this.salesPeriodsButton.Name = "salesPeriodsButton";
            this.salesPeriodsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 69, 88);
            this.salesPeriodsButton.Padding = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.salesPeriodsButton.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.salesPeriodsButton.Size = new System.Drawing.Size(195, 34);
            this.salesPeriodsButton.BackColor = System.Drawing.Color.FromArgb(24, 43, 62);
            this.salesPeriodsButton.AutoSize = false;
            this.salesPeriodsButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.salesPeriodsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.salesPeriodsButton.Text = "Đợt bán";
            this.salesPeriodsButton.UseVisualStyleBackColor = false;
            this.salesPeriodsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.salesPeriodsButton.FlatAppearance.BorderSize = 0;
            this.salesPeriodsButton.ForeColor = System.Drawing.Color.White;
            this.salesPeriodsButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.salesPeriodsButton.TabIndex = 4;

            // customersButton
            this.customersButton.Name = "customersButton";
            this.customersButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 69, 88);
            this.customersButton.Padding = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.customersButton.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.customersButton.Size = new System.Drawing.Size(195, 34);
            this.customersButton.BackColor = System.Drawing.Color.FromArgb(24, 43, 62);
            this.customersButton.AutoSize = false;
            this.customersButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.customersButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.customersButton.Text = "Khách hàng";
            this.customersButton.UseVisualStyleBackColor = false;
            this.customersButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.customersButton.FlatAppearance.BorderSize = 0;
            this.customersButton.ForeColor = System.Drawing.Color.White;
            this.customersButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.customersButton.TabIndex = 5;

            // ordersButton
            this.ordersButton.Name = "ordersButton";
            this.ordersButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 69, 88);
            this.ordersButton.Padding = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.ordersButton.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.ordersButton.Size = new System.Drawing.Size(195, 34);
            this.ordersButton.BackColor = System.Drawing.Color.FromArgb(24, 43, 62);
            this.ordersButton.AutoSize = false;
            this.ordersButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.ordersButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ordersButton.Text = "Đặt vé và giữ chỗ";
            this.ordersButton.UseVisualStyleBackColor = false;
            this.ordersButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ordersButton.FlatAppearance.BorderSize = 0;
            this.ordersButton.ForeColor = System.Drawing.Color.White;
            this.ordersButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ordersButton.TabIndex = 6;

            // paymentsButton
            this.paymentsButton.Name = "paymentsButton";
            this.paymentsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 69, 88);
            this.paymentsButton.Padding = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.paymentsButton.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.paymentsButton.Size = new System.Drawing.Size(195, 34);
            this.paymentsButton.BackColor = System.Drawing.Color.FromArgb(24, 43, 62);
            this.paymentsButton.AutoSize = false;
            this.paymentsButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.paymentsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.paymentsButton.Text = "Ghi nhận thanh toán";
            this.paymentsButton.UseVisualStyleBackColor = false;
            this.paymentsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.paymentsButton.FlatAppearance.BorderSize = 0;
            this.paymentsButton.ForeColor = System.Drawing.Color.White;
            this.paymentsButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.paymentsButton.TabIndex = 7;

            // ticketsButton
            this.ticketsButton.Name = "ticketsButton";
            this.ticketsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 69, 88);
            this.ticketsButton.Padding = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.ticketsButton.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.ticketsButton.Size = new System.Drawing.Size(195, 34);
            this.ticketsButton.BackColor = System.Drawing.Color.FromArgb(24, 43, 62);
            this.ticketsButton.AutoSize = false;
            this.ticketsButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.ticketsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ticketsButton.Text = "Phát hành vé";
            this.ticketsButton.UseVisualStyleBackColor = false;
            this.ticketsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ticketsButton.FlatAppearance.BorderSize = 0;
            this.ticketsButton.ForeColor = System.Drawing.Color.White;
            this.ticketsButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ticketsButton.TabIndex = 8;

            // checkInButton
            this.checkInButton.Name = "checkInButton";
            this.checkInButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 69, 88);
            this.checkInButton.Padding = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.checkInButton.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.checkInButton.Size = new System.Drawing.Size(195, 34);
            this.checkInButton.BackColor = System.Drawing.Color.FromArgb(24, 43, 62);
            this.checkInButton.AutoSize = false;
            this.checkInButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.checkInButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkInButton.Text = "Kiểm soát vé";
            this.checkInButton.UseVisualStyleBackColor = false;
            this.checkInButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.checkInButton.FlatAppearance.BorderSize = 0;
            this.checkInButton.ForeColor = System.Drawing.Color.White;
            this.checkInButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.checkInButton.TabIndex = 9;

            // refundsButton
            this.refundsButton.Name = "refundsButton";
            this.refundsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 69, 88);
            this.refundsButton.Padding = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.refundsButton.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.refundsButton.Size = new System.Drawing.Size(195, 34);
            this.refundsButton.BackColor = System.Drawing.Color.FromArgb(24, 43, 62);
            this.refundsButton.AutoSize = false;
            this.refundsButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.refundsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.refundsButton.Text = "Hoàn vé";
            this.refundsButton.UseVisualStyleBackColor = false;
            this.refundsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.refundsButton.FlatAppearance.BorderSize = 0;
            this.refundsButton.ForeColor = System.Drawing.Color.White;
            this.refundsButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.refundsButton.TabIndex = 10;

            // ticketReportsButton
            this.ticketReportsButton.Name = "ticketReportsButton";
            this.ticketReportsButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 69, 88);
            this.ticketReportsButton.Padding = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.ticketReportsButton.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.ticketReportsButton.Size = new System.Drawing.Size(195, 34);
            this.ticketReportsButton.BackColor = System.Drawing.Color.FromArgb(24, 43, 62);
            this.ticketReportsButton.AutoSize = false;
            this.ticketReportsButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.ticketReportsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ticketReportsButton.Text = "Thống kê vé";
            this.ticketReportsButton.UseVisualStyleBackColor = false;
            this.ticketReportsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ticketReportsButton.FlatAppearance.BorderSize = 0;
            this.ticketReportsButton.ForeColor = System.Drawing.Color.White;
            this.ticketReportsButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ticketReportsButton.TabIndex = 11;

            // revenueButton
            this.revenueButton.Name = "revenueButton";
            this.revenueButton.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(40, 69, 88);
            this.revenueButton.Padding = new System.Windows.Forms.Padding(10, 0, 4, 0);
            this.revenueButton.Margin = new System.Windows.Forms.Padding(0, 2, 0, 2);
            this.revenueButton.Size = new System.Drawing.Size(195, 34);
            this.revenueButton.BackColor = System.Drawing.Color.FromArgb(24, 43, 62);
            this.revenueButton.AutoSize = false;
            this.revenueButton.MinimumSize = new System.Drawing.Size(90, 34);
            this.revenueButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.revenueButton.Text = "Thống kê doanh thu";
            this.revenueButton.UseVisualStyleBackColor = false;
            this.revenueButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.revenueButton.FlatAppearance.BorderSize = 0;
            this.revenueButton.ForeColor = System.Drawing.Color.White;
            this.revenueButton.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.revenueButton.TabIndex = 12;

            // contentPanel
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.contentPanel.Size = new System.Drawing.Size(824, 573);
            this.contentPanel.Location = new System.Drawing.Point(226, 77);
            this.contentPanel.Padding = new System.Windows.Forms.Padding(22);
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(240, 245, 243);
            this.contentPanel.Controls.Add(this.homeLayout);

            // homeLayout
            this.homeLayout.Name = "homeLayout";
            this.homeLayout.Size = new System.Drawing.Size(780, 529);
            this.homeLayout.BackColor = System.Drawing.Color.White;
            this.homeLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.homeLayout.AutoScroll = true;
            this.homeLayout.Controls.Add(this.homeTitleLabel);
            this.homeLayout.Controls.Add(this.welcomeLabel);
            this.homeLayout.Controls.Add(this.homeHintLabel);

            // homeTitleLabel
            this.homeTitleLabel.Name = "homeTitleLabel";
            this.homeTitleLabel.Location = new System.Drawing.Point(27, 27);
            this.homeTitleLabel.AutoSize = true;
            this.homeTitleLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.homeTitleLabel.ForeColor = System.Drawing.Color.FromArgb(22, 39, 50);
            this.homeTitleLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 4);
            this.homeTitleLabel.Text = "Tổng quan";

            // welcomeLabel
            this.welcomeLabel.Name = "welcomeLabel";
            this.welcomeLabel.ForeColor = System.Drawing.Color.FromArgb(74, 88, 94);
            this.welcomeLabel.Location = new System.Drawing.Point(27, 72);
            this.welcomeLabel.AutoSize = false;
            this.welcomeLabel.AutoEllipsis = true;
            this.welcomeLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.welcomeLabel.Size = new System.Drawing.Size(726, 22);
            this.welcomeLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.welcomeLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 4);
            this.welcomeLabel.Text = "Bạn đang đăng nhập với vai trò được cấp.";

            // homeHintLabel
            this.homeHintLabel.Name = "homeHintLabel";
            this.homeHintLabel.Size = new System.Drawing.Size(726, 48);
            this.homeHintLabel.ForeColor = System.Drawing.Color.FromArgb(22, 70, 66);
            this.homeHintLabel.BackColor = System.Drawing.Color.FromArgb(232, 244, 239);
            this.homeHintLabel.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.homeHintLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.homeHintLabel.AutoSize = false;
            this.homeHintLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.homeHintLabel.Location = new System.Drawing.Point(27, 101);
            this.homeHintLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.homeHintLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 4);
            this.homeHintLabel.Text = "Chọn một chức năng trong menu để bắt đầu.";




            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.MinimumSize = new System.Drawing.Size(810, 520);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý vé sự kiện";
            this.Controls.Add(this.headerLayout);
            this.Controls.Add(this.profilePanel);
            this.Controls.Add(this.menuPanel);
            this.Controls.Add(this.contentPanel);
            this.Name = "MainForm";
            this.homeLayout.ResumeLayout(false);
            this.homeLayout.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            this.contentPanel.PerformLayout();
            this.menuPanel.ResumeLayout(false);
            this.menuPanel.PerformLayout();
            this.headerLayout.ResumeLayout(false);
            this.headerLayout.PerformLayout();
            this.profilePanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
