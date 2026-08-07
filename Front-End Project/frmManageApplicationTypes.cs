using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmManageApplicationTypes : Form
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
        private ToolStripMenuItem miEditApplicationType;

        public frmManageApplicationTypes()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;

            CustomizeUI();
            SetupDataGridView();
            SetupContextMenu();
            LoadApplicationTypesFromDatabase(); // <-- CONNECTED TO BACKEND
        }

        private void LoadApplicationTypesFromDatabase()
        {
            dgvApplicationTypes.Rows.Clear();

            // Call the backend method to get all application types
            DataTable dt = clsApplicationTypes.GetAllApplicationTypes();

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    int id = Convert.ToInt32(row["ID"]);
                    string title = row["Title"].ToString();
                    decimal fees = Convert.ToDecimal(row["Fees"]);

                    dgvApplicationTypes.Rows.Add(id, title, fees.ToString("0.000"));
                }
            }
            else
            {
                MessageBox.Show("No application types found or an error occurred while loading data.",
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

            picIcon.Image = CreateApplicationTypesIcon(100, 100);
            picIcon.BackColor = Color.Transparent;
        }

        private Bitmap CreateApplicationTypesIcon(int width, int height)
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
                    g.DrawRectangle(pen, cx - 28, cy - 32, 40, 50);
                    g.DrawLine(pen, cx - 23, cy - 22, cx + 7, cy - 22);
                    g.DrawLine(pen, cx - 23, cy - 12, cx + 7, cy - 12);
                    g.DrawLine(pen, cx - 23, cy - 2, cx + 2, cy - 2);
                }

                using (Pen pen = new Pen(accentColor, 2f))
                {
                    g.DrawRectangle(pen, cx - 18, cy - 22, 40, 50);
                    g.DrawLine(pen, cx - 13, cy - 12, cx + 17, cy - 12);
                    g.DrawLine(pen, cx - 13, cy - 2, cx + 17, cy - 2);
                    g.DrawLine(pen, cx - 13, cy + 8, cx + 12, cy + 8);
                    g.DrawLine(pen, cx - 13, cy + 18, cx + 7, cy + 18);
                }

                using (Pen pen = new Pen(Color.FromArgb(150, 150, 150), 1.5f))
                {
                    int gx = cx + 20;
                    int gy = cy + 24;
                    g.DrawEllipse(pen, gx - 14, gy - 14, 28, 28);
                    g.DrawEllipse(pen, gx - 5, gy - 5, 10, 10);
                    for (int i = 0; i < 8; i++)
                    {
                        double angle = i * Math.PI / 4;
                        int x1 = (int)(gx + 9 * Math.Cos(angle));
                        int y1 = (int)(gy + 9 * Math.Sin(angle));
                        int x2 = (int)(gx + 13 * Math.Cos(angle));
                        int y2 = (int)(gy + 13 * Math.Sin(angle));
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

            miEditApplicationType = new ToolStripMenuItem();
            miEditApplicationType.Text = "Edit Application Type";
            miEditApplicationType.Image = CreateEditIcon(16, 16);
            miEditApplicationType.BackColor = Color.FromArgb(40, 50, 70);
            miEditApplicationType.ForeColor = Color.White;
            miEditApplicationType.Font = new Font("Segoe UI", 9F);
            miEditApplicationType.Padding = new Padding(8, 6, 8, 6);
            miEditApplicationType.Click += MiEditApplicationType_Click;

            cmsEditMenu.Items.Add(miEditApplicationType);

            dgvApplicationTypes.ContextMenuStrip = cmsEditMenu;
            dgvApplicationTypes.MouseDown += DgvApplicationTypes_MouseDown;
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

        private void DgvApplicationTypes_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                DataGridView.HitTestInfo hit = dgvApplicationTypes.HitTest(e.X, e.Y);
                if (hit.RowIndex >= 0)
                {
                    dgvApplicationTypes.ClearSelection();
                    dgvApplicationTypes.Rows[hit.RowIndex].Selected = true;
                    dgvApplicationTypes.CurrentCell = dgvApplicationTypes.Rows[hit.RowIndex].Cells[0];
                }
            }
        }

        private void MiEditApplicationType_Click(object sender, EventArgs e)
        {
            if (dgvApplicationTypes.SelectedRows.Count == 0) return;

            DataGridViewRow selectedRow = dgvApplicationTypes.SelectedRows[0];
            int id = Convert.ToInt32(selectedRow.Cells["ID"].Value);
            string title = selectedRow.Cells["Title"].Value.ToString();
            decimal fees = Convert.ToDecimal(selectedRow.Cells["Fees"].Value);

            using (frmUpdateApplicationType updateForm = new frmUpdateApplicationType(id, title, fees))
            {
                if (updateForm.ShowDialog(this) == DialogResult.OK && updateForm.IsSaved)
                {
                    selectedRow.Cells["Title"].Value = updateForm.UpdatedTitle;
                    selectedRow.Cells["Fees"].Value = updateForm.UpdatedFees.ToString("0.000");
                }
            }
        }

        private void SetupDataGridView()
        {
            dgvApplicationTypes.BackgroundColor = darkBg;
            dgvApplicationTypes.BorderStyle = BorderStyle.None;
            dgvApplicationTypes.DefaultCellStyle.ForeColor = textColor;
            dgvApplicationTypes.DefaultCellStyle.BackColor = gridRowColor;
            dgvApplicationTypes.DefaultCellStyle.SelectionBackColor = accentColor;
            dgvApplicationTypes.DefaultCellStyle.SelectionForeColor = darkBg;
            dgvApplicationTypes.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvApplicationTypes.EnableHeadersVisualStyles = false;
            dgvApplicationTypes.ColumnHeadersDefaultCellStyle.BackColor = gridHeaderColor;
            dgvApplicationTypes.ColumnHeadersDefaultCellStyle.ForeColor = accentColor;
            dgvApplicationTypes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvApplicationTypes.ColumnHeadersHeight = 35;
            dgvApplicationTypes.RowsDefaultCellStyle.BackColor = gridRowColor;
            dgvApplicationTypes.AlternatingRowsDefaultCellStyle.BackColor = gridAltRowColor;
            dgvApplicationTypes.GridColor = borderColor;
            dgvApplicationTypes.RowHeadersVisible = false;
            dgvApplicationTypes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApplicationTypes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvApplicationTypes.ReadOnly = true;
            dgvApplicationTypes.AllowUserToAddRows = false;
            dgvApplicationTypes.AllowUserToDeleteRows = false;
            dgvApplicationTypes.AllowUserToResizeRows = false;
            dgvApplicationTypes.RowTemplate.Height = 28;

            dgvApplicationTypes.Columns.Clear();
            dgvApplicationTypes.Columns.Add("ID", "ID");
            dgvApplicationTypes.Columns.Add("Title", "Title");
            dgvApplicationTypes.Columns.Add("Fees", "Fees");

            dgvApplicationTypes.Columns["ID"].FillWeight = 15;
            dgvApplicationTypes.Columns["Title"].FillWeight = 60;
            dgvApplicationTypes.Columns["Fees"].FillWeight = 25;
        }

        private void UpdateRecordCount()
        {
            int count = dgvApplicationTypes.Rows.Count;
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