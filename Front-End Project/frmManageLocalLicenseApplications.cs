using System;
using System.Drawing;
using System.Windows.Forms;

namespace Front_End_Project
{
    partial class frmManageLocalLicenseApplications
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.pnlTitleSection = new Guna.UI2.WinForms.Guna2Panel();
            this.picTitle = new Guna.UI2.WinForms.Guna2PictureBox();
            this.lblMainTitle = new System.Windows.Forms.Label();
            this.pnlFilter = new Guna.UI2.WinForms.Guna2Panel();
            this.lblFilterBy = new System.Windows.Forms.Label();
            this.cmbFilter = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtFilter = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnAddNew = new Guna.UI2.WinForms.Guna2Button();
            this.dgvApplications = new System.Windows.Forms.DataGridView();
            this.lblRecords = new System.Windows.Forms.Label();
            this.cmsRowMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiShowDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiCancel = new System.Windows.Forms.ToolStripMenuItem();

            // Sub-menu declarations
            this.tsmiScheduleTests = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiScheduleVisionTest = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiScheduleWrittenTest = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiScheduleStreetTest = new System.Windows.Forms.ToolStripMenuItem();

            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiIssueLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiShowLicense = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiShowHistory = new System.Windows.Forms.ToolStripMenuItem();

            this.pnlHeader.SuspendLayout();
            this.pnlTitleSection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTitle)).BeginInit();
            this.pnlFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplications)).BeginInit();
            this.cmsRowMenu.SuspendLayout();
            this.SuspendLayout();

            Color darkBg = Color.FromArgb(15, 23, 42);
            Color accentColor = Color.FromArgb(100, 255, 218);
            Color textColor = Color.White;
            Color textGray = Color.FromArgb(148, 163, 184);
            Color inputBg = Color.FromArgb(30, 41, 59);
            Color borderColor = Color.FromArgb(51, 65, 85);
            Color errorColor = Color.FromArgb(255, 80, 80);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = darkBg;
            this.ClientSize = new System.Drawing.Size(1100, 650);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmManageLocalLicenseApplications";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Local Driving License Applications";

            // ========== HEADER ==========
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.FillColor = darkBg;
            this.pnlHeader.Height = 40;
            this.pnlHeader.Name = "pnlHeader";

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = accentColor;
            this.lblTitle.Location = new System.Drawing.Point(12, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(220, 19);
            this.lblTitle.Text = "Local Driving License Applications";

            this.btnClose.FillColor = errorColor;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.HoverState.FillColor = Color.DarkRed;
            this.btnClose.Location = new System.Drawing.Point(1055, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(32, 28);
            this.btnClose.Text = "\u2715";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.btnClose);

            // ========== TITLE SECTION ==========
            this.pnlTitleSection.BackColor = darkBg;
            this.pnlTitleSection.Location = new System.Drawing.Point(0, 40);
            this.pnlTitleSection.Name = "pnlTitleSection";
            this.pnlTitleSection.Size = new System.Drawing.Size(1100, 130);

            this.picTitle.Location = new System.Drawing.Point(490, 5);
            this.picTitle.Name = "picTitle";
            this.picTitle.Size = new System.Drawing.Size(80, 80);
            this.picTitle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.lblMainTitle.AutoSize = true;
            this.lblMainTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblMainTitle.ForeColor = Color.FromArgb(180, 40, 40);
            this.lblMainTitle.Location = new System.Drawing.Point(280, 88);
            this.lblMainTitle.Name = "lblMainTitle";
            this.lblMainTitle.Size = new System.Drawing.Size(540, 41);
            this.lblMainTitle.Text = "Local Driving License Applications";

            this.pnlTitleSection.Controls.Add(this.picTitle);
            this.pnlTitleSection.Controls.Add(this.lblMainTitle);

            // ========== FILTER PANEL ==========
            this.pnlFilter.BackColor = darkBg;
            this.pnlFilter.Location = new System.Drawing.Point(20, 175);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1060, 45);

            this.lblFilterBy.AutoSize = true;
            this.lblFilterBy.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFilterBy.ForeColor = textColor;
            this.lblFilterBy.Location = new System.Drawing.Point(0, 10);
            this.lblFilterBy.Text = "Filter By:";

            this.cmbFilter.BackColor = System.Drawing.Color.Transparent;
            this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilter.FillColor = inputBg;
            this.cmbFilter.FocusedColor = accentColor;
            this.cmbFilter.ForeColor = textColor;
            this.cmbFilter.ItemHeight = 30;
            this.cmbFilter.Location = new System.Drawing.Point(70, 5);
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Size = new System.Drawing.Size(140, 36);

            this.txtFilter.FillColor = inputBg;
            this.txtFilter.FocusedState.BorderColor = accentColor;
            this.txtFilter.ForeColor = textColor;
            this.txtFilter.HoverState.BorderColor = accentColor;
            this.txtFilter.Location = new System.Drawing.Point(220, 5);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(200, 36);
            this.txtFilter.Visible = false;

            this.btnAddNew.FillColor = Color.Transparent;
            this.btnAddNew.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.btnAddNew.ForeColor = accentColor;
            this.btnAddNew.Location = new System.Drawing.Point(1020, 0);
            this.btnAddNew.Name = "btnAddNew";
            this.btnAddNew.Size = new System.Drawing.Size(40, 40);
            this.btnAddNew.Text = "\u2295";
            this.btnAddNew.Click += new System.EventHandler(this.btnAddNew_Click);

            this.pnlFilter.Controls.Add(this.lblFilterBy);
            this.pnlFilter.Controls.Add(this.cmbFilter);
            this.pnlFilter.Controls.Add(this.txtFilter);
            this.pnlFilter.Controls.Add(this.btnAddNew);

            // ========== DATA GRID ==========
            this.dgvApplications.Location = new System.Drawing.Point(20, 230);
            this.dgvApplications.Name = "dgvApplications";
            this.dgvApplications.Size = new System.Drawing.Size(1060, 320);

            // ========== RECORDS LABEL ==========
            this.lblRecords.AutoSize = true;
            this.lblRecords.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRecords.ForeColor = textGray;
            this.lblRecords.Location = new System.Drawing.Point(20, 560);
            this.lblRecords.Text = "# Records: 0";

            // ========== CONTEXT MENU ==========
            this.cmsRowMenu.BackColor = inputBg;
            this.cmsRowMenu.ForeColor = textColor;
            this.cmsRowMenu.Size = new System.Drawing.Size(241, 238);
            this.cmsRowMenu.Renderer = new DarkContextMenuRenderer();
            this.cmsRowMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiShowDetails,
                this.tsmiEdit,
                this.tsmiDelete,
                this.toolStripSeparator1,
                this.tsmiCancel,
                this.tsmiScheduleTests,
                this.toolStripSeparator2,
                this.tsmiIssueLicense,
                this.tsmiShowLicense,
                this.tsmiShowHistory
            });

            this.tsmiShowDetails.Text = "Show Application Details";
            this.tsmiShowDetails.Image = CreateMenuIcon("details");
            this.tsmiShowDetails.Click += new System.EventHandler(this.tsmiShowDetails_Click);

            this.tsmiEdit.Text = "Edit Application";
            this.tsmiEdit.Image = CreateMenuIcon("edit");
            this.tsmiEdit.Click += new System.EventHandler(this.tsmiEdit_Click);

            this.tsmiDelete.Text = "Delete Application";
            this.tsmiDelete.Image = CreateMenuIcon("delete");
            this.tsmiDelete.Click += new System.EventHandler(this.tsmiDelete_Click);

            this.toolStripSeparator1.Size = new System.Drawing.Size(237, 6);

            this.tsmiCancel.Text = "Cancel Application";
            this.tsmiCancel.Image = CreateMenuIcon("cancel");
            this.tsmiCancel.Click += new System.EventHandler(this.tsmiCancel_Click);

            // Setup Parent Schedule Tests Menu Dropdown Container
            this.tsmiScheduleTests.Text = "Schedule Tests";
            this.tsmiScheduleTests.Image = CreateMenuIcon("schedule");
            this.tsmiScheduleTests.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiScheduleVisionTest,
                this.tsmiScheduleWrittenTest,
                this.tsmiScheduleStreetTest
            });


            // Apply dark theme to the submenu dropdown
            this.tsmiScheduleTests.DropDown.BackColor = inputBg;
            this.tsmiScheduleTests.DropDown.ForeColor = textColor;
            this.tsmiScheduleTests.DropDown.Renderer = new DarkContextMenuRenderer();

            // Dropdown sub items handlers setup cleanly
            this.tsmiScheduleVisionTest.Text = "Schedule Vision Test";
            this.tsmiScheduleVisionTest.Image = CreateMenuIcon("vision");
            this.tsmiScheduleVisionTest.Click += new System.EventHandler(this.tsmiScheduleVisionTest_Click);

            this.tsmiScheduleWrittenTest.Text = "Schedule Written Test";
            this.tsmiScheduleWrittenTest.Image = CreateMenuIcon("written");
            this.tsmiScheduleWrittenTest.Click += new System.EventHandler(this.tsmiScheduleWrittenTest_Click);

            this.tsmiScheduleStreetTest.Text = "Schedule Street Test";
            this.tsmiScheduleStreetTest.Image = CreateMenuIcon("street");
            this.tsmiScheduleStreetTest.Click += new System.EventHandler(this.tsmiScheduleStreetTest_Click);

            this.toolStripSeparator2.Size = new System.Drawing.Size(237, 6);

            this.tsmiIssueLicense.Text = "Issue Driving License (First Time)";
            this.tsmiIssueLicense.Image = CreateMenuIcon("license");
            this.tsmiIssueLicense.Click += new System.EventHandler(this.tsmiIssueLicense_Click);

            this.tsmiShowLicense.Text = "Show License";
            this.tsmiShowLicense.Image = CreateMenuIcon("show");
            this.tsmiShowLicense.Click += new System.EventHandler(this.tsmiShowLicense_Click);

            this.tsmiShowHistory.Text = "Show Person License History";
            this.tsmiShowHistory.Image = CreateMenuIcon("history");
            this.tsmiShowHistory.Click += new System.EventHandler(this.tsmiShowHistory_Click);

            // ========== ADD CONTROLS ==========
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlTitleSection);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.dgvApplications);
            this.Controls.Add(this.lblRecords);

            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlTitleSection.ResumeLayout(false);
            this.pnlTitleSection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picTitle)).EndInit();
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplications)).EndInit();
            this.cmsRowMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Bitmap CreateMenuIcon(string type)
        {
            Bitmap bmp = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                Color iconColor = Color.FromArgb(100, 255, 218);

                using (Pen pen = new Pen(iconColor, 1.5f))
                {
                    if (type == "details") { g.DrawEllipse(pen, 2, 2, 10, 10); g.DrawLine(pen, 10, 10, 16, 16); }
                    else if (type == "edit") { g.DrawLine(pen, 4, 12, 14, 2); g.DrawLine(pen, 2, 17, 5, 17); }
                    else if (type == "delete") { g.DrawRectangle(pen, 4, 6, 12, 12); g.DrawLine(pen, 6, 9, 14, 9); }
                    else if (type == "cancel") { g.DrawEllipse(pen, 2, 2, 16, 16); g.DrawLine(pen, 6, 6, 14, 14); }
                    else if (type == "schedule") { g.DrawRectangle(pen, 3, 4, 14, 13); g.DrawLine(pen, 3, 8, 17, 8); }
                    else if (type == "vision") { g.DrawEllipse(pen, 3, 6, 14, 8); g.DrawEllipse(pen, 8, 8, 4, 4); }
                    else if (type == "written") { g.DrawRectangle(pen, 5, 3, 10, 14); g.DrawLine(pen, 7, 7, 13, 7); g.DrawLine(pen, 7, 11, 13, 11); }
                    else if (type == "street") { g.DrawRectangle(pen, 3, 5, 14, 10); g.DrawEllipse(pen, 5, 11, 3, 3); g.DrawEllipse(pen, 12, 11, 3, 3); }
                    else if (type == "license") { g.DrawRectangle(pen, 2, 4, 16, 12); g.DrawEllipse(pen, 5, 7, 4, 4); }
                    else if (type == "show") { g.DrawRectangle(pen, 4, 2, 12, 16); }
                    else if (type == "history") { g.DrawEllipse(pen, 6, 3, 8, 8); }
                }
            }
            return bmp;
        }

        private Guna.UI2.WinForms.Guna2Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private Guna.UI2.WinForms.Guna2Button btnClose;
        private Guna.UI2.WinForms.Guna2Panel pnlTitleSection;
        private Guna.UI2.WinForms.Guna2PictureBox picTitle;
        private System.Windows.Forms.Label lblMainTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlFilter;
        private System.Windows.Forms.Label lblFilterBy;
        private Guna.UI2.WinForms.Guna2ComboBox cmbFilter;
        private Guna.UI2.WinForms.Guna2TextBox txtFilter;
        private Guna.UI2.WinForms.Guna2Button btnAddNew;
        private System.Windows.Forms.DataGridView dgvApplications;
        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.ContextMenuStrip cmsRowMenu;
        private System.Windows.Forms.ToolStripMenuItem tsmiShowDetails;
        private System.Windows.Forms.ToolStripMenuItem tsmiEdit;
        private System.Windows.Forms.ToolStripMenuItem tsmiDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem tsmiCancel;

        // Sub menus
        private System.Windows.Forms.ToolStripMenuItem tsmiScheduleTests;
        private System.Windows.Forms.ToolStripMenuItem tsmiScheduleVisionTest;
        private System.Windows.Forms.ToolStripMenuItem tsmiScheduleWrittenTest;
        private System.Windows.Forms.ToolStripMenuItem tsmiScheduleStreetTest;

        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem tsmiIssueLicense;
        private System.Windows.Forms.ToolStripMenuItem tsmiShowLicense;
        private System.Windows.Forms.ToolStripMenuItem tsmiShowHistory;
    }

    public class DarkContextMenuRenderer : ToolStripProfessionalRenderer
    {
        private readonly Color menuBack = Color.FromArgb(30, 41, 59);
        private readonly Color menuHover = Color.FromArgb(51, 65, 85);
        private readonly Color menuBorder = Color.FromArgb(51, 65, 85);

        public DarkContextMenuRenderer() : base(new DarkContextMenuColorTable()) { }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Selected && e.Item.Enabled)
            {
                Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);
                using (SolidBrush brush = new SolidBrush(menuHover))
                    e.Graphics.FillRectangle(brush, rect);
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
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using (Pen pen = new Pen(menuBorder))
                e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
        }
    }

    public class DarkContextMenuColorTable : ProfessionalColorTable
    {
        public override Color MenuBorder => Color.FromArgb(51, 65, 85);
        public override Color MenuItemBorder => Color.Transparent;
        public override Color MenuItemSelected => Color.FromArgb(51, 65, 85);
        public override Color MenuItemSelectedGradientBegin => Color.FromArgb(51, 65, 85);
        public override Color MenuItemSelectedGradientEnd => Color.FromArgb(51, 65, 85);
        public override Color ToolStripDropDownBackground => Color.FromArgb(30, 41, 59);
        public override Color ImageMarginGradientBegin => Color.FromArgb(30, 41, 59);
        public override Color ImageMarginGradientMiddle => Color.FromArgb(30, 41, 59);
        public override Color ImageMarginGradientEnd => Color.FromArgb(30, 41, 59);
    }
}