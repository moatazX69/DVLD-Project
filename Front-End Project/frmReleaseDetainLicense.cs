using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Back_End_Project;
using Label = System.Windows.Forms.Label;

namespace Front_End_Project
{
    public partial class frmReleaseDetainLicense : Form
    {
        #region Theme colors
        private static readonly Color ColorFormBg = Color.FromArgb(13, 19, 33);
        private static readonly Color ColorPanelBg = Color.FromArgb(19, 26, 43);
        private static readonly Color ColorBorder = Color.FromArgb(34, 44, 66);
        private static readonly Color ColorAccent = Color.FromArgb(45, 212, 191);
        private static readonly Color ColorAccentDark = Color.FromArgb(15, 30, 30);
        private static readonly Color ColorDisabled = Color.FromArgb(51, 61, 82);
        private static readonly Color ColorDisabledText = Color.FromArgb(110, 120, 140);
        private static readonly Color ColorClose = Color.FromArgb(235, 87, 87);
        private static readonly Color ColorLabel = Color.FromArgb(148, 163, 184);
        private static readonly Color ColorValue = Color.White;
        #endregion

        private const string Placeholder = "[????]";

        // Holds the currently loaded detain record
        private clsDetainedLicenses _currentDetainRecord = null;

        public frmReleaseDetainLicense()
        {
            InitializeComponent();
            ResetToInitialState();
        }

        #region Native drag support
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private static extern void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private static extern void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void EnableDrag(Control c)
        {
            c.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(this.Handle, 0x112, 0xf012, 0);
                }
            };
        }
        #endregion

        #region State management

        private void ResetToInitialState()
        {
            _currentDetainRecord = null;

            txtDetainID.Enabled = true;
            txtDetainID.ReadOnly = false;
            txtDetainID.Text = "";
            txtDetainID.Focus();

            SetDriverInfoPlaceholders();
            SetDetainInfoPlaceholders();
            SetReleaseInfoPlaceholders();

            picDriver.Image = null;
            lblPicPlaceholder.Visible = true;

            BtnRelease.Enabled = false;
            BtnRelease.FillColor = ColorDisabled;
            BtnRelease.ForeColor = ColorDisabledText;

            chkFinesPaid.Enabled = false;
            chkFinesPaid.Checked = false;

            lnkShowReleaseHistory.Enabled = false;
        }

        private void SetDriverInfoPlaceholders()
        {
            lblClassValue.Text = Placeholder;
            lblNameValue.Text = Placeholder;
            lblNameValue.ForeColor = ColorAccent;
            lblLicenseIdValue.Text = Placeholder;
            lblNationalNoValue.Text = Placeholder;
            lblGenderValue.Text = Placeholder;
            lblIssueDateValue.Text = Placeholder;
            lblIssueReasonValue.Text = Placeholder;
            lblNotesValue.Text = Placeholder;
            lblIsActiveValue.Text = Placeholder;
            lblDobValue.Text = Placeholder;
            lblDriverIdValue.Text = Placeholder;
            lblExpDateValue.Text = Placeholder;
            lblIsDetainedValue.Text = Placeholder;
            lblIsDetainedValue.ForeColor = ColorValue;
        }

        private void SetDetainInfoPlaceholders()
        {
            lblDetainIdValue.Text = Placeholder;
            lblDetainLicenseIdValue.Text = Placeholder;
            lblDetainDateValue.Text = Placeholder;
            lblCreatedByValue.Text = Placeholder;
            lblFineFeesValue.Text = Placeholder;
        }

        private void SetReleaseInfoPlaceholders()
        {
            lblReleaseIdValue.Text = Placeholder;
            lblReleaseDateValue.Text = Placeholder;
            lblReleasedByValue.Text = Placeholder;
        }

        #endregion

        #region Event handlers

        /// <summary>
        /// Search for a detained license by DetainID.
        /// Validates that the license is actually detained (not already released).
        /// </summary>
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            // ===== ALLOW RE-SEARCH: If already loaded, reset and search again =====
            if (_currentDetainRecord != null)
            {
                ResetToInitialState();
                // If textbox has old value, let user enter new one or use same
                // Don't return - continue with search if they entered a new ID
                if (string.IsNullOrWhiteSpace(txtDetainID.Text))
                    return; // Wait for user to enter new ID
            }

            if (string.IsNullOrWhiteSpace(txtDetainID.Text))
            {
                MessageBox.Show(this, "Please enter a Detain ID.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtDetainID.Text.Trim(), out int detainID))
            {
                MessageBox.Show(this, "Please enter a valid numeric Detain ID.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ===== BACKEND CALL: Find the detain record =====
            _currentDetainRecord = clsDetainedLicenses.FindByID(detainID);

            if (_currentDetainRecord == null)
            {
                MessageBox.Show(this, $"No detained license found with ID: {detainID}",
                    "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ===== VALIDATION: Check if already released =====
            if (_currentDetainRecord.IsReleased)
            {
                MessageBox.Show(this,
                    $"This detained license (ID: {detainID}) has already been released on {_currentDetainRecord.ReleaseDate:dd/MM/yyyy}.\n\n" +
                    "You cannot release a license that is already released.",
                    "Already Released", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                _currentDetainRecord = null;
                return;
            }

            // ===== VALIDATION: Check if the license is actually detained =====
            if (!clsDetainedLicenses.IsLicenseDetained(_currentDetainRecord.LicenseID))
            {
                MessageBox.Show(this,
                    $"License ID {_currentDetainRecord.LicenseID} is not currently detained.",
                    "Not Detained", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                _currentDetainRecord = null;
                return;
            }

            // ===== Populate Driver License Info =====
            if (_currentDetainRecord.LicenseInfo != null)
            {
                var lic = _currentDetainRecord.LicenseInfo;
                lblClassValue.Text = lic.ClassName;
                lblLicenseIdValue.Text = lic.LicenseID.ToString();
                lblIssueDateValue.Text = lic.IssueDate.ToString("dd/MM/yyyy");
                lblIssueReasonValue.Text = lic.IssueReasonText;
                lblNotesValue.Text = string.IsNullOrWhiteSpace(lic.Notes) ? "No Notes" : lic.Notes;
                lblIsActiveValue.Text = lic.IsActive ? "Yes" : "No";
                lblExpDateValue.Text = lic.ExpirationDate.ToString("dd/MM/yyyy");
            }

            // ===== Populate Person/Driver Info =====
            if (_currentDetainRecord.PersonInfo != null)
            {
                var person = _currentDetainRecord.PersonInfo;
                lblNameValue.Text = person.FullName;
                lblNationalNoValue.Text = person.NationalNo;
                lblGenderValue.Text = person.GenderText;
                lblDobValue.Text = person.DateOfBirth.ToString("dd/MM/yyyy");
            }

            if (_currentDetainRecord.DriverInfo != null)
            {
                lblDriverIdValue.Text = _currentDetainRecord.DriverInfo.DriverID.ToString();
            }

            // Is Detained? = YES (we already validated this)
            lblIsDetainedValue.Text = "Yes";
            lblIsDetainedValue.ForeColor = ColorClose;

            // Load driver photo if exists
            if (_currentDetainRecord.PersonInfo != null &&
                !string.IsNullOrWhiteSpace(_currentDetainRecord.PersonInfo.ImagePath))
            {
                try
                {
                    picDriver.Image = Image.FromFile(_currentDetainRecord.PersonInfo.ImagePath);
                    lblPicPlaceholder.Visible = false;
                }
                catch
                {
                    lblPicPlaceholder.Visible = true;
                }
            }
            else
            {
                lblPicPlaceholder.Visible = true;
            }

            // ===== Populate Detain Info (read-only) =====
            lblDetainIdValue.Text = _currentDetainRecord.DetainID.ToString();
            lblDetainLicenseIdValue.Text = _currentDetainRecord.LicenseID.ToString();
            lblDetainDateValue.Text = _currentDetainRecord.DetainDate.ToString("dd/MM/yyyy");
            lblFineFeesValue.Text = _currentDetainRecord.FineFees.ToString("F2");

            // Get "Created By" user name
            var createdByUser = clsUser.FindByID(_currentDetainRecord.CreatedByUserID);
            lblCreatedByValue.Text = createdByUser?.UserName ?? $"UserID-{_currentDetainRecord.CreatedByUserID}";

            // ===== Enable release controls =====
            // txtDetainID stays editable for re-search!
            chkFinesPaid.Enabled = true;
            BtnRelease.Enabled = true;
            BtnRelease.FillColor = ColorAccent;
            BtnRelease.ForeColor = ColorAccentDark;
        }

        /// <summary>
        /// Release the detained license after confirming fines are paid.
        /// Creates a release application and updates the detain record.
        /// </summary>
        private void BtnRelease_Click(object sender, EventArgs e)
        {
            if (_currentDetainRecord == null)
            {
                MessageBox.Show(this, "No detain record loaded. Please search first.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!chkFinesPaid.Checked)
            {
                MessageBox.Show(this,
                    "Please confirm the fines have been paid before releasing this license.",
                    "Fines Payment Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                chkFinesPaid.Focus();
                return;
            }

            DialogResult confirm = MessageBox.Show(this,
                $"Are you sure you want to release License ID {_currentDetainRecord.LicenseID}?\n\n" +
                $"Fine Fees: {_currentDetainRecord.FineFees:F2}\n" +
                $"Detain Date: {_currentDetainRecord.DetainDate:dd/MM/yyyy}",
                "Confirm Release",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            // ===== STEP 1: Create Release Application (ApplicationTypeID = 5 for "Release Detained License") =====
            int releaseAppTypeID = 5; // "Release Detained License" application type
            decimal releaseFees = 0;  // Usually no fees for release, or get from ApplicationTypes

            // Get fees from database if available
            var appType = clsApplicationTypes.FindByID(releaseAppTypeID);
            if (appType != null)
                releaseFees = appType.ApplicationFees;

            int releaseApplicationID = clsApplications.AddNewApplication(
                applicantPersonID: _currentDetainRecord.PersonInfo?.PersonID ?? -1,
                applicationDate: DateTime.Now,
                applicationTypeID: releaseAppTypeID,
                applicationStatus: (int)clsApplications.enApplicationStatus.Completed,
                lastStatusDate: DateTime.Now,
                paidFees: releaseFees,
                createdByUserID: clsGlobalUser.CurrentUser?.UserID ?? 1
            );

            if (releaseApplicationID <= 0)
            {
                MessageBox.Show(this, "Failed to create release application.",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ===== STEP 2: Release the detained license in database =====
            bool released = clsDetainedLicenses.ReleaseDetainedLicense(
                detainID: _currentDetainRecord.DetainID,
                releaseDate: DateTime.Now,
                releasedByUserID: clsGlobalUser.CurrentUser?.UserID ?? 1,
                releaseApplicationID: releaseApplicationID
            );

            if (!released)
            {
                MessageBox.Show(this, "Failed to release the detained license in database.",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ===== STEP 3: Update UI with release info =====
            lblReleaseIdValue.Text = releaseApplicationID.ToString();
            lblReleaseDateValue.Text = DateTime.Now.ToString("dd/MM/yyyy");

            var releasedByUser = clsGlobalUser.CurrentUser;
            lblReleasedByValue.Text = releasedByUser?.UserName ?? "Unknown";

            // Update status labels
            lblIsDetainedValue.Text = "No";
            lblIsDetainedValue.ForeColor = ColorValue;
            lblIsActiveValue.Text = "Yes";

            // Enable release history link
            lnkShowReleaseHistory.Enabled = true;

            // Disable release controls but KEEP txtDetainID editable for re-search
            BtnRelease.Enabled = false;
            BtnRelease.FillColor = ColorDisabled;
            BtnRelease.ForeColor = ColorDisabledText;
            chkFinesPaid.Enabled = false;

            // Clear the current record so next search starts fresh
            _currentDetainRecord = null;
            txtDetainID.Text = "";
            txtDetainID.Focus();

            MessageBox.Show(this,
                $"License has been successfully released!\n\n" +
                $"Release Application ID: {releaseApplicationID}",
                "Release Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnHeaderClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AllowOnlyDigits_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        #endregion
    }
}