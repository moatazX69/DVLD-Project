using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmShowInternationalLicense : Form
    {
        // Dark Theme Colors
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color labelGray = Color.FromArgb(148, 163, 184);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color titleRed = Color.FromArgb(180, 40, 40);

        // Data loaded from database
        private clsInternationalLicense _internationalLicense;
        private clsDriver _driver;
        private clsPeople _person;
        private clsLicense _localLicense;
        private clsApplications _application;

        public frmShowInternationalLicense(int internationalLicenseID)
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;
            this.Size = new Size(900, 650);

            // Load all data from database
            if (!LoadDataFromDatabase(internationalLicenseID))
            {
                MessageBox.Show("Failed to load international license data.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            InitializeCustomComponents();
        }

        // ========== LOAD ALL DATA FROM DATABASE ==========
        private bool LoadDataFromDatabase(int internationalLicenseID)
        {
            // 1. Get International License
            _internationalLicense = clsInternationalLicense.FindByID(internationalLicenseID);
            if (_internationalLicense == null) return false;

            // 2. Get Local License
            _localLicense = clsLicense.FindByID(_internationalLicense.IssuedUsingLocalLicenseID);
            if (_localLicense == null) return false;

            // 3. Get Driver
            _driver = clsDriver.FindByID(_internationalLicense.DriverID);
            if (_driver == null) return false;

            // 4. Get Person
            _person = clsPeople.FindPersonByID(_driver.PersonID);
            if (_person == null) return false;

            // 5. Get Application
            _application = clsApplications.FindByID(_internationalLicense.ApplicationID);
            if (_application == null) return false;

            return true;
        }

        private void InitializeCustomComponents()
        {
            // ========== CLOSE BUTTON (top right) ==========
            Button btnCloseTop = new Button
            {
                Text = "✕",
                Size = new Size(35, 30),
                Location = new Point(850, 8),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCloseTop.FlatAppearance.BorderSize = 0;
            btnCloseTop.Click += (s, e) => this.Close();
            this.Controls.Add(btnCloseTop);

            // ========== LICENSE ICON ==========
            PictureBox picLicense = new PictureBox
            {
                Size = new Size(80, 60),
                Location = new Point(410, 15),
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.CenterImage
            };
            Bitmap licenseBmp = new Bitmap(80, 60);
            using (Graphics g = Graphics.FromImage(licenseBmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (Pen pen = new Pen(accentColor, 2f))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(40, 60, 80)))
                {
                    g.FillRectangle(brush, 5, 5, 70, 45);
                    g.DrawRectangle(pen, 5, 5, 70, 45);
                    g.DrawEllipse(pen, 12, 12, 18, 18);
                    g.DrawLine(pen, 35, 15, 65, 15);
                    g.DrawLine(pen, 35, 25, 60, 25);
                    g.DrawRectangle(pen, 12, 32, 10, 10);
                    g.DrawRectangle(pen, 26, 32, 10, 10);
                }
            }
            picLicense.Image = licenseBmp;
            this.Controls.Add(picLicense);

            // ========== MAIN TITLE ==========
            Label lblMainTitle = new Label
            {
                Text = "Driver International License Info",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = titleRed,
                Location = new Point(0, 80),
                Size = new Size(900, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblMainTitle);

            // ========== GROUP: Driver International License Info ==========
            GroupBox gbLicenseInfo = new GroupBox
            {
                Text = "Driver International License Info",
                Location = new Point(25, 130),
                Size = new Size(850, 420),
                ForeColor = accentColor,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = darkBg
            };

            // Format dates as dd/MM/yyyy
            string issueDate = _internationalLicense.IssueDate.ToString("dd/MM/yyyy");
            string expDate = _internationalLicense.ExpirationDate.ToString("dd/MM/yyyy");
            string dob = _person.DateOfBirth.ToString("dd/MM/yyyy");

            // --- Left Column ---
            gbLicenseInfo.Controls.Add(CreateLabel("Name:", 20, 30, labelGray));
            Label lblNameVal = CreateValueLabel(_person.FullName, 130, 30, 300);
            lblNameVal.ForeColor = titleRed;
            gbLicenseInfo.Controls.Add(lblNameVal);

            gbLicenseInfo.Controls.Add(CreateLabel("Int.License ID:", 20, 60, labelGray));
            gbLicenseInfo.Controls.Add(CreateValueLabel(_internationalLicense.InternationalLicenseID.ToString(), 130, 60));

            gbLicenseInfo.Controls.Add(CreateLabel("License ID:", 20, 90, labelGray));
            gbLicenseInfo.Controls.Add(CreateValueLabel(_localLicense.LicenseID.ToString(), 130, 90));

            gbLicenseInfo.Controls.Add(CreateLabel("National No:", 20, 120, labelGray));
            gbLicenseInfo.Controls.Add(CreateValueLabel(_person.NationalNo, 130, 120));

            gbLicenseInfo.Controls.Add(CreateLabel("Gender:", 20, 150, labelGray));
            gbLicenseInfo.Controls.Add(CreateValueLabel(_person.GenderText, 130, 150));

            gbLicenseInfo.Controls.Add(CreateLabel("Issue Date:", 20, 180, labelGray));
            gbLicenseInfo.Controls.Add(CreateValueLabel(issueDate, 130, 180));

            // --- Right Column ---
            gbLicenseInfo.Controls.Add(CreateLabel("Application ID:", 400, 60, labelGray));
            gbLicenseInfo.Controls.Add(CreateValueLabel(_application.ApplicationID.ToString(), 520, 60));

            gbLicenseInfo.Controls.Add(CreateLabel("Is Active?:", 400, 90, labelGray));
            gbLicenseInfo.Controls.Add(CreateValueLabel(_internationalLicense.IsActive ? "Yes" : "No", 520, 90));

            gbLicenseInfo.Controls.Add(CreateLabel("Date Of Birth:", 400, 120, labelGray));
            gbLicenseInfo.Controls.Add(CreateValueLabel(dob, 520, 120));

            gbLicenseInfo.Controls.Add(CreateLabel("Driver ID:", 400, 150, labelGray));
            gbLicenseInfo.Controls.Add(CreateValueLabel(_driver.DriverID.ToString(), 520, 150));

            gbLicenseInfo.Controls.Add(CreateLabel("Expiration Date:", 400, 180, labelGray));
            gbLicenseInfo.Controls.Add(CreateValueLabel(expDate, 520, 180));

            // --- Photo (right side) ---
            PictureBox picPerson = new PictureBox
            {
                Size = new Size(150, 180),
                Location = new Point(660, 30),
                BackColor = panelColor,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            LoadPersonPhoto(picPerson);
            gbLicenseInfo.Controls.Add(picPerson);

            this.Controls.Add(gbLicenseInfo);

            // ========== CLOSE BUTTON ==========
            Button btnClose = new Button
            {
                Text = "Close",
                Size = new Size(120, 42),
                Location = new Point(390, 565),
                FlatStyle = FlatStyle.Flat,
                ForeColor = textColor,
                BackColor = panelColor,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderColor = borderColor;
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }

        // ========== LOAD PERSON PHOTO FROM DATABASE ==========
        private void LoadPersonPhoto(PictureBox picPerson)
        {
            if (_person == null || string.IsNullOrWhiteSpace(_person.ImagePath))
            {
                // Draw default avatar
                Bitmap defaultBmp = new Bitmap(150, 180);
                using (Graphics g = Graphics.FromImage(defaultBmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(panelColor);
                    using (Pen pen = new Pen(accentColor, 2f))
                    {
                        g.DrawEllipse(pen, 55, 30, 40, 40);
                        g.DrawArc(pen, 50, 80, 50, 40, 0, 180);
                    }
                }
                picPerson.Image = defaultBmp;
                return;
            }

            if (File.Exists(_person.ImagePath))
            {
                try
                {
                    picPerson.Image = Image.FromFile(_person.ImagePath);
                }
                catch
                {
                    picPerson.Image = null;
                }
            }
        }

        private Label CreateLabel(string text, int x, int y, Color color)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                ForeColor = color,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        private Label CreateValueLabel(string text, int x, int y, int maxWidth = 250)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                ForeColor = textColor,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = true,
                BackColor = Color.Transparent,
                MaximumSize = new Size(maxWidth, 0)
            };
        }
    }
}