using System;
using System.Drawing;

namespace Front_End_Project
{
    partial class frmNewLocalLicense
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
            this.tabPageApplicationInfo = new System.Windows.Forms.TabPage();
            this.lblAppInfoTitle = new System.Windows.Forms.Label();
            this.lblDLAppIDLabel = new System.Windows.Forms.Label();
            this.lblDLAppIDVal = new System.Windows.Forms.Label();
            this.lblAppDateLabel = new System.Windows.Forms.Label();
            this.lblAppDateVal = new System.Windows.Forms.Label();
            this.lblLicenseClassLabel = new System.Windows.Forms.Label();
            this.cmbLicenseClass = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblAppFeesLabel = new System.Windows.Forms.Label();
            this.lblAppFeesVal = new System.Windows.Forms.Label();
            this.lblCreatedByLabel = new System.Windows.Forms.Label();
            this.lblCreatedByVal = new System.Windows.Forms.Label();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.pnlHeader.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabPagePersonalInfo.SuspendLayout();
            this.pnlImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPerson)).BeginInit();
            this.tabPageApplicationInfo.SuspendLayout();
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
            this.lblTitle.Location = new System.Drawing.Point(250, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(407, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "New Local Driving License Application";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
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
            this.tabControl.Controls.Add(this.tabPageApplicationInfo);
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
            // tabPageApplicationInfo
            // 
            this.tabPageApplicationInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.tabPageApplicationInfo.Controls.Add(this.lblAppInfoTitle);
            this.tabPageApplicationInfo.Controls.Add(this.lblDLAppIDLabel);
            this.tabPageApplicationInfo.Controls.Add(this.lblDLAppIDVal);
            this.tabPageApplicationInfo.Controls.Add(this.lblAppDateLabel);
            this.tabPageApplicationInfo.Controls.Add(this.lblAppDateVal);
            this.tabPageApplicationInfo.Controls.Add(this.lblLicenseClassLabel);
            this.tabPageApplicationInfo.Controls.Add(this.cmbLicenseClass);
            this.tabPageApplicationInfo.Controls.Add(this.lblAppFeesLabel);
            this.tabPageApplicationInfo.Controls.Add(this.lblAppFeesVal);
            this.tabPageApplicationInfo.Controls.Add(this.lblCreatedByLabel);
            this.tabPageApplicationInfo.Controls.Add(this.lblCreatedByVal);
            this.tabPageApplicationInfo.Controls.Add(this.btnSave);
            this.tabPageApplicationInfo.Location = new System.Drawing.Point(4, 44);
            this.tabPageApplicationInfo.Name = "tabPageApplicationInfo";
            this.tabPageApplicationInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageApplicationInfo.Size = new System.Drawing.Size(892, 492);
            this.tabPageApplicationInfo.TabIndex = 1;
            this.tabPageApplicationInfo.Text = "Application Info";
            // 
            // lblAppInfoTitle
            // 
            this.lblAppInfoTitle.AutoSize = true;
            this.lblAppInfoTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAppInfoTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblAppInfoTitle.Location = new System.Drawing.Point(30, 30);
            this.lblAppInfoTitle.Name = "lblAppInfoTitle";
            this.lblAppInfoTitle.Size = new System.Drawing.Size(178, 20);
            this.lblAppInfoTitle.TabIndex = 0;
            this.lblAppInfoTitle.Text = "Application Information";
            // 
            // lblDLAppIDLabel
            // 
            this.lblDLAppIDLabel.AutoSize = true;
            this.lblDLAppIDLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDLAppIDLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblDLAppIDLabel.Location = new System.Drawing.Point(30, 80);
            this.lblDLAppIDLabel.Name = "lblDLAppIDLabel";
            this.lblDLAppIDLabel.Size = new System.Drawing.Size(108, 15);
            this.lblDLAppIDLabel.TabIndex = 1;
            this.lblDLAppIDLabel.Text = "D.L.Application ID:";
            // 
            // lblDLAppIDVal
            // 
            this.lblDLAppIDVal.AutoSize = true;
            this.lblDLAppIDVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDLAppIDVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblDLAppIDVal.Location = new System.Drawing.Point(180, 80);
            this.lblDLAppIDVal.Name = "lblDLAppIDVal";
            this.lblDLAppIDVal.Size = new System.Drawing.Size(43, 19);
            this.lblDLAppIDVal.TabIndex = 2;
            this.lblDLAppIDVal.Text = "[????]";
            // 
            // lblAppDateLabel
            // 
            this.lblAppDateLabel.AutoSize = true;
            this.lblAppDateLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAppDateLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblAppDateLabel.Location = new System.Drawing.Point(30, 120);
            this.lblAppDateLabel.Name = "lblAppDateLabel";
            this.lblAppDateLabel.Size = new System.Drawing.Size(102, 15);
            this.lblAppDateLabel.TabIndex = 3;
            this.lblAppDateLabel.Text = "Application Date:";
            // 
            // lblAppDateVal
            // 
            this.lblAppDateVal.AutoSize = true;
            this.lblAppDateVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAppDateVal.ForeColor = System.Drawing.Color.White;
            this.lblAppDateVal.Location = new System.Drawing.Point(180, 120);
            this.lblAppDateVal.Name = "lblAppDateVal";
            this.lblAppDateVal.Size = new System.Drawing.Size(77, 19);
            this.lblAppDateVal.TabIndex = 4;
            this.lblAppDateVal.Text = "7/17/2026";
            // 
            // lblLicenseClassLabel
            // 
            this.lblLicenseClassLabel.AutoSize = true;
            this.lblLicenseClassLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLicenseClassLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblLicenseClassLabel.Location = new System.Drawing.Point(30, 160);
            this.lblLicenseClassLabel.Name = "lblLicenseClassLabel";
            this.lblLicenseClassLabel.Size = new System.Drawing.Size(80, 15);
            this.lblLicenseClassLabel.TabIndex = 5;
            this.lblLicenseClassLabel.Text = "License Class:";
            // 
            // cmbLicenseClass
            // 
            this.cmbLicenseClass.BackColor = System.Drawing.Color.Transparent;
            this.cmbLicenseClass.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbLicenseClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLicenseClass.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbLicenseClass.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.cmbLicenseClass.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.cmbLicenseClass.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbLicenseClass.ForeColor = System.Drawing.Color.White;
            this.cmbLicenseClass.ItemHeight = 30;
            this.cmbLicenseClass.Items.AddRange(new object[] {
            "Class 1 - Small Motorcycle",
            "Class 2 - Heavy Motorcycle License",
            "Class 3 - Ordinary driving license",
            "Class 4 - Commercial",
            "Class 5 - Agricultural",
            "Class 6 - Small and medium bus",
            "Class 7 - Truck and heavy vehicle"});
            this.cmbLicenseClass.Location = new System.Drawing.Point(180, 155);
            this.cmbLicenseClass.Name = "cmbLicenseClass";
            this.cmbLicenseClass.Size = new System.Drawing.Size(280, 36);
            this.cmbLicenseClass.StartIndex = 2;
            this.cmbLicenseClass.TabIndex = 6;
            // 
            // lblAppFeesLabel
            // 
            this.lblAppFeesLabel.AutoSize = true;
            this.lblAppFeesLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAppFeesLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblAppFeesLabel.Location = new System.Drawing.Point(30, 200);
            this.lblAppFeesLabel.Name = "lblAppFeesLabel";
            this.lblAppFeesLabel.Size = new System.Drawing.Size(100, 15);
            this.lblAppFeesLabel.TabIndex = 7;
            this.lblAppFeesLabel.Text = "Application Fees:";
            // 
            // lblAppFeesVal
            // 
            this.lblAppFeesVal.AutoSize = true;
            this.lblAppFeesVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAppFeesVal.ForeColor = System.Drawing.Color.White;
            this.lblAppFeesVal.Location = new System.Drawing.Point(180, 200);
            this.lblAppFeesVal.Name = "lblAppFeesVal";
            this.lblAppFeesVal.Size = new System.Drawing.Size(25, 19);
            this.lblAppFeesVal.TabIndex = 8;
            this.lblAppFeesVal.Text = "15";
            // 
            // lblCreatedByLabel
            // 
            this.lblCreatedByLabel.AutoSize = true;
            this.lblCreatedByLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCreatedByLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblCreatedByLabel.Location = new System.Drawing.Point(30, 240);
            this.lblCreatedByLabel.Name = "lblCreatedByLabel";
            this.lblCreatedByLabel.Size = new System.Drawing.Size(71, 15);
            this.lblCreatedByLabel.TabIndex = 9;
            this.lblCreatedByLabel.Text = "Created By:";
            // 
            // lblCreatedByVal
            // 
            this.lblCreatedByVal.AutoSize = true;
            this.lblCreatedByVal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCreatedByVal.ForeColor = System.Drawing.Color.White;
            this.lblCreatedByVal.Location = new System.Drawing.Point(180, 240);
            this.lblCreatedByVal.Name = "lblCreatedByVal";
            this.lblCreatedByVal.Size = new System.Drawing.Size(75, 19);
            this.lblCreatedByVal.TabIndex = 10;
            this.lblCreatedByVal.Text = "Msaqer77";
            // 
            // btnSave
            // 
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.btnSave.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(220)))), ((int)(((byte)(190)))));
            this.btnSave.Location = new System.Drawing.Point(760, 420);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 40);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "💾 Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // frmNewLocalLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmNewLocalLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "New Local Driving License Application";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.tabControl.ResumeLayout(false);
            this.tabPagePersonalInfo.ResumeLayout(false);
            this.tabPagePersonalInfo.PerformLayout();
            this.pnlImage.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPerson)).EndInit();
            this.tabPageApplicationInfo.ResumeLayout(false);
            this.tabPageApplicationInfo.PerformLayout();
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private Guna.UI2.WinForms.Guna2TabControl tabControl;
        private System.Windows.Forms.TabPage tabPagePersonalInfo;
        private System.Windows.Forms.TabPage tabPageApplicationInfo;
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
        private System.Windows.Forms.Label lblAppInfoTitle;
        private System.Windows.Forms.Label lblDLAppIDLabel;
        private System.Windows.Forms.Label lblDLAppIDVal;
        private System.Windows.Forms.Label lblAppDateLabel;
        private System.Windows.Forms.Label lblAppDateVal;
        private System.Windows.Forms.Label lblLicenseClassLabel;
        private Guna.UI2.WinForms.Guna2ComboBox cmbLicenseClass;
        private System.Windows.Forms.Label lblAppFeesLabel;
        private System.Windows.Forms.Label lblAppFeesVal;
        private System.Windows.Forms.Label lblCreatedByLabel;
        private System.Windows.Forms.Label lblCreatedByVal;
        private Guna.UI2.WinForms.Guna2Button btnSave;
    }
}