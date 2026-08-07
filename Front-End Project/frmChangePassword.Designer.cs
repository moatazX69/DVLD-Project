namespace Front_End_Project
{
    partial class frmChangePassword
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
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.pnlPersonInfo = new Guna.UI2.WinForms.Guna2Panel();
            this.picProfilePhoto = new System.Windows.Forms.PictureBox();
            this.lblAddressValue = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.lblCountryValue = new System.Windows.Forms.Label();
            this.lblCountry = new System.Windows.Forms.Label();
            this.lblEmailValue = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPhoneValue = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblGenderValue = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblDateOfBirthValue = new System.Windows.Forms.Label();
            this.lblDateOfBirth = new System.Windows.Forms.Label();
            this.lblNationalNoValue = new System.Windows.Forms.Label();
            this.lblNationalNo = new System.Windows.Forms.Label();
            this.lblNameValue = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblPersonIDValue = new System.Windows.Forms.Label();
            this.lblPersonID = new System.Windows.Forms.Label();
            this.lblPersonInfoTitle = new System.Windows.Forms.Label();
            this.pnlLoginInfo = new Guna.UI2.WinForms.Guna2Panel();
            this.lblIsActiveValue = new System.Windows.Forms.Label();
            this.lblIsActive = new System.Windows.Forms.Label();
            this.lblUsernameValue = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblUserIDValue = new System.Windows.Forms.Label();
            this.lblUserID = new System.Windows.Forms.Label();
            this.lblLoginInfoTitle = new System.Windows.Forms.Label();
            this.pnlChangePassword = new Guna.UI2.WinForms.Guna2Panel();
            this.txtConfirmPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtNewPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.txtCurrentPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblCurrentPassword = new System.Windows.Forms.Label();
            this.lblChangePasswordTitle = new System.Windows.Forms.Label();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.btnSave = new Guna.UI2.WinForms.Guna2Button();
            this.pnlHeader.SuspendLayout();
            this.pnlPersonInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfilePhoto)).BeginInit();
            this.pnlLoginInfo.SuspendLayout();
            this.pnlChangePassword.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlHeader.Controls.Add(this.lblFormTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(750, 40);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PnlHeader_MouseDown);
            this.pnlHeader.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PnlHeader_MouseMove);
            this.pnlHeader.MouseUp += new System.Windows.Forms.MouseEventHandler(this.PnlHeader_MouseUp);
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblFormTitle.Location = new System.Drawing.Point(15, 8);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(169, 25);
            this.lblFormTitle.TabIndex = 0;
            this.lblFormTitle.Text = "Change Password";
            // 
            // pnlPersonInfo
            // 
            this.pnlPersonInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlPersonInfo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.pnlPersonInfo.BorderRadius = 8;
            this.pnlPersonInfo.BorderThickness = 1;
            this.pnlPersonInfo.Controls.Add(this.picProfilePhoto);
            this.pnlPersonInfo.Controls.Add(this.lblAddressValue);
            this.pnlPersonInfo.Controls.Add(this.lblAddress);
            this.pnlPersonInfo.Controls.Add(this.lblCountryValue);
            this.pnlPersonInfo.Controls.Add(this.lblCountry);
            this.pnlPersonInfo.Controls.Add(this.lblEmailValue);
            this.pnlPersonInfo.Controls.Add(this.lblEmail);
            this.pnlPersonInfo.Controls.Add(this.lblPhoneValue);
            this.pnlPersonInfo.Controls.Add(this.lblPhone);
            this.pnlPersonInfo.Controls.Add(this.lblGenderValue);
            this.pnlPersonInfo.Controls.Add(this.lblGender);
            this.pnlPersonInfo.Controls.Add(this.lblDateOfBirthValue);
            this.pnlPersonInfo.Controls.Add(this.lblDateOfBirth);
            this.pnlPersonInfo.Controls.Add(this.lblNationalNoValue);
            this.pnlPersonInfo.Controls.Add(this.lblNationalNo);
            this.pnlPersonInfo.Controls.Add(this.lblNameValue);
            this.pnlPersonInfo.Controls.Add(this.lblName);
            this.pnlPersonInfo.Controls.Add(this.lblPersonIDValue);
            this.pnlPersonInfo.Controls.Add(this.lblPersonID);
            this.pnlPersonInfo.Controls.Add(this.lblPersonInfoTitle);
            this.pnlPersonInfo.Location = new System.Drawing.Point(20, 55);
            this.pnlPersonInfo.Name = "pnlPersonInfo";
            this.pnlPersonInfo.Size = new System.Drawing.Size(710, 240);
            this.pnlPersonInfo.TabIndex = 1;
            // 
            // picProfilePhoto
            // 
            this.picProfilePhoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.picProfilePhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProfilePhoto.Location = new System.Drawing.Point(570, 70);
            this.picProfilePhoto.Name = "picProfilePhoto";
            this.picProfilePhoto.Size = new System.Drawing.Size(120, 120);
            this.picProfilePhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProfilePhoto.TabIndex = 20;
            this.picProfilePhoto.TabStop = false;
            // 
            // lblAddressValue
            // 
            this.lblAddressValue.AutoSize = true;
            this.lblAddressValue.BackColor = System.Drawing.Color.Transparent;
            this.lblAddressValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAddressValue.ForeColor = System.Drawing.Color.White;
            this.lblAddressValue.Location = new System.Drawing.Point(85, 170);
            this.lblAddressValue.Name = "lblAddressValue";
            this.lblAddressValue.Size = new System.Drawing.Size(99, 15);
            this.lblAddressValue.TabIndex = 18;
            this.lblAddressValue.Text = "Amman Jubaiha1";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.BackColor = System.Drawing.Color.Transparent;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAddress.ForeColor = System.Drawing.Color.Gray;
            this.lblAddress.Location = new System.Drawing.Point(15, 170);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(54, 15);
            this.lblAddress.TabIndex = 17;
            this.lblAddress.Text = "Address:";
            // 
            // lblCountryValue
            // 
            this.lblCountryValue.AutoSize = true;
            this.lblCountryValue.BackColor = System.Drawing.Color.Transparent;
            this.lblCountryValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCountryValue.ForeColor = System.Drawing.Color.White;
            this.lblCountryValue.Location = new System.Drawing.Point(345, 145);
            this.lblCountryValue.Name = "lblCountryValue";
            this.lblCountryValue.Size = new System.Drawing.Size(42, 15);
            this.lblCountryValue.TabIndex = 16;
            this.lblCountryValue.Text = "Jordan";
            // 
            // lblCountry
            // 
            this.lblCountry.AutoSize = true;
            this.lblCountry.BackColor = System.Drawing.Color.Transparent;
            this.lblCountry.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCountry.ForeColor = System.Drawing.Color.Gray;
            this.lblCountry.Location = new System.Drawing.Point(280, 145);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Size = new System.Drawing.Size(54, 15);
            this.lblCountry.TabIndex = 15;
            this.lblCountry.Text = "Country:";
            // 
            // lblEmailValue
            // 
            this.lblEmailValue.AutoSize = true;
            this.lblEmailValue.BackColor = System.Drawing.Color.Transparent;
            this.lblEmailValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmailValue.ForeColor = System.Drawing.Color.White;
            this.lblEmailValue.Location = new System.Drawing.Point(75, 145);
            this.lblEmailValue.Name = "lblEmailValue";
            this.lblEmailValue.Size = new System.Drawing.Size(114, 15);
            this.lblEmailValue.TabIndex = 14;
            this.lblEmailValue.Text = "Msaqer@gmail.com";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.Gray;
            this.lblEmail.Location = new System.Drawing.Point(15, 145);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(39, 15);
            this.lblEmail.TabIndex = 13;
            this.lblEmail.Text = "Email:";
            // 
            // lblPhoneValue
            // 
            this.lblPhoneValue.AutoSize = true;
            this.lblPhoneValue.BackColor = System.Drawing.Color.Transparent;
            this.lblPhoneValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPhoneValue.ForeColor = System.Drawing.Color.White;
            this.lblPhoneValue.Location = new System.Drawing.Point(335, 120);
            this.lblPhoneValue.Name = "lblPhoneValue";
            this.lblPhoneValue.Size = new System.Drawing.Size(43, 15);
            this.lblPhoneValue.TabIndex = 12;
            this.lblPhoneValue.Text = "999876";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.BackColor = System.Drawing.Color.Transparent;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.Gray;
            this.lblPhone.Location = new System.Drawing.Point(280, 120);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(45, 15);
            this.lblPhone.TabIndex = 11;
            this.lblPhone.Text = "Phone:";
            // 
            // lblGenderValue
            // 
            this.lblGenderValue.AutoSize = true;
            this.lblGenderValue.BackColor = System.Drawing.Color.Transparent;
            this.lblGenderValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGenderValue.ForeColor = System.Drawing.Color.White;
            this.lblGenderValue.Location = new System.Drawing.Point(75, 120);
            this.lblGenderValue.Name = "lblGenderValue";
            this.lblGenderValue.Size = new System.Drawing.Size(33, 15);
            this.lblGenderValue.TabIndex = 10;
            this.lblGenderValue.Text = "Male";
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.BackColor = System.Drawing.Color.Transparent;
            this.lblGender.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGender.ForeColor = System.Drawing.Color.Gray;
            this.lblGender.Location = new System.Drawing.Point(15, 120);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(52, 15);
            this.lblGender.TabIndex = 9;
            this.lblGender.Text = "Gender:";
            // 
            // lblDateOfBirthValue
            // 
            this.lblDateOfBirthValue.AutoSize = true;
            this.lblDateOfBirthValue.BackColor = System.Drawing.Color.Transparent;
            this.lblDateOfBirthValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDateOfBirthValue.ForeColor = System.Drawing.Color.White;
            this.lblDateOfBirthValue.Location = new System.Drawing.Point(375, 95);
            this.lblDateOfBirthValue.Name = "lblDateOfBirthValue";
            this.lblDateOfBirthValue.Size = new System.Drawing.Size(59, 15);
            this.lblDateOfBirthValue.TabIndex = 8;
            this.lblDateOfBirthValue.Text = "11/6/1977";
            // 
            // lblDateOfBirth
            // 
            this.lblDateOfBirth.AutoSize = true;
            this.lblDateOfBirth.BackColor = System.Drawing.Color.Transparent;
            this.lblDateOfBirth.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDateOfBirth.ForeColor = System.Drawing.Color.Gray;
            this.lblDateOfBirth.Location = new System.Drawing.Point(280, 95);
            this.lblDateOfBirth.Name = "lblDateOfBirth";
            this.lblDateOfBirth.Size = new System.Drawing.Size(85, 15);
            this.lblDateOfBirth.TabIndex = 7;
            this.lblDateOfBirth.Text = "Date Of Birth:";
            // 
            // lblNationalNoValue
            // 
            this.lblNationalNoValue.AutoSize = true;
            this.lblNationalNoValue.BackColor = System.Drawing.Color.Transparent;
            this.lblNationalNoValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNationalNoValue.ForeColor = System.Drawing.Color.White;
            this.lblNationalNoValue.Location = new System.Drawing.Point(105, 95);
            this.lblNationalNoValue.Name = "lblNationalNoValue";
            this.lblNationalNoValue.Size = new System.Drawing.Size(22, 15);
            this.lblNationalNoValue.TabIndex = 6;
            this.lblNationalNoValue.Text = "N1";
            // 
            // lblNationalNo
            // 
            this.lblNationalNo.AutoSize = true;
            this.lblNationalNo.BackColor = System.Drawing.Color.Transparent;
            this.lblNationalNo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNationalNo.ForeColor = System.Drawing.Color.Gray;
            this.lblNationalNo.Location = new System.Drawing.Point(15, 95);
            this.lblNationalNo.Name = "lblNationalNo";
            this.lblNationalNo.Size = new System.Drawing.Size(75, 15);
            this.lblNationalNo.TabIndex = 5;
            this.lblNationalNo.Text = "National No:";
            // 
            // lblNameValue
            // 
            this.lblNameValue.AutoSize = true;
            this.lblNameValue.BackColor = System.Drawing.Color.Transparent;
            this.lblNameValue.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNameValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.lblNameValue.Location = new System.Drawing.Point(90, 69);
            this.lblNameValue.Name = "lblNameValue";
            this.lblNameValue.Size = new System.Drawing.Size(285, 19);
            this.lblNameValue.TabIndex = 4;
            this.lblNameValue.Text = "Mohammed1 Saqer Mussa Abu-Hadhoud";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.Transparent;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblName.ForeColor = System.Drawing.Color.Gray;
            this.lblName.Location = new System.Drawing.Point(15, 70);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(43, 15);
            this.lblName.TabIndex = 3;
            this.lblName.Text = "Name:";
            // 
            // lblPersonIDValue
            // 
            this.lblPersonIDValue.AutoSize = true;
            this.lblPersonIDValue.BackColor = System.Drawing.Color.Transparent;
            this.lblPersonIDValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPersonIDValue.ForeColor = System.Drawing.Color.White;
            this.lblPersonIDValue.Location = new System.Drawing.Point(90, 45);
            this.lblPersonIDValue.Name = "lblPersonIDValue";
            this.lblPersonIDValue.Size = new System.Drawing.Size(13, 15);
            this.lblPersonIDValue.TabIndex = 2;
            this.lblPersonIDValue.Text = "1";
            // 
            // lblPersonID
            // 
            this.lblPersonID.AutoSize = true;
            this.lblPersonID.BackColor = System.Drawing.Color.Transparent;
            this.lblPersonID.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPersonID.ForeColor = System.Drawing.Color.Gray;
            this.lblPersonID.Location = new System.Drawing.Point(15, 45);
            this.lblPersonID.Name = "lblPersonID";
            this.lblPersonID.Size = new System.Drawing.Size(67, 15);
            this.lblPersonID.TabIndex = 1;
            this.lblPersonID.Text = "Person ID :";
            // 
            // lblPersonInfoTitle
            // 
            this.lblPersonInfoTitle.AutoSize = true;
            this.lblPersonInfoTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPersonInfoTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPersonInfoTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblPersonInfoTitle.Location = new System.Drawing.Point(15, 10);
            this.lblPersonInfoTitle.Name = "lblPersonInfoTitle";
            this.lblPersonInfoTitle.Size = new System.Drawing.Size(146, 20);
            this.lblPersonInfoTitle.TabIndex = 0;
            this.lblPersonInfoTitle.Text = "Person Information";
            // 
            // pnlLoginInfo
            // 
            this.pnlLoginInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlLoginInfo.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.pnlLoginInfo.BorderRadius = 8;
            this.pnlLoginInfo.BorderThickness = 1;
            this.pnlLoginInfo.Controls.Add(this.lblIsActiveValue);
            this.pnlLoginInfo.Controls.Add(this.lblIsActive);
            this.pnlLoginInfo.Controls.Add(this.lblUsernameValue);
            this.pnlLoginInfo.Controls.Add(this.lblUsername);
            this.pnlLoginInfo.Controls.Add(this.lblUserIDValue);
            this.pnlLoginInfo.Controls.Add(this.lblUserID);
            this.pnlLoginInfo.Controls.Add(this.lblLoginInfoTitle);
            this.pnlLoginInfo.Location = new System.Drawing.Point(20, 305);
            this.pnlLoginInfo.Name = "pnlLoginInfo";
            this.pnlLoginInfo.Size = new System.Drawing.Size(710, 80);
            this.pnlLoginInfo.TabIndex = 2;
            // 
            // lblIsActiveValue
            // 
            this.lblIsActiveValue.AutoSize = true;
            this.lblIsActiveValue.BackColor = System.Drawing.Color.Transparent;
            this.lblIsActiveValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIsActiveValue.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblIsActiveValue.Location = new System.Drawing.Point(420, 45);
            this.lblIsActiveValue.Name = "lblIsActiveValue";
            this.lblIsActiveValue.Size = new System.Drawing.Size(25, 15);
            this.lblIsActiveValue.TabIndex = 6;
            this.lblIsActiveValue.Text = "Yes";
            // 
            // lblIsActive
            // 
            this.lblIsActive.AutoSize = true;
            this.lblIsActive.BackColor = System.Drawing.Color.Transparent;
            this.lblIsActive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIsActive.ForeColor = System.Drawing.Color.Gray;
            this.lblIsActive.Location = new System.Drawing.Point(350, 45);
            this.lblIsActive.Name = "lblIsActive";
            this.lblIsActive.Size = new System.Drawing.Size(61, 15);
            this.lblIsActive.TabIndex = 5;
            this.lblIsActive.Text = "Is Active :";
            // 
            // lblUsernameValue
            // 
            this.lblUsernameValue.AutoSize = true;
            this.lblUsernameValue.BackColor = System.Drawing.Color.Transparent;
            this.lblUsernameValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUsernameValue.ForeColor = System.Drawing.Color.White;
            this.lblUsernameValue.Location = new System.Drawing.Point(225, 45);
            this.lblUsernameValue.Name = "lblUsernameValue";
            this.lblUsernameValue.Size = new System.Drawing.Size(58, 15);
            this.lblUsernameValue.TabIndex = 4;
            this.lblUsernameValue.Text = "Msaqer77";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.BackColor = System.Drawing.Color.Transparent;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.Gray;
            this.lblUsername.Location = new System.Drawing.Point(150, 45);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(67, 15);
            this.lblUsername.TabIndex = 3;
            this.lblUsername.Text = "Username:";
            // 
            // lblUserIDValue
            // 
            this.lblUserIDValue.AutoSize = true;
            this.lblUserIDValue.BackColor = System.Drawing.Color.Transparent;
            this.lblUserIDValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUserIDValue.ForeColor = System.Drawing.Color.White;
            this.lblUserIDValue.Location = new System.Drawing.Point(80, 45);
            this.lblUserIDValue.Name = "lblUserIDValue";
            this.lblUserIDValue.Size = new System.Drawing.Size(13, 15);
            this.lblUserIDValue.TabIndex = 2;
            this.lblUserIDValue.Text = "1";
            // 
            // lblUserID
            // 
            this.lblUserID.AutoSize = true;
            this.lblUserID.BackColor = System.Drawing.Color.Transparent;
            this.lblUserID.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUserID.ForeColor = System.Drawing.Color.Gray;
            this.lblUserID.Location = new System.Drawing.Point(15, 45);
            this.lblUserID.Name = "lblUserID";
            this.lblUserID.Size = new System.Drawing.Size(55, 15);
            this.lblUserID.TabIndex = 1;
            this.lblUserID.Text = "User ID :";
            // 
            // lblLoginInfoTitle
            // 
            this.lblLoginInfoTitle.AutoSize = true;
            this.lblLoginInfoTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblLoginInfoTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLoginInfoTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblLoginInfoTitle.Location = new System.Drawing.Point(15, 10);
            this.lblLoginInfoTitle.Name = "lblLoginInfoTitle";
            this.lblLoginInfoTitle.Size = new System.Drawing.Size(137, 20);
            this.lblLoginInfoTitle.TabIndex = 0;
            this.lblLoginInfoTitle.Text = "Login Information";
            // 
            // pnlChangePassword
            // 
            this.pnlChangePassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlChangePassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.pnlChangePassword.BorderRadius = 8;
            this.pnlChangePassword.BorderThickness = 1;
            this.pnlChangePassword.Controls.Add(this.txtConfirmPassword);
            this.pnlChangePassword.Controls.Add(this.lblConfirmPassword);
            this.pnlChangePassword.Controls.Add(this.txtNewPassword);
            this.pnlChangePassword.Controls.Add(this.lblNewPassword);
            this.pnlChangePassword.Controls.Add(this.txtCurrentPassword);
            this.pnlChangePassword.Controls.Add(this.lblCurrentPassword);
            this.pnlChangePassword.Controls.Add(this.lblChangePasswordTitle);
            this.pnlChangePassword.Location = new System.Drawing.Point(20, 400);
            this.pnlChangePassword.Name = "pnlChangePassword";
            this.pnlChangePassword.Size = new System.Drawing.Size(710, 140);
            this.pnlChangePassword.TabIndex = 3;
            // 
            // txtConfirmPassword
            // 
            this.txtConfirmPassword.BackColor = System.Drawing.Color.Transparent;
            this.txtConfirmPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.txtConfirmPassword.BorderRadius = 4;
            this.txtConfirmPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtConfirmPassword.DefaultText = "";
            this.txtConfirmPassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(50)))));
            this.txtConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtConfirmPassword.ForeColor = System.Drawing.Color.White;
            this.txtConfirmPassword.Location = new System.Drawing.Point(140, 108);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.PasswordChar = '●';
            this.txtConfirmPassword.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtConfirmPassword.PlaceholderText = "Confirm New Password";
            this.txtConfirmPassword.SelectedText = "";
            this.txtConfirmPassword.Size = new System.Drawing.Size(200, 28);
            this.txtConfirmPassword.TabIndex = 6;
            // 
            // lblConfirmPassword
            // 
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.Gray;
            this.lblConfirmPassword.Location = new System.Drawing.Point(15, 111);
            this.lblConfirmPassword.Name = "lblConfirmPassword";
            this.lblConfirmPassword.Size = new System.Drawing.Size(110, 15);
            this.lblConfirmPassword.TabIndex = 5;
            this.lblConfirmPassword.Text = "Confirm Password:";
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.BackColor = System.Drawing.Color.Transparent;
            this.txtNewPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.txtNewPassword.BorderRadius = 4;
            this.txtNewPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNewPassword.DefaultText = "";
            this.txtNewPassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(50)))));
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNewPassword.ForeColor = System.Drawing.Color.White;
            this.txtNewPassword.Location = new System.Drawing.Point(140, 75);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PasswordChar = '●';
            this.txtNewPassword.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtNewPassword.PlaceholderText = "Enter New Password";
            this.txtNewPassword.SelectedText = "";
            this.txtNewPassword.Size = new System.Drawing.Size(200, 28);
            this.txtNewPassword.TabIndex = 4;
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNewPassword.ForeColor = System.Drawing.Color.Gray;
            this.lblNewPassword.Location = new System.Drawing.Point(15, 78);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(91, 15);
            this.lblNewPassword.TabIndex = 3;
            this.lblNewPassword.Text = "New Password:";
            // 
            // txtCurrentPassword
            // 
            this.txtCurrentPassword.BackColor = System.Drawing.Color.Transparent;
            this.txtCurrentPassword.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.txtCurrentPassword.BorderRadius = 4;
            this.txtCurrentPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCurrentPassword.DefaultText = "";
            this.txtCurrentPassword.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(30)))), ((int)(((byte)(50)))));
            this.txtCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCurrentPassword.ForeColor = System.Drawing.Color.White;
            this.txtCurrentPassword.Location = new System.Drawing.Point(140, 42);
            this.txtCurrentPassword.Name = "txtCurrentPassword";
            this.txtCurrentPassword.PasswordChar = '●';
            this.txtCurrentPassword.PlaceholderForeColor = System.Drawing.Color.Gray;
            this.txtCurrentPassword.PlaceholderText = "Enter Current Password";
            this.txtCurrentPassword.SelectedText = "";
            this.txtCurrentPassword.Size = new System.Drawing.Size(200, 28);
            this.txtCurrentPassword.TabIndex = 2;
            // 
            // lblCurrentPassword
            // 
            this.lblCurrentPassword.AutoSize = true;
            this.lblCurrentPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrentPassword.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCurrentPassword.ForeColor = System.Drawing.Color.Gray;
            this.lblCurrentPassword.Location = new System.Drawing.Point(15, 45);
            this.lblCurrentPassword.Name = "lblCurrentPassword";
            this.lblCurrentPassword.Size = new System.Drawing.Size(108, 15);
            this.lblCurrentPassword.TabIndex = 1;
            this.lblCurrentPassword.Text = "Current Password:";
            // 
            // lblChangePasswordTitle
            // 
            this.lblChangePasswordTitle.AutoSize = true;
            this.lblChangePasswordTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblChangePasswordTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblChangePasswordTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(218)))));
            this.lblChangePasswordTitle.Location = new System.Drawing.Point(15, 10);
            this.lblChangePasswordTitle.Name = "lblChangePasswordTitle";
            this.lblChangePasswordTitle.Size = new System.Drawing.Size(132, 20);
            this.lblChangePasswordTitle.TabIndex = 0;
            this.lblChangePasswordTitle.Text = "Change Password";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BorderRadius = 5;
            this.btnClose.FillColor = System.Drawing.Color.Red;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.HoverState.FillColor = System.Drawing.Color.DarkRed;
            this.btnClose.Location = new System.Drawing.Point(520, 555);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 35);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BorderRadius = 5;
            this.btnSave.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(100)))));
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(80)))));
            this.btnSave.Location = new System.Drawing.Point(630, 555);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 35);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Save";
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // frmChangePassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.ClientSize = new System.Drawing.Size(750, 610);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pnlChangePassword);
            this.Controls.Add(this.pnlLoginInfo);
            this.Controls.Add(this.pnlPersonInfo);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmChangePassword";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Change Password";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlPersonInfo.ResumeLayout(false);
            this.pnlPersonInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfilePhoto)).EndInit();
            this.pnlLoginInfo.ResumeLayout(false);
            this.pnlLoginInfo.PerformLayout();
            this.pnlChangePassword.ResumeLayout(false);
            this.pnlChangePassword.PerformLayout();
            this.ResumeLayout(false);

        }

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlPersonInfo;
        private System.Windows.Forms.PictureBox picProfilePhoto;
        private System.Windows.Forms.Label lblAddressValue;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Label lblCountryValue;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.Label lblEmailValue;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPhoneValue;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblGenderValue;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblDateOfBirthValue;
        private System.Windows.Forms.Label lblDateOfBirth;
        private System.Windows.Forms.Label lblNationalNoValue;
        private System.Windows.Forms.Label lblNationalNo;
        private System.Windows.Forms.Label lblNameValue;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPersonIDValue;
        private System.Windows.Forms.Label lblPersonID;
        private System.Windows.Forms.Label lblPersonInfoTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlLoginInfo;
        private System.Windows.Forms.Label lblIsActiveValue;
        private System.Windows.Forms.Label lblIsActive;
        private System.Windows.Forms.Label lblUsernameValue;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblUserIDValue;
        private System.Windows.Forms.Label lblUserID;
        private System.Windows.Forms.Label lblLoginInfoTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlChangePassword;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtNewPassword;
        private System.Windows.Forms.Label lblNewPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtCurrentPassword;
        private System.Windows.Forms.Label lblCurrentPassword;
        private System.Windows.Forms.Label lblChangePasswordTitle;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private Guna.UI2.WinForms.Guna2Button btnSave;
    }
}