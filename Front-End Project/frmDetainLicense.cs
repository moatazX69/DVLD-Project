using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Back_End_Project;
using Label = System.Windows.Forms.Label;

namespace Front_End_Project
{
    public partial class frmDetainLicense : Form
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

        // Current data from database
        private clsLicense _currentLicense = null;
        private clsDriver _currentDriver = null;
        private clsPeople _currentPerson = null;
        private clsApplications _currentApplication = null;

        // Flags
        private bool _isLicenseFound = false;
        private bool _isDetained = false;

        public frmDetainLicense()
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

        /// <summary>Full reset — called only on form load.</summary>
        private void ResetToInitialState()
        {
            txtLicenseID.Enabled = true;
            txtLicenseID.ReadOnly = false;
            txtLicenseID.Text = "";

            ClearAllData();
        }

        /// <summary>Clears all data labels but KEEPS the search textbox value.</summary>
        private void ClearAllData()
        {
            SetDriverInfoPlaceholders();
            SetDetainInfoPlaceholders();

            picDriver.Image = null;
            lblPicPlaceholder.Visible = true;

            BtnDetain.Enabled = false;
            BtnDetain.FillColor = ColorDisabled;
            BtnDetain.ForeColor = ColorDisabledText;

            txtFineFees.Enabled = false;
            txtFineFees.Text = "";

            lnkShowDetainHistory.Enabled = false;

            _currentLicense = null;
            _currentDriver = null;
            _currentPerson = null;
            _currentApplication = null;
            _isLicenseFound = false;
            _isDetained = false;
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
        }

        private void SetDetainInfoPlaceholders()
        {
            lblDetainIdValue.Text = Placeholder;
            lblDetainLicenseIdValue.Text = Placeholder;
            lblDetainDateValue.Text = Placeholder;
            lblCreatedByValue.Text = Placeholder;
        }

        #endregion

        #region Search License from Database

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLicenseID.Text))
            {
                MessageBox.Show(this, "Please enter a License ID.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtLicenseID.Text.Trim(), out int licenseID))
            {
                MessageBox.Show(this, "License ID must be a valid number.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Clear previous data but KEEP the search text
            ClearAllData();

            // 1. Find license in database
            _currentLicense = clsLicense.FindByID(licenseID);

            if (_currentLicense == null)
            {
                MessageBox.Show(this, $"License ID '{licenseID}' not found in the database.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. VALIDATION: License must be Active
            if (!_currentLicense.IsActive)
            {
                MessageBox.Show(this,
                    "This license is NOT active.\n\nYou cannot detain an inactive license.\n" +
                    "Inactive licenses cannot be used or detained.",
                    "License Inactive",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Show info but disable everything — keep textbox editable for new search
                FillDriverInfoFromDatabase();
                lblIsActiveValue.ForeColor = ColorClose;
                return;
            }

            // 3. Get Driver info
            _currentDriver = clsDriver.FindByID(_currentLicense.DriverID);
            if (_currentDriver == null)
            {
                MessageBox.Show(this, "Driver information not found for this license.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4. Get Person info
            _currentPerson = clsPeople.FindPersonByID(_currentDriver.PersonID);
            if (_currentPerson == null)
            {
                MessageBox.Show(this, "Person information not found for this driver.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 5. Get Application info
            _currentApplication = clsApplications.FindByID(_currentLicense.ApplicationID);
            if (_currentApplication == null)
            {
                MessageBox.Show(this, "Application information not found for this license.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 6. Check if license is already detained
            if (clsDetainedLicenses.IsLicenseDetained(licenseID))
            {
                MessageBox.Show(this,
                    "This license is already detained.\nYou cannot detain it again.",
                    "Already Detained",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // Still show the info but disable detain
                FillDriverInfoFromDatabase();
                lblIsDetainedValue.Text = "Yes";
                lblIsDetainedValue.ForeColor = ColorClose;
                return;
            }

            // 7. Fill all labels with database data
            FillDriverInfoFromDatabase();

            // 8. Enable Detain button
            BtnDetain.Enabled = true;
            BtnDetain.FillColor = ColorAccent;
            BtnDetain.ForeColor = ColorAccentDark;
            txtFineFees.Enabled = true;
            _isLicenseFound = true;
        }

        private void FillDriverInfoFromDatabase()
        {
            if (_currentLicense == null || _currentPerson == null || _currentDriver == null)
                return;

            // --- Driver License Info ---
            lblClassValue.Text = _currentLicense.ClassName;
            lblNameValue.Text = _currentPerson.FullName;
            lblLicenseIdValue.Text = _currentLicense.LicenseID.ToString();
            lblNationalNoValue.Text = _currentPerson.NationalNo;
            lblGenderValue.Text = _currentPerson.GenderText;
            lblIssueDateValue.Text = _currentLicense.IssueDate.ToString("dd/MM/yyyy");
            lblIssueReasonValue.Text = _currentLicense.IssueReasonText;
            lblNotesValue.Text = string.IsNullOrWhiteSpace(_currentLicense.Notes) ? "No Notes" : _currentLicense.Notes;
            lblIsActiveValue.Text = _currentLicense.IsActive ? "Yes" : "No";
            lblIsActiveValue.ForeColor = _currentLicense.IsActive ? ColorAccent : ColorClose;
            lblDobValue.Text = _currentPerson.DateOfBirth.ToString("dd/MM/yyyy");
            lblDriverIdValue.Text = _currentLicense.DriverID.ToString();
            lblExpDateValue.Text = _currentLicense.ExpirationDate.ToString("dd/MM/yyyy");
            lblIsDetainedValue.Text = "No";
            lblIsDetainedValue.ForeColor = ColorAccent;

            // Load person photo
            LoadPersonPhoto();
        }

        private void LoadPersonPhoto()
        {
            if (_currentPerson == null || string.IsNullOrWhiteSpace(_currentPerson.ImagePath))
            {
                lblPicPlaceholder.Visible = true;
                picDriver.Image = null;
                return;
            }

            if (File.Exists(_currentPerson.ImagePath))
            {
                try
                {
                    picDriver.Image = Image.FromFile(_currentPerson.ImagePath);
                    lblPicPlaceholder.Visible = false;
                }
                catch
                {
                    lblPicPlaceholder.Visible = true;
                    picDriver.Image = null;
                }
            }
            else
            {
                lblPicPlaceholder.Visible = true;
                picDriver.Image = null;
            }
        }

        #endregion

        #region Detain License - Save to Database

        private void BtnDetain_Click(object sender, EventArgs e)
        {
            if (!_isLicenseFound || _currentLicense == null)
                return;

            // Double-check: license must be active (business rule)
            if (!_currentLicense.IsActive)
            {
                MessageBox.Show(this,
                    "This license is NOT active.\nYou cannot detain an inactive license.",
                    "License Inactive",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate fine fees
            if (string.IsNullOrWhiteSpace(txtFineFees.Text))
            {
                MessageBox.Show(this,
                    "Please enter the fine fee amount before detaining this license.",
                    "Fine Fees Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtFineFees.Focus();
                return;
            }

            if (!decimal.TryParse(txtFineFees.Text.Trim(), out decimal fineFees) || fineFees < 0)
            {
                MessageBox.Show(this,
                    "Please enter a valid fine fee amount.",
                    "Invalid Fine Fees",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtFineFees.Focus();
                return;
            }

            // Confirm
            DialogResult confirm = MessageBox.Show(this,
                "Are you sure you want to detain this license?\n\n" +
                $"License ID: {_currentLicense.LicenseID}\n" +
                $"Driver: {_currentPerson.FullName}\n" +
                $"Fine Fees: {fineFees:F2}",
                "Confirm Detain",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            // Get current user ID
            int currentUserID = clsGlobalUser.CurrentUser != null ? clsGlobalUser.CurrentUser.UserID : 1;

            // Save to database
            int newDetainID = clsDetainedLicenses.AddNewDetainedLicense(
                _currentLicense.LicenseID,
                DateTime.Now,
                fineFees,
                currentUserID
            );

            if (newDetainID == -1)
            {
                MessageBox.Show(this,
                    "Failed to detain the license. Please try again.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // Update UI with the new detain info
            lblDetainIdValue.Text = newDetainID.ToString();
            lblDetainLicenseIdValue.Text = _currentLicense.LicenseID.ToString();
            lblDetainDateValue.Text = DateTime.Now.ToString("dd/MM/yyyy");

            string createdBy = clsGlobalUser.CurrentUser != null ? clsGlobalUser.CurrentUser.UserName : "Unknown";
            lblCreatedByValue.Text = createdBy;

            _isDetained = true;

            // Update Is Detained? label
            lblIsDetainedValue.Text = "Yes";
            lblIsDetainedValue.ForeColor = ColorClose;

            // Disable detain button
            BtnDetain.Enabled = false;
            BtnDetain.FillColor = ColorDisabled;
            BtnDetain.ForeColor = ColorDisabledText;
            txtFineFees.Enabled = false;

            // Enable detain history link
            lnkShowDetainHistory.Enabled = true;

            MessageBox.Show(this,
                "License Detained Successfully!\n\n" +
                $"Detain ID: {newDetainID}\n" +
                $"License ID: {_currentLicense.LicenseID}\n" +
                $"Fine Fees: {fineFees:F2}\n" +
                $"Detain Date: {DateTime.Now:dd/MM/yyyy}",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        #endregion

        #region Other Event Handlers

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