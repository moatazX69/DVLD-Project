using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmIssueDrivingLicense : Form
    {
        // Dark theme colors
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color labelGray = Color.FromArgb(148, 163, 184);
        private readonly Color titleRed = Color.FromArgb(180, 40, 40);

        // Only the Local Driving License Application ID comes from outside
        private int _localDrivingLicenseApplicationID;

        // Fields to hold database data
        private int _applicationID;
        private int _applicantPersonID;
        private int _licenseClassID;
        private string _statusText;
        private decimal _fees;
        private string _applicationDate;
        private string _createdBy;
        private string _passedTests;
        private string _drivingClass;
        private string _applicantName;
        private int _createdByUserID;

        // Notes textbox reference for saving
        private TextBox txtNotes;

        public frmIssueDrivingLicense(int localDrivingLicenseApplicationID)
        {
            this._localDrivingLicenseApplicationID = localDrivingLicenseApplicationID;

            this.Size = new Size(900, 650);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;

            LoadDataFromDatabase();
            InitializeCustomComponents();
        }

        private void LoadDataFromDatabase()
        {
            // 1. Get Local Driving License Application from database
            clsLocalDrivingLicenseApplications localApp =
                clsLocalDrivingLicenseApplications.FindByID(_localDrivingLicenseApplicationID);

            if (localApp == null)
            {
                MessageBox.Show("Local Driving License Application not found in database.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _applicationID = localApp.ApplicationID;
            _licenseClassID = localApp.LicenseClassID;

            // 2. Get License Class Name
            if (localApp.LicenseClassInfo != null)
            {
                _drivingClass = localApp.LicenseClassInfo.ClassName;
            }
            else
            {
                _drivingClass = "Unknown";
            }

            // 3. Get Application Details
            clsApplications app = clsApplications.FindByID(_applicationID);
            if (app != null)
            {
                _applicantPersonID = app.ApplicantPersonID;
                _fees = app.PaidFees;
                _applicationDate = app.ApplicationDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

                switch (app.ApplicationStatus)
                {
                    case 1: _statusText = "New"; break;
                    case 2: _statusText = "Cancelled"; break;
                    case 3: _statusText = "Completed"; break;
                    default: _statusText = "Unknown"; break;
                }

                // 4. Get Applicant Name
                clsPeople person = clsPeople.FindPersonByID(app.ApplicantPersonID);
                if (person != null)
                {
                    _applicantName = person.FullName;
                }
                else
                {
                    _applicantName = "Unknown";
                }
            }
            else
            {
                _fees = 0;
                _applicationDate = DateTime.Now.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                _statusText = "Unknown";
                _applicantName = "Unknown";
            }

            // 5. Get Passed Tests Count
            int passedTestsCount = clsTestAppointments.GetPassedTestsCount(_localDrivingLicenseApplicationID);
            _passedTests = passedTestsCount + "/3";

            // 6. Created By = Current Logged-in User
            if (clsGlobalUser.IsLoggedIn && clsGlobalUser.CurrentUser != null)
            {
                _createdBy = clsGlobalUser.CurrentUser.UserName;
                _createdByUserID = clsGlobalUser.CurrentUser.UserID;
            }
            else
            {
                _createdBy = "Unknown";
                _createdByUserID = -1;
            }
        }

        private void InitializeCustomComponents()
        {
            // Close Window Header Button
            Button btnCloseHeader = new Button
            {
                Text = "\u2715",
                Size = new Size(35, 30),
                Location = new Point(855, 5),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnCloseHeader.FlatAppearance.BorderSize = 0;
            btnCloseHeader.Click += (s, e) => this.Close();
            this.Controls.Add(btnCloseHeader);

            // Main Title
            Label lblMainTitle = new Label
            {
                Text = "Issue Driver License For The First Time",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = titleRed,
                Location = new Point(0, 20),
                Size = new Size(900, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblMainTitle);

            // GroupBox 1: Driving License Application Info
            GroupBox gbAppInfo = new GroupBox
            {
                Text = "Driving License Application Info",
                Location = new Point(20, 80),
                Size = new Size(860, 130),
                ForeColor = accentColor,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = darkBg
            };

            gbAppInfo.Controls.Add(CreateLabel("D.L.App ID:", 20, 30, labelGray, false));
            gbAppInfo.Controls.Add(CreateValueLabel(_localDrivingLicenseApplicationID.ToString(), 140, 30));

            gbAppInfo.Controls.Add(CreateLabel("Applied For License:", 320, 30, labelGray, false));
            gbAppInfo.Controls.Add(CreateValueLabel(_drivingClass, 490, 30, 350));

            gbAppInfo.Controls.Add(CreateLabel("Passed Tests:", 320, 70, labelGray, false));
            gbAppInfo.Controls.Add(CreateValueLabel(_passedTests, 490, 70));

            this.Controls.Add(gbAppInfo);

            // GroupBox 2: Application Basic Info
            GroupBox gbBasicInfo = new GroupBox
            {
                Text = "Application Basic Info",
                Location = new Point(20, 230),
                Size = new Size(860, 220),
                ForeColor = accentColor,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                BackColor = darkBg
            };

            gbBasicInfo.Controls.Add(CreateLabel("ID:", 20, 30, labelGray, false));
            gbBasicInfo.Controls.Add(CreateValueLabel(_applicationID.ToString(), 140, 30));

            gbBasicInfo.Controls.Add(CreateLabel("Status:", 20, 70, labelGray, false));
            gbBasicInfo.Controls.Add(CreateValueLabel(_statusText, 140, 70));

            gbBasicInfo.Controls.Add(CreateLabel("Fees:", 20, 110, labelGray, false));
            gbBasicInfo.Controls.Add(CreateValueLabel(_fees.ToString("0.00"), 140, 110));

            gbBasicInfo.Controls.Add(CreateLabel("Applicant:", 20, 150, labelGray, false));
            gbBasicInfo.Controls.Add(CreateValueLabel(_applicantName, 140, 150, 300));

            gbBasicInfo.Controls.Add(CreateLabel("Date:", 460, 30, labelGray, false));
            gbBasicInfo.Controls.Add(CreateValueLabel(_applicationDate, 580, 30));

            gbBasicInfo.Controls.Add(CreateLabel("Created By:", 460, 70, labelGray, false));
            gbBasicInfo.Controls.Add(CreateValueLabel(_createdBy, 580, 70));

            this.Controls.Add(gbBasicInfo);

            // Notes Section
            Label lblNotes = new Label
            {
                Text = "Notes:",
                Location = new Point(25, 470),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = accentColor
            };
            this.Controls.Add(lblNotes);

            txtNotes = new TextBox
            {
                Location = new Point(25, 500),
                Size = new Size(850, 80),
                Multiline = true,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = textColor
            };
            this.Controls.Add(txtNotes);

            // Buttons
            Button btnClose = new Button
            {
                Text = "Close",
                Size = new Size(120, 40),
                Location = new Point(330, 600),
                FlatStyle = FlatStyle.Flat,
                ForeColor = textColor,
                BackColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(51, 65, 85);
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);

            Button btnIssue = new Button
            {
                Text = "\ud83d\udcbe Issue",
                Size = new Size(120, 40),
                Location = new Point(470, 600),
                FlatStyle = FlatStyle.Flat,
                ForeColor = darkBg,
                BackColor = accentColor,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnIssue.FlatAppearance.BorderSize = 0;
            btnIssue.Click += BtnIssue_Click;
            this.Controls.Add(btnIssue);
        }

        // ============================================
        // FIXED: Actually create Driver + License in database
        // ============================================
        private void BtnIssue_Click(object sender, EventArgs e)
        {
            // Step 1: Check if license already exists
            clsLicense existingLicense = clsLicense.FindByApplicationID(_applicationID);
            if (existingLicense != null)
            {
                MessageBox.Show("A license already exists for this application!", "Already Issued",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            // Step 2: Check if driver already exists for this person
            clsDriver driver = clsDriver.FindByPersonID(_applicantPersonID);
            int driverID;

            if (driver == null)
            {
                // Create new driver
                driverID = clsDriver.AddNewDriver(_applicantPersonID, _createdByUserID);
                if (driverID <= 0)
                {
                    MessageBox.Show("Failed to create driver record.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                driverID = driver.DriverID;
            }

            // Step 3: Get license class fees and validity
            clsLicenseClasses licenseClass = clsLicenseClasses.FindByID(_licenseClassID);
            decimal licenseFees = (licenseClass != null) ? licenseClass.ClassFees : 0;
            byte validityYears = (licenseClass != null) ? licenseClass.DefaultValidityLength : (byte)10;

            // Step 4: Calculate dates
            DateTime issueDate = DateTime.Now;
            DateTime expirationDate = issueDate.AddYears(validityYears);

            // Step 5: Create the license in database
            string notes = txtNotes != null ? txtNotes.Text.Trim() : "";
            if (string.IsNullOrWhiteSpace(notes))
                notes = null;

            int newLicenseID = clsLicense.AddNewLicense(
                _applicationID,
                driverID,
                _licenseClassID,
                issueDate,
                expirationDate,
                notes,
                licenseFees,
                true,           // IsActive
                1,              // IssueReason = FirstTime
                _createdByUserID
            );

            if (newLicenseID <= 0)
            {
                MessageBox.Show("Failed to create license record.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Step 6: Update application status to Completed (3)
            bool statusUpdated = clsApplications.UpdateApplicationStatus(_applicationID, 3);
            if (!statusUpdated)
            {
                MessageBox.Show("License created but failed to update application status.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Step 7: Lock all test appointments
            LockAllTestAppointments();

            MessageBox.Show($"License issued successfully!\nLicense ID: {newLicenseID}", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void LockAllTestAppointments()
        {
            // Get all test appointments for this local driving license application
            // and lock them (mark as completed)
            for (int testTypeID = 1; testTypeID <= 3; testTypeID++)
            {
                System.Data.DataTable dt = clsTestAppointments.GetTestAppointments(_localDrivingLicenseApplicationID, testTypeID);
                if (dt != null)
                {
                    foreach (System.Data.DataRow row in dt.Rows)
                    {
                        int appointmentID = Convert.ToInt32(row["Appointment ID"]);
                        clsTestAppointments.LockAppointment(appointmentID);
                    }
                }
            }
        }

        // Helper: Gray label
        private Label CreateLabel(string text, int x, int y, Color color, bool isBold)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                ForeColor = color,
                Font = new Font("Segoe UI", 10, isBold ? FontStyle.Bold : FontStyle.Regular),
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        // Helper: White value label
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
