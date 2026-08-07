using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmManageUsers : Form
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
        private Bitmap iconPassword;

        public frmManageUsers()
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

            iconPassword = DrawIcon(16, 16, g =>
            {
                // Lock icon
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.DrawRectangle(pen, 3, 7, 10, 7); // Lock body
                    g.DrawArc(pen, 5, 2, 6, 6, 180, 180); // Lock shackle
                    g.FillEllipse(new SolidBrush(accentColor), 7, 10, 2, 2); // Keyhole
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

            // Add User Button (+)
            btnAddUser.FillColor = Color.Transparent;
            btnAddUser.ForeColor = accentColor;
            btnAddUser.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            btnAddUser.Text = "+";
            btnAddUser.TextAlign = HorizontalAlignment.Center;
            btnAddUser.HoverState.FillColor = accentColor;
            btnAddUser.HoverState.ForeColor = darkBg;
            btnAddUser.BorderRadius = 4;
            btnAddUser.Size = new Size(35, 35);

            // Filter TextBox Styling
            txtFilterID.FillColor = inputBg;
            txtFilterID.ForeColor = textColor;
            txtFilterID.BorderColor = borderColor;
            txtFilterID.FocusedState.BorderColor = accentColor;
            txtFilterID.PlaceholderText = "Enter User ID...";
            txtFilterID.Font = new Font("Segoe UI", 9F);
            txtFilterID.BorderRadius = 4;
        }

        // ========== SETUP CONTEXT MENU WITH CUSTOM DARK RENDERER ==========
        private void SetupContextMenu()
        {
            // Apply custom dark renderer
            cmsUsersMenu.Renderer = new DarkMenuRenderer();

            // Menu styling
            cmsUsersMenu.BackColor = Color.FromArgb(40, 50, 70);
            cmsUsersMenu.ForeColor = Color.White;
            cmsUsersMenu.ShowImageMargin = true;
            cmsUsersMenu.ImageScalingSize = new Size(16, 16);

            // Assign icons to menu items
            miShowDetails.Image = iconDetails;
            miAddNewUser.Image = iconAdd;
            miEdit.Image = iconEdit;
            miDelete.Image = iconDelete;
            miChangePassword.Image = iconPassword;

            // Style each menu item
            foreach (ToolStripItem item in cmsUsersMenu.Items)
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
                    // Draw icon with a subtle glow effect when hovered
                    Rectangle imageRect = e.ImageRectangle;
                    if (e.Item.Selected)
                    {
                        // Slight background for icon area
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
            dgvUsers.BackgroundColor = darkBg;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.DefaultCellStyle.ForeColor = textColor;
            dgvUsers.DefaultCellStyle.BackColor = gridRowColor;
            dgvUsers.DefaultCellStyle.SelectionBackColor = accentColor;
            dgvUsers.DefaultCellStyle.SelectionForeColor = darkBg;
            dgvUsers.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = gridHeaderColor;
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = accentColor;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvUsers.ColumnHeadersHeight = 40;
            dgvUsers.RowsDefaultCellStyle.BackColor = gridRowColor;
            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = gridAltRowColor;
            dgvUsers.GridColor = borderColor;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AllowUserToResizeRows = false;
            dgvUsers.RowTemplate.Height = 30;

            // Define Columns
            dgvUsers.Columns.Clear();
            dgvUsers.Columns.Add("UserID", "User ID");
            dgvUsers.Columns.Add("PersonID", "Person ID");
            dgvUsers.Columns.Add("FullName", "Full Name");
            dgvUsers.Columns.Add("UserName", "UserName");

            // Is Active Checkbox Column
            DataGridViewCheckBoxColumn isActiveCol = new DataGridViewCheckBoxColumn();
            isActiveCol.HeaderText = "Is Active";
            isActiveCol.Name = "IsActive";
            isActiveCol.TrueValue = true;
            isActiveCol.FalseValue = false;
            isActiveCol.ReadOnly = true;
            dgvUsers.Columns.Add(isActiveCol);
        }

        // ========== LOAD USERS FROM DATABASE ==========
        private void LoadUsersFromDatabase()
        {
            dgvUsers.Rows.Clear();

            DataTable dtUsers = clsUser.GetAllUsers();

            if (dtUsers != null && dtUsers.Rows.Count > 0)
            {
                foreach (DataRow row in dtUsers.Rows)
                {
                    dgvUsers.Rows.Add(
                        row["UserID"].ToString(),
                        row["PersonID"].ToString(),
                        row["FullName"].ToString(),
                        row["UserName"].ToString(),
                        Convert.ToBoolean(row["IsActive"])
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

            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                if (row.IsNewRow) continue;
                string userId = row.Cells["UserID"].Value?.ToString() ?? "";
                row.Visible = string.IsNullOrEmpty(filterText) || userId.StartsWith(filterText);
            }
            UpdateRecordCount();
        }

        private void UpdateRecordCount()
        {
            int visibleCount = 0;
            foreach (DataGridViewRow row in dgvUsers.Rows)
                if (!row.IsNewRow && row.Visible) visibleCount++;
            lblRecordsCount.Text = "# Records: " + visibleCount;
        }

        // ========== EVENT HANDLERS ==========
        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddNewUser addUserForm = new frmAddNewUser();
            addUserForm.ShowDialog();
            // Refresh the grid after adding
            LoadUsersFromDatabase();
        }

        private void miShowDetails_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null && !dgvUsers.CurrentRow.IsNewRow)
            {
                string userName = dgvUsers.CurrentRow.Cells["UserName"].Value?.ToString();
                MessageBox.Show("Show Details for User: " + userName, "Info");
            }
        }

        private void miAddNewUser_Click(object sender, EventArgs e) => btnAddUser_Click(sender, e);

        private void miEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null && !dgvUsers.CurrentRow.IsNewRow)
            {
                string userName = dgvUsers.CurrentRow.Cells["UserName"].Value?.ToString();
                MessageBox.Show("Edit User: " + userName, "Info");
            }
        }

        private void miDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null && !dgvUsers.CurrentRow.IsNewRow)
            {
                string userName = dgvUsers.CurrentRow.Cells["UserName"].Value?.ToString();
                string userID = dgvUsers.CurrentRow.Cells["UserID"].Value?.ToString();

                if (MessageBox.Show($"Are you sure you want to deactivate this user?\n\nUser: {userName}\nThis will set the user as inactive.", "Confirm Deactivate",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(userID);

                    if (clsUser.DeactivateUser(id))
                    {
                        MessageBox.Show($"User '{userName}' has been deactivated successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsersFromDatabase();
                    }
                    else
                    {
                        MessageBox.Show("Failed to deactivate user. Please try again.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void miChangePassword_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword();
            frm.ShowDialog();
        }

        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            LoadUsersFromDatabase();
        }

        private void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}