using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmChangePassword : Form
    {
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color labelColor = Color.Gray;
        private readonly Color inputBg = Color.FromArgb(20, 30, 50);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color linkColor = Color.FromArgb(100, 200, 255);
        private readonly Color errorColor = Color.FromArgb(255, 80, 80);

        public frmChangePassword()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;

            CustomizeUI();
            LoadUserInfo();
        }

        private void CustomizeUI()
        {
            lblFormTitle.BackColor = Color.Transparent;
            lblFormTitle.ForeColor = accentColor;
            lblFormTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            lblPersonInfoTitle.ForeColor = accentColor;
            lblPersonInfoTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            lblLoginInfoTitle.ForeColor = accentColor;
            lblLoginInfoTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            lblChangePasswordTitle.ForeColor = accentColor;
            lblChangePasswordTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            StyleLabel(lblPersonID, "Person ID :");
            StyleLabel(lblName, "Name:");
            StyleLabel(lblNationalNo, "National No:");
            StyleLabel(lblDateOfBirth, "Date Of Birth:");
            StyleLabel(lblGender, "Gender:");
            StyleLabel(lblPhone, "Phone:");
            StyleLabel(lblEmail, "Email:");
            StyleLabel(lblCountry, "Country:");
            StyleLabel(lblAddress, "Address:");
            StyleLabel(lblUserID, "User ID :");
            StyleLabel(lblUsername, "Username:");
            StyleLabel(lblIsActive, "Is Active :");

            StyleValue(lblPersonIDValue);
            StyleValue(lblNationalNoValue);
            StyleValue(lblDateOfBirthValue);
            StyleValue(lblGenderValue);
            StyleValue(lblPhoneValue);
            StyleValue(lblEmailValue);
            StyleValue(lblCountryValue);
            StyleValue(lblAddressValue);
            StyleValue(lblUserIDValue);
            StyleValue(lblUsernameValue);
            StyleValue(lblIsActiveValue);

            lblNameValue.ForeColor = Color.FromArgb(220, 50, 50);
            lblNameValue.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            StyleLabel(lblCurrentPassword, "Current Password:");
            StyleLabel(lblNewPassword, "New Password:");
            StyleLabel(lblConfirmPassword, "Confirm Password:");

            StylePasswordTextBox(txtCurrentPassword, "Enter Current Password");
            StylePasswordTextBox(txtNewPassword, "Enter New Password");
            StylePasswordTextBox(txtConfirmPassword, "Confirm New Password");

            btnClose.FillColor = Color.Red;
            btnClose.ForeColor = Color.White;
            btnClose.Text = "Close";
            btnClose.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClose.BorderRadius = 5;
            btnClose.HoverState.FillColor = Color.DarkRed;

            btnSave.FillColor = Color.FromArgb(0, 150, 100);
            btnSave.ForeColor = Color.White;
            btnSave.Text = "Save";
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.BorderRadius = 5;
            btnSave.HoverState.FillColor = Color.FromArgb(0, 120, 80);

            picProfilePhoto.BorderStyle = BorderStyle.FixedSingle;
            picProfilePhoto.BackColor = panelColor;
        }

        private void StyleLabel(Label lbl, string text)
        {
            lbl.Text = text;
            lbl.ForeColor = labelColor;
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lbl.BackColor = Color.Transparent;
        }

        private void StyleValue(Label lbl)
        {
            lbl.ForeColor = Color.White;
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lbl.BackColor = Color.Transparent;
        }

        private void StylePasswordTextBox(Guna.UI2.WinForms.Guna2TextBox txt, string placeholder)
        {
            txt.FillColor = inputBg;
            txt.ForeColor = Color.White;
            txt.BorderColor = borderColor;
            txt.FocusedState.BorderColor = accentColor;
            txt.PlaceholderText = placeholder;
            txt.PlaceholderForeColor = Color.Gray;
            txt.Font = new Font("Segoe UI", 9F);
            txt.BorderRadius = 4;
            txt.PasswordChar = '●';
        }

        // ========== LOAD USER INFO FROM GLOBAL USER ==========
        private void LoadUserInfo()
        {
            if (!clsGlobalUser.IsLoggedIn)
            {
                MessageBox.Show("No user is currently logged in.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            clsGlobalUser user = clsGlobalUser.CurrentUser;

            // Person Information
            lblPersonIDValue.Text = user.PersonID.ToString();
            lblNameValue.Text = user.FullName;
            lblNationalNoValue.Text = user.NationalNo;
            lblDateOfBirthValue.Text = user.DateOfBirth.ToString("MM/dd/yyyy");
            lblGenderValue.Text = user.GenderText;
            lblPhoneValue.Text = user.Phone;
            lblEmailValue.Text = user.Email;
            lblCountryValue.Text = user.Nationality;
            lblAddressValue.Text = user.Address;

            // Login Information
            lblUserIDValue.Text = user.UserID.ToString();
            lblUsernameValue.Text = user.UserName;

            if (user.IsActive)
            {
                lblIsActiveValue.Text = "Yes";
                lblIsActiveValue.ForeColor = Color.LimeGreen;
            }
            else
            {
                lblIsActiveValue.Text = "No";
                lblIsActiveValue.ForeColor = Color.Red;
            }

            // Load profile photo
            LoadProfilePhoto(user.ImagePath, user.Gendor);
        }

        private void LoadProfilePhoto(string imagePath, byte gendor)
        {
            picProfilePhoto.Image = null;

            if (!string.IsNullOrWhiteSpace(imagePath))
            {
                string fullPath = imagePath;
                if (!Path.IsPathRooted(imagePath))
                {
                    string appPath = Application.StartupPath;
                    fullPath = Path.Combine(appPath, imagePath);
                    if (!File.Exists(fullPath))
                    {
                        fullPath = Path.Combine(appPath, "Images", imagePath);
                    }
                }

                if (File.Exists(fullPath))
                {
                    try
                    {
                        using (FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                        {
                            picProfilePhoto.Image = Image.FromStream(fs);
                        }
                        return;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine("Profile Photo Load Error: " + ex.Message);
                    }
                }
            }

            picProfilePhoto.Image = CreatePlaceholderImage(120, 120, gendor);
        }

        private Bitmap CreatePlaceholderImage(int width, int height, byte gendor)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(panelColor);

                Color bgColor = (gendor == 1) ? Color.FromArgb(120, 60, 80) : Color.FromArgb(60, 80, 120);
                using (SolidBrush bgBrush = new SolidBrush(bgColor))
                {
                    g.FillEllipse(bgBrush, 2, 2, width - 5, height - 5);
                }

                using (SolidBrush headBrush = new SolidBrush(Color.FromArgb(200, 180, 150)))
                {
                    g.FillEllipse(headBrush, width / 2 - 15, height / 2 - 20, 30, 30);
                }

                using (SolidBrush bodyBrush = new SolidBrush(Color.FromArgb(80, 120, 180)))
                {
                    g.FillEllipse(bodyBrush, width / 2 - 20, height / 2 + 5, 40, 25);
                }
            }
            return bmp;
        }

        private void BtnClose_Click(object sender, EventArgs e) => this.Close();

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string currentPassword = txtCurrentPassword.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            // Validation
            if (string.IsNullOrWhiteSpace(currentPassword) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Please fill all password fields!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("New Password and Confirm Password do not match!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtConfirmPassword.BorderColor = errorColor;
                txtConfirmPassword.FocusedState.BorderColor = errorColor;
                return;
            }

            if (newPassword.Length < 3)
            {
                MessageBox.Show("New password must be at least 3 characters long.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!clsGlobalUser.IsLoggedIn)
            {
                MessageBox.Show("No user is currently logged in.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int userID = clsGlobalUser.CurrentUser.UserID;

            // Change password in database
            bool success = clsUser.ChangePassword(userID, currentPassword, newPassword);

            if (success)
            {
                // Update the global user object with the new password
                clsGlobalUser.CurrentUser.Password = newPassword;

                MessageBox.Show("Password changed successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear password fields
                txtCurrentPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmPassword.Clear();
                txtCurrentPassword.Focus();
            }
            else
            {
                MessageBox.Show("Current password is incorrect. Please try again.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtCurrentPassword.BorderColor = errorColor;
                txtCurrentPassword.FocusedState.BorderColor = errorColor;
                txtCurrentPassword.Focus();
            }
        }

        private void LlblEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Edit Person Info - Coming Soon!", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool isDragging = false;
        private Point dragCursorPoint, dragFormPoint;

        private void PnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            isDragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private void PnlHeader_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(dif));
            }
        }

        private void PnlHeader_MouseUp(object sender, MouseEventArgs e) { isDragging = false; }
    }
}