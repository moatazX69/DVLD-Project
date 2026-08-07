using System.Drawing;

namespace Front_End_Project
{
    partial class frmAddNewUser
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.tabControl = new Guna.UI2.WinForms.Guna2TabControl();
            this.tabPagePersonalInfo = new System.Windows.Forms.TabPage();
            this.lblFilterBy = new System.Windows.Forms.Label();
            this.lblFindBy = new System.Windows.Forms.Label();
            this.cmbFindBy = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtFilter = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSearch = new Guna.UI2.WinForms.Guna2Button();
            this.lblSectionTitle = new System.Windows.Forms.Label();
            this.lblPersonIDLabel = new System.Windows.Forms.Label();
            this.lblNameLabel = new System.Windows.Forms.Label();
            this.lblNationalNoLabel = new System.Windows.Forms.Label();
            this.lblDOBLabel = new System.Windows.Forms.Label();
            this.lblGenderLabel = new System.Windows.Forms.Label();
            this.lblPhoneLabel = new System.Windows.Forms.Label();
            this.lblEmailLabel = new System.Windows.Forms.Label();
            this.lblCountryLabel = new System.Windows.Forms.Label();
            this.lblAddressLabel = new System.Windows.Forms.Label();
            this.lblPersonIDVal = new System.Windows.Forms.Label();
            this.lblNameVal = new System.Windows.Forms.Label();
            this.lblNationalNoVal = new System.Windows.Forms.Label();
            this.lblDOBVal = new System.Windows.Forms.Label();
            this.lblGenderVal = new System.Windows.Forms.Label();
            this.lblPhoneVal = new System.Windows.Forms.Label();
            this.lblEmailVal = new System.Windows.Forms.Label();
            this.lblCountryVal = new System.Windows.Forms.Label();
            this.lblAddressVal = new System.Windows.Forms.Label();
            this.pnlImage = new Guna.UI2.WinForms.Guna2Panel();
            this.picPerson = new Guna.UI2.WinForms.Guna2PictureBox();
            this.btnNext = new Guna.UI2.WinForms.Guna2Button();
            this.tabPageLoginInfo = new System.Windows.Forms.TabPage();
            this.lblLoginTitle = new System.Windows.Forms.Label();
            this.lblUsernameLabel = new System.Windows.Forms.Label();
            this.txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPasswordLabel = new System.Windows.Forms.Label();
            this.txtPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblConfirmPasswordLabel = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.chkActive = new Guna.UI2.WinForms.Guna2CheckBox();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.pnlHeader.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabPagePersonalInfo.SuspendLayout();
            this.pnlImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPerson)).BeginInit();
            this.tabPageLoginInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(900, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblTitle.Location = new System.Drawing.Point(350, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(162, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Add New User";
            // 
            // btnClose
            // 
            this.btnClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.HoverState.FillColor = System.Drawing.Color.DarkRed;
            this.btnClose.Location = new System.Drawing.Point(855, 15);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(32, 32);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "✕";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPagePersonalInfo);
            this.tabControl.Controls.Add(this.tabPageLoginInfo);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tabControl.ItemSize = new System.Drawing.Size(180, 40);
            this.tabControl.Location = new System.Drawing.Point(0, 60);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(900, 540);
            this.tabControl.TabButtonHoverState.BorderColor = System.Drawing.Color.Empty;
            this.tabControl.TabButtonHoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.tabControl.TabButtonHoverState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tabControl.TabButtonHoverState.ForeColor = System.Drawing.Color.White;
            this.tabControl.TabButtonHoverState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.tabControl.TabButtonIdleState.BorderColor = System.Drawing.Color.Empty;
            this.tabControl.TabButtonIdleState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.tabControl.TabButtonIdleState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tabControl.TabButtonIdleState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.tabControl.TabButtonIdleState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.tabControl.TabButtonSelectedState.BorderColor = System.Drawing.Color.Empty;
            this.tabControl.TabButtonSelectedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tabControl.TabButtonSelectedState.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.tabControl.TabButtonSelectedState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.tabControl.TabButtonSelectedState.InnerColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.tabControl.TabButtonSize = new System.Drawing.Size(180, 40);
            this.tabControl.TabIndex = 0;
            this.tabControl.TabMenuBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.tabControl.TabMenuOrientation = Guna.UI2.WinForms.TabMenuOrientation.HorizontalTop;
            // 
            // tabPagePersonalInfo
            // 
            this.tabPagePersonalInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tabPagePersonalInfo.Controls.Add(this.lblFilterBy);
            this.tabPagePersonalInfo.Controls.Add(this.lblFindBy);
            this.tabPagePersonalInfo.Controls.Add(this.cmbFindBy);
            this.tabPagePersonalInfo.Controls.Add(this.txtFilter);
            this.tabPagePersonalInfo.Controls.Add(this.btnSearch);
            this.tabPagePersonalInfo.Controls.Add(this.lblSectionTitle);
            this.tabPagePersonalInfo.Controls.Add(this.lblPersonIDLabel);
            this.tabPagePersonalInfo.Controls.Add(this.lblNameLabel);
            this.tabPagePersonalInfo.Controls.Add(this.lblNationalNoLabel);
            this.tabPagePersonalInfo.Controls.Add(this.lblDOBLabel);
            this.tabPagePersonalInfo.Controls.Add(this.lblGenderLabel);
            this.tabPagePersonalInfo.Controls.Add(this.lblPhoneLabel);
            this.tabPagePersonalInfo.Controls.Add(this.lblEmailLabel);
            this.tabPagePersonalInfo.Controls.Add(this.lblCountryLabel);
            this.tabPagePersonalInfo.Controls.Add(this.lblAddressLabel);
            this.tabPagePersonalInfo.Controls.Add(this.lblPersonIDVal);
            this.tabPagePersonalInfo.Controls.Add(this.lblNameVal);
            this.tabPagePersonalInfo.Controls.Add(this.lblNationalNoVal);
            this.tabPagePersonalInfo.Controls.Add(this.lblDOBVal);
            this.tabPagePersonalInfo.Controls.Add(this.lblGenderVal);
            this.tabPagePersonalInfo.Controls.Add(this.lblPhoneVal);
            this.tabPagePersonalInfo.Controls.Add(this.lblEmailVal);
            this.tabPagePersonalInfo.Controls.Add(this.lblCountryVal);
            this.tabPagePersonalInfo.Controls.Add(this.lblAddressVal);
            this.tabPagePersonalInfo.Controls.Add(this.pnlImage);
            this.tabPagePersonalInfo.Controls.Add(this.btnNext);
            this.tabPagePersonalInfo.Location = new System.Drawing.Point(4, 44);
            this.tabPagePersonalInfo.Name = "tabPagePersonalInfo";
            this.tabPagePersonalInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tabPagePersonalInfo.Size = new System.Drawing.Size(892, 492);
            this.tabPagePersonalInfo.TabIndex = 0;
            this.tabPagePersonalInfo.Text = "Personal Info";
            // 
            // lblFilterBy
            // 
            this.lblFilterBy.AutoSize = true;
            this.lblFilterBy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFilterBy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblFilterBy.Location = new System.Drawing.Point(30, 20);
            this.lblFilterBy.Name = "lblFilterBy";
            this.lblFilterBy.Size = new System.Drawing.Size(36, 15);
            this.lblFilterBy.TabIndex = 0;
            this.lblFilterBy.Text = "Filter";
            // 
            // lblFindBy
            // 
            this.lblFindBy.AutoSize = true;
            this.lblFindBy.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFindBy.ForeColor = System.Drawing.Color.White;
            this.lblFindBy.Location = new System.Drawing.Point(30, 50);
            this.lblFindBy.Name = "lblFindBy";
            this.lblFindBy.Size = new System.Drawing.Size(50, 15);
            this.lblFindBy.TabIndex = 1;
            this.lblFindBy.Text = "Find By:";
            // 
            // cmbFindBy
            // 
            this.cmbFindBy.BackColor = System.Drawing.Color.Transparent;
            this.cmbFindBy.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbFindBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFindBy.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbFindBy.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.cmbFindBy.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.cmbFindBy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFindBy.ForeColor = System.Drawing.Color.White;
            this.cmbFindBy.ItemHeight = 30;
            this.cmbFindBy.Items.AddRange(new object[] {
            "Person ID"});
            this.cmbFindBy.Location = new System.Drawing.Point(90, 45);
            this.cmbFindBy.Name = "cmbFindBy";
            this.cmbFindBy.Size = new System.Drawing.Size(140, 36);
            this.cmbFindBy.StartIndex = 0;
            this.cmbFindBy.TabIndex = 2;
            // 
            // txtFilter
            // 
            this.txtFilter.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFilter.DefaultText = "";
            this.txtFilter.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtFilter.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.txtFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFilter.ForeColor = System.Drawing.Color.White;
            this.txtFilter.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.txtFilter.Location = new System.Drawing.Point(250, 45);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.PlaceholderText = "Enter Person ID...";
            this.txtFilter.SelectedText = "";
            this.txtFilter.Size = new System.Drawing.Size(200, 36);
            this.txtFilter.TabIndex = 3;
            // 
            // btnSearch
            // 
            this.btnSearch.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.btnSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.btnSearch.Location = new System.Drawing.Point(460, 45);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(40, 36);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "🔍";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // lblSectionTitle
            // 
            this.lblSectionTitle.AutoSize = true;
            this.lblSectionTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSectionTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblSectionTitle.Location = new System.Drawing.Point(30, 100);
            this.lblSectionTitle.Name = "lblSectionTitle";
            this.lblSectionTitle.Size = new System.Drawing.Size(146, 20);
            this.lblSectionTitle.TabIndex = 5;
            this.lblSectionTitle.Text = "Person Information";
            // 
            // lblPersonIDLabel
            // 
            this.lblPersonIDLabel.AutoSize = true;
            this.lblPersonIDLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPersonIDLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPersonIDLabel.Location = new System.Drawing.Point(30, 140);
            this.lblPersonIDLabel.Name = "lblPersonIDLabel";
            this.lblPersonIDLabel.Size = new System.Drawing.Size(67, 15);
            this.lblPersonIDLabel.TabIndex = 6;
            this.lblPersonIDLabel.Text = "Person ID :";
            // 
            // lblNameLabel
            // 
            this.lblNameLabel.AutoSize = true;
            this.lblNameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblNameLabel.Location = new System.Drawing.Point(30, 170);
            this.lblNameLabel.Name = "lblNameLabel";
            this.lblNameLabel.Size = new System.Drawing.Size(43, 15);
            this.lblNameLabel.TabIndex = 8;
            this.lblNameLabel.Text = "Name:";
            // 
            // lblNationalNoLabel
            // 
            this.lblNationalNoLabel.AutoSize = true;
            this.lblNationalNoLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNationalNoLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblNationalNoLabel.Location = new System.Drawing.Point(30, 200);
            this.lblNationalNoLabel.Name = "lblNationalNoLabel";
            this.lblNationalNoLabel.Size = new System.Drawing.Size(75, 15);
            this.lblNationalNoLabel.TabIndex = 10;
            this.lblNationalNoLabel.Text = "National No:";
            // 
            // lblDOBLabel
            // 
            this.lblDOBLabel.AutoSize = true;
            this.lblDOBLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDOBLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblDOBLabel.Location = new System.Drawing.Point(400, 200);
            this.lblDOBLabel.Name = "lblDOBLabel";
            this.lblDOBLabel.Size = new System.Drawing.Size(85, 15);
            this.lblDOBLabel.TabIndex = 12;
            this.lblDOBLabel.Text = "Date Of Birth:";
            // 
            // lblGenderLabel
            // 
            this.lblGenderLabel.AutoSize = true;
            this.lblGenderLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGenderLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblGenderLabel.Location = new System.Drawing.Point(30, 230);
            this.lblGenderLabel.Name = "lblGenderLabel";
            this.lblGenderLabel.Size = new System.Drawing.Size(52, 15);
            this.lblGenderLabel.TabIndex = 14;
            this.lblGenderLabel.Text = "Gender:";
            // 
            // lblPhoneLabel
            // 
            this.lblPhoneLabel.AutoSize = true;
            this.lblPhoneLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPhoneLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPhoneLabel.Location = new System.Drawing.Point(400, 230);
            this.lblPhoneLabel.Name = "lblPhoneLabel";
            this.lblPhoneLabel.Size = new System.Drawing.Size(45, 15);
            this.lblPhoneLabel.TabIndex = 16;
            this.lblPhoneLabel.Text = "Phone:";
            // 
            // lblEmailLabel
            // 
            this.lblEmailLabel.AutoSize = true;
            this.lblEmailLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmailLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblEmailLabel.Location = new System.Drawing.Point(30, 260);
            this.lblEmailLabel.Name = "lblEmailLabel";
            this.lblEmailLabel.Size = new System.Drawing.Size(39, 15);
            this.lblEmailLabel.TabIndex = 18;
            this.lblEmailLabel.Text = "Email:";
            // 
            // lblCountryLabel
            // 
            this.lblCountryLabel.AutoSize = true;
            this.lblCountryLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCountryLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblCountryLabel.Location = new System.Drawing.Point(400, 260);
            this.lblCountryLabel.Name = "lblCountryLabel";
            this.lblCountryLabel.Size = new System.Drawing.Size(54, 15);
            this.lblCountryLabel.TabIndex = 20;
            this.lblCountryLabel.Text = "Country:";
            // 
            // lblAddressLabel
            // 
            this.lblAddressLabel.AutoSize = true;
            this.lblAddressLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAddressLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblAddressLabel.Location = new System.Drawing.Point(30, 290);
            this.lblAddressLabel.Name = "lblAddressLabel";
            this.lblAddressLabel.Size = new System.Drawing.Size(54, 15);
            this.lblAddressLabel.TabIndex = 22;
            this.lblAddressLabel.Text = "Address:";
            // 
            // lblPersonIDVal
            // 
            this.lblPersonIDVal.AutoSize = true;
            this.lblPersonIDVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPersonIDVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblPersonIDVal.Location = new System.Drawing.Point(140, 140);
            this.lblPersonIDVal.Name = "lblPersonIDVal";
            this.lblPersonIDVal.Size = new System.Drawing.Size(43, 19);
            this.lblPersonIDVal.TabIndex = 7;
            this.lblPersonIDVal.Text = "[????]";
            // 
            // lblNameVal
            // 
            this.lblNameVal.AutoSize = true;
            this.lblNameVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNameVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblNameVal.Location = new System.Drawing.Point(140, 170);
            this.lblNameVal.Name = "lblNameVal";
            this.lblNameVal.Size = new System.Drawing.Size(43, 19);
            this.lblNameVal.TabIndex = 9;
            this.lblNameVal.Text = "[????]";
            // 
            // lblNationalNoVal
            // 
            this.lblNationalNoVal.AutoSize = true;
            this.lblNationalNoVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNationalNoVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblNationalNoVal.Location = new System.Drawing.Point(140, 200);
            this.lblNationalNoVal.Name = "lblNationalNoVal";
            this.lblNationalNoVal.Size = new System.Drawing.Size(43, 19);
            this.lblNationalNoVal.TabIndex = 11;
            this.lblNationalNoVal.Text = "[????]";
            // 
            // lblDOBVal
            // 
            this.lblDOBVal.AutoSize = true;
            this.lblDOBVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDOBVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblDOBVal.Location = new System.Drawing.Point(520, 200);
            this.lblDOBVal.Name = "lblDOBVal";
            this.lblDOBVal.Size = new System.Drawing.Size(43, 19);
            this.lblDOBVal.TabIndex = 13;
            this.lblDOBVal.Text = "[????]";
            // 
            // lblGenderVal
            // 
            this.lblGenderVal.AutoSize = true;
            this.lblGenderVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGenderVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblGenderVal.Location = new System.Drawing.Point(140, 230);
            this.lblGenderVal.Name = "lblGenderVal";
            this.lblGenderVal.Size = new System.Drawing.Size(43, 19);
            this.lblGenderVal.TabIndex = 15;
            this.lblGenderVal.Text = "[????]";
            // 
            // lblPhoneVal
            // 
            this.lblPhoneVal.AutoSize = true;
            this.lblPhoneVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPhoneVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblPhoneVal.Location = new System.Drawing.Point(520, 230);
            this.lblPhoneVal.Name = "lblPhoneVal";
            this.lblPhoneVal.Size = new System.Drawing.Size(43, 19);
            this.lblPhoneVal.TabIndex = 17;
            this.lblPhoneVal.Text = "[????]";
            // 
            // lblEmailVal
            // 
            this.lblEmailVal.AutoSize = true;
            this.lblEmailVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmailVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblEmailVal.Location = new System.Drawing.Point(140, 260);
            this.lblEmailVal.Name = "lblEmailVal";
            this.lblEmailVal.Size = new System.Drawing.Size(43, 19);
            this.lblEmailVal.TabIndex = 19;
            this.lblEmailVal.Text = "[????]";
            // 
            // lblCountryVal
            // 
            this.lblCountryVal.AutoSize = true;
            this.lblCountryVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCountryVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblCountryVal.Location = new System.Drawing.Point(520, 260);
            this.lblCountryVal.Name = "lblCountryVal";
            this.lblCountryVal.Size = new System.Drawing.Size(43, 19);
            this.lblCountryVal.TabIndex = 21;
            this.lblCountryVal.Text = "[????]";
            // 
            // lblAddressVal
            // 
            this.lblAddressVal.AutoSize = true;
            this.lblAddressVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAddressVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblAddressVal.Location = new System.Drawing.Point(140, 290);
            this.lblAddressVal.Name = "lblAddressVal";
            this.lblAddressVal.Size = new System.Drawing.Size(43, 19);
            this.lblAddressVal.TabIndex = 23;
            this.lblAddressVal.Text = "[????]";
            // 
            // pnlImage
            // 
            this.pnlImage.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.pnlImage.BorderRadius = 12;
            this.pnlImage.Controls.Add(this.picPerson);
            this.pnlImage.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlImage.Location = new System.Drawing.Point(700, 140);
            this.pnlImage.Name = "pnlImage";
            this.pnlImage.Size = new System.Drawing.Size(160, 200);
            this.pnlImage.TabIndex = 24;
            // 
            // picPerson
            // 
            this.picPerson.ImageRotate = 0F;
            this.picPerson.Location = new System.Drawing.Point(30, 30);
            this.picPerson.Name = "picPerson";
            this.picPerson.Size = new System.Drawing.Size(100, 100);
            this.picPerson.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPerson.TabIndex = 0;
            this.picPerson.TabStop = false;
            // 
            // btnNext
            // 
            this.btnNext.Enabled = false;
            this.btnNext.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.btnNext.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNext.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnNext.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(220)))), ((int)(((byte)(190)))));
            this.btnNext.Location = new System.Drawing.Point(760, 420);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(100, 40);
            this.btnNext.TabIndex = 25;
            this.btnNext.Text = "Next →";
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // tabPageLoginInfo
            // 
            this.tabPageLoginInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tabPageLoginInfo.Controls.Add(this.lblLoginTitle);
            this.tabPageLoginInfo.Controls.Add(this.lblUsernameLabel);
            this.tabPageLoginInfo.Controls.Add(this.txtUsername);
            this.tabPageLoginInfo.Controls.Add(this.lblPasswordLabel);
            this.tabPageLoginInfo.Controls.Add(this.txtPassword);
            this.tabPageLoginInfo.Controls.Add(this.lblConfirmPasswordLabel);
            this.tabPageLoginInfo.Controls.Add(this.txtConfirmPassword);
            this.tabPageLoginInfo.Controls.Add(this.chkActive);
            this.tabPageLoginInfo.Controls.Add(this.btnSave);
            this.tabPageLoginInfo.Location = new System.Drawing.Point(4, 44);
            this.tabPageLoginInfo.Name = "tabPageLoginInfo";
            this.tabPageLoginInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageLoginInfo.Size = new System.Drawing.Size(892, 492);
            this.tabPageLoginInfo.TabIndex = 1;
            this.tabPageLoginInfo.Text = "Login Info";
            // 
            // lblLoginTitle
            // 
            this.lblLoginTitle.AutoSize = true;
            this.lblLoginTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLoginTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblLoginTitle.Location = new System.Drawing.Point(30, 30);
            this.lblLoginTitle.Name = "lblLoginTitle";
            this.lblLoginTitle.Size = new System.Drawing.Size(137, 20);
            this.lblLoginTitle.TabIndex = 0;
            this.lblLoginTitle.Text = "Login Information";
            // 
            // lblUsernameLabel
            // 
            this.lblUsernameLabel.AutoSize = true;
            this.lblUsernameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsernameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblUsernameLabel.Location = new System.Drawing.Point(30, 80);
            this.lblUsernameLabel.Name = "lblUsernameLabel";
            this.lblUsernameLabel.Size = new System.Drawing.Size(67, 15);
            this.lblUsernameLabel.TabIndex = 1;
            this.lblUsernameLabel.Text = "Username:";
            // 
            // txtUsername
            // 
            this.txtUsername.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUsername.DefaultText = "";
            this.txtUsername.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtUsername.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtUsername.ForeColor = System.Drawing.Color.White;
            this.txtUsername.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.txtUsername.Location = new System.Drawing.Point(140, 75);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.PlaceholderText = "Enter username...";
            this.txtUsername.SelectedText = "";
            this.txtUsername.Size = new System.Drawing.Size(250, 36);
            this.txtUsername.TabIndex = 2;
            // 
            // lblPasswordLabel
            // 
            this.lblPasswordLabel.AutoSize = true;
            this.lblPasswordLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPasswordLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblPasswordLabel.Location = new System.Drawing.Point(30, 130);
            this.lblPasswordLabel.Name = "lblPasswordLabel";
            this.lblPasswordLabel.Size = new System.Drawing.Size(62, 15);
            this.lblPasswordLabel.TabIndex = 3;
            this.lblPasswordLabel.Text = "Password:";
            // 
            // txtPassword
            // 
            this.txtPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPassword.DefaultText = "";
            this.txtPassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPassword.ForeColor = System.Drawing.Color.White;
            this.txtPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.txtPassword.Location = new System.Drawing.Point(140, 125);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.PlaceholderText = "Enter password...";
            this.txtPassword.SelectedText = "";
            this.txtPassword.Size = new System.Drawing.Size(250, 36);
            this.txtPassword.TabIndex = 4;
            // 
            // lblConfirmPasswordLabel
            // 
            this.lblConfirmPasswordLabel.AutoSize = true;
            this.lblConfirmPasswordLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPasswordLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblConfirmPasswordLabel.Location = new System.Drawing.Point(30, 180);
            this.lblConfirmPasswordLabel.Name = "lblConfirmPasswordLabel";
            this.lblConfirmPasswordLabel.Size = new System.Drawing.Size(110, 15);
            this.lblConfirmPasswordLabel.TabIndex = 5;
            this.lblConfirmPasswordLabel.Text = "Confirm Password:";
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtConfirmPassword.DefaultText = "";
            this.txtConfirmPassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtConfirmPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.White;
            this.txtConfirmPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.txtConfirmPassword.Location = new System.Drawing.Point(140, 175);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '●';
            this.txtConfirmPassword.PlaceholderText = "Confirm password...";
            this.txtConfirmPassword.SelectedText = "";
            this.txtConfirmPassword.Size = new System.Drawing.Size(250, 36);
            this.txtConfirmPassword.TabIndex = 6;
            // 
            // chkActive
            // 
            this.chkActive.Checked = true;
            this.chkActive.CheckedState.BorderRadius = 0;
            this.chkActive.CheckedState.BorderThickness = 0;
            this.chkActive.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActive.ForeColor = System.Drawing.Color.White;
            this.chkActive.Location = new System.Drawing.Point(30, 230);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(100, 24);
            this.chkActive.TabIndex = 7;
            this.chkActive.Text = "Is Active";
            this.chkActive.UncheckedState.BorderRadius = 0;
            this.chkActive.UncheckedState.BorderThickness = 0;
            // 
            // btnSave
            // 
            this.btnSave.Enabled = false;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnSave.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(220)))), ((int)(((byte)(190)))));
            this.btnSave.Location = new System.Drawing.Point(760, 420);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 40);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "💾 Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // frmAddNewUser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmAddNewUser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add New User";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.tabPagePersonalInfo.ResumeLayout(false);
            this.tabPagePersonalInfo.PerformLayout();
            this.pnlImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPerson)).EndInit();
            this.tabPageLoginInfo.ResumeLayout(false);
            this.tabPageLoginInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private Guna.UI2.WinForms.Guna2TabControl tabControl;
        private System.Windows.Forms.TabPage tabPagePersonalInfo;
        private System.Windows.Forms.TabPage tabPageLoginInfo;
        private System.Windows.Forms.Label lblFilterBy;
        private System.Windows.Forms.Label lblFindBy;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFindBy;
        private Guna.UI2.WinForms.Guna2TextBox txtFilter;
        private Guna.UI2.WinForms.Guna2Button btnSearch;
        private System.Windows.Forms.Label lblSectionTitle;
        private System.Windows.Forms.Label lblPersonIDLabel;
        private System.Windows.Forms.Label lblNameLabel;
        private System.Windows.Forms.Label lblNationalNoLabel;
        private System.Windows.Forms.Label lblDOBLabel;
        private System.Windows.Forms.Label lblGenderLabel;
        private System.Windows.Forms.Label lblPhoneLabel;
        private System.Windows.Forms.Label lblEmailLabel;
        private System.Windows.Forms.Label lblCountryLabel;
        private System.Windows.Forms.Label lblAddressLabel;
        private System.Windows.Forms.Label lblPersonIDVal;
        private System.Windows.Forms.Label lblNameVal;
        private System.Windows.Forms.Label lblNationalNoVal;
        private System.Windows.Forms.Label lblDOBVal;
        private System.Windows.Forms.Label lblGenderVal;
        private System.Windows.Forms.Label lblPhoneVal;
        private System.Windows.Forms.Label lblEmailVal;
        private System.Windows.Forms.Label lblCountryVal;
        private System.Windows.Forms.Label lblAddressVal;
        private Guna.UI2.WinForms.Guna2Panel pnlImage;
        private Guna.UI2.WinForms.Guna2PictureBox picPerson;
        private Guna.UI2.WinForms.Guna2Button btnNext;
        private System.Windows.Forms.Label lblLoginTitle;
        private System.Windows.Forms.Label lblUsernameLabel;
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private System.Windows.Forms.Label lblPasswordLabel;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirmPasswordLabel;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmPassword;
        private Guna.UI2.WinForms.Guna2CheckBox chkActive;
        private Guna.UI2.WinForms.Guna2Button btnSave;
    }
}