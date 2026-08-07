using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmReplaceLicense : Form
    {
        // Dark Theme Colors
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color labelGray = Color.FromArgb(148, 163, 184);
        private readonly Color inputBg = Color.FromArgb(20, 30, 50);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color errorColor = Color.FromArgb(235, 87, 87);
        private readonly Color errorHover = Color.FromArgb(200, 60, 60);
        private readonly Color titleRed = Color.FromArgb(248, 113, 113);
        private readonly Color unknownColor = Color.FromArgb(100, 255, 218);
        private readonly Color disabledBtnBg = Color.FromArgb(51, 65, 85);

        // Current loaded license
        private clsLicense _currentLicense = null;
        private clsDriver _currentDriver = null;
        private clsPeople _currentPerson = null;
        private bool _isReplaced = false;

        // Application Type IDs (CORRECTED from database screenshot)
        // Type 3 = Lost ($10.00), Type 4 = Damaged ($5.00)
        private const int LOST_APP_TYPE_ID = 3;      // Replacement for a Lost Driving License - $10.00
        private const int DAMAGED_APP_TYPE_ID = 4;   // Replacement for a Damaged Driving License - $5.00

        // Native drag support
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        public frmReplaceLicense()
        {
            InitializeComponent();
            this.BackColor = darkBg;
            SetupDragSupport();
            SetupCloseButton();
        }

        // ========== DRAG SUPPORT ==========
        private void SetupDragSupport()
        {
            this.MouseDown += Form_MouseDown;
            if (lblTitle != null)
                lblTitle.MouseDown += Form_MouseDown;
        }

        private void Form_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        // ========== CLOSE BUTTON SETUP ==========
        private void SetupCloseButton()
        {
            if (btnControlClose == null) return;

            btnControlClose.Text = "✕";
            btnControlClose.FillColor = errorColor;
            btnControlClose.ForeColor = Color.White;
            btnControlClose.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnControlClose.BorderRadius = 6;
            btnControlClose.Size = new Size(32, 32);
            btnControlClose.Location = new Point(this.ClientSize.Width - 44, 12);
            btnControlClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            btnControlClose.MouseEnter += (s, e) => btnControlClose.FillColor = errorHover;
            btnControlClose.MouseLeave += (s, e) => btnControlClose.FillColor = errorColor;

            btnControlClose.Click += btnClose_Click;
        }

        private void frmReplaceLicense_Load(object sender, EventArgs e)
        {
            rbDamagedLicense.Checked = true;
            UpdateTitleAndFees();
            ResetLicenseInfo();
        }

        private void rbReplacementType_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTitleAndFees();
            // If license is loaded, update the fees display from database
            if (_currentLicense != null)
            {
                LoadApplicationFeesFromDatabase();
            }
        }

        private void UpdateTitleAndFees()
        {
            if (rbDamagedLicense.Checked)
            {
                lblTitle.Text = "Replacement for Damaged License";
            }
            else if (rbLostLicense.Checked)
            {
                lblTitle.Text = "Replacement for Lost License";
            }
        }

        // ========== GET FEES FROM DATABASE ==========
        private decimal GetApplicationFeesFromDatabase()
        {
            int appTypeID = rbDamagedLicense.Checked ? DAMAGED_APP_TYPE_ID : LOST_APP_TYPE_ID;
            var appType = clsApplicationTypes.FindByID(appTypeID);

            if (appType != null)
            {
                return appType.ApplicationFees;
            }

            // Fallback only if database call fails
            return rbDamagedLicense.Checked ? 5.00m : 10.00m;
        }

        private void LoadApplicationFeesFromDatabase()
        {
            decimal fees = GetApplicationFeesFromDatabase();
            lblApplicationFeesValue.Text = fees.ToString("F2");
            lblApplicationFeesValue.ForeColor = textColor;
        }

        // ========== SEARCH LICENSE ==========
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchID = txtSearchLicenseID.Text.Trim();

            // Allow re-search: if already loaded, reset first
            if (_currentLicense != null)
            {
                ResetLicenseInfo();
                if (string.IsNullOrWhiteSpace(searchID))
                    return;
            }

            if (string.IsNullOrWhiteSpace(searchID))
            {
                MessageBox.Show("Please enter a License ID.", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(searchID, out int licenseID))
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
                ResetLicenseInfo();
                return;
            }

            // ===== VALIDATION 1: License must be ACTIVE =====
            if (!_currentLicense.IsActive)
            {
                MessageBox.Show($"License ID {licenseID} is NOT active.\n\n" +
                    "Only active licenses can be replaced.",
                    "License Inactive", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                ResetLicenseInfo();
                return;
            }

            // ===== VALIDATION 2: License must NOT be detained =====
            if (clsDetainedLicenses.IsLicenseDetained(_currentLicense.LicenseID))
            {
                MessageBox.Show($"License ID {licenseID} is currently DETAINED.\n\n" +
                    "You cannot replace a detained license. Please release the detention first.",
                    "License Detained", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                ResetLicenseInfo();
                return;
            }

            // All validations passed - load info
            LoadLicenseInfo();
        }

        // ========== LOAD LICENSE INFO TO UI ==========
        private void LoadLicenseInfo()
        {
            if (_currentLicense == null) return;

            // Load Driver info
            _currentDriver = clsDriver.FindByID(_currentLicense.DriverID);
            if (_currentDriver != null)
            {
                _currentPerson = clsPeople.FindPersonByID(_currentDriver.PersonID);
            }

            // ===== Driver License Info =====
            lblClassValue.Text = _currentLicense.ClassName;
            lblClassValue.ForeColor = textColor;

            lblLicenseIDValue.Text = _currentLicense.LicenseID.ToString();
            lblLicenseIDValue.ForeColor = textColor;

            lblIssueDateValue.Text = _currentLicense.IssueDate.ToString("dd/MM/yyyy");
            lblIssueDateValue.ForeColor = textColor;

            lblIssueReasonValue.Text = _currentLicense.IssueReasonText;
            lblIssueReasonValue.ForeColor = textColor;

            lblIsActiveValue.Text = _currentLicense.IsActive ? "Yes" : "No";
            lblIsActiveValue.ForeColor = textColor;

            lblExpirationDateValue.Text = _currentLicense.ExpirationDate.ToString("dd/MM/yyyy");
            lblExpirationDateValue.ForeColor = textColor;

            if (_currentPerson != null)
            {
                lblNameValue.Text = _currentPerson.FullName;
                lblNameValue.ForeColor = titleRed;

                lblNationalNoValue.Text = _currentPerson.NationalNo;
                lblNationalNoValue.ForeColor = textColor;

                lblGendorValue.Text = _currentPerson.GenderText;
                lblGendorValue.ForeColor = textColor;

                lblDateOfBirthValue.Text = _currentPerson.DateOfBirth.ToString("dd/MM/yyyy");
                lblDateOfBirthValue.ForeColor = textColor;

                // Load photo
                if (!string.IsNullOrWhiteSpace(_currentPerson.ImagePath))
                {
                    try
                    {
                        pbDriverImage.Image = Image.FromFile(_currentPerson.ImagePath);
                    }
                    catch
                    {
                        pbDriverImage.Image = null;
                    }
                }
                else
                {
                    pbDriverImage.Image = null;
                }
            }

            if (_currentDriver != null)
            {
                lblDriverIDValue.Text = _currentDriver.DriverID.ToString();
                lblDriverIDValue.ForeColor = textColor;
            }

            // Is Detained?
            bool isDetained = clsDetainedLicenses.IsLicenseDetained(_currentLicense.LicenseID);
            lblIsDetainedValue.Text = isDetained ? "Yes" : "No";
            lblIsDetainedValue.ForeColor = textColor;

            // ===== Application Info (pre-fill from DATABASE) =====
            lblOldLicenseIDValue.Text = _currentLicense.LicenseID.ToString();
            lblOldLicenseIDValue.ForeColor = textColor;

            lblApplicationDateValue.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblApplicationDateValue.ForeColor = textColor;

            // Get fees from DATABASE dynamically
            LoadApplicationFeesFromDatabase();

            // Created By from current user
            var currentUser = clsGlobalUser.CurrentUser;
            lblCreatedByValue.Text = currentUser?.UserName ?? "Unknown";
            lblCreatedByValue.ForeColor = textColor;

            // Enable Issue Replacement button
            btnIssueReplacement.Enabled = true;
            btnIssueReplacement.FillColor = accentColor;
            btnIssueReplacement.ForeColor = darkBg;
            btnIssueReplacement.Cursor = Cursors.Hand;

            // Enable history link
            llShowLicensesHistory.Enabled = true;
        }

        // ========== ISSUE REPLACEMENT ==========
        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if (_currentLicense == null || !_currentLicense.IsActive)
            {
                MessageBox.Show("No valid license loaded for replacement.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Determine replacement type and get correct AppTypeID
            int appTypeID;
            string replacementType;
            byte issueReason;

            if (rbDamagedLicense.Checked)
            {
                appTypeID = DAMAGED_APP_TYPE_ID;  // Type 4 = Damaged ($5.00)
                replacementType = "Damaged";
                issueReason = (byte)clsLicense.enIssueReason.ReplacementForDamaged;
            }
            else
            {
                appTypeID = LOST_APP_TYPE_ID;     // Type 3 = Lost ($10.00)
                replacementType = "Lost";
                issueReason = (byte)clsLicense.enIssueReason.ReplacementForLost;
            }

            // Get fees FROM DATABASE
            var appType = clsApplicationTypes.FindByID(appTypeID);
            decimal appFees = appType?.ApplicationFees ?? 0;

            var licenseClass = clsLicenseClasses.FindByID(_currentLicense.LicenseClassID);
            decimal licenseFees = licenseClass?.ClassFees ?? 0;

            decimal totalFees = appFees + licenseFees;

            // Confirm replacement
            DialogResult confirm = MessageBox.Show(
                $"Are you sure you want to issue a replacement for License ID {_currentLicense.LicenseID}?\n\n" +
                $"Person: {_currentPerson?.FullName ?? "Unknown"}\n" +
                $"Class: {_currentLicense.ClassName}\n" +
                $"Replacement Type: {replacementType}\n" +
                $"Application Fees: {appFees:F2}\n" +
                $"License Fees: {licenseFees:F2}\n" +
                $"Total Fees: {totalFees:F2}\n\n" +
                "This will:\n" +
                "• Create a new replacement application\n" +
                "• Deactivate the old license\n" +
                "• Issue a new replacement license",
                "Confirm Replacement",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            // ===== STEP 1: Create Replacement Application =====
            int replacementApplicationID = clsApplications.AddNewApplication(
                applicantPersonID: _currentPerson?.PersonID ?? -1,
                applicationDate: DateTime.Now,
                applicationTypeID: appTypeID,
                applicationStatus: (int)clsApplications.enApplicationStatus.Completed,
                lastStatusDate: DateTime.Now,
                paidFees: totalFees,
                createdByUserID: clsGlobalUser.CurrentUser?.UserID ?? 1
            );

            if (replacementApplicationID <= 0)
            {
                MessageBox.Show("Failed to create replacement application.", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ===== STEP 2: Deactivate OLD license =====
            bool deactivated = clsLicense.DeactivateLicense(_currentLicense.LicenseID);
            if (!deactivated)
            {
                MessageBox.Show("Failed to deactivate old license.", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ===== STEP 3: Create NEW replacement license =====
            DateTime newIssueDate = DateTime.Now;
            DateTime newExpirationDate = _currentLicense.ExpirationDate; // Same expiry as old

            int newLicenseID = clsLicense.AddNewLicense(
                applicationID: replacementApplicationID,
                driverID: _currentLicense.DriverID,
                licenseClassID: _currentLicense.LicenseClassID,
                issueDate: newIssueDate,
                expirationDate: newExpirationDate,
                notes: $"Replacement for {replacementType.ToLower()} license. Old License ID: {_currentLicense.LicenseID}",
                paidFees: licenseFees,
                isActive: true,
                issueReason: issueReason,
                createdByUserID: clsGlobalUser.CurrentUser?.UserID ?? 1
            );

            if (newLicenseID <= 0)
            {
                MessageBox.Show("Failed to create new replacement license.", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ===== STEP 4: Update UI with replacement info =====
            lblLRApplicationIDValue.Text = replacementApplicationID.ToString();
            lblLRApplicationIDValue.ForeColor = accentColor;

            lblReplacedLicenseIDValue.Text = newLicenseID.ToString();
            lblReplacedLicenseIDValue.ForeColor = accentColor;

            lblApplicationDateValue.Text = newIssueDate.ToString("dd/MM/yyyy");
            lblOldLicenseIDValue.Text = _currentLicense.LicenseID.ToString();

            _isReplaced = true;

            // Enable new license info link
            llShowNewLicensesInfo.Enabled = true;
            llShowNewLicensesInfo.LinkColor = accentColor;
            llShowNewLicensesInfo.VisitedLinkColor = accentColor;
            llShowNewLicensesInfo.ActiveLinkColor = Color.White;

            // Disable Issue Replacement button
            btnIssueReplacement.Enabled = false;
            btnIssueReplacement.FillColor = disabledBtnBg;
            btnIssueReplacement.ForeColor = textColor;
            btnIssueReplacement.Cursor = Cursors.Default;
            btnIssueReplacement.Text = "✅ Issued";

            // Disable filter and replacement type
            gbFilter.Enabled = false;
            gbReplacementFor.Enabled = false;

            // Update old license status in UI
            lblIsActiveValue.Text = "No (Replaced)";

            MessageBox.Show("Replacement License Issued Successfully!\n\n" +
                $"Replacement Application ID: {replacementApplicationID}\n" +
                $"New License ID: {newLicenseID}\n" +
                $"Old License ID: {_currentLicense.LicenseID}\n" +
                $"Expiration Date: {newExpirationDate:dd/MM/yyyy}\n" +
                $"Total Fees Paid: {totalFees:F2}",
                "Replacement Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            // Clear current license
            _currentLicense = null;
            _currentDriver = null;
            _currentPerson = null;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ========== RESET FORM ==========
        private void ResetLicenseInfo()
        {
            _currentLicense = null;
            _currentDriver = null;
            _currentPerson = null;
            _isReplaced = false;

            txtSearchLicenseID.Text = "";
            txtSearchLicenseID.Focus();

            // Reset Driver License Info
            lblClassValue.Text = "[???]"; lblClassValue.ForeColor = unknownColor;
            lblNameValue.Text = "[???]"; lblNameValue.ForeColor = unknownColor;
            lblLicenseIDValue.Text = "[???]"; lblLicenseIDValue.ForeColor = unknownColor;
            lblNationalNoValue.Text = "[???]"; lblNationalNoValue.ForeColor = unknownColor;
            lblGendorValue.Text = "[???]"; lblGendorValue.ForeColor = unknownColor;
            lblIssueDateValue.Text = "[???]"; lblIssueDateValue.ForeColor = unknownColor;
            lblIssueReasonValue.Text = "[???]"; lblIssueReasonValue.ForeColor = unknownColor;
            lblIsActiveValue.Text = "[???]"; lblIsActiveValue.ForeColor = unknownColor;
            lblDateOfBirthValue.Text = "[???]"; lblDateOfBirthValue.ForeColor = unknownColor;
            lblDriverIDValue.Text = "[???]"; lblDriverIDValue.ForeColor = unknownColor;
            lblExpirationDateValue.Text = "[???]"; lblExpirationDateValue.ForeColor = unknownColor;
            lblIsDetainedValue.Text = "[???]"; lblIsDetainedValue.ForeColor = unknownColor;

            // Reset Application Info
            lblLRApplicationIDValue.Text = "[???]"; lblLRApplicationIDValue.ForeColor = unknownColor;
            lblReplacedLicenseIDValue.Text = "[???]"; lblReplacedLicenseIDValue.ForeColor = unknownColor;
            lblOldLicenseIDValue.Text = "[???]"; lblOldLicenseIDValue.ForeColor = unknownColor;
            lblApplicationDateValue.Text = DateTime.Now.ToString("dd/MM/yyyy");

            // Reset fees - get from database based on current selection
            LoadApplicationFeesFromDatabase();

            lblCreatedByValue.Text = "[???]";

            // Reset photo
            pbDriverImage.Image = null;

            // Disable Issue Replacement button
            btnIssueReplacement.Enabled = false;
            btnIssueReplacement.FillColor = disabledBtnBg;
            btnIssueReplacement.ForeColor = textColor;
            btnIssueReplacement.Cursor = Cursors.Default;
            btnIssueReplacement.Text = "Issue Replacement";

            // Re-enable filter and replacement type
            gbFilter.Enabled = true;
            gbReplacementFor.Enabled = true;

            // Disable new license info link
            llShowNewLicensesInfo.Enabled = false;
            llShowNewLicensesInfo.LinkColor = labelGray;

            // Disable history link
            llShowLicensesHistory.Enabled = false;
        }
    }
}
