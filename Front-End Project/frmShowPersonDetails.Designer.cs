namespace Front_End_Project
{
    partial class frmShowPersonDetails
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
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlContent = new Guna.UI2.WinForms.Guna2Panel();

            // Section Title
            this.lblSectionTitle = new System.Windows.Forms.Label();
            this.lblEditLink = new System.Windows.Forms.Label();

            // Data Labels (Left Side)
            this.lblPersonID = new System.Windows.Forms.Label();
            this.lblPersonIDVal = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblNameVal = new System.Windows.Forms.Label();
            this.lblNationalNo = new System.Windows.Forms.Label();
            this.lblNationalNoVal = new System.Windows.Forms.Label();
            this.lblDOB = new System.Windows.Forms.Label();
            this.lblDOBVal = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblGenderVal = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblPhoneVal = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblEmailVal = new System.Windows.Forms.Label();
            this.lblCountry = new System.Windows.Forms.Label();
            this.lblCountryVal = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblAddressVal = new System.Windows.Forms.Label();

            // Image Panel (Right Side)
            this.pnlImage = new Guna.UI2.WinForms.Guna2Panel();
            this.picPerson = new Guna.UI2.WinForms.Guna2PictureBox();

            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPerson)).BeginInit();
            this.SuspendLayout();

            // ═══════════════════════════════════════════════════════════════
            // HEADER
            // ═══════════════════════════════════════════════════════════════
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(800, 50);

            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(130, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Person Details";

            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(760, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(30, 30);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "✕";
            this.btnClose.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Controls.Add(this.lblTitle);

            // ═══════════════════════════════════════════════════════════════
            // CONTENT PANEL
            // ═══════════════════════════════════════════════════════════════
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 50);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(800, 450);

            // Section Title
            this.lblSectionTitle.Text = "Person Information";
            this.lblSectionTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSectionTitle.ForeColor = System.Drawing.Color.Gray;
            this.lblSectionTitle.Font = new System.Drawing.Font("Segoe UI", 11, System.Drawing.FontStyle.Bold);
            this.lblSectionTitle.Location = new System.Drawing.Point(30, 20);
            this.lblSectionTitle.AutoSize = true;
            this.lblSectionTitle.Name = "lblSectionTitle";
            this.lblSectionTitle.Size = new System.Drawing.Size(140, 20);
            this.lblSectionTitle.TabIndex = 2;

            // Edit Link
            this.lblEditLink.Text = "Edit Person Info";
            this.lblEditLink.BackColor = System.Drawing.Color.Transparent;
            this.lblEditLink.ForeColor = System.Drawing.Color.FromArgb(100, 255, 218);
            this.lblEditLink.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Underline);
            this.lblEditLink.Location = new System.Drawing.Point(550, 20);
            this.lblEditLink.AutoSize = true;
            this.lblEditLink.Name = "lblEditLink";
            this.lblEditLink.Size = new System.Drawing.Size(90, 15);
            this.lblEditLink.TabIndex = 3;
            this.lblEditLink.Click += new System.EventHandler(this.lblEditLink_Click);

            // --- Field Labels (Left Column) ---
            this.lblPersonID.Text = "Person ID :";
            this.lblPersonID.BackColor = System.Drawing.Color.Transparent;
            this.lblPersonID.ForeColor = System.Drawing.Color.Gray;
            this.lblPersonID.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblPersonID.Location = new System.Drawing.Point(30, 60);
            this.lblPersonID.AutoSize = true;
            this.lblPersonID.Name = "lblPersonID";
            this.lblPersonID.Size = new System.Drawing.Size(70, 15);
            this.lblPersonID.TabIndex = 4;

            this.lblName.Text = "Name:";
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.ForeColor = System.Drawing.Color.Gray;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblName.Location = new System.Drawing.Point(30, 90);
            this.lblName.AutoSize = true;
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(42, 15);
            this.lblName.TabIndex = 6;

            this.lblNationalNo.Text = "National No:";
            this.lblNationalNo.BackColor = System.Drawing.Color.Transparent;
            this.lblNationalNo.ForeColor = System.Drawing.Color.Gray;
            this.lblNationalNo.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblNationalNo.Location = new System.Drawing.Point(30, 120);
            this.lblNationalNo.AutoSize = true;
            this.lblNationalNo.Name = "lblNationalNo";
            this.lblNationalNo.Size = new System.Drawing.Size(78, 15);
            this.lblNationalNo.TabIndex = 8;

            this.lblGender.Text = "Gender:";
            this.lblGender.BackColor = System.Drawing.Color.Transparent;
            this.lblGender.ForeColor = System.Drawing.Color.Gray;
            this.lblGender.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblGender.Location = new System.Drawing.Point(30, 150);
            this.lblGender.AutoSize = true;
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(51, 15);
            this.lblGender.TabIndex = 12;

            this.lblEmail.Text = "Email:";
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.ForeColor = System.Drawing.Color.Gray;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblEmail.Location = new System.Drawing.Point(30, 180);
            this.lblEmail.AutoSize = true;
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(39, 15);
            this.lblEmail.TabIndex = 16;

            this.lblAddress.Text = "Address:";
            this.lblAddress.BackColor = System.Drawing.Color.Transparent;
            this.lblAddress.ForeColor = System.Drawing.Color.Gray;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblAddress.Location = new System.Drawing.Point(30, 210);
            this.lblAddress.AutoSize = true;
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(52, 15);
            this.lblAddress.TabIndex = 20;

            // --- Field Labels (Right Column) ---
            this.lblDOB.Text = "Date Of Birth:";
            this.lblDOB.BackColor = System.Drawing.Color.Transparent;
            this.lblDOB.ForeColor = System.Drawing.Color.Gray;
            this.lblDOB.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblDOB.Location = new System.Drawing.Point(300, 120);
            this.lblDOB.AutoSize = true;
            this.lblDOB.Name = "lblDOB";
            this.lblDOB.Size = new System.Drawing.Size(83, 15);
            this.lblDOB.TabIndex = 10;

            this.lblPhone.Text = "Phone:";
            this.lblPhone.BackColor = System.Drawing.Color.Transparent;
            this.lblPhone.ForeColor = System.Drawing.Color.Gray;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblPhone.Location = new System.Drawing.Point(300, 150);
            this.lblPhone.AutoSize = true;
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(44, 15);
            this.lblPhone.TabIndex = 14;

            this.lblCountry.Text = "Country:";
            this.lblCountry.BackColor = System.Drawing.Color.Transparent;
            this.lblCountry.ForeColor = System.Drawing.Color.Gray;
            this.lblCountry.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.lblCountry.Location = new System.Drawing.Point(300, 180);
            this.lblCountry.AutoSize = true;
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Size = new System.Drawing.Size(53, 15);
            this.lblCountry.TabIndex = 18;

            // --- Value Labels (Left Column) ---
            this.lblPersonIDVal.BackColor = System.Drawing.Color.Transparent;
            this.lblPersonIDVal.ForeColor = System.Drawing.Color.White;
            this.lblPersonIDVal.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Regular);
            this.lblPersonIDVal.Location = new System.Drawing.Point(120, 60);
            this.lblPersonIDVal.AutoSize = true;
            this.lblPersonIDVal.Name = "lblPersonIDVal";
            this.lblPersonIDVal.Size = new System.Drawing.Size(50, 19);
            this.lblPersonIDVal.TabIndex = 5;

            this.lblNameVal.BackColor = System.Drawing.Color.Transparent;
            this.lblNameVal.ForeColor = System.Drawing.Color.White;
            this.lblNameVal.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Regular);
            this.lblNameVal.Location = new System.Drawing.Point(120, 90);
            this.lblNameVal.AutoSize = true;
            this.lblNameVal.Name = "lblNameVal";
            this.lblNameVal.Size = new System.Drawing.Size(50, 19);
            this.lblNameVal.TabIndex = 7;

            this.lblNationalNoVal.BackColor = System.Drawing.Color.Transparent;
            this.lblNationalNoVal.ForeColor = System.Drawing.Color.White;
            this.lblNationalNoVal.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Regular);
            this.lblNationalNoVal.Location = new System.Drawing.Point(120, 120);
            this.lblNationalNoVal.AutoSize = true;
            this.lblNationalNoVal.Name = "lblNationalNoVal";
            this.lblNationalNoVal.Size = new System.Drawing.Size(50, 19);
            this.lblNationalNoVal.TabIndex = 9;

            this.lblGenderVal.BackColor = System.Drawing.Color.Transparent;
            this.lblGenderVal.ForeColor = System.Drawing.Color.White;
            this.lblGenderVal.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Regular);
            this.lblGenderVal.Location = new System.Drawing.Point(120, 150);
            this.lblGenderVal.AutoSize = true;
            this.lblGenderVal.Name = "lblGenderVal";
            this.lblGenderVal.Size = new System.Drawing.Size(50, 19);
            this.lblGenderVal.TabIndex = 13;

            this.lblEmailVal.BackColor = System.Drawing.Color.Transparent;
            this.lblEmailVal.ForeColor = System.Drawing.Color.White;
            this.lblEmailVal.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Regular);
            this.lblEmailVal.Location = new System.Drawing.Point(120, 180);
            this.lblEmailVal.AutoSize = true;
            this.lblEmailVal.Name = "lblEmailVal";
            this.lblEmailVal.Size = new System.Drawing.Size(50, 19);
            this.lblEmailVal.TabIndex = 17;

            this.lblAddressVal.BackColor = System.Drawing.Color.Transparent;
            this.lblAddressVal.ForeColor = System.Drawing.Color.White;
            this.lblAddressVal.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Regular);
            this.lblAddressVal.Location = new System.Drawing.Point(120, 210);
            this.lblAddressVal.AutoSize = true;
            this.lblAddressVal.Name = "lblAddressVal";
            this.lblAddressVal.Size = new System.Drawing.Size(50, 19);
            this.lblAddressVal.TabIndex = 21;

            // --- Value Labels (Right Column) ---
            this.lblDOBVal.BackColor = System.Drawing.Color.Transparent;
            this.lblDOBVal.ForeColor = System.Drawing.Color.White;
            this.lblDOBVal.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Regular);
            this.lblDOBVal.Location = new System.Drawing.Point(400, 120);
            this.lblDOBVal.AutoSize = true;
            this.lblDOBVal.Name = "lblDOBVal";
            this.lblDOBVal.Size = new System.Drawing.Size(50, 19);
            this.lblDOBVal.TabIndex = 11;

            this.lblPhoneVal.BackColor = System.Drawing.Color.Transparent;
            this.lblPhoneVal.ForeColor = System.Drawing.Color.White;
            this.lblPhoneVal.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Regular);
            this.lblPhoneVal.Location = new System.Drawing.Point(400, 150);
            this.lblPhoneVal.AutoSize = true;
            this.lblPhoneVal.Name = "lblPhoneVal";
            this.lblPhoneVal.Size = new System.Drawing.Size(50, 19);
            this.lblPhoneVal.TabIndex = 15;

            this.lblCountryVal.BackColor = System.Drawing.Color.Transparent;
            this.lblCountryVal.ForeColor = System.Drawing.Color.White;
            this.lblCountryVal.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Regular);
            this.lblCountryVal.Location = new System.Drawing.Point(400, 180);
            this.lblCountryVal.AutoSize = true;
            this.lblCountryVal.Name = "lblCountryVal";
            this.lblCountryVal.Size = new System.Drawing.Size(50, 19);
            this.lblCountryVal.TabIndex = 19;

            // --- Image Panel ---
            this.pnlImage.Location = new System.Drawing.Point(580, 60);
            this.pnlImage.Name = "pnlImage";
            this.pnlImage.Size = new System.Drawing.Size(180, 220);
            this.pnlImage.TabIndex = 22;

            this.picPerson.Location = new System.Drawing.Point(10, 10);
            this.picPerson.Name = "picPerson";
            this.picPerson.Size = new System.Drawing.Size(160, 200);
            this.picPerson.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPerson.TabIndex = 0;
            this.picPerson.TabStop = false;

            this.pnlImage.Controls.Add(this.picPerson);

            // Add all controls to Content Panel
            this.pnlContent.Controls.Add(this.lblSectionTitle);
            this.pnlContent.Controls.Add(this.lblEditLink);
            this.pnlContent.Controls.Add(this.lblPersonID);
            this.pnlContent.Controls.Add(this.lblPersonIDVal);
            this.pnlContent.Controls.Add(this.lblName);
            this.pnlContent.Controls.Add(this.lblNameVal);
            this.pnlContent.Controls.Add(this.lblNationalNo);
            this.pnlContent.Controls.Add(this.lblNationalNoVal);
            this.pnlContent.Controls.Add(this.lblDOB);
            this.pnlContent.Controls.Add(this.lblDOBVal);
            this.pnlContent.Controls.Add(this.lblGender);
            this.pnlContent.Controls.Add(this.lblGenderVal);
            this.pnlContent.Controls.Add(this.lblPhone);
            this.pnlContent.Controls.Add(this.lblPhoneVal);
            this.pnlContent.Controls.Add(this.lblEmail);
            this.pnlContent.Controls.Add(this.lblEmailVal);
            this.pnlContent.Controls.Add(this.lblCountry);
            this.pnlContent.Controls.Add(this.lblCountryVal);
            this.pnlContent.Controls.Add(this.lblAddress);
            this.pnlContent.Controls.Add(this.lblAddressVal);
            this.pnlContent.Controls.Add(this.pnlImage);

            // ═══════════════════════════════════════════════════════════════
            // FORM
            // ═══════════════════════════════════════════════════════════════
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmShowPersonDetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Person Details";
            this.ShowInTaskbar = false;

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPerson)).EndInit();
            this.ResumeLayout(false);
        }

        // ═══════════════════════════════════════════════════════════════
        // CONTROL DECLARATIONS
        // ═══════════════════════════════════════════════════════════════

        // Header
        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2Panel pnlContent;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSectionTitle;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private System.Windows.Forms.Label lblEditLink;

        // Data Labels
        private System.Windows.Forms.Label lblPersonID;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblNationalNo;
        private System.Windows.Forms.Label lblDOB;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.Label lblAddress;

        // Value Labels
        private System.Windows.Forms.Label lblPersonIDVal;
        private System.Windows.Forms.Label lblNameVal;
        private System.Windows.Forms.Label lblNationalNoVal;
        private System.Windows.Forms.Label lblDOBVal;
        private System.Windows.Forms.Label lblGenderVal;
        private System.Windows.Forms.Label lblPhoneVal;
        private System.Windows.Forms.Label lblEmailVal;
        private System.Windows.Forms.Label lblCountryVal;
        private System.Windows.Forms.Label lblAddressVal;

        // Image
        private Guna.UI2.WinForms.Guna2Panel pnlImage;
        private Guna.UI2.WinForms.Guna2PictureBox picPerson;
    }
}