namespace Front_End_Project
{
    partial class frmAddEditPerson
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
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlContent = new Guna.UI2.WinForms.Guna2Panel();
            this.lblError = new System.Windows.Forms.Label();
            this.lblFirst = new System.Windows.Forms.Label();
            this.txtFirstName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblSecond = new System.Windows.Forms.Label();
            this.txtSecondName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblThird = new System.Windows.Forms.Label();
            this.txtThirdName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblLast = new System.Windows.Forms.Label();
            this.txtLastName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblNationalNo = new System.Windows.Forms.Label();
            this.txtNationalNo = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDOB = new System.Windows.Forms.Label();
            this.dtpDateOfBirth = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblGender = new System.Windows.Forms.Label();
            this.radMale = new Guna.UI2.WinForms.Guna2RadioButton();
            this.radFemale = new Guna.UI2.WinForms.Guna2RadioButton();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblCountry = new System.Windows.Forms.Label();
            this.cmbCountry = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new Guna.UI2.WinForms.Guna2TextBox();
            this.pnlImage = new Guna.UI2.WinForms.Guna2Panel();
            this.picPerson = new Guna.UI2.WinForms.Guna2PictureBox();
            this.lblSetImage = new System.Windows.Forms.Label();
            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.pnlFooter = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPerson)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(900, 60);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(855, 12);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(35, 35);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "✕";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(25, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(185, 30);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Add New Person";
            // 
            // pnlContent
            // 
            this.pnlContent.Controls.Add(this.pnlImage);
            this.pnlContent.Controls.Add(this.btnCancel);
            this.pnlContent.Controls.Add(this.btnSave);
            this.pnlContent.Controls.Add(this.txtAddress);
            this.pnlContent.Controls.Add(this.lblAddress);
            this.pnlContent.Controls.Add(this.cmbCountry);
            this.pnlContent.Controls.Add(this.lblCountry);
            this.pnlContent.Controls.Add(this.txtEmail);
            this.pnlContent.Controls.Add(this.lblEmail);
            this.pnlContent.Controls.Add(this.txtPhone);
            this.pnlContent.Controls.Add(this.lblPhone);
            this.pnlContent.Controls.Add(this.radFemale);
            this.pnlContent.Controls.Add(this.radMale);
            this.pnlContent.Controls.Add(this.lblGender);
            this.pnlContent.Controls.Add(this.dtpDateOfBirth);
            this.pnlContent.Controls.Add(this.lblDOB);
            this.pnlContent.Controls.Add(this.txtNationalNo);
            this.pnlContent.Controls.Add(this.lblNationalNo);
            this.pnlContent.Controls.Add(this.txtLastName);
            this.pnlContent.Controls.Add(this.lblLast);
            this.pnlContent.Controls.Add(this.txtThirdName);
            this.pnlContent.Controls.Add(this.lblThird);
            this.pnlContent.Controls.Add(this.txtSecondName);
            this.pnlContent.Controls.Add(this.lblSecond);
            this.pnlContent.Controls.Add(this.txtFirstName);
            this.pnlContent.Controls.Add(this.lblFirst);
            this.pnlContent.Controls.Add(this.lblError);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(0, 60);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Padding = new System.Windows.Forms.Padding(30, 20, 30, 20);
            this.pnlContent.Size = new System.Drawing.Size(900, 490);
            this.pnlContent.TabIndex = 1;
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblError.Location = new System.Drawing.Point(30, 10);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(0, 19);
            this.lblError.TabIndex = 100;
            // 
            // === ROW 1: Symmetrical Name Fields (4 columns across 900px width) ===
            // lblFirst
            this.lblFirst.AutoSize = true;
            this.lblFirst.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFirst.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblFirst.Location = new System.Drawing.Point(30, 40);
            this.lblFirst.Name = "lblFirst";
            this.lblFirst.Size = new System.Drawing.Size(75, 19);
            this.lblFirst.TabIndex = 0;
            this.lblFirst.Text = "First Name";
            // txtFirstName
            this.txtFirstName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFirstName.DefaultText = "";
            this.txtFirstName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtFirstName.Location = new System.Drawing.Point(30, 62);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.PlaceholderText = "First Name";
            this.txtFirstName.SelectedText = "";
            this.txtFirstName.Size = new System.Drawing.Size(180, 36);
            this.txtFirstName.TabIndex = 1;
            // lblSecond
            this.lblSecond.AutoSize = true;
            this.lblSecond.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSecond.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblSecond.Location = new System.Drawing.Point(250, 40);
            this.lblSecond.Name = "lblSecond";
            this.lblSecond.Size = new System.Drawing.Size(93, 19);
            this.lblSecond.TabIndex = 2;
            this.lblSecond.Text = "Second Name";
            // txtSecondName
            this.txtSecondName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSecondName.DefaultText = "";
            this.txtSecondName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSecondName.Location = new System.Drawing.Point(250, 62);
            this.txtSecondName.Name = "txtSecondName";
            this.txtSecondName.PlaceholderText = "Second Name";
            this.txtSecondName.SelectedText = "";
            this.txtSecondName.Size = new System.Drawing.Size(180, 36);
            this.txtSecondName.TabIndex = 3;
            // lblThird
            this.lblThird.AutoSize = true;
            this.lblThird.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblThird.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblThird.Location = new System.Drawing.Point(470, 40);
            this.lblThird.Name = "lblThird";
            this.lblThird.Size = new System.Drawing.Size(80, 19);
            this.lblThird.TabIndex = 4;
            this.lblThird.Text = "Third Name";
            // txtThirdName
            this.txtThirdName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtThirdName.DefaultText = "";
            this.txtThirdName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtThirdName.Location = new System.Drawing.Point(470, 62);
            this.txtThirdName.Name = "txtThirdName";
            this.txtThirdName.PlaceholderText = "Third Name";
            this.txtThirdName.SelectedText = "";
            this.txtThirdName.Size = new System.Drawing.Size(180, 36);
            this.txtThirdName.TabIndex = 5;
            // lblLast
            this.lblLast.AutoSize = true;
            this.lblLast.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblLast.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblLast.Location = new System.Drawing.Point(690, 40);
            this.lblLast.Name = "lblLast";
            this.lblLast.Size = new System.Drawing.Size(74, 19);
            this.lblLast.TabIndex = 6;
            this.lblLast.Text = "Last Name";
            // txtLastName
            this.txtLastName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLastName.DefaultText = "";
            this.txtLastName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLastName.Location = new System.Drawing.Point(690, 62);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.PlaceholderText = "Last Name";
            this.txtLastName.SelectedText = "";
            this.txtLastName.Size = new System.Drawing.Size(180, 36);
            this.txtLastName.TabIndex = 7;

            // === ROW 2: NATIONAL NO & DOB ===
            // lblNationalNo
            this.lblNationalNo.AutoSize = true;
            this.lblNationalNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblNationalNo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblNationalNo.Location = new System.Drawing.Point(30, 118);
            this.lblNationalNo.Name = "lblNationalNo";
            this.lblNationalNo.Size = new System.Drawing.Size(85, 19);
            this.lblNationalNo.TabIndex = 8;
            this.lblNationalNo.Text = "National No:";
            // txtNationalNo
            this.txtNationalNo.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNationalNo.DefaultText = "";
            this.txtNationalNo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNationalNo.Location = new System.Drawing.Point(30, 140);
            this.txtNationalNo.Name = "txtNationalNo";
            this.txtNationalNo.PlaceholderText = "National Number";
            this.txtNationalNo.SelectedText = "";
            this.txtNationalNo.Size = new System.Drawing.Size(250, 36);
            this.txtNationalNo.TabIndex = 9;
            // lblDOB
            this.lblDOB.AutoSize = true;
            this.lblDOB.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDOB.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblDOB.Location = new System.Drawing.Point(310, 118);
            this.lblDOB.Name = "lblDOB";
            this.lblDOB.Size = new System.Drawing.Size(93, 19);
            this.lblDOB.TabIndex = 10;
            this.lblDOB.Text = "Date Of Birth:";
            // dtpDateOfBirth
            this.dtpDateOfBirth.Checked = true;
            this.dtpDateOfBirth.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDateOfBirth.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateOfBirth.Location = new System.Drawing.Point(310, 140);
            this.dtpDateOfBirth.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpDateOfBirth.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpDateOfBirth.Name = "dtpDateOfBirth";
            this.dtpDateOfBirth.Size = new System.Drawing.Size(250, 36);
            this.dtpDateOfBirth.TabIndex = 11;

            // === ROW 3: GENDER & PHONE ===
            // lblGender
            this.lblGender.AutoSize = true;
            this.lblGender.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblGender.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblGender.Location = new System.Drawing.Point(30, 196);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(57, 19);
            this.lblGender.TabIndex = 12;
            this.lblGender.Text = "Gender:";
            // radMale
            this.radMale.CheckedState.BorderThickness = 0;
            this.radMale.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.radMale.Location = new System.Drawing.Point(30, 218);
            this.radMale.Name = "radMale";
            this.radMale.Size = new System.Drawing.Size(80, 24);
            this.radMale.TabIndex = 13;
            this.radMale.Text = "Male";
            this.radMale.UncheckedState.BorderThickness = 0;
            // radFemale
            this.radFemale.CheckedState.BorderThickness = 0;
            this.radFemale.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.radFemale.Location = new System.Drawing.Point(120, 218);
            this.radFemale.Name = "radFemale";
            this.radFemale.Size = new System.Drawing.Size(80, 24);
            this.radFemale.TabIndex = 14;
            this.radFemale.Text = "Female";
            this.radFemale.UncheckedState.BorderThickness = 0;
            // lblPhone
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblPhone.Location = new System.Drawing.Point(310, 196);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(51, 19);
            this.lblPhone.TabIndex = 15;
            this.lblPhone.Text = "Phone:";
            // txtPhone
            this.txtPhone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPhone.DefaultText = "";
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPhone.Location = new System.Drawing.Point(310, 218);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.PlaceholderText = "Phone Number";
            this.txtPhone.SelectedText = "";
            this.txtPhone.Size = new System.Drawing.Size(250, 36);
            this.txtPhone.TabIndex = 16;

            // === ROW 4: EMAIL & COUNTRY ===
            // lblEmail
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblEmail.Location = new System.Drawing.Point(30, 274);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(44, 19);
            this.lblEmail.TabIndex = 17;
            this.lblEmail.Text = "Email:";
            // txtEmail
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.DefaultText = "";
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(30, 296);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.PlaceholderText = "example@gmail.com";
            this.txtEmail.SelectedText = "";
            this.txtEmail.Size = new System.Drawing.Size(250, 36);
            this.txtEmail.TabIndex = 18;
            // lblCountry
            this.lblCountry.AutoSize = true;
            this.lblCountry.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCountry.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblCountry.Location = new System.Drawing.Point(310, 274);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Size = new System.Drawing.Size(62, 19);
            this.lblCountry.TabIndex = 19;
            this.lblCountry.Text = "Country:";
            // cmbCountry
            this.cmbCountry.BackColor = System.Drawing.Color.Transparent;
            this.cmbCountry.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbCountry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCountry.FocusedColor = System.Drawing.Color.Empty;
            this.cmbCountry.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCountry.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbCountry.ItemHeight = 30;
            this.cmbCountry.Location = new System.Drawing.Point(310, 296);
            this.cmbCountry.Name = "cmbCountry";
            this.cmbCountry.Size = new System.Drawing.Size(250, 36);
            this.cmbCountry.TabIndex = 20;

            // === ROW 5: ADDRESS ===
            // lblAddress
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.lblAddress.Location = new System.Drawing.Point(30, 352);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(61, 19);
            this.lblAddress.TabIndex = 21;
            this.lblAddress.Text = "Address:";
            // txtAddress
            this.txtAddress.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAddress.DefaultText = "";
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAddress.Location = new System.Drawing.Point(30, 374);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.PlaceholderText = "Enter full address...";
            this.txtAddress.SelectedText = "";
            this.txtAddress.Size = new System.Drawing.Size(530, 70);
            this.txtAddress.TabIndex = 22;

            // === IMAGE PANEL (Slightly adjusted top to stay clean with row layouts) ===
            // pnlImage
            this.pnlImage.Controls.Add(this.lblSetImage);
            this.pnlImage.Controls.Add(this.picPerson);
            this.pnlImage.Location = new System.Drawing.Point(620, 118);
            this.pnlImage.Name = "pnlImage";
            this.pnlImage.Size = new System.Drawing.Size(250, 214);
            this.pnlImage.TabIndex = 23;
            // picPerson
            this.picPerson.ImageRotate = 0F;
            this.picPerson.Location = new System.Drawing.Point(48, 15);
            this.picPerson.Name = "picPerson";
            this.picPerson.Size = new System.Drawing.Size(154, 140);
            this.picPerson.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPerson.TabIndex = 0;
            this.picPerson.TabStop = false;
            // lblSetImage
            this.lblSetImage.AutoSize = true;
            this.lblSetImage.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Underline);
            this.lblSetImage.Location = new System.Drawing.Point(90, 170);
            this.lblSetImage.Name = "lblSetImage";
            this.lblSetImage.Size = new System.Drawing.Size(70, 19);
            this.lblSetImage.TabIndex = 1;
            this.lblSetImage.Text = "Set Image";
            this.lblSetImage.Click += new System.EventHandler(this.lblSetImage_Click);

            // === BUTTONS ===
            // btnSave
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(740, 374);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(130, 42);
            this.btnSave.TabIndex = 24;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // btnCancel
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(600, 374);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(130, 42);
            this.btnCancel.TabIndex = 25;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // === FOOTER ===
            // pnlFooter
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 550);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(900, 70);
            this.pnlFooter.TabIndex = 2;

            // === FORM ===
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmAddEditPerson";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add New Person";
            this.Load += new System.EventHandler(this.frmAddEditPerson_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlImage.ResumeLayout(false);
            this.pnlImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPerson)).EndInit();
            this.ResumeLayout(false);
        }

        // --- CONTROL DECLARATIONS ---
        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2Panel pnlContent;
        private Guna.UI2.WinForms.Guna2Panel pnlFooter;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblFirst;
        private Guna.UI2.WinForms.Guna2TextBox txtFirstName;
        private System.Windows.Forms.Label lblSecond;
        private Guna.UI2.WinForms.Guna2TextBox txtSecondName;
        private System.Windows.Forms.Label lblThird;
        private Guna.UI2.WinForms.Guna2TextBox txtThirdName;
        private System.Windows.Forms.Label lblLast;
        private Guna.UI2.WinForms.Guna2TextBox txtLastName;
        private System.Windows.Forms.Label lblNationalNo;
        private Guna.UI2.WinForms.Guna2TextBox txtNationalNo;
        private System.Windows.Forms.Label lblDOB;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDateOfBirth;
        private System.Windows.Forms.Label lblGender;
        private Guna.UI2.WinForms.Guna2RadioButton radMale;
        private Guna.UI2.WinForms.Guna2RadioButton radFemale;
        private System.Windows.Forms.Label lblPhone;
        private Guna.UI2.WinForms.Guna2TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private System.Windows.Forms.Label lblCountry;
        private Guna.UI2.WinForms.Guna2ComboBox cmbCountry;
        private System.Windows.Forms.Label lblAddress;
        private Guna.UI2.WinForms.Guna2TextBox txtAddress;
        private Guna.UI2.WinForms.Guna2Panel pnlImage;
        private Guna.UI2.WinForms.Guna2PictureBox picPerson;
        private System.Windows.Forms.Label lblSetImage;
        private Guna.UI2.WinForms.Guna2Button btnSave;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
    }
}