using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmManageLocalLicenseApplications : Form
    {
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color textGray = Color.FromArgb(148, 163, 184);
        private readonly Color inputBg = Color.FromArgb(30, 41, 59);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color errorColor = Color.FromArgb(255, 80, 80);
        private readonly Color gridHeaderBg = Color.FromArgb(30, 41, 59);
        private readonly Color gridRowBg = Color.FromArgb(15, 23, 42);
        private readonly Color gridAltRowBg = Color.FromArgb(22, 30, 50);

        private DataTable applicationsTable;
        private DataView dataView;

        // Track which applications have issued licenses
        private System.Collections.Generic.HashSet<string> _issuedLicenses = new System.Collections.Generic.HashSet<string>();

        public frmManageLocalLicenseApplications()
        {
            InitializeComponent();
            GenerateTitleIcon();

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;

            LoadDataFromDatabase(); // <-- CONNECTED TO BACKEND
            SetupDataGridView();
            SetupFilter();
            SetupValidation();
            UpdateRecordCount();
        }

        private void LoadDataFromDatabase()
        {
            // Call backend to get all local driving license applications from database
            applicationsTable = clsLocalDrivingLicenseApplications.GetAllLocalDrivingLicenseApplications();

            if (applicationsTable == null)
            {
                MessageBox.Show("Error loading data from database.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                applicationsTable = new DataTable();
            }

            dataView = applicationsTable.DefaultView;
            dgvApplications.DataSource = dataView;
        }

        private void GenerateTitleIcon()
        {
            Bitmap titleIcon = new Bitmap(80, 80);
            using (Graphics g = Graphics.FromImage(titleIcon))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                Color docColor1 = Color.FromArgb(120, 160, 200);
                Color docColor2 = Color.FromArgb(100, 140, 180);
                Color gearColor = Color.FromArgb(180, 140, 100);

                using (Pen pen1 = new Pen(docColor1, 2.5f))
                {
                    g.DrawRectangle(pen1, 15, 5, 40, 55);
                    g.DrawLine(pen1, 22, 15, 48, 15);
                    g.DrawLine(pen1, 22, 25, 48, 25);
                }
                using (Pen pen2 = new Pen(docColor2, 2.5f))
                {
                    g.DrawRectangle(pen2, 30, 20, 40, 55);
                    g.DrawLine(pen2, 37, 30, 63, 30);
                }
                using (Pen gearPen = new Pen(gearColor, 2f))
                {
                    int cx = 62, cy = 62, r = 15;
                    g.DrawEllipse(gearPen, cx - r, cy - r, r * 2, r * 2);
                }
            }
            this.picTitle.Image = titleIcon;
        }

        private void SetupDataGridView()
        {
            dgvApplications.AllowUserToAddRows = false;
            dgvApplications.AllowUserToDeleteRows = false;
            dgvApplications.AllowUserToResizeRows = false;
            dgvApplications.ReadOnly = true;
            dgvApplications.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvApplications.MultiSelect = false;
            dgvApplications.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApplications.BorderStyle = BorderStyle.None;
            dgvApplications.BackgroundColor = darkBg;
            dgvApplications.GridColor = borderColor;
            dgvApplications.RowHeadersVisible = false;
            dgvApplications.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvApplications.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvApplications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvApplications.ColumnHeadersDefaultCellStyle.BackColor = gridHeaderBg;
            dgvApplications.ColumnHeadersDefaultCellStyle.ForeColor = accentColor;
            dgvApplications.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvApplications.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvApplications.ColumnHeadersHeight = 35;
            dgvApplications.EnableHeadersVisualStyles = false;

            dgvApplications.DefaultCellStyle.BackColor = gridRowBg;
            dgvApplications.DefaultCellStyle.ForeColor = textColor;
            dgvApplications.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvApplications.DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 255, 218);
            dgvApplications.DefaultCellStyle.SelectionForeColor = darkBg;
            dgvApplications.AlternatingRowsDefaultCellStyle.BackColor = gridAltRowBg;
            dgvApplications.RowTemplate.Height = 30;

            dgvApplications.MouseDown += DgvApplications_MouseDown;
        }

        private void DgvApplications_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                DataGridView.HitTestInfo hit = dgvApplications.HitTest(e.X, e.Y);
                if (hit.RowIndex >= 0)
                {
                    dgvApplications.ClearSelection();
                    dgvApplications.Rows[hit.RowIndex].Selected = true;

                    // Read sequential passed tests constraint
                    string passedTestsStr = dgvApplications.Rows[hit.RowIndex].Cells["PassedTests"].Value.ToString();
                    int passedTests = int.TryParse(passedTestsStr, out int result) ? result : 0;
                    string appID = dgvApplications.Rows[hit.RowIndex].Cells["L.D.L.AppID"].Value.ToString();

                    // Read Status
                    string status = dgvApplications.Rows[hit.RowIndex].Cells["Status"].Value.ToString();
                    bool isCancelled = (status == "Cancelled");
                    bool isCompleted = (status == "Completed");

                    // Disable ALL menu items if status is Cancelled OR Completed
                    tsmiShowDetails.Enabled = !isCancelled && !isCompleted;
                    tsmiEdit.Enabled = !isCancelled && !isCompleted;
                    tsmiDelete.Enabled = !isCancelled && !isCompleted;
                    tsmiCancel.Enabled = !isCancelled && !isCompleted;
                    tsmiScheduleTests.Enabled = !isCancelled && !isCompleted;
                    tsmiScheduleVisionTest.Enabled = !isCancelled && !isCompleted;
                    tsmiScheduleWrittenTest.Enabled = !isCancelled && !isCompleted;
                    tsmiScheduleStreetTest.Enabled = !isCancelled && !isCompleted;
                    tsmiIssueLicense.Enabled = !isCancelled && !isCompleted;
                    tsmiShowLicense.Enabled = !isCancelled && !isCompleted;
                    tsmiShowHistory.Enabled = !isCancelled && !isCompleted;

                    // If NOT cancelled AND NOT completed, apply normal business logic
                    if (!isCancelled && !isCompleted)
                    {
                        // Sequential unlocking implementation
                        tsmiScheduleVisionTest.Enabled = (passedTests == 0);
                        tsmiScheduleWrittenTest.Enabled = (passedTests == 1);
                        tsmiScheduleStreetTest.Enabled = (passedTests == 2);

                        // BUSINESS LOGIC: Issue License only when all 3 tests passed
                        tsmiIssueLicense.Enabled = (passedTests == 3);

                        // BUSINESS LOGIC: Show License if license was already issued
                        tsmiShowLicense.Enabled = _issuedLicenses.Contains(appID);
                    }

                    // If status is Completed, only Show License and Show History are enabled
                    if (isCompleted)
                    {
                        tsmiShowLicense.Enabled = true;
                        tsmiShowHistory.Enabled = true;
                    }

                    cmsRowMenu.Show(dgvApplications, e.Location);
                }
            }
        }

        private void tsmiScheduleVisionTest_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow != null)
            {
                int dlAppID = Convert.ToInt32(dgvApplications.CurrentRow.Cells["L.D.L.AppID"].Value);
                string drivingClass = dgvApplications.CurrentRow.Cells["DrivingClass"].Value.ToString();
                string applicantName = dgvApplications.CurrentRow.Cells["FullName"].Value.ToString();

                frmVisionTestAppointments visionForm = new frmVisionTestAppointments(dlAppID, drivingClass, applicantName);
                visionForm.ShowDialog();

                // Refresh data from database and re-apply current filter
                LoadDataFromDatabase();
                ApplyFilter();
            }
        }

        private void tsmiScheduleWrittenTest_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow != null)
            {
                int dlAppID = Convert.ToInt32(dgvApplications.CurrentRow.Cells["L.D.L.AppID"].Value);
                string drivingClass = dgvApplications.CurrentRow.Cells["DrivingClass"].Value.ToString();
                string applicantName = dgvApplications.CurrentRow.Cells["FullName"].Value.ToString();

                frmWrittenTestAppointments writtenForm = new frmWrittenTestAppointments(dlAppID, drivingClass, applicantName);
                writtenForm.ShowDialog();

                // Refresh data from database and re-apply current filter
                LoadDataFromDatabase();
                ApplyFilter();
            }
        }

        private void tsmiScheduleStreetTest_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow != null)
            {
                int dlAppID = Convert.ToInt32(dgvApplications.CurrentRow.Cells["L.D.L.AppID"].Value);
                string drivingClass = dgvApplications.CurrentRow.Cells["DrivingClass"].Value.ToString();
                string applicantName = dgvApplications.CurrentRow.Cells["FullName"].Value.ToString();

                frmStreetTestAppointments streetForm = new frmStreetTestAppointments(dlAppID, drivingClass, applicantName);
                streetForm.ShowDialog();

                // Refresh data from database and re-apply current filter
                LoadDataFromDatabase();
                ApplyFilter();
            }
        }

        private void tsmiIssueLicense_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow != null)
            {
                int dlAppID = Convert.ToInt32(dgvApplications.CurrentRow.Cells["L.D.L.AppID"].Value);

                // Pass ONLY the Local Driving License Application ID
                // All other data (DrivingClass, ApplicantName, etc.) comes from the database
                frmIssueDrivingLicense issueForm = new frmIssueDrivingLicense(dlAppID);

                // When form closes with success
                if (issueForm.ShowDialog() == DialogResult.OK)
                {
                    _issuedLicenses.Add(dlAppID.ToString());

                    // Update the database status to Completed (3)
                    var localApp = clsLocalDrivingLicenseApplications.FindByID(dlAppID);
                    if (localApp != null)
                    {
                        clsApplications.UpdateApplicationStatus(localApp.ApplicationID, 3);
                    }

                    // Reload data from database to reflect the changes
                    LoadDataFromDatabase();
                    ApplyFilter();
                }
            }
        }

        private void tsmiShowLicense_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow != null)
            {
                int localDrivingLicenseApplicationID = Convert.ToInt32(dgvApplications.CurrentRow.Cells["L.D.L.AppID"].Value);

                // Check if license actually exists in database (not just memory)
                var localApp = clsLocalDrivingLicenseApplications.FindByID(localDrivingLicenseApplicationID);
                if (localApp != null)
                {
                    var license = clsLicense.FindByApplicationID(localApp.ApplicationID);
                    if (license == null)
                    {
                        MessageBox.Show("No license has been issued for this application yet.", "No License",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }

                frmShowLicense showForm = new frmShowLicense(localDrivingLicenseApplicationID);
                showForm.ShowDialog();
            }
        }

        private void SetupFilter()
        {
            cmbFilter.Items.AddRange(new object[] { "None", "L.D.L.AppID", "National No.", "Full Name", "Status" });
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += (s, e) => {
                txtFilter.Text = "";
                txtFilter.Visible = cmbFilter.SelectedItem.ToString() != "None";
                ApplyFilter();
            };
            txtFilter.TextChanged += (s, e) => ApplyFilter();
        }

        private void SetupValidation()
        {
            txtFilter.KeyPress += (s, e) => {
                if (cmbFilter.SelectedItem?.ToString() == "L.D.L.AppID" && !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };
        }

        private void ApplyFilter()
        {
            string filterColumn = cmbFilter.SelectedItem?.ToString() ?? "None";
            string filterText = txtFilter.Text.Trim();

            if (filterColumn == "None" || string.IsNullOrEmpty(filterText))
            {
                dataView.RowFilter = "";
            }
            else
            {
                string columnName = filterColumn == "L.D.L.AppID" ? "L.D.L.AppID" :
                                    filterColumn == "National No." ? "NationalNo" :
                                    filterColumn == "Full Name" ? "FullName" : "Status";

                // For numeric columns (L.D.L.AppID), use = or CONVERT to string for LIKE
                if (columnName == "L.D.L.AppID")
                {
                    // Exact match for numeric ID, or use CONVERT for partial match
                    if (int.TryParse(filterText, out int id))
                    {
                        dataView.RowFilter = $"[{columnName}] = {id}";
                    }
                    else
                    {
                        dataView.RowFilter = ""; // Invalid number, show all
                    }
                }
                else
                {
                    // String columns can use LIKE
                    dataView.RowFilter = $"[{columnName}] LIKE '%{filterText}%'";
                }
            }
            UpdateRecordCount();
        }



        private void UpdateRecordCount() => lblRecords.Text = $"# Records: {dgvApplications.Rows.Count}";
        private void btnClose_Click(object sender, EventArgs e) => this.Close();
        private void btnAddNew_Click(object sender, EventArgs e) => MessageBox.Show("Add New Clicked");
        private void tsmiShowDetails_Click(object sender, EventArgs e) { }
        private void tsmiEdit_Click(object sender, EventArgs e) { }
        private void tsmiDelete_Click(object sender, EventArgs e) { }
        private void tsmiCancel_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow != null)
            {
                // 1. Get the Local Driving License Application ID from the grid
                int localAppID = Convert.ToInt32(dgvApplications.CurrentRow.Cells["L.D.L.AppID"].Value);

                // 2. Find the application object to get the main ApplicationID
                clsLocalDrivingLicenseApplications localApp = clsLocalDrivingLicenseApplications.FindByID(localAppID);

                if (localApp != null)
                {
                    // 3. Confirm with the user
                    if (MessageBox.Show("Are you sure you want to cancel Application ID: " + localApp.ApplicationID + "?",
                        "Confirm Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        // 4. Update status to 2 (Cancelled) in the database
                        // Note: In DVLD system, 1=New, 2=Cancelled, 3=Completed
                        bool success = clsApplications.UpdateStatus(localApp.ApplicationID, 2);

                        if (success)
                        {
                            MessageBox.Show("Application cancelled successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 5. Refresh the grid to show the new status
                            LoadDataFromDatabase();
                            ApplyFilter();
                        }
                        else
                        {
                            MessageBox.Show("Failed to cancel the application. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }
        private void tsmiShowHistory_Click(object sender, EventArgs e) { }
    }
}