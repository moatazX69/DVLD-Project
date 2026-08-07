using Back_End_Project;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace Front_End_Project
{
    public partial class frmShowLicense : Form
    {
        private int _localDrivingLicenseApplicationID = -1;
        private clsLocalDrivingLicenseApplications _localApp = null;
        private clsApplications _application = null;
        private clsLicense _license = null;
        private clsDriver _driver = null;
        private clsPeople _person = null;

        // Your system colors
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color valueColor = Color.FromArgb(148, 163, 184);

        // Default constructor
        public frmShowLicense()
        {
            InitializeComponent();
        }

        // Constructor with Local Driving License Application ID
        public frmShowLicense(int localDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _localDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
        }

        // Constructor with License ID directly
        public frmShowLicense(int licenseID, bool byLicenseID)
        {
            InitializeComponent();
            if (byLicenseID)
            {
                _license = clsLicense.FindByID(licenseID);
                if (_license != null)
                {
                    _application = clsApplications.FindByID(_license.ApplicationID);
                    if (_application != null)
                    {
                        _localApp = FindLocalAppByApplicationID(_license.ApplicationID);
                        if (_localApp != null)
                            _localDrivingLicenseApplicationID = _localApp.LocalDrivingLicenseApplicationID;
                    }
                }
            }
            else
            {
                _localDrivingLicenseApplicationID = licenseID;
            }
        }

        private void frmShowLicense_Load(object sender, EventArgs e)
        {
            if (_localDrivingLicenseApplicationID > 0)
            {
                LoadLicenseInfo();
            }
            else
            {
                MessageBox.Show("No License Application ID provided.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private clsLocalDrivingLicenseApplications FindLocalAppByApplicationID(int applicationID)
        {
            DataTable dt = clsLocalDrivingLicenseApplications.GetAllLocalDrivingLicenseApplications();
            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    int localAppID = Convert.ToInt32(row["L.D.L.AppID"]);
                    var localApp = clsLocalDrivingLicenseApplications.FindByID(localAppID);
                    if (localApp != null && localApp.ApplicationID == applicationID)
                        return localApp;
                }
            }
            return null;
        }

        private void LoadLicenseInfo()
        {
            _localApp = clsLocalDrivingLicenseApplications.FindByID(_localDrivingLicenseApplicationID);
            if (_localApp == null)
            {
                MessageBox.Show("Local Driving License Application not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _application = _localApp.ApplicationInfo;
            if (_application == null)
            {
                MessageBox.Show("Application not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _license = clsLicense.FindByApplicationID(_application.ApplicationID);
            if (_license == null)
            {
                MessageBox.Show("License not found for this application.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _driver = clsDriver.FindByID(_license.DriverID);
            if (_driver == null)
            {
                MessageBox.Show("Driver not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _person = clsPeople.FindPersonByID(_driver.PersonID);
            if (_person == null)
            {
                MessageBox.Show("Person not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            FillLicenseInfo();
        }

        private void FillLicenseInfo()
        {
            // === License Class ===
            lblClassValue.Text = _license.ClassName;
            lblClassValue.ForeColor = valueColor;

            // === Person Name (in red color like screenshot) ===
            lblNameValue.Text = _person.FullName;
            lblNameValue.ForeColor = Color.FromArgb(220, 53, 69);

            // === License ID ===
            lblLicenseIDValue.Text = _license.LicenseID.ToString();
            lblLicenseIDValue.ForeColor = valueColor;

            // === Expiration Date - ENGLISH NUMBERS ONLY ===
            lblExpirationDateValue.Text = _license.ExpirationDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            lblExpirationDateValue.ForeColor = valueColor;

            // === Is Active ===
            lblIsActiveValue.Text = _license.IsActive ? "Yes" : "No";
            lblIsActiveValue.ForeColor = valueColor;

            // === Issue Reason ===
            lblIssueReasonValue.Text = _license.IssueReasonText;
            lblIssueReasonValue.ForeColor = valueColor;

            // === National No ===
            lblNationalNoValue.Text = _person.NationalNo;
            lblNationalNoValue.ForeColor = valueColor;

            // === Is Detained ===
            lblIsDetainedValue.Text = "No";
            lblIsDetainedValue.ForeColor = valueColor;

            // === Date of Birth - ENGLISH NUMBERS ONLY ===
            lblDateOfBirthValue.Text = _person.DateOfBirth.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            lblDateOfBirthValue.ForeColor = valueColor;

            // === Notes ===
            lblNotesValue.Text = string.IsNullOrWhiteSpace(_license.Notes) ? "No Notes" : _license.Notes;
            lblNotesValue.ForeColor = valueColor;

            // === Gender ===
            lblGenderValue.Text = _person.GenderText;
            lblGenderValue.ForeColor = valueColor;

            // === Driver ID ===
            lblDriverIDValue.Text = _driver.DriverID.ToString();
            lblDriverIDValue.ForeColor = valueColor;

            // === Issue Date - ENGLISH NUMBERS ONLY ===
            lblIssueDateValue.Text = _license.IssueDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            lblIssueDateValue.ForeColor = valueColor;

            // === Labels (titles) - accent color ===
            lblClass.ForeColor = accentColor;
            lblNameLabel.ForeColor = accentColor;
            lblLicenseID.ForeColor = accentColor;
            lblExpirationDate.ForeColor = accentColor;
            lblIsActive.ForeColor = accentColor;
            lblIssueReason.ForeColor = accentColor;
            lblNationalNo.ForeColor = accentColor;
            lblIsDetained.ForeColor = accentColor;
            lblDateOfBirth.ForeColor = accentColor;
            lblNotes.ForeColor = accentColor;
            lblGender.ForeColor = accentColor;
            lblDriverID.ForeColor = accentColor;
            lblIssueDate.ForeColor = accentColor;

            // === GroupBox ===
            gbDriverLicenseInfo.ForeColor = accentColor;

            // === Person Image ===
            LoadPersonImage();
        }

        private void LoadPersonImage()
        {
            string imagePath = _person.ImagePath;

            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath))
            {
                string defaultImage = _person.Gendor == 1
                    ? @"C:\DVLD_Images\Female_Default.png"
                    : @"C:\DVLD_Images\Male_Default.png";

                if (File.Exists(defaultImage))
                {
                    picPersonImage.Image = Image.FromFile(defaultImage);
                }
                else
                {
                    picPersonImage.Image = CreatePlaceholderImage(_person.FirstName, _person.LastName);
                }
            }
            else
            {
                try
                {
                    using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                    {
                        picPersonImage.Image = Image.FromStream(fs);
                    }
                }
                catch
                {
                    picPersonImage.Image = CreatePlaceholderImage(_person.FirstName, _person.LastName);
                }
            }

            picPersonImage.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private Image CreatePlaceholderImage(string firstName, string lastName)
        {
            Bitmap bmp = new Bitmap(140, 170);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(30, 41, 59));

                using (Pen pen = new Pen(accentColor, 3))
                {
                    g.DrawEllipse(pen, 45, 30, 50, 50);
                    g.DrawArc(pen, 25, 80, 90, 70, 0, 180);
                }
            }
            return bmp;
        }

        // Custom paint for GroupBox border in accent color
        private void gbDriverLicenseInfo_Paint(object sender, PaintEventArgs e)
        {
            GroupBox box = sender as GroupBox;
            if (box != null)
            {
                using (Pen pen = new Pen(accentColor, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 10, box.Width - 1, box.Height - 11);
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
