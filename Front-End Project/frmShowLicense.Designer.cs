using System.Drawing;

namespace Front_End_Project
{
    partial class frmShowLicense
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
            this.gbDriverLicenseInfo = new System.Windows.Forms.GroupBox();
            this.picPersonImage = new System.Windows.Forms.PictureBox();
            this.lblNotesValue = new System.Windows.Forms.Label();
            this.lblNotes = new System.Windows.Forms.Label();
            this.lblIsDetainedValue = new System.Windows.Forms.Label();
            this.lblIsDetained = new System.Windows.Forms.Label();
            this.lblIssueReasonValue = new System.Windows.Forms.Label();
            this.lblIssueReason = new System.Windows.Forms.Label();
            this.lblExpirationDateValue = new System.Windows.Forms.Label();
            this.lblExpirationDate = new System.Windows.Forms.Label();
            this.lblDriverIDValue = new System.Windows.Forms.Label();
            this.lblDriverID = new System.Windows.Forms.Label();
            this.lblDateOfBirthValue = new System.Windows.Forms.Label();
            this.lblDateOfBirth = new System.Windows.Forms.Label();
            this.lblIssueDateValue = new System.Windows.Forms.Label();
            this.lblIssueDate = new System.Windows.Forms.Label();
            this.lblGenderValue = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblNationalNoValue = new System.Windows.Forms.Label();
            this.lblNationalNo = new System.Windows.Forms.Label();
            this.lblIsActiveValue = new System.Windows.Forms.Label();
            this.lblIsActive = new System.Windows.Forms.Label();
            this.lblLicenseIDValue = new System.Windows.Forms.Label();
            this.lblLicenseID = new System.Windows.Forms.Label();
            this.lblNameValue = new System.Windows.Forms.Label();
            this.lblNameLabel = new System.Windows.Forms.Label();
            this.lblClassValue = new System.Windows.Forms.Label();
            this.lblClass = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.gbDriverLicenseInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPersonImage)).BeginInit();
            this.SuspendLayout();

            // Color constants matching YOUR system theme
            Color darkBg = Color.FromArgb(15, 23, 42);
            Color accentColor = Color.FromArgb(100, 255, 218);
            Color titleRed = Color.FromArgb(220, 53, 69);
            Color valueColor = Color.FromArgb(148, 163, 184);

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = titleRed;
            this.lblTitle.Location = new System.Drawing.Point(280, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(240, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Driver License Info";
            // 
            // gbDriverLicenseInfo
            // 
            this.gbDriverLicenseInfo.Controls.Add(this.picPersonImage);
            this.gbDriverLicenseInfo.Controls.Add(this.lblNotesValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblNotes);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIsDetainedValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIsDetained);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIssueReasonValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIssueReason);
            this.gbDriverLicenseInfo.Controls.Add(this.lblExpirationDateValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblExpirationDate);
            this.gbDriverLicenseInfo.Controls.Add(this.lblDriverIDValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblDriverID);
            this.gbDriverLicenseInfo.Controls.Add(this.lblDateOfBirthValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblDateOfBirth);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIssueDateValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIssueDate);
            this.gbDriverLicenseInfo.Controls.Add(this.lblGenderValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblGender);
            this.gbDriverLicenseInfo.Controls.Add(this.lblNationalNoValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblNationalNo);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIsActiveValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblIsActive);
            this.gbDriverLicenseInfo.Controls.Add(this.lblLicenseIDValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblLicenseID);
            this.gbDriverLicenseInfo.Controls.Add(this.lblNameValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblNameLabel);
            this.gbDriverLicenseInfo.Controls.Add(this.lblClassValue);
            this.gbDriverLicenseInfo.Controls.Add(this.lblClass);
            this.gbDriverLicenseInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbDriverLicenseInfo.ForeColor = accentColor;
            this.gbDriverLicenseInfo.Location = new System.Drawing.Point(20, 65);
            this.gbDriverLicenseInfo.Name = "gbDriverLicenseInfo";
            this.gbDriverLicenseInfo.Size = new System.Drawing.Size(760, 330);
            this.gbDriverLicenseInfo.TabIndex = 1;
            this.gbDriverLicenseInfo.TabStop = false;
            this.gbDriverLicenseInfo.Text = "Driver License Info";
            this.gbDriverLicenseInfo.Paint += new System.Windows.Forms.PaintEventHandler(this.gbDriverLicenseInfo_Paint);
            // 
            // picPersonImage
            // 
            this.picPersonImage.BackColor = Color.FromArgb(30, 41, 59);
            this.picPersonImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPersonImage.Location = new System.Drawing.Point(600, 35);
            this.picPersonImage.Name = "picPersonImage";
            this.picPersonImage.Size = new System.Drawing.Size(140, 170);
            this.picPersonImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPersonImage.TabIndex = 26;
            this.picPersonImage.TabStop = false;
            // 
            // lblNotesValue
            // 
            this.lblNotesValue.AutoSize = true;
            this.lblNotesValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNotesValue.ForeColor = valueColor;
            this.lblNotesValue.Location = new System.Drawing.Point(480, 220);
            this.lblNotesValue.Name = "lblNotesValue";
            this.lblNotesValue.Size = new System.Drawing.Size(68, 19);
            this.lblNotesValue.TabIndex = 25;
            this.lblNotesValue.Text = "No Notes";
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNotes.ForeColor = accentColor;
            this.lblNotes.Location = new System.Drawing.Point(380, 220);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(51, 19);
            this.lblNotes.TabIndex = 24;
            this.lblNotes.Text = "Notes:";
            // 
            // lblIsDetainedValue
            // 
            this.lblIsDetainedValue.AutoSize = true;
            this.lblIsDetainedValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblIsDetainedValue.ForeColor = valueColor;
            this.lblIsDetainedValue.Location = new System.Drawing.Point(480, 180);
            this.lblIsDetainedValue.Name = "lblIsDetainedValue";
            this.lblIsDetainedValue.Size = new System.Drawing.Size(28, 19);
            this.lblIsDetainedValue.TabIndex = 23;
            this.lblIsDetainedValue.Text = "No";
            // 
            // lblIsDetained
            // 
            this.lblIsDetained.AutoSize = true;
            this.lblIsDetained.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblIsDetained.ForeColor = accentColor;
            this.lblIsDetained.Location = new System.Drawing.Point(380, 180);
            this.lblIsDetained.Name = "lblIsDetained";
            this.lblIsDetained.Size = new System.Drawing.Size(88, 19);
            this.lblIsDetained.TabIndex = 22;
            this.lblIsDetained.Text = "Is Detained:";
            // 
            // lblIssueReasonValue
            // 
            this.lblIssueReasonValue.AutoSize = true;
            this.lblIssueReasonValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblIssueReasonValue.ForeColor = valueColor;
            this.lblIssueReasonValue.Location = new System.Drawing.Point(480, 140);
            this.lblIssueReasonValue.Name = "lblIssueReasonValue";
            this.lblIssueReasonValue.Size = new System.Drawing.Size(69, 19);
            this.lblIssueReasonValue.TabIndex = 21;
            this.lblIssueReasonValue.Text = "First Time";
            // 
            // lblIssueReason
            // 
            this.lblIssueReason.AutoSize = true;
            this.lblIssueReason.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblIssueReason.ForeColor = accentColor;
            this.lblIssueReason.Location = new System.Drawing.Point(380, 140);
            this.lblIssueReason.Name = "lblIssueReason";
            this.lblIssueReason.Size = new System.Drawing.Size(99, 19);
            this.lblIssueReason.TabIndex = 20;
            this.lblIssueReason.Text = "Issue Reason:";
            // 
            // lblExpirationDateValue
            // 
            this.lblExpirationDateValue.AutoSize = true;
            this.lblExpirationDateValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblExpirationDateValue.ForeColor = valueColor;
            this.lblExpirationDateValue.Location = new System.Drawing.Point(480, 100);
            this.lblExpirationDateValue.Name = "lblExpirationDateValue";
            this.lblExpirationDateValue.Size = new System.Drawing.Size(90, 19);
            this.lblExpirationDateValue.TabIndex = 19;
            this.lblExpirationDateValue.Text = "09/Oct/2033";
            // 
            // lblExpirationDate
            // 
            this.lblExpirationDate.AutoSize = true;
            this.lblExpirationDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblExpirationDate.ForeColor = accentColor;
            this.lblExpirationDate.Location = new System.Drawing.Point(380, 100);
            this.lblExpirationDate.Name = "lblExpirationDate";
            this.lblExpirationDate.Size = new System.Drawing.Size(112, 19);
            this.lblExpirationDate.TabIndex = 18;
            this.lblExpirationDate.Text = "Expiration Date:";
            // 
            // lblDriverIDValue
            // 
            this.lblDriverIDValue.AutoSize = true;
            this.lblDriverIDValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDriverIDValue.ForeColor = valueColor;
            this.lblDriverIDValue.Location = new System.Drawing.Point(480, 260);
            this.lblDriverIDValue.Name = "lblDriverIDValue";
            this.lblDriverIDValue.Size = new System.Drawing.Size(24, 19);
            this.lblDriverIDValue.TabIndex = 17;
            this.lblDriverIDValue.Text = "11";
            // 
            // lblDriverID
            // 
            this.lblDriverID.AutoSize = true;
            this.lblDriverID.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDriverID.ForeColor = accentColor;
            this.lblDriverID.Location = new System.Drawing.Point(380, 260);
            this.lblDriverID.Name = "lblDriverID";
            this.lblDriverID.Size = new System.Drawing.Size(70, 19);
            this.lblDriverID.TabIndex = 16;
            this.lblDriverID.Text = "Driver ID:";
            // 
            // lblDateOfBirthValue
            // 
            this.lblDateOfBirthValue.AutoSize = true;
            this.lblDateOfBirthValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDateOfBirthValue.ForeColor = valueColor;
            this.lblDateOfBirthValue.Location = new System.Drawing.Point(150, 220);
            this.lblDateOfBirthValue.Name = "lblDateOfBirthValue";
            this.lblDateOfBirthValue.Size = new System.Drawing.Size(90, 19);
            this.lblDateOfBirthValue.TabIndex = 15;
            this.lblDateOfBirthValue.Text = "09/Oct/2005";
            // 
            // lblDateOfBirth
            // 
            this.lblDateOfBirth.AutoSize = true;
            this.lblDateOfBirth.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDateOfBirth.ForeColor = accentColor;
            this.lblDateOfBirth.Location = new System.Drawing.Point(20, 220);
            this.lblDateOfBirth.Name = "lblDateOfBirth";
            this.lblDateOfBirth.Size = new System.Drawing.Size(98, 19);
            this.lblDateOfBirth.TabIndex = 14;
            this.lblDateOfBirth.Text = "Date Of Birth:";
            // 
            // lblIssueDateValue
            // 
            this.lblIssueDateValue.AutoSize = true;
            this.lblIssueDateValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblIssueDateValue.ForeColor = valueColor;
            this.lblIssueDateValue.Location = new System.Drawing.Point(150, 260);
            this.lblIssueDateValue.Name = "lblIssueDateValue";
            this.lblIssueDateValue.Size = new System.Drawing.Size(90, 19);
            this.lblIssueDateValue.TabIndex = 13;
            this.lblIssueDateValue.Text = "09/Oct/2023";
            // 
            // lblIssueDate
            // 
            this.lblIssueDate.AutoSize = true;
            this.lblIssueDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblIssueDate.ForeColor = accentColor;
            this.lblIssueDate.Location = new System.Drawing.Point(20, 260);
            this.lblIssueDate.Name = "lblIssueDate";
            this.lblIssueDate.Size = new System.Drawing.Size(79, 19);
            this.lblIssueDate.TabIndex = 12;
            this.lblIssueDate.Text = "Issue Date:";
            // 
            // lblGenderValue
            // 
            this.lblGenderValue.AutoSize = true;
            this.lblGenderValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGenderValue.ForeColor = valueColor;
            this.lblGenderValue.Location = new System.Drawing.Point(150, 180);
            this.lblGenderValue.Name = "lblGenderValue";
            this.lblGenderValue.Size = new System.Drawing.Size(36, 19);
            this.lblGenderValue.TabIndex = 11;
            this.lblGenderValue.Text = "Male";
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGender.ForeColor = accentColor;
            this.lblGender.Location = new System.Drawing.Point(20, 180);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(62, 19);
            this.lblGender.TabIndex = 10;
            this.lblGender.Text = "Gender:";
            // 
            // lblNationalNoValue
            // 
            this.lblNationalNoValue.AutoSize = true;
            this.lblNationalNoValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNationalNoValue.ForeColor = valueColor;
            this.lblNationalNoValue.Location = new System.Drawing.Point(150, 140);
            this.lblNationalNoValue.Name = "lblNationalNoValue";
            this.lblNationalNoValue.Size = new System.Drawing.Size(32, 19);
            this.lblNationalNoValue.TabIndex = 9;
            this.lblNationalNoValue.Text = "N10";
            // 
            // lblNationalNo
            // 
            this.lblNationalNo.AutoSize = true;
            this.lblNationalNo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNationalNo.ForeColor = accentColor;
            this.lblNationalNo.Location = new System.Drawing.Point(20, 140);
            this.lblNationalNo.Name = "lblNationalNo";
            this.lblNationalNo.Size = new System.Drawing.Size(93, 19);
            this.lblNationalNo.TabIndex = 8;
            this.lblNationalNo.Text = "National No:";
            // 
            // lblIsActiveValue
            // 
            this.lblIsActiveValue.AutoSize = true;
            this.lblIsActiveValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblIsActiveValue.ForeColor = valueColor;
            this.lblIsActiveValue.Location = new System.Drawing.Point(150, 100);
            this.lblIsActiveValue.Name = "lblIsActiveValue";
            this.lblIsActiveValue.Size = new System.Drawing.Size(29, 19);
            this.lblIsActiveValue.TabIndex = 7;
            this.lblIsActiveValue.Text = "Yes";
            // 
            // lblIsActive
            // 
            this.lblIsActive.AutoSize = true;
            this.lblIsActive.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblIsActive.ForeColor = accentColor;
            this.lblIsActive.Location = new System.Drawing.Point(20, 100);
            this.lblIsActive.Name = "lblIsActive";
            this.lblIsActive.Size = new System.Drawing.Size(68, 19);
            this.lblIsActive.TabIndex = 6;
            this.lblIsActive.Text = "Is Active:";
            // 
            // lblLicenseIDValue
            // 
            this.lblLicenseIDValue.AutoSize = true;
            this.lblLicenseIDValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLicenseIDValue.ForeColor = valueColor;
            this.lblLicenseIDValue.Location = new System.Drawing.Point(150, 60);
            this.lblLicenseIDValue.Name = "lblLicenseIDValue";
            this.lblLicenseIDValue.Size = new System.Drawing.Size(24, 19);
            this.lblLicenseIDValue.TabIndex = 5;
            this.lblLicenseIDValue.Text = "25";
            // 
            // lblLicenseID
            // 
            this.lblLicenseID.AutoSize = true;
            this.lblLicenseID.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblLicenseID.ForeColor = accentColor;
            this.lblLicenseID.Location = new System.Drawing.Point(20, 60);
            this.lblLicenseID.Name = "lblLicenseID";
            this.lblLicenseID.Size = new System.Drawing.Size(79, 19);
            this.lblLicenseID.TabIndex = 4;
            this.lblLicenseID.Text = "License ID:";
            // 
            // lblNameValue
            // 
            this.lblNameValue.AutoSize = true;
            this.lblNameValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNameValue.ForeColor = titleRed;
            this.lblNameValue.Location = new System.Drawing.Point(150, 40);
            this.lblNameValue.Name = "lblNameValue";
            this.lblNameValue.Size = new System.Drawing.Size(161, 19);
            this.lblNameValue.TabIndex = 3;
            this.lblNameValue.Text = "Khalid Ali Maher hamed";
            // 
            // lblNameLabel
            // 
            this.lblNameLabel.AutoSize = true;
            this.lblNameLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNameLabel.ForeColor = accentColor;
            this.lblNameLabel.Location = new System.Drawing.Point(20, 40);
            this.lblNameLabel.Name = "lblNameLabel";
            this.lblNameLabel.Size = new System.Drawing.Size(53, 19);
            this.lblNameLabel.TabIndex = 2;
            this.lblNameLabel.Text = "Name:";
            // 
            // lblClassValue
            // 
            this.lblClassValue.AutoSize = true;
            this.lblClassValue.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblClassValue.ForeColor = valueColor;
            this.lblClassValue.Location = new System.Drawing.Point(150, 20);
            this.lblClassValue.Name = "lblClassValue";
            this.lblClassValue.Size = new System.Drawing.Size(210, 19);
            this.lblClassValue.TabIndex = 1;
            this.lblClassValue.Text = "Class 7 - Truck and heavy vehicle";
            // 
            // lblClass
            // 
            this.lblClass.AutoSize = true;
            this.lblClass.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblClass.ForeColor = accentColor;
            this.lblClass.Location = new System.Drawing.Point(20, 20);
            this.lblClass.Name = "lblClass";
            this.lblClass.Size = new System.Drawing.Size(47, 19);
            this.lblClass.TabIndex = 0;
            this.lblClass.Text = "Class:";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = Color.FromArgb(30, 41, 59);
            this.btnClose.FlatAppearance.BorderColor = accentColor;
            this.btnClose.FlatAppearance.BorderSize = 1;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = accentColor;
            this.btnClose.Location = new System.Drawing.Point(340, 410);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 40);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmShowLicense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = darkBg;
            this.ClientSize = new System.Drawing.Size(800, 470);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.gbDriverLicenseInfo);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmShowLicense";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Show License";
            this.Load += new System.EventHandler(this.frmShowLicense_Load);
            this.gbDriverLicenseInfo.ResumeLayout(false);
            this.gbDriverLicenseInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPersonImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox gbDriverLicenseInfo;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.Label lblClassValue;
        private System.Windows.Forms.Label lblNameLabel;
        private System.Windows.Forms.Label lblNameValue;
        private System.Windows.Forms.Label lblLicenseID;
        private System.Windows.Forms.Label lblLicenseIDValue;
        private System.Windows.Forms.Label lblIsActive;
        private System.Windows.Forms.Label lblIsActiveValue;
        private System.Windows.Forms.Label lblNationalNo;
        private System.Windows.Forms.Label lblNationalNoValue;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblGenderValue;
        private System.Windows.Forms.Label lblDateOfBirth;
        private System.Windows.Forms.Label lblDateOfBirthValue;
        private System.Windows.Forms.Label lblIssueDate;
        private System.Windows.Forms.Label lblIssueDateValue;
        private System.Windows.Forms.Label lblExpirationDate;
        private System.Windows.Forms.Label lblExpirationDateValue;
        private System.Windows.Forms.Label lblDriverID;
        private System.Windows.Forms.Label lblDriverIDValue;
        private System.Windows.Forms.Label lblIssueReason;
        private System.Windows.Forms.Label lblIssueReasonValue;
        private System.Windows.Forms.Label lblIsDetained;
        private System.Windows.Forms.Label lblIsDetainedValue;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Label lblNotesValue;
        private System.Windows.Forms.PictureBox picPersonImage;
        private System.Windows.Forms.Button btnClose;
    }
}
