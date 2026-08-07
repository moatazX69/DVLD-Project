using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Back_End_Project;
using Label = System.Windows.Forms.Label;

namespace Front_End_Project
{
    public partial class frmManageDetainedLicenses : Form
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

        private DataTable _rawData;

        public frmManageDetainedLicenses()
        {
            InitializeComponent();
            LoadDataFromDatabase();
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

        #region Load Data from Database

        private void LoadDataFromDatabase()
        {
            // Get raw data from backend
            _rawData = clsDetainedLicenses.GetAllDetainedLicenses();

            if (_rawData == null)
            {
                MessageBox.Show("Failed to load detained licenses from database.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Clear existing rows (keep Designer columns)
            dgvDetained.Rows.Clear();

            // Populate rows manually using Designer columns
            foreach (DataRow row in _rawData.Rows)
            {
                // Format DetainDate
                string detainDate = "";
                if (row["DetainDate"] != null && row["DetainDate"] != DBNull.Value)
                {
                    detainDate = Convert.ToDateTime(row["DetainDate"]).ToString("dd/MM/yyyy");
                }

                // Format IsReleased
                bool isReleased = row["IsReleased"] != DBNull.Value && Convert.ToBoolean(row["IsReleased"]);
                string isReleasedText = isReleased ? "✔" : "✘";

                // Format FineFees
                string fineFees = "";
                if (row["FineFees"] != null && row["FineFees"] != DBNull.Value)
                {
                    fineFees = Convert.ToDecimal(row["FineFees"]).ToString("0.0000");
                }

                // Format ReleaseDate
                string releaseDate = "—";
                if (row["ReleaseDate"] != null && row["ReleaseDate"] != DBNull.Value)
                {
                    releaseDate = Convert.ToDateTime(row["ReleaseDate"]).ToString("dd/MM/yyyy");
                }

                // Format ReleaseApplicationID
                string releaseAppId = "—";
                if (row["ReleaseApplicationID"] != null && row["ReleaseApplicationID"] != DBNull.Value)
                {
                    releaseAppId = row["ReleaseApplicationID"].ToString();
                }

                // Add row to existing Designer grid
                int rowIndex = dgvDetained.Rows.Add(
                    row["DetainID"].ToString(),
                    row["LicenseID"].ToString(),
                    detainDate,
                    isReleasedText,
                    fineFees,
                    releaseDate,
                    row["NationalNo"] != null ? row["NationalNo"].ToString() : "",
                    row["FullName"] != null ? row["FullName"].ToString() : "",
                    releaseAppId
                );

                // Color the IsReleased cell
                dgvDetained.Rows[rowIndex].Cells["colIsReleased"].Style.ForeColor = isReleased ? ColorAccent : ColorClose;
            }

            UpdateRecordCount();
        }

        #endregion

        #region Filtering

        private void ApplyFilter()
        {
            string filterBy = cmbFilterBy.SelectedItem as string ?? "None";
            string filterValue = txtFilterValue.Text.Trim();

            if (filterBy == "None" || string.IsNullOrEmpty(filterValue))
            {
                // Show all rows
                foreach (DataGridViewRow row in dgvDetained.Rows)
                {
                    row.Visible = true;
                }
            }
            else
            {
                // Filter rows by hiding non-matching ones
                foreach (DataGridViewRow row in dgvDetained.Rows)
                {
                    if (row.IsNewRow) continue;

                    bool match = false;
                    string cellValue = "";

                    switch (filterBy)
                    {
                        case "Detain ID":
                            cellValue = row.Cells["colDetainId"].Value?.ToString() ?? "";
                            match = cellValue.Contains(filterValue);
                            break;

                        case "Is Released":
                            bool wantsReleased = filterValue.Equals("yes", StringComparison.OrdinalIgnoreCase)
                                                  || filterValue.Equals("true", StringComparison.OrdinalIgnoreCase)
                                                  || filterValue == "1"
                                                  || filterValue.Equals("✔");
                            cellValue = row.Cells["colIsReleased"].Value?.ToString() ?? "";
                            match = (wantsReleased && cellValue == "✔") || (!wantsReleased && cellValue == "✘");
                            break;

                        case "National No.":
                            cellValue = row.Cells["colNationalNo"].Value?.ToString() ?? "";
                            match = cellValue.IndexOf(filterValue, StringComparison.OrdinalIgnoreCase) >= 0;
                            break;

                        case "Full Name":
                            cellValue = row.Cells["colFullName"].Value?.ToString() ?? "";
                            match = cellValue.IndexOf(filterValue, StringComparison.OrdinalIgnoreCase) >= 0;
                            break;

                        case "Release Application ID":
                            cellValue = row.Cells["colReleaseAppId"].Value?.ToString() ?? "";
                            match = cellValue.Contains(filterValue);
                            break;
                    }

                    row.Visible = match;
                }
            }

            UpdateRecordCount();
        }

        #endregion

        #region Event handlers

        private void cmbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            string filterBy = cmbFilterBy.SelectedItem as string ?? "None";

            txtFilterValue.Enabled = filterBy != "None";
            if (filterBy == "None")
            {
                txtFilterValue.Text = "";
            }
            else
            {
                txtFilterValue.PlaceholderText = "Enter " + filterBy + "...";
                txtFilterValue.Focus();
            }

            ApplyFilter();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void UpdateRecordCount()
        {
            int visibleCount = 0;
            foreach (DataGridViewRow row in dgvDetained.Rows)
            {
                if (row.Visible && !row.IsNewRow)
                    visibleCount++;
            }
            lblRecordCount.Text = "# Records: " + visibleCount;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnHeaderClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion
    }
}