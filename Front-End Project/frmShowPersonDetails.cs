using Back_End_Project;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Front_End_Project
{
    public partial class frmShowPersonDetails : Form
    {
        // Dark Theme Colors
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color labelColor = Color.Gray;

        private int _personID = -1;

        // Default constructor (for design-time)
        public frmShowPersonDetails()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;

            CustomizeUI();
            LoadTestData();
        }

        // Constructor with PersonID
        public frmShowPersonDetails(int personID)
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;

            _personID = personID;

            CustomizeUI();
            LoadPersonData();
        }

        private void CustomizeUI()
        {
            // Header & Content Panels - Make Transparent/Seamless
            pnlHeader.FillColor = Color.Transparent;
            pnlContent.FillColor = Color.Transparent;

            lblTitle.ForeColor = accentColor;
            lblSectionTitle.ForeColor = labelColor;

            // Red Close Button
            btnClose.FillColor = Color.Red;
            btnClose.ForeColor = Color.White;
            btnClose.HoverState.FillColor = Color.DarkRed;

            // Edit Link Styling
            lblEditLink.ForeColor = accentColor;
            lblEditLink.Font = new Font("Segoe UI", 9, FontStyle.Underline);
            lblEditLink.Cursor = Cursors.Hand;

            // Image Panel Styling (Cyan Border)
            pnlImage.FillColor = Color.Transparent;
            pnlImage.BorderColor = accentColor;
            pnlImage.BorderThickness = 2;
            pnlImage.BorderRadius = 10;

            // Apply Transparent Background to ALL Value Labels
            StyleValueLabel(lblPersonIDVal); StyleValueLabel(lblNameVal);
            StyleValueLabel(lblNationalNoVal); StyleValueLabel(lblDOBVal);
            StyleValueLabel(lblGenderVal); StyleValueLabel(lblPhoneVal);
            StyleValueLabel(lblEmailVal); StyleValueLabel(lblCountryVal);
            StyleValueLabel(lblAddressVal);

            // Apply Transparent Background to ALL Field Name Labels
            StyleFieldLabel(lblPersonID); StyleFieldLabel(lblName);
            StyleFieldLabel(lblNationalNo); StyleFieldLabel(lblDOB);
            StyleFieldLabel(lblGender); StyleFieldLabel(lblPhone);
            StyleFieldLabel(lblEmail); StyleFieldLabel(lblCountry);
            StyleFieldLabel(lblAddress);
        }

        private void StyleValueLabel(Label lbl)
        {
            lbl.BackColor = Color.Transparent;
            lbl.ForeColor = textColor;
            lbl.Font = new Font("Segoe UI", 10, FontStyle.Regular);
        }

        private void StyleFieldLabel(Label lbl)
        {
            lbl.BackColor = Color.Transparent;
            lbl.ForeColor = labelColor;
            lbl.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        }

        // --- LOAD REAL DATA FROM DATABASE ---
        private void LoadPersonData()
        {
            clsPeople person = clsPeople.FindPersonByID(_personID);

            if (person == null)
            {
                MessageBox.Show("Person not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblPersonIDVal.Text = person.PersonID.ToString();
            lblNameVal.Text = person.FullName;
            lblNationalNoVal.Text = person.NationalNo;
            lblDOBVal.Text = person.DateOfBirth.ToShortDateString();
            lblGenderVal.Text = person.GenderText;
            lblPhoneVal.Text = person.Phone;
            lblEmailVal.Text = person.Email;
            lblCountryVal.Text = person.Nationality;
            lblAddressVal.Text = person.Address;

            // Load image if exists
            if (!string.IsNullOrEmpty(person.ImagePath) && File.Exists(person.ImagePath))
            {
                picPerson.Image = Image.FromFile(person.ImagePath);
            }
            else
            {
                picPerson.Image = null; // Or set a default placeholder
            }
        }

        // --- TEST DATA (for design-time) ---
        private void LoadTestData()
        {
            lblPersonIDVal.Text = "1025";
            lblNameVal.Text = "Khalid Ali";
            lblNationalNoVal.Text = "n4";
            lblDOBVal.Text = "9/24/2005";
            lblGenderVal.Text = "Male";
            lblPhoneVal.Text = "566543";
            lblEmailVal.Text = "Kh@k.com";
            lblCountryVal.Text = "Jordan";
            lblAddressVal.Text = "Amman - Uni";
        }

        // --- EVENTS ---
        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void lblEditLink_Click(object sender, EventArgs e)
        {
            if (_personID > 0)
            {
                frmAddEditPerson editForm = new frmAddEditPerson(_personID);
                editForm.ShowDialog();

                // Refresh data after edit
                LoadPersonData();
            }
        }
    }
}