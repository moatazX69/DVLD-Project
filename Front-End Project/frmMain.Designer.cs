namespace Front_End_Project
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panelTop = new Guna.UI2.WinForms.Guna2Panel();
            this.btnAccount = new Guna.UI2.WinForms.Guna2Button();
            this.btnUsers = new Guna.UI2.WinForms.Guna2Button();
            this.btnDrivers = new Guna.UI2.WinForms.Guna2Button();
            this.btnPeople = new Guna.UI2.WinForms.Guna2Button();
            this.btnApplications = new Guna.UI2.WinForms.Guna2Button();
            this.btnMinimize = new Guna.UI2.WinForms.Guna2Button();
            this.btnSignOut = new Guna.UI2.WinForms.Guna2Button();
            this.lblAppName = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.cmsAccountMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miCurrentUserInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.miChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.cmsApplicationsMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.miDrivingLicensesServices = new System.Windows.Forms.ToolStripMenuItem();
            this.miManageApplications = new System.Windows.Forms.ToolStripMenuItem();
            this.miDetainLicenses = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.miManageApplicationTypes = new System.Windows.Forms.ToolStripMenuItem();
            this.miManageTestTypes = new System.Windows.Forms.ToolStripMenuItem();
            this.panelTop.SuspendLayout();
            this.cmsAccountMenu.SuspendLayout();
            this.cmsApplicationsMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnAccount);
            this.panelTop.Controls.Add(this.btnUsers);
            this.panelTop.Controls.Add(this.btnDrivers);
            this.panelTop.Controls.Add(this.btnPeople);
            this.panelTop.Controls.Add(this.btnApplications);
            this.panelTop.Controls.Add(this.btnMinimize);
            this.panelTop.Controls.Add(this.btnSignOut);
            this.panelTop.Controls.Add(this.lblAppName);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1200, 50);
            this.panelTop.TabIndex = 0;
            this.panelTop.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panelTop_MouseDown);
            this.panelTop.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panelTop_MouseMove);
            this.panelTop.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panelTop_MouseUp);
            // 
            // btnAccount
            // 
            this.btnAccount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAccount.ForeColor = System.Drawing.Color.White;
            this.btnAccount.Location = new System.Drawing.Point(650, 8);
            this.btnAccount.Name = "btnAccount";
            this.btnAccount.Size = new System.Drawing.Size(160, 34);
            this.btnAccount.TabIndex = 7;
            this.btnAccount.Text = "Account Settings";
            this.btnAccount.Click += new System.EventHandler(this.btnAccount_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnUsers.ForeColor = System.Drawing.Color.White;
            this.btnUsers.Location = new System.Drawing.Point(550, 8);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(90, 34);
            this.btnUsers.TabIndex = 6;
            this.btnUsers.Text = "Users";
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnDrivers
            // 
            this.btnDrivers.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnDrivers.ForeColor = System.Drawing.Color.White;
            this.btnDrivers.Location = new System.Drawing.Point(440, 8);
            this.btnDrivers.Name = "btnDrivers";
            this.btnDrivers.Size = new System.Drawing.Size(100, 34);
            this.btnDrivers.TabIndex = 5;
            this.btnDrivers.Text = "Drivers";
            this.btnDrivers.Click += new System.EventHandler(this.btnDrivers_Click);
            // 
            // btnPeople
            // 
            this.btnPeople.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnPeople.ForeColor = System.Drawing.Color.White;
            this.btnPeople.Location = new System.Drawing.Point(330, 8);
            this.btnPeople.Name = "btnPeople";
            this.btnPeople.Size = new System.Drawing.Size(100, 34);
            this.btnPeople.TabIndex = 4;
            this.btnPeople.Text = "People";
            this.btnPeople.Click += new System.EventHandler(this.btnPeople_Click);
            // 
            // btnApplications
            // 
            this.btnApplications.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnApplications.ForeColor = System.Drawing.Color.White;
            this.btnApplications.Location = new System.Drawing.Point(180, 8);
            this.btnApplications.Name = "btnApplications";
            this.btnApplications.Size = new System.Drawing.Size(140, 34);
            this.btnApplications.TabIndex = 3;
            this.btnApplications.Text = "Applications";
            this.btnApplications.Click += new System.EventHandler(this.btnApplications_Click);
            // 
            // btnMinimize
            // 
            this.btnMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnMinimize.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnMinimize.ForeColor = System.Drawing.Color.White;
            this.btnMinimize.Location = new System.Drawing.Point(1054, 8);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(35, 30);
            this.btnMinimize.TabIndex = 1;
            this.btnMinimize.Text = "−";
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnSignOut
            // 
            this.btnSignOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSignOut.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSignOut.ForeColor = System.Drawing.Color.White;
            this.btnSignOut.Location = new System.Drawing.Point(1098, 8);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(90, 30);
            this.btnSignOut.TabIndex = 2;
            this.btnSignOut.Text = "Sign Out";
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.BackColor = System.Drawing.Color.Transparent;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblAppName.Location = new System.Drawing.Point(12, 12);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(131, 25);
            this.lblAppName.TabIndex = 0;
            this.lblAppName.Text = "DVLD System";
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 50);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1200, 650);
            this.panelContent.TabIndex = 1;
            // 
            // cmsAccountMenu
            // 
            this.cmsAccountMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miCurrentUserInfo,
            this.miChangePassword,
            this.toolStripSeparator1});
            this.cmsAccountMenu.Name = "cmsAccountMenu";
            this.cmsAccountMenu.Size = new System.Drawing.Size(169, 54);
            // 
            // miCurrentUserInfo
            // 
            this.miCurrentUserInfo.Name = "miCurrentUserInfo";
            this.miCurrentUserInfo.Size = new System.Drawing.Size(168, 22);
            this.miCurrentUserInfo.Text = "Current User Info";
            this.miCurrentUserInfo.Click += new System.EventHandler(this.miCurrentUserInfo_Click);
            // 
            // miChangePassword
            // 
            this.miChangePassword.Name = "miChangePassword";
            this.miChangePassword.Size = new System.Drawing.Size(168, 22);
            this.miChangePassword.Text = "Change Password";
            this.miChangePassword.Click += new System.EventHandler(this.miChangePassword_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(165, 6);
            // 
            // cmsApplicationsMenu
            // 
            this.cmsApplicationsMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miDrivingLicensesServices,
            this.miManageApplications,
            this.miDetainLicenses,
            this.toolStripSeparator2,
            this.miManageApplicationTypes,
            this.miManageTestTypes});
            this.cmsApplicationsMenu.Name = "cmsApplicationsMenu";
            this.cmsApplicationsMenu.Size = new System.Drawing.Size(214, 120);
            // 
            // miDrivingLicensesServices
            // 
            this.miDrivingLicensesServices.Name = "miDrivingLicensesServices";
            this.miDrivingLicensesServices.Size = new System.Drawing.Size(213, 22);
            this.miDrivingLicensesServices.Text = "Driving Licenses Services";
            this.miDrivingLicensesServices.Click += new System.EventHandler(this.miDrivingLicensesServices_Click);
            // 
            // miManageApplications
            // 
            this.miManageApplications.Name = "miManageApplications";
            this.miManageApplications.Size = new System.Drawing.Size(213, 22);
            this.miManageApplications.Text = "Manage Applications";
            this.miManageApplications.Click += new System.EventHandler(this.miManageApplications_Click);
            // 
            // miDetainLicenses
            // 
            this.miDetainLicenses.Name = "miDetainLicenses";
            this.miDetainLicenses.Size = new System.Drawing.Size(213, 22);
            this.miDetainLicenses.Text = "Detain Licenses";
            this.miDetainLicenses.Click += new System.EventHandler(this.miDetainLicenses_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(210, 6);
            // 
            // miManageApplicationTypes
            // 
            this.miManageApplicationTypes.Name = "miManageApplicationTypes";
            this.miManageApplicationTypes.Size = new System.Drawing.Size(213, 22);
            this.miManageApplicationTypes.Text = "Manage Application Types";
            this.miManageApplicationTypes.Click += new System.EventHandler(this.miManageApplicationTypes_Click);
            // 
            // miManageTestTypes
            // 
            this.miManageTestTypes.Name = "miManageTestTypes";
            this.miManageTestTypes.Size = new System.Drawing.Size(213, 22);
            this.miManageTestTypes.Text = "Manage Test Types";
            this.miManageTestTypes.Click += new System.EventHandler(this.miManageTestTypes_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DVLD - Main";
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.cmsAccountMenu.ResumeLayout(false);
            this.cmsApplicationsMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2Panel panelTop;
        private System.Windows.Forms.Label lblAppName;
        private Guna.UI2.WinForms.Guna2Button btnMinimize;
        private Guna.UI2.WinForms.Guna2Button btnSignOut;
        private Guna.UI2.WinForms.Guna2Button btnApplications;
        private Guna.UI2.WinForms.Guna2Button btnPeople;
        private Guna.UI2.WinForms.Guna2Button btnDrivers;
        private Guna.UI2.WinForms.Guna2Button btnUsers;
        private Guna.UI2.WinForms.Guna2Button btnAccount;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.ContextMenuStrip cmsAccountMenu;
        private System.Windows.Forms.ToolStripMenuItem miCurrentUserInfo;
        private System.Windows.Forms.ToolStripMenuItem miChangePassword;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ContextMenuStrip cmsApplicationsMenu;
        private System.Windows.Forms.ToolStripMenuItem miDrivingLicensesServices;
        private System.Windows.Forms.ToolStripMenuItem miManageApplications;
        private System.Windows.Forms.ToolStripMenuItem miDetainLicenses;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem miManageApplicationTypes;
        private System.Windows.Forms.ToolStripMenuItem miManageTestTypes;
    }
}