using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmManageInternationalLicenseApplications : Form
    {
        // Dark Theme Colors
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color textGray = Color.FromArgb(148, 163, 184);
        private readonly Color inputBg = Color.FromArgb(30, 41, 59);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color titleRed = Color.FromArgb(180, 40, 40);
        private readonly Color errorColor = Color.FromArgb(255, 80, 80);
        private readonly Color gridHeaderBg = Color.FromArgb(30, 41, 59);
        private readonly Color gridRowBg = Color.FromArgb(15, 23, 42);
        private readonly Color gridAltRowBg = Color.FromArgb(22, 30, 50);

        private DataTable applicationsTable;
        private DataView dataView;

        public frmManageInternationalLicenseApplications()
        {
            InitializeComponent();
            GenerateTitleIcon();

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;

            LoadDataFromDatabase();
            SetupDataGridView();
            SetupFilter();
            UpdateRecordCount();
        }

        private void GenerateTitleIcon()
        {
            Bitmap titleIcon = new Bitmap(80, 80);
            using (Graphics g = Graphics.FromImage(titleIcon))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (Pen pen = new Pen(accentColor, 2f))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(40, 60, 80)))
                {
                    // Documents stack
                    g.DrawRectangle(pen, 15, 10, 35, 45);
                    g.DrawRectangle(pen, 20, 5, 35, 45);
                    g.FillRectangle(brush, 20, 5, 35, 45);

                    // Lines on document
                    g.DrawLine(pen, 26, 14, 48, 14);
                    g.DrawLine(pen, 26, 22, 45, 22);
                    g.DrawLine(pen, 26, 30, 42, 30);

                    // Globe
                    g.DrawEllipse(pen, 48, 8, 22, 22);
                    g.DrawArc(pen, 48, 15, 22, 8, 0, 180);
                    g.DrawArc(pen, 48, 15, 22, 8, 180, 180);
                    g.DrawLine(pen, 59, 8, 59, 30);
                }
            }
            this.picTitle.Image = titleIcon;
        }

        // ========== LOAD REAL DATA FROM DATABASE ==========
        private void LoadDataFromDatabase()
        {
            // Get data from backend (BLL -> DB)
            DataTable dt = clsInternationalLicense.GetAllInternationalLicenses();

            if (dt == null)
            {
                MessageBox.Show("Failed to load data from database.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                applicationsTable = new DataTable();
                return;
            }

            // Create a formatted table for the grid with proper column names
            applicationsTable = new DataTable();
            applicationsTable.Columns.Add("IntLicenseID", typeof(string));
            applicationsTable.Columns.Add("ApplicationID", typeof(string));
            applicationsTable.Columns.Add("DriverID", typeof(string));
            applicationsTable.Columns.Add("LLicenseID", typeof(string));
            applicationsTable.Columns.Add("IssueDate", typeof(string));
            applicationsTable.Columns.Add("ExpirationDate", typeof(string));
            applicationsTable.Columns.Add("IsActive", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                DateTime issueDate = Convert.ToDateTime(row["IssueDate"]);
                DateTime expDate = Convert.ToDateTime(row["ExpirationDate"]);
                bool isActive = Convert.ToBoolean(row["IsActive"]);

                applicationsTable.Rows.Add(
                    row["InternationalLicenseID"].ToString(),
                    row["ApplicationID"].ToString(),
                    row["DriverID"].ToString(),
                    row["IssuedUsingLocalLicenseID"].ToString(),
                    issueDate.ToString("dd/MM/yyyy"),
                    expDate.ToString("dd/MM/yyyy"),
                    isActive ? "Yes" : "No"
                );
            }

            dataView = applicationsTable.DefaultView;
            dgvApplications.DataSource = dataView;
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
            dgvApplications.DefaultCellStyle.SelectionBackColor = accentColor;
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
                    cmsRowMenu.Show(dgvApplications, e.Location);
                }
            }
        }

        private void SetupFilter()
        {
            cmbFilter.Items.AddRange(new object[] { "None", "Int.License ID", "Application ID", "Driver ID", "L.License ID" });
            cmbFilter.SelectedIndex = 0;
            cmbFilter.SelectedIndexChanged += (s, e) => {
                txtFilter.Text = "";
                txtFilter.Visible = cmbFilter.SelectedItem.ToString() != "None";
                ApplyFilter();
            };
            txtFilter.TextChanged += (s, e) => ApplyFilter();
        }

        private void ApplyFilter()
        {
            string filterColumn = cmbFilter.SelectedItem?.ToString() ?? "None";
            string filterText = txtFilter.Text.Trim();

            if (filterColumn == "None" || string.IsNullOrEmpty(filterText))
                dataView.RowFilter = "";
            else
            {
                string columnName = filterColumn == "Int.License ID" ? "IntLicenseID" :
                                    filterColumn == "Application ID" ? "ApplicationID" :
                                    filterColumn == "Driver ID" ? "DriverID" : "LLicenseID";
                dataView.RowFilter = $"{columnName} LIKE '%{filterText}%'";
            }
            UpdateRecordCount();
        }

        private void UpdateRecordCount() => lblRecords.Text = $"# Records: {dgvApplications.Rows.Count}";

        // ========== CONTEXT MENU HANDLERS ==========
        private void tsmiShowPersonDetails_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow == null) return;
            string intLicenseID = dgvApplications.CurrentRow.Cells["IntLicenseID"].Value.ToString();
            MessageBox.Show($"Show Person Details for International License ID: {intLicenseID}", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tsmiShowLicenseDetails_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow == null) return;

            // Get the IntLicenseID from the selected row
            string intLicenseIDText = dgvApplications.CurrentRow.Cells["IntLicenseID"].Value.ToString();
            if (!int.TryParse(intLicenseIDText, out int intLicenseID))
            {
                MessageBox.Show("Invalid International License ID.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Open the details form with real database data
            frmShowInternationalLicense frm = new frmShowInternationalLicense(intLicenseID);
            frm.ShowDialog();
        }

        private void tsmiShowLicenseHistory_Click(object sender, EventArgs e)
        {
            if (dgvApplications.CurrentRow == null) return;
            string intLicenseID = dgvApplications.CurrentRow.Cells["IntLicenseID"].Value.ToString();
            MessageBox.Show($"Show License History for International License ID: {intLicenseID}", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}