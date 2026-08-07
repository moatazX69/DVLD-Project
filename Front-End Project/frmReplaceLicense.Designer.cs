namespace Front_End_Project
{
    partial class frmReplaceLicense
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnControlClose = new Guna.UI2.WinForms.Guna2Button();
            this.gbFilter = new Guna.UI2.WinForms.Guna2GroupBox();
            this.btnSearch = new Guna.UI2.WinForms.Guna2Button();
            this.txtSearchLicenseID = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblLicenseIDSearch = new System.Windows.Forms.Label();
            this.gbReplacementFor = new Guna.UI2.WinForms.Guna2GroupBox();
            this.rbLostLicense = new Guna.UI2.WinForms.Guna2CustomRadioButton();
            this.lblLostLicense = new System.Windows.Forms.Label();
            this.rbDamagedLicense = new Guna.UI2.WinForms.Guna2CustomRadioButton();
            this.lblDamagedLicense = new System.Windows.Forms.Label();
            this.gbDriverLicenseInfo = new Guna.UI2.WinForms.Guna2GroupBox();
            this.pbDriverImage = new Guna.UI2.WinForms.Guna2PictureBox();
            this.lblIsDetainedValue = new System.Windows.Forms.Label();
            this.lblIsDetained = new System.Windows.Forms.Label();
            this.lblExpirationDateValue = new System.Windows.Forms.Label();
            this.lblExpirationDate = new System.Windows.Forms.Label();
            this.lblDriverIDValue = new System.Windows.Forms.Label();
            this.lblDriverID = new System.Windows.Forms.Label();
            this.lblDateOfBirthValue = new System.Windows.Forms.Label();
            this.lblDateOfBirth = new System.Windows.Forms.Label();
            this.lblIsActiveValue = new System.Windows.Forms.Label();
            this.lblIsActive = new System.Windows.Forms.Label();
            this.lblIssueReasonValue = new System.Windows.Forms.Label();
            this.lblIssueReason = new System.Windows.Forms.Label();
            this.lblIssueDateValue = new System.Windows.Forms.Label();
            this.lblIssueDate = new System.Windows.Forms.Label();
            this.lblGendorValue = new System.Windows.Forms.Label();
            this.lblGendor = new System.Windows.Forms.Label();
            this.lblNationalNoValue = new System.Windows.Forms.Label();
            this.lblNationalNo = new System.Windows.Forms.Label();
            this.lblLicenseIDValue = new System.Windows.Forms.Label();
            this.lblLicenseID = new System.Windows.Forms.Label();
            this.lblNameValue = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblClassValue = new System.Windows.Forms.Label();
            this.lblClass = new System.Windows.Forms.Label();
            this.gbApplicationInfo = new Guna.UI2.WinForms.Guna2GroupBox();
            this.lblCreatedByValue = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblOldLicenseIDValue = new System.Windows.Forms.Label();
            this.lblOldLicenseID = new System.Windows.Forms.Label();
            this.lblReplacedLicenseIDValue = new System.Windows.Forms.Label();
            this.lblReplacedLicenseID = new System.Windows.Forms.Label();
            this.lblApplicationFeesValue = new System.Windows.Forms.Label();
            this.lblApplicationFees = new System.Windows.Forms.Label();
            this.lblApplicationDateValue = new System.Windows.Forms.Label();
            this.lblApplicationDate = new System.Windows.Forms.Label();
            this.lblLRApplicationIDValue = new System.Windows.Forms.Label();
            this.lblLRApplicationID = new System.Windows.Forms.Label();
            this.llShowLicensesHistory = new System.Windows.Forms.LinkLabel();
            this.llShowNewLicensesInfo = new System.Windows.Forms.LinkLabel();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.btnIssueReplacement = new Guna.UI2.WinForms.Guna2Button();

            this.gbFilter.SuspendLayout();
            this.gbReplacementFor.SuspendLayout();
            this.gbDriverLicenseInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbDriverImage)).BeginInit();
            this.gbApplicationInfo.SuspendLayout();
            this.SuspendLayout();

            // 
            // btnControlClose (Top-Right Close Button - Pushed down to clear top nav)
            // 
            this.btnControlClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnControlClose.BorderRadius = 6;
            this.btnControlClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.btnControlClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnControlClose.ForeColor = System.Drawing.Color.White;
            this.btnControlClose.Location = new System.Drawing.Point(740, 15);
            this.btnControlClose.Name = "btnControlClose";
            this.btnControlClose.Size = new System.Drawing.Size(28, 28);
            this.btnControlClose.TabIndex = 9;
            this.btnControlClose.Text = "✕";
            this.btnControlClose.Click += new System.EventHandler(this.btnClose_Click);

            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.lblTitle.Location = new System.Drawing.Point(12, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(710, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Replacement for Damaged License";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // gbFilter
            // 
            this.gbFilter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.gbFilter.BorderRadius = 8;
            this.gbFilter.Controls.Add(this.btnSearch);
            this.gbFilter.Controls.Add(this.txtSearchLicenseID);
            this.gbFilter.Controls.Add(this.lblLicenseIDSearch);
            this.gbFilter.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.gbFilter.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.gbFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gbFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.gbFilter.Location = new System.Drawing.Point(16, 60);
            this.gbFilter.Name = "gbFilter";
            this.gbFilter.Size = new System.Drawing.Size(470, 75);
            this.gbFilter.TabIndex = 1;
            this.gbFilter.Text = "Filter";

            this.lblLicenseIDSearch.AutoSize = true;
            this.lblLicenseIDSearch.BackColor = System.Drawing.Color.Transparent;
            this.lblLicenseIDSearch.ForeColor = System.Drawing.Color.White;
            this.lblLicenseIDSearch.Location = new System.Drawing.Point(15, 43);
            this.lblLicenseIDSearch.Name = "lblLicenseIDSearch";
            this.lblLicenseIDSearch.Size = new System.Drawing.Size(68, 15);
            this.lblLicenseIDSearch.Text = "LicenseID:";

            this.txtSearchLicenseID.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.txtSearchLicenseID.BorderRadius = 6;
            this.txtSearchLicenseID.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtSearchLicenseID.ForeColor = System.Drawing.Color.White;
            this.txtSearchLicenseID.Location = new System.Drawing.Point(90, 36);
            this.txtSearchLicenseID.Name = "txtSearchLicenseID";
            this.txtSearchLicenseID.Size = new System.Drawing.Size(280, 28);
            this.txtSearchLicenseID.TabIndex = 0;

            this.btnSearch.BorderRadius = 6;
            this.btnSearch.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.btnSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.btnSearch.Location = new System.Drawing.Point(380, 36);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 28);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Search";
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // 
            // gbReplacementFor
            // 
            this.gbReplacementFor.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.gbReplacementFor.BorderRadius = 8;
            this.gbReplacementFor.Controls.Add(this.lblLostLicense);
            this.gbReplacementFor.Controls.Add(this.rbLostLicense);
            this.gbReplacementFor.Controls.Add(this.lblDamagedLicense);
            this.gbReplacementFor.Controls.Add(this.rbDamagedLicense);
            this.gbReplacementFor.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.gbReplacementFor.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.gbReplacementFor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gbReplacementFor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.gbReplacementFor.Location = new System.Drawing.Point(496, 60);
            this.gbReplacementFor.Name = "gbReplacementFor";
            this.gbReplacementFor.Size = new System.Drawing.Size(272, 75);
            this.gbReplacementFor.TabIndex = 2;
            this.gbReplacementFor.Text = "Replacement For:";

            this.rbDamagedLicense.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.rbDamagedLicense.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.rbDamagedLicense.Location = new System.Drawing.Point(12, 43);
            this.rbDamagedLicense.Name = "rbDamagedLicense";
            this.rbDamagedLicense.Size = new System.Drawing.Size(16, 16);
            this.rbDamagedLicense.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.rbDamagedLicense.CheckedChanged += new System.EventHandler(this.rbReplacementType_CheckedChanged);

            this.lblDamagedLicense.AutoSize = true;
            this.lblDamagedLicense.BackColor = System.Drawing.Color.Transparent;
            this.lblDamagedLicense.ForeColor = System.Drawing.Color.White;
            this.lblDamagedLicense.Location = new System.Drawing.Point(32, 43);
            this.lblDamagedLicense.Name = "lblDamagedLicense";
            this.lblDamagedLicense.Size = new System.Drawing.Size(103, 15);
            this.lblDamagedLicense.Text = "Damaged License";

            this.rbLostLicense.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.rbLostLicense.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.rbLostLicense.Location = new System.Drawing.Point(145, 43);
            this.rbLostLicense.Name = "rbLostLicense";
            this.rbLostLicense.Size = new System.Drawing.Size(16, 16);
            this.rbLostLicense.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.rbLostLicense.CheckedChanged += new System.EventHandler(this.rbReplacementType_CheckedChanged);

            this.lblLostLicense.AutoSize = true;
            this.lblLostLicense.BackColor = System.Drawing.Color.Transparent;
            this.lblLostLicense.ForeColor = System.Drawing.Color.White;
            this.lblLostLicense.Location = new System.Drawing.Point(165, 43);
            this.lblLostLicense.Name = "lblLostLicense";
            this.lblLostLicense.Size = new System.Drawing.Size(74, 15);
            this.lblLostLicense.Text = "Lost License";

            // 
            // gbDriverLicenseInfo (Fixed header spacing and overlaps)
            // 
            this.gbDriverLicenseInfo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.gbDriverLicenseInfo.BorderRadius = 8;
            this.gbDriverLicenseInfo.Controls.Add(this.pbDriverImage);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIsDetainedValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIsDetained);
            this.gbDriverLicenseInfo.Controls.Add(this.lblExpirationDateValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblExpirationDate);
            this.gbDriverLicenseInfo.Controls.Add(this.lblDriverIDValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblDriverID);
            this.gbDriverLicenseInfo.Controls.Add(this.lblDateOfBirthValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblDateOfBirth);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIsActiveValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIsActive);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIssueReasonValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIssueReason);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIssueDateValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIssueDate);
            this.gbDriverLicenseInfo.Controls.Add(this.lblGendorValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblGendor);
            this.gbDriverLicenseInfo.Controls.Add(this.lblNationalNoValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblNationalNo);
            this.gbDriverLicenseInfo.Controls.Add(this.lblLicenseIDValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblLicenseID);
            this.gbDriverLicenseInfo.Controls.Add(this.lblNameValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblName);
            this.gbDriverLicenseInfo.Controls.Add(this.lblClassValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblClass);
            this.gbDriverLicenseInfo.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.gbDriverLicenseInfo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.gbDriverLicenseInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gbDriverLicenseInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.gbDriverLicenseInfo.Location = new System.Drawing.Point(16, 145);
            this.gbDriverLicenseInfo.Name = "gbDriverLicenseInfo";
            this.gbDriverLicenseInfo.Size = new System.Drawing.Size(752, 220);
            this.gbDriverLicenseInfo.TabIndex = 3;
            this.gbDriverLicenseInfo.Text = "Driver License Info";

            // Labels with top margins starting at Y=48 to clear Guna2 header bar
            this.lblClass.BackColor = System.Drawing.Color.Transparent;
            this.lblClass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblClass.Location = new System.Drawing.Point(15, 48);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(80, 20);
            this.lblClass.Text = "Class:";

            this.lblClassValue.BackColor = System.Drawing.Color.Transparent;
            this.lblClassValue.ForeColor = System.Drawing.Color.White;
            this.lblClassValue.Location = new System.Drawing.Point(100, 48);
            this.lblClassValue.Name = "lblClassValue";
            this.lblClassValue.Size = new System.Drawing.Size(250, 20);
            this.lblClassValue.Text = "[???]";

            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblName.Location = new System.Drawing.Point(15, 72);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(80, 20);
            this.lblName.Text = "Name:";

            this.lblNameValue.BackColor = System.Drawing.Color.Transparent;
            this.lblNameValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(113)))), ((int)(((byte)(113)))));
            this.lblNameValue.Location = new System.Drawing.Point(100, 72);
            this.lblNameValue.Name = "lblNameValue";
            this.lblNameValue.Size = new System.Drawing.Size(250, 20);
            this.lblNameValue.Text = "[???]";

            this.lblLicenseID.BackColor = System.Drawing.Color.Transparent;
            this.lblLicenseID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblLicenseID.Location = new System.Drawing.Point(15, 96);
            this.lblLicenseID.Name = "lblLicenseID";
            this.lblLicenseID.Size = new System.Drawing.Size(80, 20);
            this.lblLicenseID.Text = "License ID:";

            this.lblLicenseIDValue.BackColor = System.Drawing.Color.Transparent;
            this.lblLicenseIDValue.ForeColor = System.Drawing.Color.White;
            this.lblLicenseIDValue.Location = new System.Drawing.Point(100, 96);
            this.lblLicenseIDValue.Name = "lblLicenseIDValue";
            this.lblLicenseIDValue.Size = new System.Drawing.Size(100, 20);
            this.lblLicenseIDValue.Text = "[???]";

            this.lblNationalNo.BackColor = System.Drawing.Color.Transparent;
            this.lblNationalNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblNationalNo.Location = new System.Drawing.Point(15, 120);
            this.lblNationalNo.Name = "lblNationalNo";
            this.lblNationalNo.Size = new System.Drawing.Size(80, 20);
            this.lblNationalNo.Text = "National No:";

            this.lblNationalNoValue.BackColor = System.Drawing.Color.Transparent;
            this.lblNationalNoValue.ForeColor = System.Drawing.Color.White;
            this.lblNationalNoValue.Location = new System.Drawing.Point(100, 120);
            this.lblNationalNoValue.Name = "lblNationalNoValue";
            this.lblNationalNoValue.Size = new System.Drawing.Size(100, 20);
            this.lblNationalNoValue.Text = "[???]";

            this.lblGendor.BackColor = System.Drawing.Color.Transparent;
            this.lblGendor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblGendor.Location = new System.Drawing.Point(15, 144);
            this.lblGendor.Name = "lblGendor";
            this.lblGendor.Size = new System.Drawing.Size(80, 20);
            this.lblGendor.Text = "Gendor:";

            this.lblGendorValue.BackColor = System.Drawing.Color.Transparent;
            this.lblGendorValue.ForeColor = System.Drawing.Color.White;
            this.lblGendorValue.Location = new System.Drawing.Point(100, 144);
            this.lblGendorValue.Name = "lblGendorValue";
            this.lblGendorValue.Size = new System.Drawing.Size(100, 20);
            this.lblGendorValue.Text = "[???]";

            this.lblIssueDate.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblIssueDate.Location = new System.Drawing.Point(15, 168);
            this.lblIssueDate.Name = "lblIssueDate";
            this.lblIssueDate.Size = new System.Drawing.Size(80, 20);
            this.lblIssueDate.Text = "Issue Date:";

            this.lblIssueDateValue.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueDateValue.ForeColor = System.Drawing.Color.White;
            this.lblIssueDateValue.Location = new System.Drawing.Point(100, 168);
            this.lblIssueDateValue.Name = "lblIssueDateValue";
            this.lblIssueDateValue.Size = new System.Drawing.Size(100, 20);
            this.lblIssueDateValue.Text = "[???]";

            this.lblIssueReason.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblIssueReason.Location = new System.Drawing.Point(15, 192);
            this.lblIssueReason.Name = "lblIssueReason";
            this.lblIssueReason.Size = new System.Drawing.Size(80, 20);
            this.lblIssueReason.Text = "Issue Reason:";

            this.lblIssueReasonValue.BackColor = System.Drawing.Color.Transparent;
            this.lblIssueReasonValue.ForeColor = System.Drawing.Color.White;
            this.lblIssueReasonValue.Location = new System.Drawing.Point(100, 192);
            this.lblIssueReasonValue.Name = "lblIssueReasonValue";
            this.lblIssueReasonValue.Size = new System.Drawing.Size(200, 20);
            this.lblIssueReasonValue.Text = "[???]";

            // Column 2 inside License Info
            this.lblIsActive.BackColor = System.Drawing.Color.Transparent;
            this.lblIsActive.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblIsActive.Location = new System.Drawing.Point(350, 96);
            this.lblIsActive.Name = "lblIsActive";
            this.lblIsActive.Size = new System.Drawing.Size(90, 20);
            this.lblIsActive.Text = "Is Active?";

            this.lblIsActiveValue.BackColor = System.Drawing.Color.Transparent;
            this.lblIsActiveValue.ForeColor = System.Drawing.Color.White;
            this.lblIsActiveValue.Location = new System.Drawing.Point(450, 96);
            this.lblIsActiveValue.Name = "lblIsActiveValue";
            this.lblIsActiveValue.Size = new System.Drawing.Size(100, 20);
            this.lblIsActiveValue.Text = "[???]";

            this.lblDateOfBirth.BackColor = System.Drawing.Color.Transparent;
            this.lblDateOfBirth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblDateOfBirth.Location = new System.Drawing.Point(350, 120);
            this.lblDateOfBirth.Name = "lblDateOfBirth";
            this.lblDateOfBirth.Size = new System.Drawing.Size(90, 20);
            this.lblDateOfBirth.Text = "Date Of Birth:";

            this.lblDateOfBirthValue.BackColor = System.Drawing.Color.Transparent;
            this.lblDateOfBirthValue.ForeColor = System.Drawing.Color.White;
            this.lblDateOfBirthValue.Location = new System.Drawing.Point(450, 120);
            this.lblDateOfBirthValue.Name = "lblDateOfBirthValue";
            this.lblDateOfBirthValue.Size = new System.Drawing.Size(100, 20);
            this.lblDateOfBirthValue.Text = "[???]";

            this.lblDriverID.BackColor = System.Drawing.Color.Transparent;
            this.lblDriverID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblDriverID.Location = new System.Drawing.Point(350, 144);
            this.lblDriverID.Name = "lblDriverID";
            this.lblDriverID.Size = new System.Drawing.Size(90, 20);
            this.lblDriverID.Text = "Driver ID:";

            this.lblDriverIDValue.BackColor = System.Drawing.Color.Transparent;
            this.lblDriverIDValue.ForeColor = System.Drawing.Color.White;
            this.lblDriverIDValue.Location = new System.Drawing.Point(450, 144);
            this.lblDriverIDValue.Name = "lblDriverIDValue";
            this.lblDriverIDValue.Size = new System.Drawing.Size(100, 20);
            this.lblDriverIDValue.Text = "[???]";

            this.lblExpirationDate.BackColor = System.Drawing.Color.Transparent;
            this.lblExpirationDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblExpirationDate.Location = new System.Drawing.Point(350, 168);
            this.lblExpirationDate.Name = "lblExpirationDate";
            this.lblExpirationDate.Size = new System.Drawing.Size(90, 20);
            this.lblExpirationDate.Text = "Expiration Date:";

            this.lblExpirationDateValue.BackColor = System.Drawing.Color.Transparent;
            this.lblExpirationDateValue.ForeColor = System.Drawing.Color.White;
            this.lblExpirationDateValue.Location = new System.Drawing.Point(450, 168);
            this.lblExpirationDateValue.Name = "lblExpirationDateValue";
            this.lblExpirationDateValue.Size = new System.Drawing.Size(100, 20);
            this.lblExpirationDateValue.Text = "[???]";

            this.lblIsDetained.BackColor = System.Drawing.Color.Transparent;
            this.lblIsDetained.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblIsDetained.Location = new System.Drawing.Point(350, 192);
            this.lblIsDetained.Name = "lblIsDetained";
            this.lblIsDetained.Size = new System.Drawing.Size(90, 20);
            this.lblIsDetained.Text = "Is Detained?";

            this.lblIsDetainedValue.BackColor = System.Drawing.Color.Transparent;
            this.lblIsDetainedValue.ForeColor = System.Drawing.Color.White;
            this.lblIsDetainedValue.Location = new System.Drawing.Point(450, 192);
            this.lblIsDetainedValue.Name = "lblIsDetainedValue";
            this.lblIsDetainedValue.Size = new System.Drawing.Size(100, 20);
            this.lblIsDetainedValue.Text = "[???]";

            // Driver Photo
            this.pbDriverImage.BorderRadius = 8;
            this.pbDriverImage.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pbDriverImage.Location = new System.Drawing.Point(595, 48);
            this.pbDriverImage.Name = "pbDriverImage";
            this.pbDriverImage.Size = new System.Drawing.Size(140, 150);
            this.pbDriverImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // 
            // gbApplicationInfo
            // 
            this.gbApplicationInfo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.gbApplicationInfo.BorderRadius = 8;
            this.gbApplicationInfo.Controls.Add(this.lblCreatedByValue);
            this.gbApplicationInfo.Controls.Add(this.lblCreatedBy);
            this.gbApplicationInfo.Controls.Add(this.lblOldLicenseIDValue);
            this.gbApplicationInfo.Controls.Add(this.lblOldLicenseID);
            this.gbApplicationInfo.Controls.Add(this.lblReplacedLicenseIDValue);
            this.gbApplicationInfo.Controls.Add(this.lblReplacedLicenseID);
            this.gbApplicationInfo.Controls.Add(this.lblApplicationFeesValue);
            this.gbApplicationInfo.Controls.Add(this.lblApplicationFees);
            this.gbApplicationInfo.Controls.Add(this.lblApplicationDateValue);
            this.gbApplicationInfo.Controls.Add(this.lblApplicationDate);
            this.gbApplicationInfo.Controls.Add(this.lblLRApplicationIDValue);
            this.gbApplicationInfo.Controls.Add(this.lblLRApplicationID);
            this.gbApplicationInfo.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.gbApplicationInfo.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.gbApplicationInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.gbApplicationInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.gbApplicationInfo.Location = new System.Drawing.Point(16, 375);
            this.gbApplicationInfo.Name = "gbApplicationInfo";
            this.gbApplicationInfo.Size = new System.Drawing.Size(752, 115);
            this.gbApplicationInfo.TabIndex = 4;
            this.gbApplicationInfo.Text = "Application Info for License Replacement";

            this.lblLRApplicationID.BackColor = System.Drawing.Color.Transparent;
            this.lblLRApplicationID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblLRApplicationID.Location = new System.Drawing.Point(15, 48);
            this.lblLRApplicationID.Name = "lblLRApplicationID";
            this.lblLRApplicationID.Size = new System.Drawing.Size(120, 18);
            this.lblLRApplicationID.Text = "L.R.Application ID:";

            this.lblLRApplicationIDValue.BackColor = System.Drawing.Color.Transparent;
            this.lblLRApplicationIDValue.ForeColor = System.Drawing.Color.White;
            this.lblLRApplicationIDValue.Location = new System.Drawing.Point(140, 48);
            this.lblLRApplicationIDValue.Name = "lblLRApplicationIDValue";
            this.lblLRApplicationIDValue.Size = new System.Drawing.Size(80, 18);
            this.lblLRApplicationIDValue.Text = "[???]";

            this.lblApplicationDate.BackColor = System.Drawing.Color.Transparent;
            this.lblApplicationDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblApplicationDate.Location = new System.Drawing.Point(15, 68);
            this.lblApplicationDate.Name = "lblApplicationDate";
            this.lblApplicationDate.Size = new System.Drawing.Size(120, 18);
            this.lblApplicationDate.Text = "Application Date:";

            this.lblApplicationDateValue.BackColor = System.Drawing.Color.Transparent;
            this.lblApplicationDateValue.ForeColor = System.Drawing.Color.White;
            this.lblApplicationDateValue.Location = new System.Drawing.Point(140, 68);
            this.lblApplicationDateValue.Name = "lblApplicationDateValue";
            this.lblApplicationDateValue.Size = new System.Drawing.Size(100, 18);
            this.lblApplicationDateValue.Text = "10/Oct/2023";

            this.lblApplicationFees.BackColor = System.Drawing.Color.Transparent;
            this.lblApplicationFees.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblApplicationFees.Location = new System.Drawing.Point(15, 88);
            this.lblApplicationFees.Name = "lblApplicationFees";
            this.lblApplicationFees.Size = new System.Drawing.Size(120, 18);
            this.lblApplicationFees.Text = "Application Fees:";

            this.lblApplicationFeesValue.BackColor = System.Drawing.Color.Transparent;
            this.lblApplicationFeesValue.ForeColor = System.Drawing.Color.White;
            this.lblApplicationFeesValue.Location = new System.Drawing.Point(140, 88);
            this.lblApplicationFeesValue.Name = "lblApplicationFeesValue";
            this.lblApplicationFeesValue.Size = new System.Drawing.Size(80, 18);
            this.lblApplicationFeesValue.Text = "$5";

            this.lblReplacedLicenseID.BackColor = System.Drawing.Color.Transparent;
            this.lblReplacedLicenseID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblReplacedLicenseID.Location = new System.Drawing.Point(390, 48);
            this.lblReplacedLicenseID.Name = "lblReplacedLicenseID";
            this.lblReplacedLicenseID.Size = new System.Drawing.Size(130, 18);
            this.lblReplacedLicenseID.Text = "Replaced License ID:";

            this.lblReplacedLicenseIDValue.BackColor = System.Drawing.Color.Transparent;
            this.lblReplacedLicenseIDValue.ForeColor = System.Drawing.Color.White;
            this.lblReplacedLicenseIDValue.Location = new System.Drawing.Point(530, 48);
            this.lblReplacedLicenseIDValue.Name = "lblReplacedLicenseIDValue";
            this.lblReplacedLicenseIDValue.Size = new System.Drawing.Size(80, 18);
            this.lblReplacedLicenseIDValue.Text = "[???]";

            this.lblOldLicenseID.BackColor = System.Drawing.Color.Transparent;
            this.lblOldLicenseID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblOldLicenseID.Location = new System.Drawing.Point(390, 68);
            this.lblOldLicenseID.Name = "lblOldLicenseID";
            this.lblOldLicenseID.Size = new System.Drawing.Size(130, 18);
            this.lblOldLicenseID.Text = "Old License ID:";

            this.lblOldLicenseIDValue.BackColor = System.Drawing.Color.Transparent;
            this.lblOldLicenseIDValue.ForeColor = System.Drawing.Color.White;
            this.lblOldLicenseIDValue.Location = new System.Drawing.Point(530, 68);
            this.lblOldLicenseIDValue.Name = "lblOldLicenseIDValue";
            this.lblOldLicenseIDValue.Size = new System.Drawing.Size(80, 18);
            this.lblOldLicenseIDValue.Text = "[???]";

            this.lblCreatedBy.BackColor = System.Drawing.Color.Transparent;
            this.lblCreatedBy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblCreatedBy.Location = new System.Drawing.Point(390, 88);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(130, 18);
            this.lblCreatedBy.Text = "Created By:";

            this.lblCreatedByValue.BackColor = System.Drawing.Color.Transparent;
            this.lblCreatedByValue.ForeColor = System.Drawing.Color.White;
            this.lblCreatedByValue.Location = new System.Drawing.Point(530, 88);
            this.lblCreatedByValue.Name = "lblCreatedByValue";
            this.lblCreatedByValue.Size = new System.Drawing.Size(100, 18);
            this.lblCreatedByValue.Text = "Msaqer77";

            // 
            // Link Labels & Buttons at bottom
            // 
            this.llShowLicensesHistory.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.llShowLicensesHistory.AutoSize = true;
            this.llShowLicensesHistory.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.llShowLicensesHistory.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.llShowLicensesHistory.Location = new System.Drawing.Point(18, 506);
            this.llShowLicensesHistory.Name = "llShowLicensesHistory";
            this.llShowLicensesHistory.Size = new System.Drawing.Size(131, 17);
            this.llShowLicensesHistory.TabIndex = 5;
            this.llShowLicensesHistory.TabStop = true;
            this.llShowLicensesHistory.Text = "Show Licenses History";

            this.llShowNewLicensesInfo.ActiveLinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.llShowNewLicensesInfo.AutoSize = true;
            this.llShowNewLicensesInfo.Enabled = false;
            this.llShowNewLicensesInfo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.llShowNewLicensesInfo.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.llShowNewLicensesInfo.Location = new System.Drawing.Point(160, 506);
            this.llShowNewLicensesInfo.Name = "llShowNewLicensesInfo";
            this.llShowNewLicensesInfo.Size = new System.Drawing.Size(142, 17);
            this.llShowNewLicensesInfo.TabIndex = 6;
            this.llShowNewLicensesInfo.TabStop = true;
            this.llShowNewLicensesInfo.Text = "Show New Licenses Info";

            this.btnClose.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnClose.BorderRadius = 6;
            this.btnClose.BorderThickness = 1;
            this.btnClose.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(485, 498);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(125, 35);
            this.btnClose.TabIndex = 7;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.btnIssueReplacement.BorderRadius = 6;
            this.btnIssueReplacement.Enabled = false;
            this.btnIssueReplacement.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.btnIssueReplacement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnIssueReplacement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.btnIssueReplacement.Location = new System.Drawing.Point(620, 498);
            this.btnIssueReplacement.Name = "btnIssueReplacement";
            this.btnIssueReplacement.Size = new System.Drawing.Size(148, 35);
            this.btnIssueReplacement.TabIndex = 8;
            this.btnIssueReplacement.Text = "Issue Replacement";
            this.btnIssueReplacement.Click += new System.EventHandler(this.btnIssueReplacement_Click);

            // 
            // frmReplaceLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 545);
            this.Controls.Add(this.btnControlClose);
            this.Controls.Add(this.btnIssueReplacement);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.llShowNewLicensesInfo);
            this.Controls.Add(this.llShowLicensesHistory);
            this.Controls.Add(this.gbApplicationInfo);
            this.Controls.Add(this.gbDriverLicenseInfo);
            this.Controls.Add(this.gbReplacementFor);
            this.Controls.Add(this.gbFilter);
            this.Controls.Add(this.lblTitle);

            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReplaceLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Replacement for License";
            this.Load += new System.EventHandler(this.frmReplaceLicense_Load);

            this.gbFilter.ResumeLayout(false);
            this.gbFilter.PerformLayout();
            this.gbReplacementFor.ResumeLayout(false);
            this.gbReplacementFor.PerformLayout();
            this.gbDriverLicenseInfo.ResumeLayout(false);
            this.gbDriverLicenseInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbDriverImage)).EndInit();
            this.gbApplicationInfo.ResumeLayout(false);
            this.gbApplicationInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Button btnControlClose;
        private Guna.UI2.WinForms.Guna2GroupBox gbFilter;
        private System.Windows.Forms.Label lblLicenseIDSearch;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchLicenseID;
        private Guna.UI2.WinForms.Guna2Button btnSearch;
        private Guna.UI2.WinForms.Guna2GroupBox gbReplacementFor;
        private Guna.UI2.WinForms.Guna2CustomRadioButton rbDamagedLicense;
        private System.Windows.Forms.Label lblDamagedLicense;
        private Guna.UI2.WinForms.Guna2CustomRadioButton rbLostLicense;
        private System.Windows.Forms.Label lblLostLicense;
        private Guna.UI2.WinForms.Guna2GroupBox gbDriverLicenseInfo;
        private Guna.UI2.WinForms.Guna2PictureBox pbDriverImage;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.Label lblClassValue;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblNameValue;
        private System.Windows.Forms.Label lblLicenseID;
        private System.Windows.Forms.Label lblLicenseIDValue;
        private System.Windows.Forms.Label lblNationalNo;
        private System.Windows.Forms.Label lblNationalNoValue;
        private System.Windows.Forms.Label lblGendor;
        private System.Windows.Forms.Label lblGendorValue;
        private System.Windows.Forms.Label lblIssueDate;
        private System.Windows.Forms.Label lblIssueDateValue;
        private System.Windows.Forms.Label lblIssueReason;
        private System.Windows.Forms.Label lblIssueReasonValue;
        private System.Windows.Forms.Label lblIsActive;
        private System.Windows.Forms.Label lblIsActiveValue;
        private System.Windows.Forms.Label lblDateOfBirth;
        private System.Windows.Forms.Label lblDateOfBirthValue;
        private System.Windows.Forms.Label lblDriverID;
        private System.Windows.Forms.Label lblDriverIDValue;
        private System.Windows.Forms.Label lblExpirationDate;
        private System.Windows.Forms.Label lblExpirationDateValue;
        private System.Windows.Forms.Label lblIsDetained;
        private System.Windows.Forms.Label lblIsDetainedValue;
        private Guna.UI2.WinForms.Guna2GroupBox gbApplicationInfo;
        private System.Windows.Forms.Label lblLRApplicationID;
        private System.Windows.Forms.Label lblLRApplicationIDValue;
        private System.Windows.Forms.Label lblApplicationDate;
        private System.Windows.Forms.Label lblApplicationDateValue;
        private System.Windows.Forms.Label lblApplicationFees;
        private System.Windows.Forms.Label lblApplicationFeesValue;
        private System.Windows.Forms.Label lblReplacedLicenseID;
        private System.Windows.Forms.Label lblReplacedLicenseIDValue;
        private System.Windows.Forms.Label lblOldLicenseID;
        private System.Windows.Forms.Label lblOldLicenseIDValue;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblCreatedByValue;
        private System.Windows.Forms.LinkLabel llShowLicensesHistory;
        private System.Windows.Forms.LinkLabel llShowNewLicensesInfo;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private Guna.UI2.WinForms.Guna2Button btnIssueReplacement;
    }
}