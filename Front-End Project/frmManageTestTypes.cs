using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmManageTestTypes : Form
    {
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color labelColor = Color.Gray;
        private readonly Color gridHeaderColor = Color.FromArgb(51, 65, 85);
        private readonly Color gridRowColor = Color.FromArgb(15, 23, 42);
        private readonly Color gridAltRowColor = Color.FromArgb(20, 30, 50);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);

        private ContextMenuStrip cmsEditMenu;
        private ToolStripMenuItem miEditTestType;

        public frmManageTestTypes()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;

            CustomizeUI();
            SetupDataGridView();
            SetupContextMenu();
            LoadTestTypesFromDatabase(); // <-- CONNECTED TO BACKEND
        }

        private void LoadTestTypesFromDatabase()
        {
            dgvTestTypes.Rows.Clear();

            // Call the backend method to get all test types
            DataTable dt = clsTestTypes.GetAllTestTypes();

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    int id = Convert.ToInt32(row["ID"]);
                    string title = row["Title"].ToString();
                    string description = row["Description"].ToString();
                    decimal fees = Convert.ToDecimal(row["Fees"]);

                    dgvTestTypes.Rows.Add(id, title, description, fees.ToString("0.000"));
                }
            }
            else
            {
                MessageBox.Show("No test types found or an error occurred while loading data.",
                                "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            UpdateRecordCount();
        }

        private void CustomizeUI()
        {
            lblFormTitle.BackColor = Color.Transparent;
            lblFormTitle.ForeColor = accentColor;
            lblFormTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            lblTitle.ForeColor = Color.FromArgb(220, 50, 50);
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.BackColor = Color.Transparent;

            lblRecordsCount.ForeColor = labelColor;
            lblRecordsCount.Font = new Font("Segoe UI", 9F);
            lblRecordsCount.BackColor = Color.Transparent;

            btnClose.FillColor = Color.Red;
            btnClose.ForeColor = Color.White;
            btnClose.Text = "Close";
            btnClose.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClose.BorderRadius = 5;
            btnClose.HoverState.FillColor = Color.DarkRed;
            btnClose.TextAlign = HorizontalAlignment.Center;

            picIcon.Image = CreateTestTypesIcon(100, 100);
            picIcon.BackColor = Color.Transparent;
        }

        private Bitmap CreateTestTypesIcon(int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                int cx = width / 2;
                int cy = height / 2;

                using (Pen pen = new Pen(Color.FromArgb(200, 180, 100), 2f))
                {
                    g.DrawRectangle(pen, cx - 25, cy - 30, 40, 50);
                    g.DrawLine(pen, cx - 15, cy - 30, cx - 15, cy - 38);
                    g.DrawLine(pen, cx + 5, cy - 30, cx + 5, cy - 38);
                    g.DrawLine(pen, cx - 15, cy - 38, cx + 5, cy - 38);
                }

                using (Pen greenPen = new Pen(Color.FromArgb(34, 197, 94), 2f))
                {
                    g.DrawLine(greenPen, cx - 18, cy - 18, cx - 14, cy - 14);
                    g.DrawLine(greenPen, cx - 14, cy - 14, cx - 8, cy - 22);
                }

                using (Pen redPen = new Pen(Color.FromArgb(239, 68, 68), 2f))
                {
                    g.DrawLine(redPen, cx - 18, cy - 4, cx - 8, cy + 6);
                    g.DrawLine(redPen, cx - 18, cy + 6, cx - 8, cy - 4);
                }

                using (Pen greenPen2 = new Pen(Color.FromArgb(34, 197, 94), 2f))
                {
                    g.DrawLine(greenPen2, cx - 18, cy + 12, cx - 14, cy + 16);
                    g.DrawLine(greenPen2, cx - 14, cy + 16, cx - 8, cy + 8);
                }

                using (Pen pen = new Pen(accentColor, 2f))
                {
                    int gx = cx + 18;
                    int gy = cy + 18;
                    g.DrawEllipse(pen, gx - 12, gy - 12, 24, 24);
                    g.DrawEllipse(pen, gx - 5, gy - 5, 10, 10);
                    for (int i = 0; i < 8; i++)
                    {
                        double angle = i * Math.PI / 4;
                        int x1 = (int)(gx + 8 * Math.Cos(angle));
                        int y1 = (int)(gy + 8 * Math.Sin(angle));
                        int x2 = (int)(gx + 12 * Math.Cos(angle));
                        int y2 = (int)(gy + 12 * Math.Sin(angle));
                        g.DrawLine(pen, x1, y1, x2, y2);
                    }
                }
            }
            return bmp;
        }

        private void SetupContextMenu()
        {
            cmsEditMenu = new ContextMenuStrip();
            cmsEditMenu.Renderer = new DarkMenuRenderer();
            cmsEditMenu.BackColor = Color.FromArgb(40, 50, 70);
            cmsEditMenu.ForeColor = Color.White;
            cmsEditMenu.ShowImageMargin = true;
            cmsEditMenu.ImageScalingSize = new Size(16, 16);

            miEditTestType = new ToolStripMenuItem();
            miEditTestType.Text = "Edit Test Type";
            miEditTestType.Image = CreateEditIcon(16, 16);
            miEditTestType.BackColor = Color.FromArgb(40, 50, 70);
            miEditTestType.ForeColor = Color.White;
            miEditTestType.Font = new Font("Segoe UI", 9F);
            miEditTestType.Padding = new Padding(8, 6, 8, 6);
            miEditTestType.Click += MiEditTestType_Click;

            cmsEditMenu.Items.Add(miEditTestType);

            dgvTestTypes.ContextMenuStrip = cmsEditMenu;
            dgvTestTypes.MouseDown += DgvTestTypes_MouseDown;
        }

        private Bitmap CreateEditIcon(int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                using (Pen pen = new Pen(accentColor, 1.5f))
                {
                    g.DrawLine(pen, 3, 13, 5, 11);
                    g.DrawLine(pen, 5, 11, 12, 4);
                    g.DrawLine(pen, 12, 4, 14, 2);
                    g.DrawLine(pen, 14, 2, 14, 4);
                    g.DrawLine(pen, 14, 4, 7, 11);
                    g.DrawLine(pen, 7, 11, 5, 13);
                    g.DrawLine(pen, 3, 13, 5, 13);
                }
            }
            return bmp;
        }

        private void DgvTestTypes_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                DataGridView.HitTestInfo hit = dgvTestTypes.HitTest(e.X, e.Y);
                if (hit.RowIndex >= 0)
                {
                    dgvTestTypes.ClearSelection();
                    dgvTestTypes.Rows[hit.RowIndex].Selected = true;
                    dgvTestTypes.CurrentCell = dgvTestTypes.Rows[hit.RowIndex].Cells[0];
                }
            }
        }

        private void MiEditTestType_Click(object sender, EventArgs e)
        {
            if (dgvTestTypes.SelectedRows.Count == 0) return;

            DataGridViewRow selectedRow = dgvTestTypes.SelectedRows[0];
            int id = Convert.ToInt32(selectedRow.Cells["ID"].Value);
            string title = selectedRow.Cells["Title"].Value.ToString();
            string description = selectedRow.Cells["Description"].Value.ToString();
            decimal fees = Convert.ToDecimal(selectedRow.Cells["Fees"].Value);

            using (frmUpdateTestType updateForm = new frmUpdateTestType(id, title, description, fees))
            {
                if (updateForm.ShowDialog(this) == DialogResult.OK && updateForm.IsSaved)
                {
                    selectedRow.Cells["Title"].Value = updateForm.UpdatedTitle;
                    selectedRow.Cells["Description"].Value = updateForm.UpdatedDescription;
                    selectedRow.Cells["Fees"].Value = updateForm.UpdatedFees.ToString("0.000");
                }
            }
        }

        private void SetupDataGridView()
        {
            dgvTestTypes.BackgroundColor = darkBg;
            dgvTestTypes.BorderStyle = BorderStyle.None;
            dgvTestTypes.DefaultCellStyle.ForeColor = textColor;
            dgvTestTypes.DefaultCellStyle.BackColor = gridRowColor;
            dgvTestTypes.DefaultCellStyle.SelectionBackColor = accentColor;
            dgvTestTypes.DefaultCellStyle.SelectionForeColor = darkBg;
            dgvTestTypes.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvTestTypes.EnableHeadersVisualStyles = false;
            dgvTestTypes.ColumnHeadersDefaultCellStyle.BackColor = gridHeaderColor;
            dgvTestTypes.ColumnHeadersDefaultCellStyle.ForeColor = accentColor;
            dgvTestTypes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvTestTypes.ColumnHeadersHeight = 35;
            dgvTestTypes.RowsDefaultCellStyle.BackColor = gridRowColor;
            dgvTestTypes.AlternatingRowsDefaultCellStyle.BackColor = gridAltRowColor;
            dgvTestTypes.GridColor = borderColor;
            dgvTestTypes.RowHeadersVisible = false;
            dgvTestTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTestTypes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTestTypes.ReadOnly = true;
            dgvTestTypes.AllowUserToAddRows = false;
            dgvTestTypes.AllowUserToDeleteRows = false;
            dgvTestTypes.AllowUserToResizeRows = false;
            dgvTestTypes.RowTemplate.Height = 28;

            dgvTestTypes.Columns.Clear();
            dgvTestTypes.Columns.Add("ID", "ID");
            dgvTestTypes.Columns.Add("Title", "Title");
            dgvTestTypes.Columns.Add("Description", "Description");
            dgvTestTypes.Columns.Add("Fees", "Fees");

            dgvTestTypes.Columns["ID"].FillWeight = 10;
            dgvTestTypes.Columns["Title"].FillWeight = 25;
            dgvTestTypes.Columns["Description"].FillWeight = 50;
            dgvTestTypes.Columns["Fees"].FillWeight = 15;
        }

        private void UpdateRecordCount()
        {
            int count = dgvTestTypes.Rows.Count;
            lblRecordsCount.Text = "# Records: " + count;
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();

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

        private void pnlHeader_MouseUp(object sender, MouseEventArgs e) { isDragging = false; }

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
    }
}