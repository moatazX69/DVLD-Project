using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmNewLocalLicense : Form
    {
        // Dark Theme Colors
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color textGray = Color.FromArgb(148, 163, 184);
        private readonly Color unknownColor = Color.FromArgb(100, 255, 218);
        private readonly Color inputBg = Color.FromArgb(30, 41, 59);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color errorColor = Color.FromArgb(255, 80, 80);

        private bool canSwitchToApplicationTab = false;
        private int foundPersonID = -1;
        private clsPeople foundPerson = null;

        public frmNewLocalLicense()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            SetupTabLocking();
            SetupValidation();
            LoadLicenseClasses();
            SetupApplicationInfo();
        }

        private void SetupApplicationInfo()
        {
            // Set today's real date (auto-updates every day)
            lblAppDateVal.Text = DateTime.Now.ToString("M/d/yyyy");

            // Set Created By from Global User
            if (clsGlobalUser.IsLoggedIn)
            {
                lblCreatedByVal.Text = clsGlobalUser.CurrentUser.UserName;
            }
            else
            {
                lblCreatedByVal.Text = "Unknown";
            }

            // D.L. Application ID is unknown until saved
            lblDLAppIDVal.Text = "[????]";

            // License class change event to update fees
            cmbLicenseClass.SelectedIndexChanged += CmbLicenseClass_SelectedIndexChanged;
        }

        private void LoadLicenseClasses()
        {
            cmbLicenseClass.Items.Clear();

            DataTable dt = clsLicenseClasses.GetAllLicenseClasses();

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    int id = Convert.ToInt32(row["LicenseClassID"]);
                    string name = row["ClassName"].ToString();
                    cmbLicenseClass.Items.Add(new LicenseClassItem(id, name));
                }

                // Select "Class 3 - Ordinary driving license" by default (index 2)
                if (cmbLicenseClass.Items.Count > 2)
                    cmbLicenseClass.SelectedIndex = 2;
                else if (cmbLicenseClass.Items.Count > 0)
                    cmbLicenseClass.SelectedIndex = 0;

                UpdateApplicationFees();
            }
        }

        private void CmbLicenseClass_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateApplicationFees();
        }

        // In your frmNewLocalLicense.cs, replace the UpdateApplicationFees method:
        private void UpdateApplicationFees()
        {
            // Application Fees comes from ApplicationTypes table (New Local Driving License = ID 1)
            clsApplicationTypes appType = clsApplicationTypes.FindByID(1);
            decimal applicationFees = appType?.ApplicationFees ?? 15;

            lblAppFeesVal.Text = applicationFees.ToString("0");
        }

        private void SetupTabLocking()
        {
            tabControl.Selecting += (sender, e) =>
            {
                if (e.TabPage == tabPageApplicationInfo && !canSwitchToApplicationTab)
                {
                    e.Cancel = true;
                }
            };
        }

        private void SetupValidation()
        {
            txtFilter.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                    txtFilter.BorderColor = errorColor;
                    txtFilter.FocusedState.BorderColor = errorColor;
                }
                else
                {
                    txtFilter.BorderColor = borderColor;
                    txtFilter.FocusedState.BorderColor = accentColor;
                }
            };
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchValue = txtFilter.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchValue))
            {
                MessageBox.Show("Please enter a Person ID.", "Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(searchValue, out int personID))
            {
                MessageBox.Show("Please enter a valid numeric Person ID.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SearchPersonFromDatabase(personID);
        }

        private void SearchPersonFromDatabase(int personID)
        {
            // Call backend to find person
            foundPerson = clsPeople.FindPersonByID(personID);

            if (foundPerson != null)
            {
                foundPersonID = personID;

                // Display person info
                lblPersonIDVal.Text = foundPerson.PersonID.ToString();
                lblNameVal.Text = foundPerson.FullName;
                lblNationalNoVal.Text = foundPerson.NationalNo;
                lblDOBVal.Text = foundPerson.DateOfBirth.ToString("M/d/yyyy");
                lblGenderVal.Text = foundPerson.GenderText;
                lblPhoneVal.Text = foundPerson.Phone;
                lblEmailVal.Text = foundPerson.Email;
                lblCountryVal.Text = foundPerson.Nationality;
                lblAddressVal.Text = foundPerson.Address;

                SetKnown(lblPersonIDVal); SetKnown(lblNameVal);
                SetKnown(lblNationalNoVal); SetKnown(lblDOBVal);
                SetKnown(lblGenderVal); SetKnown(lblPhoneVal);
                SetKnown(lblEmailVal); SetKnown(lblCountryVal);
                SetKnown(lblAddressVal);

                // Load person's image
                LoadPersonImage(foundPerson.ImagePath);

                btnNext.Enabled = true;
                canSwitchToApplicationTab = true;

                MessageBox.Show($"Person ID {personID} found successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Person ID '{personID}' not found in the database.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ResetAllValueLabels();
                ClearPersonImage();
                btnNext.Enabled = false;
                canSwitchToApplicationTab = false;
                foundPersonID = -1;
                foundPerson = null;
            }
        }

        private void LoadPersonImage(string imagePath)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
                {
                    picPerson.Image = Image.FromFile(imagePath);
                }
                else
                {
                    // Show default placeholder (empty or default image)
                    picPerson.Image = null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error loading image: " + ex.Message);
                picPerson.Image = null;
            }
        }

        private void ClearPersonImage()
        {
            picPerson.Image = null;
        }

        private void SetKnown(Label lbl)
        {
            lbl.ForeColor = textColor;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }

        private void SetUnknown(Label lbl)
        {
            lbl.ForeColor = unknownColor;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lbl.Text = "[????]";
        }

        private void ResetAllValueLabels()
        {
            Label[] vals = { lblPersonIDVal, lblNameVal, lblNationalNoVal, lblDOBVal,
                           lblGenderVal, lblPhoneVal, lblEmailVal, lblCountryVal, lblAddressVal };
            foreach (var lbl in vals)
            {
                SetUnknown(lbl);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tabControl.SelectedTab = tabPageApplicationInfo;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (foundPersonID == -1 || foundPerson == null)
            {
                MessageBox.Show("Please find a person first.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbLicenseClass.SelectedItem == null)
            {
                MessageBox.Show("Please select a license class.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!clsGlobalUser.IsLoggedIn)
            {
                MessageBox.Show("No user is logged in. Please login first.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Get selected license class
            LicenseClassItem selectedClass = (LicenseClassItem)cmbLicenseClass.SelectedItem;
            int licenseClassID = selectedClass.ID;

            // VALIDATION: Check if person already has an application for this license class
            bool hasExistingApplication = clsLocalDrivingLicenseApplications.IsPersonHasApplicationForClass(
                foundPersonID, licenseClassID);

            if (hasExistingApplication)
            {
                MessageBox.Show(
                    $"This person (ID: {foundPersonID}) already has an active application for {selectedClass.Name}.\n\n" +
                    $"Each person can only have one application per license class.",
                    "Duplicate Application",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // Get Application Type info from clsApplicationTypes (Application Fees = 15)
            clsApplicationTypes appType = clsApplicationTypes.FindByID(1); // ID 1 = New Local Driving License
            int applicationTypeID = appType?.ApplicationTypeID ?? 1;
            decimal applicationFees = appType?.ApplicationFees ?? 15; // This is what shows in lblAppFeesVal

            // Get current user info
            int createdByUserID = clsGlobalUser.CurrentUser.UserID;

            // Step 1: Add to Applications table
            DateTime today = DateTime.Now;
            int applicationStatus = (int)clsApplications.enApplicationStatus.New;

            int newApplicationID = clsApplications.AddNewApplication(
                foundPersonID,
                today,
                applicationTypeID,
                applicationStatus,
                today,
                applicationFees,    // PaidFees = Application Fees from ApplicationTypes (15)
                createdByUserID
            );

            if (newApplicationID == -1)
            {
                MessageBox.Show("Failed to save application. Please try again.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Step 2: Add to LocalDrivingLicenseApplications table
            int newLocalAppID = clsLocalDrivingLicenseApplications.AddNewLocalDrivingLicenseApplication(
                newApplicationID,
                licenseClassID
            );

            if (newLocalAppID == -1)
            {
                MessageBox.Show("Failed to save local driving license application. Please try again.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Update the UI with the new ID
            lblDLAppIDVal.Text = newLocalAppID.ToString();

            MessageBox.Show(
                $"Local Driving License Application saved successfully!\n\n" +
                $"D.L. Application ID: {newLocalAppID}\n" +
                $"Application ID: {newApplicationID}\n" +
                $"Person ID: {foundPersonID}\n" +
                $"License Class: {selectedClass.Name}\n" +
                $"Application Date: {today.ToString("M/d/yyyy")}\n" +
                $"Application Fees: {applicationFees}\n" +
                $"Created By: {clsGlobalUser.CurrentUser.UserName}",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        // In your frmNewLocalLicense.cs, replace the UpdateApplicationFees method:

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void lblSetImage_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Image picker would open here.", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }

    // Helper class for ComboBox items
    public class LicenseClassItem
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public LicenseClassItem(int id, string name)
        {
            ID = id;
            Name = name;
        }

        public override string ToString()
        {
            return Name;
        }
    }
}