using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmRenewLicenseApplication : Form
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

        // Current loaded license
        private clsLicense _currentLicense = null;
        private clsDriver _currentDriver = null;
        private clsPeople _currentPerson = null;
        private bool _isRenewed = false;

        // Application Type ID for Renewal = 2 (from your database screenshot)
        private const int RENEWAL_APP_TYPE_ID = 2;

        public frmRenewLicenseApplication()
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
            Guna.UI2.WinForms.Guna2Button btnCloseTop = new Guna.UI2.WinForms.Guna2Button
            {
                Text = "✕",
                Size = new Size(35, 30),
                Location = new Point(850, 8),
                FillColor = errorColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BorderRadius = 4,
                Cursor = Cursors.Hand
            };
            btnCloseTop.Click += (s, e) => this.Close();
            this.Controls.Add(btnCloseTop);

            // ========== MAIN TITLE ==========
            Label lblMainTitle = new Label
            {
                Text = "Renew License Application",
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

            // Search button
            Button btnSearch = new Button
            {
                Name = "btnSearch",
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

            // Photo placeholder
            PictureBox picPerson = new PictureBox
            {
                Name = "picPerson",
                Size = new Size(140, 160),
                Location = new Point(680, 25),
                BackColor = panelColor,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom  // <-- FIXED: shows full image
            };
            gbLicenseInfo.Controls.Add(picPerson);

            this.Controls.Add(gbLicenseInfo);

            // ========== APPLICATION NEW LICENSE INFO GROUP ==========
            GroupBox gbRenewInfo = new GroupBox
            {
                Text = "Application New License Info",
                Location = new Point(25, 435),
                Size = new Size(850, 170),
                ForeColor = accentColor,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = darkBg
            };

            // Left Column
            gbRenewInfo.Controls.Add(CreateLabel("R.L.Application ID:", 20, 25, labelGray));
            Label lblRLAppIDVal = CreateValueLabel("[???]", 150, 25, 100, "lblRLAppIDVal");
            gbRenewInfo.Controls.Add(lblRLAppIDVal);

            gbRenewInfo.Controls.Add(CreateLabel("Application Date:", 20, 55, labelGray));
            Label lblAppDateVal = CreateValueLabel(DateTime.Now.ToString("dd/MM/yyyy"), 150, 55, 150, "lblAppDateVal");
            gbRenewInfo.Controls.Add(lblAppDateVal);

            gbRenewInfo.Controls.Add(CreateLabel("Issue Date:", 20, 85, labelGray));
            Label lblRenewIssueDateVal = CreateValueLabel(DateTime.Now.ToString("dd/MM/yyyy"), 150, 85, 150, "lblRenewIssueDateVal");
            gbRenewInfo.Controls.Add(lblRenewIssueDateVal);

            gbRenewInfo.Controls.Add(CreateLabel("Application Fees:", 20, 115, labelGray));
            Label lblAppFeesVal = CreateValueLabel("[???]", 150, 115, 100, "lblAppFeesVal");
            gbRenewInfo.Controls.Add(lblAppFeesVal);

            gbRenewInfo.Controls.Add(CreateLabel("License Fees:", 20, 145, labelGray));
            Label lblLicenseFeesVal = CreateValueLabel("[???]", 150, 145, 100, "lblLicenseFeesVal");
            gbRenewInfo.Controls.Add(lblLicenseFeesVal);

            // Right Column
            gbRenewInfo.Controls.Add(CreateLabel("Renewed License ID:", 400, 25, labelGray));
            Label lblRenewedLicenseIDVal = CreateValueLabel("[???]", 530, 25, 100, "lblRenewedLicenseIDVal");
            gbRenewInfo.Controls.Add(lblRenewedLicenseIDVal);

            gbRenewInfo.Controls.Add(CreateLabel("Old License ID:", 400, 55, labelGray));
            Label lblOldLicenseIDVal = CreateValueLabel("[???]", 530, 55, 100, "lblOldLicenseIDVal");
            gbRenewInfo.Controls.Add(lblOldLicenseIDVal);

            gbRenewInfo.Controls.Add(CreateLabel("Expiration Date:", 400, 85, labelGray));
            Label lblRenewExpDateVal = CreateValueLabel("[???]", 530, 85, 150, "lblRenewExpDateVal");
            gbRenewInfo.Controls.Add(lblRenewExpDateVal);

            gbRenewInfo.Controls.Add(CreateLabel("Created By:", 400, 115, labelGray));
            Label lblCreatedByVal = CreateValueLabel("[???]", 530, 115, 150, "lblCreatedByVal");
            gbRenewInfo.Controls.Add(lblCreatedByVal);

            gbRenewInfo.Controls.Add(CreateLabel("Total Fees:", 400, 145, labelGray));
            Label lblTotalFeesVal = CreateValueLabel("[???]", 530, 145, 100, "lblTotalFeesVal");
            gbRenewInfo.Controls.Add(lblTotalFeesVal);

            this.Controls.Add(gbRenewInfo);

            // ========== LINK LABELS ==========
            LinkLabel llShowLicensesHistory = new LinkLabel
            {
                Name = "llShowLicensesHistory",
                Text = "Show Licenses History",
                Location = new Point(30, 615),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Underline),
                LinkColor = disabledBtnBg,
                VisitedLinkColor = disabledBtnBg,
                ActiveLinkColor = disabledBtnBg,
                BackColor = Color.Transparent,
                Cursor = Cursors.Default,
                Enabled = false
            };
            llShowLicensesHistory.LinkClicked += (s, e) => MessageBox.Show("Licenses History would open here.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Controls.Add(llShowLicensesHistory);

            LinkLabel llShowLicenseInfo = new LinkLabel
            {
                Name = "llShowLicenseInfo",
                Text = "Show New Licenses Info",
                Location = new Point(200, 615),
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
                if (_isRenewed)
                {
                    MessageBox.Show("Show new license info would open here.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            this.Controls.Add(llShowLicenseInfo);

            // ========== BUTTONS ==========
            Button btnClose = new Button
            {
                Text = "❌ Close",
                Size = new Size(120, 42),
                Location = new Point(580, 610),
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

            Button btnRenew = new Button
            {
                Name = "btnRenew",
                Text = "🔄 Renew",
                Size = new Size(120, 42),
                Location = new Point(720, 610),
                FlatStyle = FlatStyle.Flat,
                ForeColor = darkBg,
                BackColor = disabledBtnBg,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Default,
                Enabled = false
            };
            btnRenew.FlatAppearance.BorderColor = borderColor;
            btnRenew.FlatAppearance.BorderSize = 1;
            btnRenew.Click += (s, e) => RenewLicense();
            this.Controls.Add(btnRenew);
        }

        // ========== SEARCH LICENSE ==========
        private void SearchLicense(string licenseIDText)
        {
            // Allow re-search: if already loaded, reset first
            if (_currentLicense != null)
            {
                ResetForm();
                // If user clicked search with same or empty text, just reset and stop
                if (string.IsNullOrWhiteSpace(licenseIDText))
                    return;
            }

            if (string.IsNullOrWhiteSpace(licenseIDText))
            {
                MessageBox.Show("Please enter a License ID.", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(licenseIDText, out int licenseID))
            {
                MessageBox.Show("Please enter a valid numeric License ID.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ===== BACKEND CALL: Find license by ID =====
            _currentLicense = clsLicense.FindByID(licenseID);

            if (_currentLicense == null)
            {
                MessageBox.Show($"License ID '{licenseID}' not found.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ResetForm();
                return;
            }

            // ===== VALIDATION 1: License must be ACTIVE =====
            if (!_currentLicense.IsActive)
            {
                MessageBox.Show($"License ID {licenseID} is NOT active.\n\n" +
                    "Only active licenses can be renewed.",
                    "License Inactive", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                ResetForm();
                return;
            }

            // ===== VALIDATION 2: License must NOT be detained =====
            if (clsDetainedLicenses.IsLicenseDetained(_currentLicense.LicenseID))
            {
                MessageBox.Show($"License ID {licenseID} is currently DETAINED.\n\n" +
                    "You cannot renew a detained license. Please release the detention first.",
                    "License Detained", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                ResetForm();
                return;
            }

            // ===== VALIDATION 3: Check expiration (can renew if expired or about to expire) =====
            // Allow renewal if expiration date has passed OR is within 30 days
            DateTime today = DateTime.Now.Date;
            int daysUntilExpiry = (_currentLicense.ExpirationDate.Date - today).Days;

            if (daysUntilExpiry > 30)
            {
                MessageBox.Show($"License ID {licenseID} is still valid.\n\n" +
                    $"Expiration Date: {_currentLicense.ExpirationDate:dd/MM/yyyy}\n" +
                    $"Days remaining: {daysUntilExpiry}\n\n" +
                    "You can only renew licenses that have expired or expire within 30 days.",
                    "Not Eligible for Renewal", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Still show the info but don't allow renewal
                LoadLicenseInfo(false);
                return;
            }

            // All validations passed - load info and enable renew
            LoadLicenseInfo(true);
        }

        // ========== LOAD LICENSE INFO TO UI ==========
        private void LoadLicenseInfo(bool enableRenew)
        {
            if (_currentLicense == null) return;

            // Load Driver info
            _currentDriver = clsDriver.FindByID(_currentLicense.DriverID);
            if (_currentDriver != null)
            {
                _currentPerson = clsPeople.FindPersonByID(_currentDriver.PersonID);
            }

            // ===== Driver License Info =====
            SetValueLabel("lblClassVal", _currentLicense.ClassName);
            SetValueLabel("lblLicenseIDVal", _currentLicense.LicenseID.ToString());
            SetValueLabel("lblIssueDateVal", _currentLicense.IssueDate.ToString("dd/MM/yyyy"));
            SetValueLabel("lblIssueReasonVal", _currentLicense.IssueReasonText);
            SetValueLabel("lblNotesVal", string.IsNullOrWhiteSpace(_currentLicense.Notes) ? "No Notes" : _currentLicense.Notes);
            SetValueLabel("lblIsActiveVal", _currentLicense.IsActive ? "Yes" : "No");
            SetValueLabel("lblExpDateVal", _currentLicense.ExpirationDate.ToString("dd/MM/yyyy"));

            if (_currentPerson != null)
            {
                SetValueLabel("lblNameVal", _currentPerson.FullName);
                SetValueLabel("lblNationalNoVal", _currentPerson.NationalNo);
                SetValueLabel("lblGenderVal", _currentPerson.GenderText);
                SetValueLabel("lblDOBVal", _currentPerson.DateOfBirth.ToString("dd/MM/yyyy"));
            }

            if (_currentDriver != null)
            {
                SetValueLabel("lblDriverIDVal", _currentDriver.DriverID.ToString());
            }

            // Is Detained?
            bool isDetained = clsDetainedLicenses.IsLicenseDetained(_currentLicense.LicenseID);
            SetValueLabel("lblIsDetainedVal", isDetained ? "Yes" : "No");

            // Load photo
            PictureBox picPerson = FindControl<PictureBox>("picPerson");
            if (picPerson != null)
            {
                if (_currentPerson != null && !string.IsNullOrWhiteSpace(_currentPerson.ImagePath))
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

            // ===== Application New License Info (pre-fill) =====
            SetValueLabel("lblOldLicenseIDVal", _currentLicense.LicenseID.ToString());
            SetValueLabel("lblRenewIssueDateVal", DateTime.Now.ToString("dd/MM/yyyy"));

            // Get fees from database
            decimal appFees = 0;
            decimal licenseFees = 0;

            // Application fees from ApplicationTypes (Renew = ID 2)
            var appType = clsApplicationTypes.FindByID(RENEWAL_APP_TYPE_ID);
            if (appType != null)
                appFees = appType.ApplicationFees;

            // License fees from LicenseClasses
            var licenseClass = clsLicenseClasses.FindByID(_currentLicense.LicenseClassID);
            if (licenseClass != null)
                licenseFees = licenseClass.ClassFees;

            SetValueLabel("lblAppFeesVal", appFees.ToString("F2"));
            SetValueLabel("lblLicenseFeesVal", licenseFees.ToString("F2"));
            SetValueLabel("lblTotalFeesVal", (appFees + licenseFees).ToString("F2"));

            // Created By
            var currentUser = clsGlobalUser.CurrentUser;
            SetValueLabel("lblCreatedByVal", currentUser?.UserName ?? "Unknown");

            // Calculate new expiration date (today + validity years from license class)
            DateTime newExpirationDate = DateTime.Now;
            if (licenseClass != null)
            {
                newExpirationDate = DateTime.Now.AddYears(licenseClass.DefaultValidityLength);
            }
            else
            {
                newExpirationDate = DateTime.Now.AddYears(10); // default fallback
            }
            SetValueLabel("lblRenewExpDateVal", newExpirationDate.ToString("dd/MM/yyyy"));

            // Enable/disable Renew button
            Button btnRenew = FindControl<Button>("btnRenew");
            if (btnRenew != null)
            {
                btnRenew.Enabled = enableRenew;
                btnRenew.BackColor = enableRenew ? accentColor : disabledBtnBg;
                btnRenew.Cursor = enableRenew ? Cursors.Hand : Cursors.Default;
            }
        }

        // ========== RENEW LICENSE ==========
        private void RenewLicense()
        {
            if (_currentLicense == null || !_currentLicense.IsActive)
            {
                MessageBox.Show("No valid license loaded for renewal.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Confirm renewal
            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to renew License ID {_currentLicense.LicenseID}?\n\n" +
                $"Person: {_currentPerson?.FullName ?? "Unknown"}\n" +
                $"Class: {_currentLicense.ClassName}\n" +
                $"Current Expiry: {_currentLicense.ExpirationDate:dd/MM/yyyy}\n\n" +
                "This will:\n" +
                "• Create a new renewal application\n" +
                "• Deactivate the old license\n" +
                "• Issue a new license with updated expiration date",
                "Confirm Renewal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            // ===== STEP 1: Get fees =====
            decimal appFees = 0;
            decimal licenseFees = 0;
            byte validityYears = 10;

            var appType = clsApplicationTypes.FindByID(RENEWAL_APP_TYPE_ID);
            if (appType != null)
                appFees = appType.ApplicationFees;

            var licenseClass = clsLicenseClasses.FindByID(_currentLicense.LicenseClassID);
            if (licenseClass != null)
            {
                licenseFees = licenseClass.ClassFees;
                validityYears = licenseClass.DefaultValidityLength;
            }

            decimal totalFees = appFees + licenseFees;

            // ===== STEP 2: Create Renewal Application =====
            int renewalApplicationID = clsApplications.AddNewApplication(
                applicantPersonID: _currentPerson?.PersonID ?? -1,
                applicationDate: DateTime.Now,
                applicationTypeID: RENEWAL_APP_TYPE_ID,
                applicationStatus: (int)clsApplications.enApplicationStatus.Completed,
                lastStatusDate: DateTime.Now,
                paidFees: totalFees,
                createdByUserID: clsGlobalUser.CurrentUser?.UserID ?? 1
            );

            if (renewalApplicationID <= 0)
            {
                MessageBox.Show("Failed to create renewal application.", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ===== STEP 3: Deactivate OLD license =====
            bool deactivated = clsLicense.DeactivateLicense(_currentLicense.LicenseID);
            if (!deactivated)
            {
                MessageBox.Show("Failed to deactivate old license.", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ===== STEP 4: Create NEW license =====
            DateTime newIssueDate = DateTime.Now;
            DateTime newExpirationDate = newIssueDate.AddYears(validityYears);

            int newLicenseID = clsLicense.AddNewLicense(
                applicationID: renewalApplicationID,
                driverID: _currentLicense.DriverID,
                licenseClassID: _currentLicense.LicenseClassID,
                issueDate: newIssueDate,
                expirationDate: newExpirationDate,
                notes: "", // or from a notes textbox if you have one
                paidFees: licenseFees,
                isActive: true,
                issueReason: (byte)clsLicense.enIssueReason.Renewal,
                createdByUserID: clsGlobalUser.CurrentUser?.UserID ?? 1
            );

            if (newLicenseID <= 0)
            {
                MessageBox.Show("Failed to create new license.", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ===== STEP 5: Update UI with renewal info =====
            SetValueLabel("lblRLAppIDVal", renewalApplicationID.ToString());
            SetValueLabel("lblRenewedLicenseIDVal", newLicenseID.ToString());
            SetValueLabel("lblRenewIssueDateVal", newIssueDate.ToString("dd/MM/yyyy"));
            SetValueLabel("lblRenewExpDateVal", newExpirationDate.ToString("dd/MM/yyyy"));
            SetValueLabel("lblOldLicenseIDVal", _currentLicense.LicenseID.ToString());

            _isRenewed = true;

            // Enable links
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
                llShowLicensesHistory.LinkColor = accentColor;
                llShowLicensesHistory.VisitedLinkColor = accentColor;
                llShowLicensesHistory.ActiveLinkColor = Color.White;
                llShowLicensesHistory.Cursor = Cursors.Hand;
            }

            // Disable Renew button
            Button btnRenew = FindControl<Button>("btnRenew");
            if (btnRenew != null)
            {
                btnRenew.Enabled = false;
                btnRenew.BackColor = disabledBtnBg;
                btnRenew.Cursor = Cursors.Default;
                btnRenew.Text = "✅ Renewed";
            }

            // Update old license status in UI
            SetValueLabel("lblIsActiveVal", "No (Renewed)");

            MessageBox.Show("License Renewed Successfully!\n\n" +
                $"Renewal Application ID: {renewalApplicationID}\n" +
                $"New License ID: {newLicenseID}\n" +
                $"New Expiration Date: {newExpirationDate:dd/MM/yyyy}\n" +
                $"Total Fees Paid: {totalFees:F2}",
                "Renewal Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Clear current license so user can search again
            _currentLicense = null;
            _currentDriver = null;
            _currentPerson = null;
        }

        // ========== RESET FORM FOR RE-SEARCH ==========
        private void ResetForm()
        {
            _currentLicense = null;
            _currentDriver = null;
            _currentPerson = null;
            _isRenewed = false;

            TextBox txtLicenseID = FindControl<TextBox>("txtLicenseID");
            if (txtLicenseID != null)
            {
                txtLicenseID.Text = "";
                txtLicenseID.Focus();
            }

            // Reset all value labels
            string[] valueLabels = {
                "lblClassVal", "lblNameVal", "lblLicenseIDVal", "lblNationalNoVal",
                "lblGenderVal", "lblDOBVal", "lblIssueDateVal", "lblExpirationDateVal",
                "lblIssueReasonVal", "lblNotesVal", "lblIsActiveVal", "lblIsDetainedVal",
                "lblDriverIDVal", "lblOldLicenseIDVal", "lblRenewedLicenseIDVal",
                "lblRenewExpDateVal", "lblRLAppIDVal", "lblAppFeesVal",
                "lblLicenseFeesVal", "lblTotalFeesVal", "lblCreatedByVal"
            };

            foreach (string name in valueLabels)
            {
                Label lbl = FindControl<Label>(name);
                if (lbl != null)
                {
                    lbl.Text = "[???]";
                    lbl.ForeColor = unknownColor;
                }
            }

            // Reset date labels
            SetValueLabel("lblAppDateVal", DateTime.Now.ToString("dd/MM/yyyy"));
            SetValueLabel("lblRenewIssueDateVal", DateTime.Now.ToString("dd/MM/yyyy"));

            // Reset photo
            PictureBox picPerson = FindControl<PictureBox>("picPerson");
            if (picPerson != null)
                picPerson.Image = null;

            // Reset buttons
            Button btnRenew = FindControl<Button>("btnRenew");
            if (btnRenew != null)
            {
                btnRenew.Enabled = false;
                btnRenew.BackColor = disabledBtnBg;
                btnRenew.Cursor = Cursors.Default;
                btnRenew.Text = "🔄 Renew";
            }

            // Reset links
            LinkLabel llShowLicenseInfo = FindControl<LinkLabel>("llShowLicenseInfo");
            if (llShowLicenseInfo != null)
            {
                llShowLicenseInfo.Enabled = false;
                llShowLicenseInfo.LinkColor = disabledBtnBg;
                llShowLicenseInfo.Cursor = Cursors.Default;
            }

            LinkLabel llShowLicensesHistory = FindControl<LinkLabel>("llShowLicensesHistory");
            if (llShowLicensesHistory != null)
            {
                llShowLicensesHistory.Enabled = false;
                llShowLicensesHistory.LinkColor = disabledBtnBg;
                llShowLicensesHistory.Cursor = Cursors.Default;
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