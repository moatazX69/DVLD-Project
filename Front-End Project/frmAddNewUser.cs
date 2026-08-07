using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmAddNewUser : Form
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

        private bool canSwitchToLoginTab = false;
        private int foundPersonID = -1;
        private clsPeople foundPerson = null;

        public frmAddNewUser()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            SetupTabLocking();
            SetupValidation();
            ResetAllValueLabels();
        }

        private void SetupTabLocking()
        {
            tabControl.Selecting += (sender, e) =>
            {
                if (e.TabPage == tabPageLoginInfo && !canSwitchToLoginTab)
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

            txtUsername.TextChanged += (s, e) => CheckLoginCompletion();
            txtPassword.TextChanged += (s, e) => CheckLoginCompletion();
            txtConfirmPassword.TextChanged += (s, e) => CheckLoginCompletion();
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
            foundPerson = clsPeople.FindPersonByID(personID);

            if (foundPerson != null)
            {
                foundPersonID = foundPerson.PersonID;

                // Fill all labels with person data
                lblPersonIDVal.Text = foundPerson.PersonID.ToString();
                lblNameVal.Text = foundPerson.FullName;
                lblNationalNoVal.Text = foundPerson.NationalNo;
                lblDOBVal.Text = foundPerson.DateOfBirth.ToString("MM/dd/yyyy");
                lblGenderVal.Text = foundPerson.GenderText;
                lblPhoneVal.Text = foundPerson.Phone;
                lblEmailVal.Text = foundPerson.Email;
                lblCountryVal.Text = foundPerson.Nationality;
                lblAddressVal.Text = foundPerson.Address;

                // Load person image
                LoadPersonImage(foundPerson.ImagePath);

                // Style all value labels as known
                SetKnown(lblPersonIDVal); SetKnown(lblNameVal);
                SetKnown(lblNationalNoVal); SetKnown(lblDOBVal);
                SetKnown(lblGenderVal); SetKnown(lblPhoneVal);
                SetKnown(lblEmailVal); SetKnown(lblCountryVal);
                SetKnown(lblAddressVal);

                btnNext.Enabled = true;
                canSwitchToLoginTab = true;

                MessageBox.Show($"Person ID {personID} found successfully!\n\nName: {foundPerson.FullName}", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Person ID '{personID}' not found in the database.", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ResetAllValueLabels();
                btnNext.Enabled = false;
                canSwitchToLoginTab = false;
                foundPersonID = -1;
                foundPerson = null;
            }
        }

        private void LoadPersonImage(string imagePath)
        {
            // Clear previous image
            picPerson.Image = null;

            if (string.IsNullOrWhiteSpace(imagePath))
            {
                // No image path - show default based on gender
                picPerson.Image = GetDefaultPersonImage();
                return;
            }

            string fullPath = imagePath;

            // If path is relative, try to resolve it
            if (!Path.IsPathRooted(imagePath))
            {
                // Try common locations: application folder, or a known images folder
                string appPath = Application.StartupPath;
                fullPath = Path.Combine(appPath, imagePath);

                if (!File.Exists(fullPath))
                {
                    // Try Images subfolder
                    fullPath = Path.Combine(appPath, "Images", imagePath);
                }
            }

            if (File.Exists(fullPath))
            {
                try
                {
                    // Load image without locking the file
                    using (FileStream fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                    {
                        picPerson.Image = Image.FromStream(fs);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Image Load Error: " + ex.Message);
                    picPerson.Image = GetDefaultPersonImage();
                }
            }
            else
            {
                // File not found - show default
                picPerson.Image = GetDefaultPersonImage();
            }
        }

        private Image GetDefaultPersonImage()
        {
            // Return a default placeholder image based on gender
            // If no gender info, return a neutral default
            if (foundPerson != null)
            {
                if (foundPerson.Gendor == 1) // Female
                    return GetDefaultFemaleImage();
                else // Male or Unknown
                    return GetDefaultMaleImage();
            }
            return GetDefaultMaleImage();
        }

        private Image GetDefaultMaleImage()
        {
            // Create a simple default male avatar bitmap
            Bitmap bmp = new Bitmap(100, 100);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(40, 50, 70));

                // Draw circle background
                using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(60, 80, 120)))
                {
                    g.FillEllipse(bgBrush, 10, 10, 80, 80);
                }

                // Draw head
                using (SolidBrush headBrush = new SolidBrush(Color.FromArgb(200, 180, 150)))
                {
                    g.FillEllipse(headBrush, 30, 25, 40, 40);
                }

                // Draw body
                using (SolidBrush bodyBrush = new SolidBrush(Color.FromArgb(80, 120, 180)))
                {
                    g.FillEllipse(bodyBrush, 15, 60, 70, 50);
                }
            }
            return bmp;
        }

        private Image GetDefaultFemaleImage()
        {
            // Create a simple default female avatar bitmap
            Bitmap bmp = new Bitmap(100, 100);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(40, 50, 70));

                // Draw circle background
                using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(120, 60, 80)))
                {
                    g.FillEllipse(bgBrush, 10, 10, 80, 80);
                }

                // Draw head
                using (SolidBrush headBrush = new SolidBrush(Color.FromArgb(220, 190, 160)))
                {
                    g.FillEllipse(headBrush, 30, 25, 40, 40);
                }

                // Draw hair
                using (SolidBrush hairBrush = new SolidBrush(Color.FromArgb(80, 50, 30)))
                {
                    g.FillEllipse(hairBrush, 25, 15, 50, 35);
                }

                // Draw body
                using (SolidBrush bodyBrush = new SolidBrush(Color.FromArgb(180, 80, 120)))
                {
                    g.FillEllipse(bodyBrush, 15, 60, 70, 50);
                }
            }
            return bmp;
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

            // Clear image when resetting
            picPerson.Image = null;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tabControl.SelectedTab = tabPageLoginInfo;
        }

        private void CheckLoginCompletion()
        {
            bool hasUsername = !string.IsNullOrWhiteSpace(txtUsername.Text);
            bool hasPassword = !string.IsNullOrWhiteSpace(txtPassword.Text);
            bool hasConfirm = !string.IsNullOrWhiteSpace(txtConfirmPassword.Text);
            bool passwordsMatch = txtPassword.Text == txtConfirmPassword.Text;

            if (!string.IsNullOrEmpty(txtPassword.Text) && !string.IsNullOrEmpty(txtConfirmPassword.Text))
            {
                if (!passwordsMatch)
                {
                    txtConfirmPassword.BorderColor = errorColor;
                    txtConfirmPassword.FocusedState.BorderColor = errorColor;
                }
                else
                {
                    txtConfirmPassword.BorderColor = accentColor;
                    txtConfirmPassword.FocusedState.BorderColor = accentColor;
                }
            }
            else
            {
                txtConfirmPassword.BorderColor = borderColor;
                txtConfirmPassword.FocusedState.BorderColor = accentColor;
            }

            btnSave.Enabled = hasUsername && hasPassword && hasConfirm && passwordsMatch;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (foundPersonID == -1)
            {
                MessageBox.Show("No person selected. Please search first.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string userName = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            bool isActive = chkActive.Checked;

            // Check if username already exists
            if (clsUser.IsUserNameExists(userName))
            {
                MessageBox.Show($"Username '{userName}' already exists. Please choose a different username.",
                    "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            // Add new user to database
            int newUserID = clsUser.AddNewUser(foundPersonID, userName, password, isActive);

            if (newUserID > 0)
            {
                MessageBox.Show($"User saved successfully!\n\nUser ID: {newUserID}\nPerson ID: {foundPersonID}\nUsername: {userName}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to save user. Please try again.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void lblSetImage_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Image picker would open here.", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}