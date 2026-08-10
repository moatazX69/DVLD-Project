using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmManageDrivers : Form
    {
        // Dark Theme Colors
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color inputBg = Color.FromArgb(20, 30, 50);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color gridHeaderColor = Color.FromArgb(51, 65, 85);
        private readonly Color gridRowColor = Color.FromArgb(15, 23, 42);
        private readonly Color gridAltRowColor = Color.FromArgb(20, 30, 50);

        // Menu Icons (16x16 bitmaps drawn in code)
        private Bitmap iconDetails;
        private Bitmap iconAdd;
        private Bitmap iconEdit;
        private Bitmap iconDelete;
        private Bitmap iconLicense;

        public frmManageDrivers()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;

            CreateMenuIcons();
            CustomizeUI();
            SetupContextMenu();
            SetupDataGridView();
        }

        // ========== CREATE MENU ICONS (Drawn in code - no external files) ==========
        private void CreateMenuIcons()
        {
            iconDetails = DrawIcon(16, 16, g =>
            {
                // Person icon (circle head + body)
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.DrawEllipse(pen, 4, 2, 8, 8);      // Head
                    g.DrawArc(pen, 2, 10, 12, 8, 0, 180); // Shoulders
                }
            });

            iconAdd = DrawIcon(16, 16, g =>
            {
                // Plus icon
                using (var pen = new Pen(accentColor, 2f))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.DrawLine(pen, 8, 3, 8, 13);
                    g.DrawLine(pen, 3, 8, 13, 8);
                }
            });

            iconEdit = DrawIcon(16, 16, g =>
            {
                // Pencil icon
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.DrawLine(pen, 12, 2, 14, 4);
                    g.DrawLine(pen, 3, 11, 5, 13);
                    g.DrawLine(pen, 5, 13, 14, 4);
                    g.DrawLine(pen, 3, 11, 2, 14);
                    g.DrawLine(pen, 2, 14, 5, 13);
                }
            });

            iconDelete = DrawIcon(16, 16, g =>
            {
                // Trash bin icon
                using (var pen = new Pen(Color.FromArgb(255, 100, 100), 1.5f))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.DrawLine(pen, 5, 3, 11, 3);   // Lid
                    g.DrawLine(pen, 6, 3, 6, 2);    // Handle left
                    g.DrawLine(pen, 10, 3, 10, 2);  // Handle right
                    g.DrawLine(pen, 6, 2, 10, 2);   // Handle top
                    g.DrawRectangle(pen, 4, 5, 8, 9); // Bin body
                    g.DrawLine(pen, 7, 7, 7, 11);   // Line 1
                    g.DrawLine(pen, 9, 7, 9, 11);   // Line 2
                }
            });

            iconLicense = DrawIcon(16, 16, g =>
            {
                // License card icon
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.DrawRectangle(pen, 2, 3, 12, 10); // Card body
                    g.DrawEllipse(pen, 4, 5, 4, 4);     // Photo
                    g.DrawLine(pen, 9, 6, 12, 6);         // Text line 1
                    g.DrawLine(pen, 9, 8, 12, 8);         // Text line 2
                    g.DrawLine(pen, 4, 11, 12, 11);     // Bottom line
                }
            });
        }

        private Bitmap DrawIcon(int width, int height, Action<Graphics> drawAction)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                drawAction(g);
            }
            return bmp;
        }

        // ========== CUSTOMIZE UI ==========
        private void CustomizeUI()
        {
            // Panels
            pnlHeader.FillColor = panelColor;
            pnlFooter.FillColor = panelColor;

            // Title Label
            lblTitle.BackColor = Color.Transparent;
            lblTitle.ForeColor = accentColor;
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            // Filter Label
            lblFilterBy.BackColor = Color.Transparent;
            lblFilterBy.ForeColor = Color.Gray;
            lblFilterBy.Font = new Font("Segoe UI", 9F);

            // Records Count Label
            lblRecordsCount.BackColor = Color.Transparent;
            lblRecordsCount.ForeColor = Color.Gray;
            lblRecordsCount.Font = new Font("Segoe UI", 9F);

            // Red Close Button (X)
            btnClose.FillColor = Color.Red;
            btnClose.ForeColor = Color.White;
            btnClose.Text = "X";
            btnClose.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClose.TextAlign = HorizontalAlignment.Center;
            btnClose.HoverState.FillColor = Color.DarkRed;
            btnClose.BorderRadius = 4;
            btnClose.Size = new Size(30, 30);

            // Filter TextBox Styling
            txtFilterID.FillColor = inputBg;
            txtFilterID.ForeColor = textColor;
            txtFilterID.BorderColor = borderColor;
            txtFilterID.FocusedState.BorderColor = accentColor;
            txtFilterID.PlaceholderText = "Enter Driver ID...";
            txtFilterID.Font = new Font("Segoe UI", 9F);
            txtFilterID.BorderRadius = 4;
        }

        // ========== SETUP CONTEXT MENU WITH CUSTOM DARK RENDERER ==========
        private void SetupContextMenu()
        {
            // Apply custom dark renderer
            cmsDriversMenu.Renderer = new DarkMenuRenderer();

            // Menu styling
            cmsDriversMenu.BackColor = Color.FromArgb(40, 50, 70);
            cmsDriversMenu.ForeColor = Color.White;
            cmsDriversMenu.ShowImageMargin = true;
            cmsDriversMenu.ImageScalingSize = new Size(16, 16);

            // Assign icons to menu items
            miShowDetails.Image = iconDetails;
            miAddNewDriver.Image = iconAdd;
            miEdit.Image = iconEdit;
            miDelete.Image = iconDelete;
            miShowLicenses.Image = iconLicense;

            // Style each menu item
            foreach (ToolStripItem item in cmsDriversMenu.Items)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    menuItem.BackColor = Color.FromArgb(40, 50, 70);
                    menuItem.ForeColor = Color.White;
                    menuItem.Font = new Font("Segoe UI", 9F);
                    menuItem.Padding = new Padding(8, 6, 8, 6);
                    menuItem.Margin = Padding.Empty;
                }
                else if (item is ToolStripSeparator separator)
                {
                    separator.BackColor = Color.FromArgb(40, 50, 70);
                    separator.ForeColor = borderColor;
                }
            }
        }

        // ========== CUSTOM DARK MENU RENDERER ==========
        private class DarkMenuRenderer : ToolStripProfessionalRenderer
        {
            private readonly Color menuBack = Color.FromArgb(40, 50, 70);
            private readonly Color menuHover = Color.FromArgb(51, 65, 85);
            private readonly Color menuBorder = Color.FromArgb(60, 70, 90);
            private readonly Color accent = Color.FromArgb(100, 255, 218);

            public DarkMenuRenderer() : base(new DarkMenuColorTable()) { }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                if (e.Item.Selected || e.Item.Pressed)
                {
                    Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);
                    using (SolidBrush brush = new SolidBrush(menuHover))
                    {
                        e.Graphics.FillRectangle(brush, rect);
                    }
                    // Left accent bar on hover
                    using (SolidBrush accentBrush = new SolidBrush(accent))
                    {
                        e.Graphics.FillRectangle(accentBrush, 0, 0, 3, rect.Height);
                    }
                }
                else
                {
                    base.OnRenderMenuItemBackground(e);
                }
            }

            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);
                using (Pen pen = new Pen(Color.FromArgb(60, 70, 90)))
                {
                    int y = rect.Height / 2;
                    e.Graphics.DrawLine(pen, 28, y, rect.Width - 5, y);
                }
            }

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                using (SolidBrush brush = new SolidBrush(menuBack))
                {
                    e.Graphics.FillRectangle(brush, e.AffectedBounds);
                }
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                using (Pen pen = new Pen(menuBorder))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
                }
            }

            protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
            {
                if (e.Image != null)
                {
                    Rectangle imageRect = e.ImageRectangle;
                    if (e.Item.Selected)
                    {
                        using (SolidBrush bg = new SolidBrush(Color.FromArgb(30, 40, 60)))
                        {
                            e.Graphics.FillRectangle(bg, 2, 2, 22, e.Item.Height - 4);
                        }
                    }
                    e.Graphics.DrawImage(e.Image, imageRect);
                }
            }
        }

        // ========== COLOR TABLE FOR DARK MENU ==========
        private class DarkMenuColorTable : ProfessionalColorTable
        {
            public override Color MenuBorder => Color.FromArgb(60, 70, 90);
            public override Color MenuItemBorder => Color.Transparent;
            public override Color MenuItemSelected => Color.FromArgb(51, 65, 85);
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(51, 65, 85);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(51, 65, 85);
            public override Color MenuItemPressedGradientBegin => Color.FromArgb(51, 65, 85);
            public override Color MenuItemPressedGradientEnd => Color.FromArgb(51, 65, 85);
            public override Color ToolStripDropDownBackground => Color.FromArgb(40, 50, 70);
            public override Color ImageMarginGradientBegin => Color.FromArgb(35, 45, 65);
            public override Color ImageMarginGradientMiddle => Color.FromArgb(35, 45, 65);
            public override Color ImageMarginGradientEnd => Color.FromArgb(35, 45, 65);
            public override Color SeparatorDark => Color.FromArgb(60, 70, 90);
            public override Color SeparatorLight => Color.FromArgb(60, 70, 90);
        }

        // ========== SETUP DATA GRID VIEW ==========
        private void SetupDataGridView()
        {
            dgvDrivers.BackgroundColor = darkBg;
            dgvDrivers.BorderStyle = BorderStyle.None;
            dgvDrivers.DefaultCellStyle.ForeColor = textColor;
            dgvDrivers.DefaultCellStyle.BackColor = gridRowColor;
            dgvDrivers.DefaultCellStyle.SelectionBackColor = accentColor;
            dgvDrivers.DefaultCellStyle.SelectionForeColor = darkBg;
            dgvDrivers.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvDrivers.EnableHeadersVisualStyles = false;
            dgvDrivers.ColumnHeadersDefaultCellStyle.BackColor = gridHeaderColor;
            dgvDrivers.ColumnHeadersDefaultCellStyle.ForeColor = accentColor;
            dgvDrivers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvDrivers.ColumnHeadersHeight = 40;
            dgvDrivers.RowsDefaultCellStyle.BackColor = gridRowColor;
            dgvDrivers.AlternatingRowsDefaultCellStyle.BackColor = gridAltRowColor;
            dgvDrivers.GridColor = borderColor;
            dgvDrivers.RowHeadersVisible = false;
            dgvDrivers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDrivers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDrivers.ReadOnly = true;
            dgvDrivers.AllowUserToAddRows = false;
            dgvDrivers.AllowUserToDeleteRows = false;
            dgvDrivers.AllowUserToResizeRows = false;
            dgvDrivers.RowTemplate.Height = 30;

            // Define Columns matching Drivers table structure
            dgvDrivers.Columns.Clear();
            dgvDrivers.Columns.Add("DriverID", "Driver ID");
            dgvDrivers.Columns.Add("PersonID", "Person ID");
            dgvDrivers.Columns.Add("CreatedByUserID", "Created By User ID");
            dgvDrivers.Columns.Add("CreatedDate", "Created Date");
        }

        // ========== LOAD DRIVERS FROM DATABASE ==========
        private void LoadDriversFromDatabase()
        {
            dgvDrivers.Rows.Clear();

            DataTable dtDrivers = clsDriver.GetAllDrivers();

            if (dtDrivers != null && dtDrivers.Rows.Count > 0)
            {
                foreach (DataRow row in dtDrivers.Rows)
                {
                    dgvDrivers.Rows.Add(
                        row["DriverID"].ToString(),
                        row["PersonID"].ToString(),
                        row["CreatedByUserID"].ToString(),
                        Convert.ToDateTime(row["CreatedDate"]).ToString("yyyy-MM-dd HH:mm:ss")
                    );
                }
            }

            UpdateRecordCount();
        }

        // ========== FILTER LOGIC ==========
        private void txtFilterID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void txtFilterID_TextChanged(object sender, EventArgs e)
        {
            string filterText = txtFilterID.Text.Trim();

            foreach (DataGridViewRow row in dgvDrivers.Rows)
            {
                if (row.IsNewRow) continue;
                string driverId = row.Cells["DriverID"].Value?.ToString() ?? "";
                row.Visible = string.IsNullOrEmpty(filterText) || driverId.StartsWith(filterText);
            }
            UpdateRecordCount();
        }

        private void UpdateRecordCount()
        {
            int visibleCount = 0;
            foreach (DataGridViewRow row in dgvDrivers.Rows)
                if (!row.IsNewRow && row.Visible) visibleCount++;
            lblRecordsCount.Text = "# Records: " + visibleCount;
        }

        // ========== EVENT HANDLERS ==========
        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void btnAddDriver_Click(object sender, EventArgs e)
        {
            // TODO: Open frmAddNewDriver when you create it
            MessageBox.Show("Add New Driver form will open here.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Refresh the grid after adding
            LoadDriversFromDatabase();
        }

        private void miShowDetails_Click(object sender, EventArgs e)
        {
            if (dgvDrivers.CurrentRow != null && !dgvDrivers.CurrentRow.IsNewRow)
            {
                string driverID = dgvDrivers.CurrentRow.Cells["DriverID"].Value?.ToString();
                MessageBox.Show("Show Details for Driver ID: " + driverID, "Info");
            }
        }

        private void miAddNewDriver_Click(object sender, EventArgs e) => btnAddDriver_Click(sender, e);

        private void miEdit_Click(object sender, EventArgs e)
        {
            if (dgvDrivers.CurrentRow != null && !dgvDrivers.CurrentRow.IsNewRow)
            {
                string driverID = dgvDrivers.CurrentRow.Cells["DriverID"].Value?.ToString();
                MessageBox.Show("Edit Driver ID: " + driverID, "Info");
            }
        }

        private void miDelete_Click(object sender, EventArgs e)
        {
            if (dgvDrivers.CurrentRow != null && !dgvDrivers.CurrentRow.IsNewRow)
            {
                string driverID = dgvDrivers.CurrentRow.Cells["DriverID"].Value?.ToString();
                string personID = dgvDrivers.CurrentRow.Cells["PersonID"].Value?.ToString();

                if (MessageBox.Show($"Are you sure you want to delete this driver?\n\nDriver ID: {driverID}\nPerson ID: {personID}", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(driverID);

                    if (clsDriver.DeleteDriver(id))
                    {
                        MessageBox.Show($"Driver '{driverID}' has been deleted successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDriversFromDatabase();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete driver. Please try again.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void miShowLicenses_Click(object sender, EventArgs e)
        {
            if (dgvDrivers.CurrentRow != null && !dgvDrivers.CurrentRow.IsNewRow)
            {
                string driverID = dgvDrivers.CurrentRow.Cells["DriverID"].Value?.ToString();
                MessageBox.Show("Show Licenses for Driver ID: " + driverID, "Info");
            }
        }

        private void frmManageDrivers_Load(object sender, EventArgs e)
        {
            LoadDriversFromDatabase();
        }

        private void dgvDrivers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
