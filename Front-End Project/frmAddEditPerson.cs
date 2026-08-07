using Back_End_Project;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Front_End_Project
{
    public partial class frmAddEditPerson : Form
    {
        // Dark Theme Colors
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color inputBg = Color.FromArgb(20, 30, 50);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color errorColor = Color.FromArgb(255, 80, 80);
        private readonly Color labelGray = Color.FromArgb(150, 160, 180);

        // Mode: true = Add, false = Edit
        public bool IsAddMode { get; set; } = true;
        public int PersonID { get; set; } = -1;

        private string _selectedImagePath = "";
        private DataTable _countriesTable;

        private bool isDragging = false;
        private Point dragCursorPoint, dragFormPoint;

        public frmAddEditPerson()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;
            this.Size = new Size(900, 620);

            CustomizeUI();
            SetupDateValidation();
            SetupEvents();
            LoadCountriesFromDatabase();
        }

        // Constructor for Edit Mode
        public frmAddEditPerson(int personID)
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;
            this.Size = new Size(900, 620);

            IsAddMode = false;
            PersonID = personID;

            CustomizeUI();
            SetupDateValidation();
            SetupEvents();
            LoadCountriesFromDatabase();
            LoadPersonData();
        }

        // ============================================
        // LOAD COUNTRIES FROM DATABASE
        // ============================================
        private void LoadCountriesFromDatabase()
        {
            cmbCountry.Items.Clear();
            _countriesTable = clsPeople.GetAllCountries();

            foreach (DataRow row in _countriesTable.Rows)
            {
                cmbCountry.Items.Add(row["CountryName"].ToString());
            }

            if (cmbCountry.Items.Count > 0)
                cmbCountry.SelectedIndex = 0;
        }

        // Get CountryID from selected country name
        private int GetSelectedCountryID()
        {
            if (cmbCountry.SelectedIndex < 0 || _countriesTable == null)
                return -1;

            string selectedCountry = cmbCountry.SelectedItem.ToString();

            foreach (DataRow row in _countriesTable.Rows)
            {
                if (row["CountryName"].ToString() == selectedCountry)
                {
                    return Convert.ToInt32(row["CountryID"]);
                }
            }
            return -1;
        }

        // ============================================
        // LOAD PERSON DATA (Edit Mode)
        // ============================================
        private void LoadPersonData()
        {
            clsPeople person = clsPeople.FindPersonByID(PersonID);

            if (person == null)
            {
                MessageBox.Show("Person not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtFirstName.Text = person.FirstName;
            txtSecondName.Text = person.SecondName;
            txtThirdName.Text = person.ThirdName;
            txtLastName.Text = person.LastName;
            txtNationalNo.Text = person.NationalNo;
            dtpDateOfBirth.Value = person.DateOfBirth;

            if (person.Gendor == 0)
                radMale.Checked = true;
            else
                radFemale.Checked = true;

            txtPhone.Text = person.Phone;
            txtEmail.Text = person.Email;
            txtAddress.Text = person.Address;

            // Select country in combo
            for (int i = 0; i < cmbCountry.Items.Count; i++)
            {
                if (_countriesTable.Rows[i]["CountryName"].ToString() == person.Nationality)
                {
                    cmbCountry.SelectedIndex = i;
                    break;
                }
            }

            // Load image if exists
            if (!string.IsNullOrEmpty(person.ImagePath) && File.Exists(person.ImagePath))
            {
                picPerson.Image = Image.FromFile(person.ImagePath);
                _selectedImagePath = person.ImagePath;
                lblSetImage.Text = "Change Image";
            }
        }

        private void CustomizeUI()
        {
            // --- HEADER PANEL ---
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 60;
            pnlHeader.FillColor = panelColor;
            pnlHeader.BackColor = panelColor;

            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = accentColor;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(25, 18);

            // Close Button
            btnClose.FillColor = Color.Transparent;
            btnClose.ForeColor = Color.White;
            btnClose.Text = "✕";
            btnClose.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnClose.TextAlign = HorizontalAlignment.Center;
            btnClose.HoverState.FillColor = Color.Red;
            btnClose.BorderRadius = 4;
            btnClose.Size = new Size(35, 35);
            btnClose.Location = new Point(850, 12);
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // --- CONTENT PANEL ---
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.FillColor = Color.Transparent;
            pnlContent.BackColor = Color.Transparent;
            pnlContent.Padding = new Padding(30, 20, 30, 20);

            // --- SECTION LABELS ---
            StyleSectionLabel(lblFirst, "First Name");
            StyleSectionLabel(lblSecond, "Second Name");
            StyleSectionLabel(lblThird, "Third Name");
            StyleSectionLabel(lblLast, "Last Name");
            StyleSectionLabel(lblNationalNo, "National No:");
            StyleSectionLabel(lblDOB, "Date Of Birth:");
            StyleSectionLabel(lblGender, "Gender:");
            StyleSectionLabel(lblPhone, "Phone:");
            StyleSectionLabel(lblEmail, "Email:");
            StyleSectionLabel(lblCountry, "Country:");
            StyleSectionLabel(lblAddress, "Address:");

            // --- TEXT INPUTS ---
            StyleInput(txtFirstName, "First Name");
            StyleInput(txtSecondName, "Second Name");
            StyleInput(txtThirdName, "Third Name");
            StyleInput(txtLastName, "Last Name");
            StyleInput(txtNationalNo, "National Number");
            StyleInput(txtPhone, "Phone Number");
            StyleInput(txtEmail, "example@gmail.com");
            StyleInput(txtAddress, "Enter full address...");

            // --- DATE PICKER ---
            dtpDateOfBirth.FillColor = inputBg;
            dtpDateOfBirth.ForeColor = textColor;
            dtpDateOfBirth.BorderColor = borderColor;
            dtpDateOfBirth.BorderRadius = 6;
            dtpDateOfBirth.Font = new Font("Segoe UI", 10);
            dtpDateOfBirth.Format = DateTimePickerFormat.Short;
            dtpDateOfBirth.TextOffset = new Point(5, 0);

            // --- COMBO BOX ---
            cmbCountry.FillColor = inputBg;
            cmbCountry.ForeColor = textColor;
            cmbCountry.BorderColor = borderColor;
            cmbCountry.BorderRadius = 6;
            cmbCountry.Font = new Font("Segoe UI", 10);
            cmbCountry.ItemHeight = 30;
            cmbCountry.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCountry.TextOffset = new Point(5, 0);

            // --- GENDER RADIO BUTTONS ---
            radMale.ForeColor = textColor;
            radFemale.ForeColor = textColor;
            radMale.Font = new Font("Segoe UI", 10);
            radFemale.Font = new Font("Segoe UI", 10);
            radMale.CheckedState.FillColor = accentColor;
            radFemale.CheckedState.FillColor = accentColor;
            radMale.UncheckedState.BorderColor = borderColor;
            radFemale.UncheckedState.BorderColor = borderColor;
            radMale.UncheckedState.FillColor = inputBg;
            radFemale.UncheckedState.FillColor = inputBg;
            radMale.Size = new Size(80, 24);
            radFemale.Size = new Size(80, 24);

            // --- IMAGE SECTION ---
            pnlImage.FillColor = inputBg;
            pnlImage.BorderColor = borderColor;
            pnlImage.BorderRadius = 10;
            pnlImage.BorderThickness = 1;

            picPerson.SizeMode = PictureBoxSizeMode.Zoom;
            picPerson.BackColor = Color.Transparent;
            picPerson.ImageRotate = 0F;
            picPerson.BorderRadius = 8;
            picPerson.FillColor = Color.Transparent;

            lblSetImage.ForeColor = accentColor;
            lblSetImage.Font = new Font("Segoe UI", 10, FontStyle.Underline);
            lblSetImage.Cursor = Cursors.Hand;
            lblSetImage.BackColor = Color.Transparent;
            lblSetImage.TextAlign = ContentAlignment.MiddleCenter;

            // --- BUTTONS ---
            btnSave.FillColor = accentColor;
            btnSave.ForeColor = darkBg;
            btnSave.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnSave.HoverState.FillColor = Color.FromArgb(80, 220, 190);
            btnSave.BorderRadius = 6;
            btnSave.Text = "Save";
            btnSave.Size = new Size(130, 42);

            btnCancel.FillColor = Color.Transparent;
            btnCancel.ForeColor = accentColor;
            btnCancel.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCancel.HoverState.FillColor = Color.FromArgb(51, 65, 85);
            btnCancel.HoverState.ForeColor = textColor;
            btnCancel.BorderColor = accentColor;
            btnCancel.BorderThickness = 1;
            btnCancel.BorderRadius = 6;
            btnCancel.Text = "Cancel";
            btnCancel.Size = new Size(130, 42);

            // --- FOOTER ---
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Height = 70;
            pnlFooter.FillColor = panelColor;
            pnlFooter.BackColor = panelColor;

            // --- ERROR LABEL ---
            lblError.ForeColor = errorColor;
            lblError.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblError.BackColor = Color.Transparent;
            lblError.Visible = false;
            lblError.AutoSize = true;
            lblError.Location = new Point(30, 10);
        }

        private void StyleSectionLabel(Label lbl, string text)
        {
            lbl.Text = text;
            lbl.ForeColor = labelGray;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lbl.BackColor = Color.Transparent;
            lbl.AutoSize = true;
        }

        private void StyleInput(Guna.UI2.WinForms.Guna2TextBox txt, string placeholder)
        {
            txt.FillColor = inputBg;
            txt.ForeColor = textColor;
            txt.BorderColor = borderColor;
            txt.BorderRadius = 6;
            txt.FocusedState.BorderColor = accentColor;
            txt.HoverState.BorderColor = accentColor;
            txt.Font = new Font("Segoe UI", 10);
            txt.PlaceholderText = placeholder;
            txt.PlaceholderForeColor = Color.FromArgb(100, 110, 130);
            txt.TextOffset = new Point(5, 0);
            txt.Cursor = Cursors.IBeam;
        }

        private void SetupDateValidation()
        {
            DateTime maxAllowedDate = DateTime.Today.AddYears(-18);
            dtpDateOfBirth.MaxDate = maxAllowedDate;
            dtpDateOfBirth.MinDate = DateTime.Today.AddYears(-100);
            dtpDateOfBirth.Value = maxAllowedDate;
        }

        private void SetupEvents()
        {
            // Header drag
            pnlHeader.MouseDown += PnlHeader_MouseDown;
            pnlHeader.MouseMove += PnlHeader_MouseMove;
            pnlHeader.MouseUp += PnlHeader_MouseUp;

            // Clear error on text change
            txtFirstName.TextChanged += (s, e) => { txtFirstName.BorderColor = borderColor; ClearError(); };
            txtSecondName.TextChanged += (s, e) => { txtSecondName.BorderColor = borderColor; ClearError(); };
            txtThirdName.TextChanged += (s, e) => { txtThirdName.BorderColor = borderColor; ClearError(); };
            txtLastName.TextChanged += (s, e) => { txtLastName.BorderColor = borderColor; ClearError(); };
            txtNationalNo.TextChanged += (s, e) => { txtNationalNo.BorderColor = borderColor; ClearError(); };
            txtPhone.TextChanged += (s, e) => { txtPhone.BorderColor = borderColor; ClearError(); };
            txtEmail.TextChanged += (s, e) => { txtEmail.BorderColor = borderColor; ClearError(); };
            txtAddress.TextChanged += (s, e) => { txtAddress.BorderColor = borderColor; ClearError(); };
            radMale.CheckedChanged += (s, e) => ClearError();
            radFemale.CheckedChanged += (s, e) => ClearError();
            cmbCountry.SelectedIndexChanged += (s, e) => ClearError();

            // Phone: only digits allowed
            txtPhone.KeyPress += TxtPhone_KeyPress;
        }

        // --- DRAGGING ---
        private void PnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                dragCursorPoint = Cursor.Position;
                dragFormPoint = this.Location;
            }
        }

        private void PnlHeader_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(dif));
            }
        }

        private void PnlHeader_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        // --- BUTTON EVENTS ---
        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to close?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to cancel?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        // ============================================
        // SAVE BUTTON - WITH FULL VALIDATION
        // ============================================
        private void btnSave_Click(object sender, EventArgs e)
        {
            ClearError();

            // ========================================
            // VALIDATION: All required fields must be filled
            // ========================================
            if (!ValidateRequiredField(txtFirstName, "First Name")) return;
            if (!ValidateRequiredField(txtLastName, "Last Name")) return;
            if (!ValidateRequiredField(txtNationalNo, "National Number")) return;
            if (!ValidateRequiredField(txtPhone, "Phone")) return;
            if (!ValidateRequiredField(txtEmail, "Email")) return;
            if (!ValidateRequiredField(txtAddress, "Address")) return;

            // Validate Gender
            if (!ValidateGender()) return;

            // Validate Country selected
            if (cmbCountry.SelectedIndex < 0)
            {
                ShowError("Please select a country.");
                return;
            }

            // ========================================
            // VALIDATION: Email must end with @gmail.com
            // ========================================
            if (!ValidateEmail()) return;

            // ========================================
            // VALIDATION: Age must be 18+
            // ========================================
            if (dtpDateOfBirth.Value > DateTime.Today.AddYears(-18))
            {
                ShowError("Person must be at least 18 years old.");
                return;
            }

            // ========================================
            // GET VALUES FROM FORM
            // ========================================
            string nationalNo = txtNationalNo.Text.Trim();
            string firstName = txtFirstName.Text.Trim();
            string secondName = txtSecondName.Text.Trim();
            string thirdName = txtThirdName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            byte gendor = radMale.Checked ? (byte)0 : (byte)1;
            DateTime dateOfBirth = dtpDateOfBirth.Value;
            string address = txtAddress.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim().ToLower();
            int countryID = GetSelectedCountryID();

            // ========================================
            // VALIDATION: Phone must contain only digits
            // ========================================
            bool hasOnlyDigits = true;
            foreach (char c in phone)
            {
                if (!char.IsDigit(c))
                {
                    hasOnlyDigits = false;
                    break;
                }
            }

            if (!hasOnlyDigits)
            {
                txtPhone.BorderColor = errorColor;
                ShowError("Phone number must contain only digits (0-9).");
                txtPhone.Focus();
                return;
            }

            // ========================================
            // SAVE TO DATABASE
            // ========================================
            if (IsAddMode)
            {
                // ========================================
                // VALIDATION: NationalNo must be unique (Add mode only)
                // ========================================
                if (clsPeople.IsNationalNoExists(nationalNo))
                {
                    txtNationalNo.BorderColor = errorColor;
                    ShowError("National Number already exists. Please use a different one.");
                    txtNationalNo.Focus();
                    return;
                }

                int newPersonID = clsPeople.AddNewPerson(
                    nationalNo,
                    firstName,
                    secondName,
                    thirdName,
                    lastName,
                    gendor,
                    dateOfBirth,
                    address,
                    phone,
                    email,
                    countryID,
                    _selectedImagePath);

                if (newPersonID > 0)
                {
                    MessageBox.Show($"Person added successfully! Person ID: {newPersonID}", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    ShowError("Failed to add person. Please try again.");
                }
            }
            else
            {
                // ========================================
                // EDIT MODE: Update existing person
                // PersonID stays the same - cannot be edited
                // ========================================

                // In edit mode, check if NationalNo changed and if new one already exists
                clsPeople existingPerson = clsPeople.FindPersonByID(PersonID);
                if (existingPerson != null && existingPerson.NationalNo != nationalNo)
                {
                    if (clsPeople.IsNationalNoExists(nationalNo))
                    {
                        txtNationalNo.BorderColor = errorColor;
                        ShowError("National Number already exists. Please use a different one.");
                        txtNationalNo.Focus();
                        return;
                    }
                }

                bool isUpdated = clsPeople.UpdatePerson(
                    PersonID,           // Same ID - cannot be changed
                    nationalNo,
                    firstName,
                    secondName,
                    thirdName,
                    lastName,
                    gendor,
                    dateOfBirth,
                    address,
                    phone,
                    email,
                    countryID,
                    _selectedImagePath);

                if (isUpdated)
                {
                    MessageBox.Show("Person updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    ShowError("Failed to update person. Please try again.");
                }
            }
        }

        // --- VALIDATION METHODS ---
        private bool ValidateRequiredField(Guna.UI2.WinForms.Guna2TextBox txt, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(txt.Text))
            {
                txt.BorderColor = errorColor;
                txt.FocusedState.BorderColor = errorColor;
                ShowError(fieldName + " is required.");
                txt.Focus();
                return false;
            }
            txt.BorderColor = borderColor;
            txt.FocusedState.BorderColor = accentColor;
            return true;
        }

        private void TxtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow: digits (0-9), backspace, and control keys (like Ctrl+C, Ctrl+V)
            // Block: letters, special characters, spaces

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Block the character
            }
        }

        private bool ValidateEmail()
        {
            string email = txtEmail.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(email))
            {
                txtEmail.BorderColor = errorColor;
                ShowError("Email is required.");
                txtEmail.Focus();
                return false;
            }

            if (!email.EndsWith("@gmail.com"))
            {
                txtEmail.BorderColor = errorColor;
                txtEmail.FocusedState.BorderColor = errorColor;
                ShowError("Email must end with @gmail.com");
                txtEmail.Focus();
                return false;
            }

            txtEmail.BorderColor = borderColor;
            txtEmail.FocusedState.BorderColor = accentColor;
            return true;
        }

        private bool ValidateGender()
        {
            if (!radMale.Checked && !radFemale.Checked)
            {
                ShowError("Please select a gender.");
                return false;
            }
            return true;
        }

        private void ShowError(string message)
        {
            lblError.Text = "⚠ " + message;
            lblError.Visible = true;
        }

        private void ClearError()
        {
            lblError.Visible = false;
        }

        // --- IMAGE SELECTION ---
        private void lblSetImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select Person Image";
                openFileDialog.Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp;*.gif)|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All Files (*.*)|*.*";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Image img = Image.FromFile(openFileDialog.FileName);
                        picPerson.Image = img;
                        picPerson.SizeMode = PictureBoxSizeMode.Zoom;
                        lblSetImage.Text = "Change Image";

                        // Copy image to application folder and save path
                        string appImagesFolder = Path.Combine(Application.StartupPath, "PeopleImages");
                        if (!Directory.Exists(appImagesFolder))
                            Directory.CreateDirectory(appImagesFolder);

                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(openFileDialog.FileName);
                        string destPath = Path.Combine(appImagesFolder, fileName);
                        File.Copy(openFileDialog.FileName, destPath, true);

                        _selectedImagePath = destPath;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading image: " + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // --- FORM LOAD ---
        private void frmAddEditPerson_Load(object sender, EventArgs e)
        {
            if (IsAddMode)
            {
                lblTitle.Text = "Add New Person";
                this.Text = "Add New Person";
            }
            else
            {
                lblTitle.Text = "Edit Person";
                this.Text = "Edit Person";
            }
        }

        private void pnlImage_Paint(object sender, PaintEventArgs e) { }
        private void pnlHeader_Paint(object sender, PaintEventArgs e) { }
    }
}