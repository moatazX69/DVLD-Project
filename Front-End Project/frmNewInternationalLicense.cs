using System;
using System.Drawing;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmNewInternationalLicense : Form
    {
        // Dark Theme Colors
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color labelGray = Color.FromArgb(148, 163, 184);
        private readonly Color inputBg = Color.FromArgb(20, 30, 50);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color errorColor = Color.FromArgb(255, 80, 80);
        private readonly Color titleRed = Color.FromArgb(180, 40, 40);
        private readonly Color unknownColor = Color.FromArgb(100, 255, 218);
        private readonly Color disabledBtnBg = Color.FromArgb(51, 65, 85);

        // Current data from database
        private clsLicense _currentLocalLicense = null;
        private clsDriver _currentDriver = null;
        private clsPeople _currentPerson = null;
        private clsApplications _currentLocalApplication = null;

        // Application Type for International License
        private const int INTERNATIONAL_LICENSE_APP_TYPE_ID = 6;

        // Flags
        private bool _isLicenseFound = false;
        private bool _isIssued = false;

        public frmNewInternationalLicense()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;
            this.Size = new Size(900, 720);

            InitializeCustomComponents();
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
                BackColor = errorColor,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCloseTop.FlatAppearance.BorderSize = 0;
            btnCloseTop.Click += (s, e) => this.Close();
            this.Controls.Add(btnCloseTop);

            // ========== MAIN TITLE ==========
            Label lblMainTitle = new Label
            {
                Text = "International License Application",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = titleRed,
                Location = new Point(0, 15),
                Size = new Size(900, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblMainTitle);

            // ========== FILTER SECTION ==========
            GroupBox gbFilter = new GroupBox
            {
                Text = "Filter",
                Location = new Point(25, 65),
                Size = new Size(850, 70),
                ForeColor = accentColor,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = darkBg
            };

            gbFilter.Controls.Add(CreateLabel("License ID:", 20, 28, labelGray));

            TextBox txtLicenseID = new TextBox
            {
                Name = "txtLicenseID",
                Location = new Point(100, 25),
                Size = new Size(250, 28),
                BackColor = inputBg,
                ForeColor = textColor,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
            txtLicenseID.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };
            gbFilter.Controls.Add(txtLicenseID);

            Button btnSearch = new Button
            {
                Text = "🔍",
                Size = new Size(40, 28),
                Location = new Point(360, 25),
                FlatStyle = FlatStyle.Flat,
                ForeColor = textColor,
                BackColor = panelColor,
                Font = new Font("Segoe UI", 10),
                Cursor = Cursors.Hand
            };
            btnSearch.FlatAppearance.BorderColor = borderColor;
            btnSearch.Click += (s, e) => SearchLicense(txtLicenseID.Text.Trim());
            gbFilter.Controls.Add(btnSearch);

            this.Controls.Add(gbFilter);

            // ========== DRIVER LICENSE INFO GROUP ==========
            GroupBox gbLicenseInfo = new GroupBox
            {
                Text = "Driver License Info",
                Location = new Point(25, 145),
                Size = new Size(850, 280),
                ForeColor = accentColor,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = darkBg
            };

            // Left Column
            gbLicenseInfo.Controls.Add(CreateLabel("Class:", 20, 25, labelGray));
            Label lblClassVal = CreateValueLabel("[???]", 120, 25, 300, "lblClassVal");
            gbLicenseInfo.Controls.Add(lblClassVal);

            gbLicenseInfo.Controls.Add(CreateLabel("Name:", 20, 55, labelGray));
            Label lblNameVal = CreateValueLabel("[???]", 120, 55, 300, "lblNameVal");
            lblNameVal.ForeColor = titleRed;
            gbLicenseInfo.Controls.Add(lblNameVal);

            gbLicenseInfo.Controls.Add(CreateLabel("License ID:", 20, 85, labelGray));
            Label lblLicenseIDVal = CreateValueLabel("[???]", 120, 85, 150, "lblLicenseIDVal");
            gbLicenseInfo.Controls.Add(lblLicenseIDVal);

            gbLicenseInfo.Controls.Add(CreateLabel("National No:", 20, 115, labelGray));
            Label lblNationalNoVal = CreateValueLabel("[???]", 120, 115, 150, "lblNationalNoVal");
            gbLicenseInfo.Controls.Add(lblNationalNoVal);

            gbLicenseInfo.Controls.Add(CreateLabel("Gender:", 20, 145, labelGray));
            Label lblGenderVal = CreateValueLabel("[???]", 120, 145, 150, "lblGenderVal");
            gbLicenseInfo.Controls.Add(lblGenderVal);

            gbLicenseInfo.Controls.Add(CreateLabel("Issue Date:", 20, 175, labelGray));
            Label lblIssueDateVal = CreateValueLabel("[???]", 120, 175, 150, "lblIssueDateVal");
            gbLicenseInfo.Controls.Add(lblIssueDateVal);

            gbLicenseInfo.Controls.Add(CreateLabel("Issue Reason:", 20, 205, labelGray));
            Label lblIssueReasonVal = CreateValueLabel("[???]", 120, 205, 150, "lblIssueReasonVal");
            gbLicenseInfo.Controls.Add(lblIssueReasonVal);

            gbLicenseInfo.Controls.Add(CreateLabel("Notes:", 20, 235, labelGray));
            Label lblNotesVal = CreateValueLabel("[???]", 120, 235, 300, "lblNotesVal");
            gbLicenseInfo.Controls.Add(lblNotesVal);

            // Right Column
            gbLicenseInfo.Controls.Add(CreateLabel("Is Active?:", 400, 85, labelGray));
            Label lblIsActiveVal = CreateValueLabel("[???]", 500, 85, 100, "lblIsActiveVal");
            gbLicenseInfo.Controls.Add(lblIsActiveVal);

            gbLicenseInfo.Controls.Add(CreateLabel("Date Of Birth:", 400, 115, labelGray));
            Label lblDOBVal = CreateValueLabel("[???]", 500, 115, 150, "lblDOBVal");
            gbLicenseInfo.Controls.Add(lblDOBVal);

            gbLicenseInfo.Controls.Add(CreateLabel("Driver ID:", 400, 145, labelGray));
            Label lblDriverIDVal = CreateValueLabel("[???]", 500, 145, 100, "lblDriverIDVal");
            gbLicenseInfo.Controls.Add(lblDriverIDVal);

            gbLicenseInfo.Controls.Add(CreateLabel("Expiration Date:", 400, 175, labelGray));
            Label lblExpirationDateVal = CreateValueLabel("[???]", 500, 175, 150, "lblExpirationDateVal");
            gbLicenseInfo.Controls.Add(lblExpirationDateVal);

            gbLicenseInfo.Controls.Add(CreateLabel("Is Detained?:", 400, 205, labelGray));
            Label lblIsDetainedVal = CreateValueLabel("[???]", 500, 205, 100, "lblIsDetainedVal");
            gbLicenseInfo.Controls.Add(lblIsDetainedVal);

            // Photo
            PictureBox picPerson = new PictureBox
            {
                Name = "picPerson",
                Size = new Size(140, 160),
                Location = new Point(680, 25),
                BackColor = panelColor,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            gbLicenseInfo.Controls.Add(picPerson);

            this.Controls.Add(gbLicenseInfo);

            // ========== APPLICATION INFO GROUP ==========
            GroupBox gbAppInfo = new GroupBox
            {
                Text = "Application Info",
                Location = new Point(25, 435),
                Size = new Size(850, 140),
                ForeColor = accentColor,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = darkBg
            };

            gbAppInfo.Controls.Add(CreateLabel("I.L.Application ID:", 20, 25, labelGray));
            Label lblILAppIDVal = CreateValueLabel("[???]", 150, 25, 100, "lblILAppIDVal");
            gbAppInfo.Controls.Add(lblILAppIDVal);

            gbAppInfo.Controls.Add(CreateLabel("Application Date:", 20, 55, labelGray));
            Label lblAppDateVal = CreateValueLabel("[???]", 150, 55, 150, "lblAppDateVal");
            gbAppInfo.Controls.Add(lblAppDateVal);

            gbAppInfo.Controls.Add(CreateLabel("Issue Date:", 20, 85, labelGray));
            Label lblAppIssueDateVal = CreateValueLabel("[???]", 150, 85, 150, "lblAppIssueDateVal");
            gbAppInfo.Controls.Add(lblAppIssueDateVal);

            gbAppInfo.Controls.Add(CreateLabel("Fees:", 20, 115, labelGray));
            Label lblFeesVal = CreateValueLabel("[???]", 150, 115, 100, "lblFeesVal");
            gbAppInfo.Controls.Add(lblFeesVal);

            // Right Column
            gbAppInfo.Controls.Add(CreateLabel("I.L.License ID:", 400, 25, labelGray));
            Label lblILLicenseIDVal = CreateValueLabel("[???]", 520, 25, 100, "lblILLicenseIDVal");
            gbAppInfo.Controls.Add(lblILLicenseIDVal);

            gbAppInfo.Controls.Add(CreateLabel("Local License ID:", 400, 55, labelGray));
            Label lblLocalLicenseIDVal = CreateValueLabel("[???]", 520, 55, 100, "lblLocalLicenseIDVal");
            gbAppInfo.Controls.Add(lblLocalLicenseIDVal);

            gbAppInfo.Controls.Add(CreateLabel("Expiration Date:", 400, 85, labelGray));
            Label lblAppExpDateVal = CreateValueLabel("[???]", 520, 85, 150, "lblAppExpDateVal");
            gbAppInfo.Controls.Add(lblAppExpDateVal);

            gbAppInfo.Controls.Add(CreateLabel("Created By:", 400, 115, labelGray));
            Label lblCreatedByVal = CreateValueLabel("[???]", 520, 115, 150, "lblCreatedByVal");
            gbAppInfo.Controls.Add(lblCreatedByVal);

            this.Controls.Add(gbAppInfo);

            // ========== LINK LABELS ==========
            LinkLabel llShowLicensesHistory = new LinkLabel
            {
                Name = "llShowLicensesHistory",
                Text = "Show Licenses History",
                Location = new Point(30, 585),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Underline),
                LinkColor = accentColor,
                VisitedLinkColor = accentColor,
                ActiveLinkColor = Color.White,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            llShowLicensesHistory.LinkClicked += (s, e) =>
            {
                if (_currentDriver != null)
                {
                    MessageBox.Show($"License History for Driver ID: {_currentDriver.DriverID}", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            this.Controls.Add(llShowLicensesHistory);

            LinkLabel llShowLicenseInfo = new LinkLabel
            {
                Name = "llShowLicenseInfo",
                Text = "Show License Info",
                Location = new Point(200, 585),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Underline),
                LinkColor = disabledBtnBg,
                VisitedLinkColor = disabledBtnBg,
                ActiveLinkColor = disabledBtnBg,
                BackColor = Color.Transparent,
                Cursor = Cursors.Default,
                Enabled = false
            };
            llShowLicenseInfo.LinkClicked += (s, e) =>
            {
                if (_isIssued && _currentLocalLicense != null)
                {
                    MessageBox.Show($"International License Info\n\nLocal License ID: {_currentLocalLicense.LicenseID}",
                        "License Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            this.Controls.Add(llShowLicenseInfo);

            // ========== BUTTONS ==========
            Button btnClose = new Button
            {
                Text = "❌ Close",
                Size = new Size(120, 42),
                Location = new Point(580, 580),
                FlatStyle = FlatStyle.Flat,
                ForeColor = textColor,
                BackColor = panelColor,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderColor = borderColor;
            btnClose.FlatAppearance.BorderSize = 1;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);

            Button btnIssue = new Button
            {
                Name = "btnIssue",
                Text = "🌍 Issue",
                Size = new Size(120, 42),
                Location = new Point(720, 580),
                FlatStyle = FlatStyle.Flat,
                ForeColor = darkBg,
                BackColor = disabledBtnBg,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Default,
                Enabled = false
            };
            btnIssue.FlatAppearance.BorderColor = borderColor;
            btnIssue.FlatAppearance.BorderSize = 1;
            btnIssue.Click += (s, e) => IssueInternationalLicense();
            this.Controls.Add(btnIssue);
        }

        // ========== SEARCH LICENSE FROM DATABASE ==========
        private void SearchLicense(string licenseIDText)
        {
            if (string.IsNullOrWhiteSpace(licenseIDText))
            {
                MessageBox.Show("Please enter a License ID.", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(licenseIDText, out int licenseID))
            {
                MessageBox.Show("License ID must be a valid number.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ResetAllLabels();
            DisableIssueButton();
            _isLicenseFound = false;

            _currentLocalLicense = clsLicense.FindByID(licenseID);

            if (_currentLocalLicense == null)
            {
                MessageBox.Show($"License ID '{licenseID}' not found in the database.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_currentLocalLicense.IsActive)
            {
                MessageBox.Show("This license is NOT active. Cannot issue an International License for an inactive license.",
                    "License Inactive", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetAllLabels();
                return;
            }

            _currentDriver = clsDriver.FindByID(_currentLocalLicense.DriverID);
            if (_currentDriver == null)
            {
                MessageBox.Show("Driver information not found for this license.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _currentPerson = clsPeople.FindPersonByID(_currentDriver.PersonID);
            if (_currentPerson == null)
            {
                MessageBox.Show("Person information not found for this driver.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _currentLocalApplication = clsApplications.FindByID(_currentLocalLicense.ApplicationID);
            if (_currentLocalApplication == null)
            {
                MessageBox.Show("Application information not found for this license.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (clsInternationalLicense.IsLocalLicenseHasActiveInternational(licenseID))
            {
                MessageBox.Show("This local license already has an active International License.\nYou cannot issue another one until the existing one expires or is deactivated.",
                    "Already Has International License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ResetAllLabels();
                return;
            }

            FillLicenseInfoFromDatabase();
            EnableIssueButton();
            _isLicenseFound = true;
        }

        // ========== FILL ALL LABELS FROM DATABASE ==========
        private void FillLicenseInfoFromDatabase()
        {
            if (_currentLocalLicense == null || _currentPerson == null || _currentDriver == null)
                return;

            DateTime today = DateTime.Now;
            DateTime expirationDate = today.AddYears(1);
            decimal fees = clsInternationalLicense.GetInternationalLicenseFees();

            // --- Driver License Info ---
            SetValueLabel("lblClassVal", _currentLocalLicense.ClassName);
            SetValueLabel("lblNameVal", _currentPerson.FullName);
            SetValueLabel("lblLicenseIDVal", _currentLocalLicense.LicenseID.ToString());
            SetValueLabel("lblNationalNoVal", _currentPerson.NationalNo);
            SetValueLabel("lblGenderVal", _currentPerson.GenderText);
            SetValueLabel("lblIssueDateVal", _currentLocalLicense.IssueDate.ToString("dd/MM/yyyy"));
            SetValueLabel("lblIssueReasonVal", _currentLocalLicense.IssueReasonText);
            SetValueLabel("lblNotesVal", string.IsNullOrWhiteSpace(_currentLocalLicense.Notes) ? "No Notes" : _currentLocalLicense.Notes);
            SetValueLabel("lblIsActiveVal", _currentLocalLicense.IsActive ? "Yes" : "No");
            SetValueLabel("lblDOBVal", _currentPerson.DateOfBirth.ToString("dd/MM/yyyy"));
            SetValueLabel("lblDriverIDVal", _currentLocalLicense.DriverID.ToString());
            SetValueLabel("lblExpirationDateVal", _currentLocalLicense.ExpirationDate.ToString("dd/MM/yyyy"));
            SetValueLabel("lblIsDetainedVal", "No");

            // --- Application Info (before issue) ---
            SetValueLabel("lblLocalLicenseIDVal", _currentLocalLicense.LicenseID.ToString());
            SetValueLabel("lblAppDateVal", today.ToString("dd/MM/yyyy"));
            SetValueLabel("lblAppIssueDateVal", today.ToString("dd/MM/yyyy"));
            SetValueLabel("lblAppExpDateVal", expirationDate.ToString("dd/MM/yyyy"));
            SetValueLabel("lblFeesVal", fees.ToString("F2"));

            string createdBy = clsGlobalUser.CurrentUser != null ? clsGlobalUser.CurrentUser.UserName : "Unknown";
            SetValueLabel("lblCreatedByVal", createdBy);

            LoadPersonPhoto();
        }

        // ========== LOAD PERSON PHOTO ==========
        private void LoadPersonPhoto()
        {
            PictureBox picPerson = FindControl<PictureBox>("picPerson");
            if (picPerson == null || _currentPerson == null)
                return;

            if (!string.IsNullOrWhiteSpace(_currentPerson.ImagePath) && System.IO.File.Exists(_currentPerson.ImagePath))
            {
                try
                {
                    picPerson.Image = Image.FromFile(_currentPerson.ImagePath);
                }
                catch
                {
                    picPerson.Image = null;
                }
            }
            else
            {
                picPerson.Image = null;
            }
        }

        // ========== ISSUE INTERNATIONAL LICENSE ==========
        private void IssueInternationalLicense()
        {
            if (!_isLicenseFound || _currentLocalLicense == null || _currentDriver == null)
                return;

            if (MessageBox.Show(
                "Are you sure you want to issue an International License for this driver?\n\n" +
                $"Driver: {_currentPerson.FullName}\n" +
                $"Local License ID: {_currentLocalLicense.LicenseID}\n" +
                $"Fees: {clsInternationalLicense.GetInternationalLicenseFees():F2}",
                "Confirm Issue", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            decimal fees = clsInternationalLicense.GetInternationalLicenseFees();
            DateTime today = DateTime.Now;
            DateTime expirationDate = today.AddYears(1);

            int currentUserID = clsGlobalUser.CurrentUser != null ? clsGlobalUser.CurrentUser.UserID : 1;

            int newApplicationID = clsApplications.AddNewApplication(
                _currentLocalApplication.ApplicantPersonID,
                today,
                INTERNATIONAL_LICENSE_APP_TYPE_ID,
                1,
                today,
                fees,
                currentUserID
            );

            if (newApplicationID == -1)
            {
                MessageBox.Show("Failed to create the application. Please try again.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsApplications.UpdateApplicationStatus(newApplicationID, 3);

            int newInternationalLicenseID = clsInternationalLicense.AddNewInternationalLicense(
                newApplicationID,
                _currentLocalLicense.DriverID,
                _currentLocalLicense.LicenseID,
                today,
                expirationDate,
                true,
                currentUserID
            );

            if (newInternationalLicenseID == -1)
            {
                MessageBox.Show("Failed to create the International License. Please try again.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SetValueLabel("lblILAppIDVal", newApplicationID.ToString());
            SetValueLabel("lblILLicenseIDVal", newInternationalLicenseID.ToString());

            _isIssued = true;

            LinkLabel llShowLicenseInfo = FindControl<LinkLabel>("llShowLicenseInfo");
            if (llShowLicenseInfo != null)
            {
                llShowLicenseInfo.Enabled = true;
                llShowLicenseInfo.LinkColor = accentColor;
                llShowLicenseInfo.VisitedLinkColor = accentColor;
                llShowLicenseInfo.ActiveLinkColor = Color.White;
                llShowLicenseInfo.Cursor = Cursors.Hand;
            }

            LinkLabel llShowLicensesHistory = FindControl<LinkLabel>("llShowLicensesHistory");
            if (llShowLicensesHistory != null)
            {
                llShowLicensesHistory.Enabled = true;
            }

            DisableIssueButton();
            Button btnIssue = FindControl<Button>("btnIssue");
            if (btnIssue != null)
            {
                btnIssue.Text = "✅ Issued";
            }

            MessageBox.Show(
                "International License Issued Successfully!\n\n" +
                $"I.L. Application ID: {newApplicationID}\n" +
                $"I.L. License ID: {newInternationalLicenseID}\n" +
                $"Issue Date: {today:dd/MM/yyyy}\n" +
                $"Expiration Date: {expirationDate:dd/MM/yyyy}",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========== RESET ALL LABELS TO [???] ==========
        private void ResetAllLabels()
        {
            string[] valueLabels = {
                "lblClassVal", "lblNameVal", "lblLicenseIDVal", "lblNationalNoVal",
                "lblGenderVal", "lblDOBVal", "lblIssueDateVal", "lblExpirationDateVal",
                "lblIssueReasonVal", "lblNotesVal", "lblIsActiveVal", "lblIsDetainedVal",
                "lblDriverIDVal", "lblLocalLicenseIDVal", "lblILAppIDVal", "lblILLicenseIDVal",
                "lblAppDateVal", "lblAppIssueDateVal", "lblAppExpDateVal", "lblFeesVal", "lblCreatedByVal"
            };

            foreach (string name in valueLabels)
            {
                SetUnknownLabel(name);
            }

            PictureBox picPerson = FindControl<PictureBox>("picPerson");
            if (picPerson != null)
                picPerson.Image = null;

            _currentLocalLicense = null;
            _currentDriver = null;
            _currentPerson = null;
            _currentLocalApplication = null;
            _isIssued = false;
        }

        // ========== ENABLE/DISABLE ISSUE BUTTON ==========
        private void EnableIssueButton()
        {
            Button btnIssue = FindControl<Button>("btnIssue");
            if (btnIssue != null)
            {
                btnIssue.Enabled = true;
                btnIssue.BackColor = accentColor;
                btnIssue.Cursor = Cursors.Hand;
                btnIssue.Text = "🌍 Issue";
            }
        }

        private void DisableIssueButton()
        {
            Button btnIssue = FindControl<Button>("btnIssue");
            if (btnIssue != null)
            {
                btnIssue.Enabled = false;
                btnIssue.BackColor = disabledBtnBg;
                btnIssue.Cursor = Cursors.Default;
            }
        }

        // ========== HELPERS ==========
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

        private Label CreateValueLabel(string text, int x, int y, int maxWidth, string name)
        {
            return new Label
            {
                Name = name,
                Text = text,
                Location = new Point(x, y),
                ForeColor = unknownColor,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                BackColor = Color.Transparent,
                MaximumSize = new Size(maxWidth, 0)
            };
        }

        private void SetValueLabel(string name, string value)
        {
            Label lbl = FindControl<Label>(name);
            if (lbl != null)
            {
                lbl.Text = value;
                lbl.ForeColor = textColor;
            }
        }

        private void SetUnknownLabel(string name)
        {
            Label lbl = FindControl<Label>(name);
            if (lbl != null)
            {
                lbl.Text = "[???]";
                lbl.ForeColor = unknownColor;
            }
        }

        private string GetLabelText(string name)
        {
            Label lbl = FindControl<Label>(name);
            return lbl?.Text ?? "";
        }

        private T FindControl<T>(string name) where T : Control
        {
            return FindControlRecursive<T>(this, name);
        }

        private T FindControlRecursive<T>(Control parent, string name) where T : Control
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl.Name == name && ctrl is T tCtrl)
                    return tCtrl;

                T found = FindControlRecursive<T>(ctrl, name);
                if (found != null)
                    return found;
            }
            return null;
        }
    }
}