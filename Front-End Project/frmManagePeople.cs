using Back_End_Project;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Front_End_Project
{
    public partial class frmManagePeople : Form
    {
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color inputBg = Color.FromArgb(20, 30, 50);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color gridHeaderColor = Color.FromArgb(51, 65, 85);
        private readonly Color gridRowColor = Color.FromArgb(15, 23, 42);
        private readonly Color gridAltRowColor = Color.FromArgb(20, 30, 50);

        private Bitmap iconShowDetails;
        private Bitmap iconAdd;
        private Bitmap iconEdit;
        private Bitmap iconDelete;

        public frmManagePeople()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;

            CreateMenuIcons();
            CustomizeUI();
            SetupContextMenu();
            SetupDataGridView();
            LoadPeopleFromDatabase(); 
        }

        

        private void CreateMenuIcons()
        {
            iconShowDetails = DrawIcon(16, 16, g =>
            {
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.DrawEllipse(pen, 4, 2, 8, 8);
                    g.DrawArc(pen, 2, 10, 12, 8, 0, 180);
                }
            });

            iconAdd = DrawIcon(16, 16, g =>
            {
                using (var pen = new Pen(accentColor, 2f))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.DrawLine(pen, 8, 3, 8, 13);
                    g.DrawLine(pen, 3, 8, 13, 8);
                }
            });

            iconEdit = DrawIcon(16, 16, g =>
            {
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
                using (var pen = new Pen(Color.FromArgb(255, 100, 100), 1.5f))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.DrawLine(pen, 5, 3, 11, 3);
                    g.DrawLine(pen, 6, 3, 6, 2);
                    g.DrawLine(pen, 10, 3, 10, 2);
                    g.DrawLine(pen, 6, 2, 10, 2);
                    g.DrawRectangle(pen, 4, 5, 8, 9);
                    g.DrawLine(pen, 7, 7, 7, 11);
                    g.DrawLine(pen, 9, 7, 9, 11);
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

        private void CustomizeUI()
        {
            pnlHeader.FillColor = panelColor;
            pnlFooter.FillColor = panelColor;

            lblTitle.BackColor = Color.Transparent;
            lblTitle.ForeColor = accentColor;
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            lblFilterBy.BackColor = Color.Transparent;
            lblFilterBy.ForeColor = Color.Gray;
            lblFilterBy.Font = new Font("Segoe UI", 9F);

            lblRecordsCount.BackColor = Color.Transparent;
            lblRecordsCount.ForeColor = Color.Gray;
            lblRecordsCount.Font = new Font("Segoe UI", 9F);

            btnClose.FillColor = Color.Red;
            btnClose.ForeColor = Color.White;
            btnClose.Text = "X";
            btnClose.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClose.TextAlign = HorizontalAlignment.Center;
            btnClose.HoverState.FillColor = Color.DarkRed;
            btnClose.BorderRadius = 4;
            btnClose.Size = new Size(30, 30);

            btnAddPerson.FillColor = Color.Transparent;
            btnAddPerson.ForeColor = accentColor;
            btnAddPerson.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            btnAddPerson.Text = "+";
            btnAddPerson.TextAlign = HorizontalAlignment.Center;
            btnAddPerson.HoverState.FillColor = accentColor;
            btnAddPerson.HoverState.ForeColor = darkBg;
            btnAddPerson.BorderRadius = 4;
            btnAddPerson.Size = new Size(35, 35);

            cmbFilterBy.BackColor = inputBg;
            cmbFilterBy.ForeColor = textColor;
            cmbFilterBy.Font = new Font("Segoe UI", 9F);
            cmbFilterBy.BorderColor = borderColor;
            cmbFilterBy.FocusedState.BorderColor = accentColor;

            txtFilterValue.FillColor = inputBg;
            txtFilterValue.ForeColor = textColor;
            txtFilterValue.BorderColor = borderColor;
            txtFilterValue.FocusedState.BorderColor = accentColor;
            txtFilterValue.PlaceholderText = "Enter value...";
            txtFilterValue.Font = new Font("Segoe UI", 9F);
            txtFilterValue.BorderRadius = 4;
        }

        private void SetupContextMenu()
        {
            cmsPeopleMenu.Renderer = new DarkMenuRenderer();
            cmsPeopleMenu.BackColor = Color.FromArgb(40, 50, 70);
            cmsPeopleMenu.ForeColor = Color.White;
            cmsPeopleMenu.ShowImageMargin = true;
            cmsPeopleMenu.ImageScalingSize = new Size(16, 16);

            miShowDetails.Image = iconShowDetails;
            miAddNewPerson.Image = iconAdd;
            miEdit.Image = iconEdit;
            miDelete.Image = iconDelete;

            foreach (ToolStripItem item in cmsPeopleMenu.Items)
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
                        e.Graphics.FillRectangle(brush, rect);
                    using (SolidBrush accentBrush = new SolidBrush(accent))
                        e.Graphics.FillRectangle(accentBrush, 0, 0, 3, rect.Height);
                }
                else base.OnRenderMenuItemBackground(e);
            }

            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);
                using (Pen pen = new Pen(Color.FromArgb(60, 70, 90)))
                    e.Graphics.DrawLine(pen, 28, rect.Height / 2, rect.Width - 5, rect.Height / 2);
            }

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                using (SolidBrush brush = new SolidBrush(menuBack))
                    e.Graphics.FillRectangle(brush, e.AffectedBounds);
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                using (Pen pen = new Pen(menuBorder))
                    e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            }

            protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
            {
                if (e.Image != null)
                {
                    if (e.Item.Selected)
                        using (SolidBrush bg = new SolidBrush(Color.FromArgb(30, 40, 60)))
                            e.Graphics.FillRectangle(bg, 2, 2, 22, e.Item.Height - 4);
                    e.Graphics.DrawImage(e.Image, e.ImageRectangle);
                }
            }

            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
            {
                e.ArrowColor = Color.White;
                base.OnRenderArrow(e);
            }
        }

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

        private void SetupDataGridView()
        {
            dgvPeople.BackgroundColor = darkBg;
            dgvPeople.BorderStyle = BorderStyle.None;
            dgvPeople.DefaultCellStyle.ForeColor = textColor;
            dgvPeople.DefaultCellStyle.BackColor = gridRowColor;
            dgvPeople.DefaultCellStyle.SelectionBackColor = accentColor;
            dgvPeople.DefaultCellStyle.SelectionForeColor = darkBg;
            dgvPeople.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvPeople.EnableHeadersVisualStyles = false;
            dgvPeople.ColumnHeadersDefaultCellStyle.BackColor = gridHeaderColor;
            dgvPeople.ColumnHeadersDefaultCellStyle.ForeColor = accentColor;
            dgvPeople.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvPeople.ColumnHeadersHeight = 40;
            dgvPeople.RowsDefaultCellStyle.BackColor = gridRowColor;
            dgvPeople.AlternatingRowsDefaultCellStyle.BackColor = gridAltRowColor;
            dgvPeople.GridColor = borderColor;
            dgvPeople.RowHeadersVisible = false;
            dgvPeople.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPeople.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPeople.ReadOnly = true;
            dgvPeople.AllowUserToAddRows = false;
            dgvPeople.AllowUserToDeleteRows = false;
            dgvPeople.AllowUserToResizeRows = false;
            dgvPeople.RowTemplate.Height = 30;
            dgvPeople.AutoGenerateColumns = true;
        }

        private void LoadPeopleFromDatabase()
        {
            DataTable peopleTable = clsPeople.GetAllPeople();
            dgvPeople.DataSource = peopleTable;
            ApplyColumnSettings();
            UpdateRecordCount();
        }

        private void ApplyColumnSettings()
        {
            // Map: Database Column Name -> (Display Header, FillWeight)
            var columnMap = new Dictionary<string, (string Header, int Weight)>
    {
        { "PersonID",     ("Person ID",      10) },
        { "NationalNo",   ("National No",    12) },
        { "FullName",     ("Full Name",      25) },
        { "Gender",       ("Gender",         10) },
        { "DateOfBirth",  ("Date Of Birth",  15) },
        { "Nationality",  ("Nationality",    12) },
        { "Phone",        ("Phone",          10) },
        { "Email",        ("Email",          18) }
    };

            foreach (DataGridViewColumn col in dgvPeople.Columns)
            {
                if (columnMap.ContainsKey(col.Name))
                {
                    col.HeaderText = columnMap[col.Name].Header;
                    col.FillWeight = columnMap[col.Name].Weight;
                }

                // Ensure all columns use the correct style
                col.DefaultCellStyle.ForeColor = textColor;
                col.DefaultCellStyle.BackColor = gridRowColor;
                col.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            }
        }

        private void UpdateRecordCount()
        {
            int count = 0;

            if (dgvPeople.DataSource is DataTable dt)
            {
                count = dt.DefaultView.Count;
            }
            else
            {
                count = dgvPeople.Rows.Count;
            }

            lblRecordsCount.Text = "# Records: " + count;
        }

        private void FilterData()
        {
            if (!(dgvPeople.DataSource is DataTable dt)) return;

            string filterColumn = cmbFilterBy.SelectedItem?.ToString() ?? "None";
            string filterText = txtFilterValue.Text.Trim().ToLower();

            if (filterColumn == "None" || string.IsNullOrEmpty(filterText))
            {
                dt.DefaultView.RowFilter = "";
            }
            else
            {
                string columnName = filterColumn.Replace(" ", "");

                if (filterColumn == "Person ID") columnName = "PersonID";
                else if (filterColumn == "National No") columnName = "NationalNo";
                else if (filterColumn == "Full Name") columnName = "FullName";

                dt.DefaultView.RowFilter = string.Format("[{0}] LIKE '%{1}%'", columnName, filterText.Replace("'", "''"));
            }

            UpdateRecordCount();
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson addForm = new frmAddEditPerson();

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                // Refresh the grid after adding
                LoadPeopleFromDatabase();
            }
        }

        private int GetSelectedPersonID()
        {
            if (dgvPeople.CurrentRow == null || dgvPeople.CurrentRow.IsNewRow)
                return -1;

            // Get PersonID from the "PersonID" column
            object value = dgvPeople.CurrentRow.Cells["PersonID"].Value;
            if (value == null || value == DBNull.Value)
                return -1;

            return Convert.ToInt32(value);
        }

        private void miShowDetails_Click(object sender, EventArgs e)
        {
            int personID = GetSelectedPersonID();

            if (personID <= 0)
            {
                MessageBox.Show("Please select a person first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            frmShowPersonDetails detailsForm = new frmShowPersonDetails(personID);
            detailsForm.ShowDialog();
        }


        private void miAddNewPerson_Click(object sender, EventArgs e) => btnAddPerson_Click(sender, e);

        private void miEdit_Click(object sender, EventArgs e)
        {
            int personID = GetSelectedPersonID();

            if (personID <= 0)
            {
                MessageBox.Show("Please select a person first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Open AddEdit form in Edit mode - PersonID is passed but cannot be changed
            frmAddEditPerson editForm = new frmAddEditPerson(personID);

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                // Refresh grid after editing
                LoadPeopleFromDatabase();
            }
        }

        private void miDelete_Click(object sender, EventArgs e)
        {
            int personID = GetSelectedPersonID();

            if (personID <= 0)
            {
                MessageBox.Show("Please select a person first.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fullName = dgvPeople.CurrentRow.Cells["FullName"].Value?.ToString();

            if (MessageBox.Show($"Are you sure you want to delete {fullName}?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                // Delete from database
                if (clsPeople.DeletePerson(personID))
                {
                    MessageBox.Show("Person deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Refresh grid from database
                    LoadPeopleFromDatabase();
                }
                else
                {
                    MessageBox.Show("Failed to delete person.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cmbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterData();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            FilterData();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            string filterColumn = cmbFilterBy.SelectedItem?.ToString() ?? "None";
            if (filterColumn == "Person ID" && !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private bool isDragging = false;
        private Point dragCursorPoint, dragFormPoint;

        private void pnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            isDragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private void pnlHeader_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(dif));
            }
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlHeader_MouseUp(object sender, MouseEventArgs e) { isDragging = false; }
    }
}