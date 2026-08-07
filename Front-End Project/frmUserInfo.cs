using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmUserInfo : Form
    {
        // Dark Theme Colors
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color labelColor = Color.Gray;
        private readonly Color valueColor = Color.White;
        private readonly Color sectionBorder = Color.FromArgb(51, 65, 85);
        private readonly Color linkColor = Color.FromArgb(100, 200, 255);

        public frmUserInfo()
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
            // Form title
            lblFormTitle.BackColor = Color.Transparent;
            lblFormTitle.ForeColor = accentColor;
            lblFormTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            // Section titles
            lblPersonInfoTitle.ForeColor = accentColor;
            lblPersonInfoTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            lblLoginInfoTitle.ForeColor = accentColor;
            lblLoginInfoTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            // Labels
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

            // Values
            StyleValue(lblPersonIDValue);
            StyleValue(lblNameValue);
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

            // Name value special (red color like screenshot)
            lblNameValue.ForeColor = Color.FromArgb(220, 50, 50);
            lblNameValue.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Close button
            btnClose.FillColor = Color.Red;
            btnClose.ForeColor = Color.White;
            btnClose.Text = "Close";
            btnClose.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClose.BorderRadius = 5;
            btnClose.HoverState.FillColor = Color.DarkRed;
            btnClose.TextAlign = HorizontalAlignment.Center;

            // Photo placeholder styling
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
            lbl.ForeColor = valueColor;
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lbl.BackColor = Color.Transparent;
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

            // Show default avatar if no image or load failed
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

        // ========== EVENT HANDLERS ==========
        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void llblEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        // Dragging for borderless form
        private bool isDragging = false;
        private Point dragCursorPoint, dragFormPoint;

        private void pnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            isDragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private void pnlHeader_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(dif));
            }
        }

        private void pnlHeader_MouseUp(object sender, MouseEventArgs e) { isDragging = false; }
    }
}