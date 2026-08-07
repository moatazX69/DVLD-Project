using System;
using System.Drawing;
using System.Windows.Forms;

namespace Front_End_Project
{
    partial class frmManageInternationalLicenseApplications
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
            this.dgvApplications = new System.Windows.Forms.DataGridView();
            this.lblRecords = new System.Windows.Forms.Label();
            this.cmsRowMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmiShowPersonDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiShowLicenseDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiShowLicenseHistory = new System.Windows.Forms.ToolStripMenuItem();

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
            this.Name = "frmManageInternationalLicenseApplications";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "International License Applications";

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
            this.lblTitle.Size = new System.Drawing.Size(240, 19);
            this.lblTitle.Text = "International License Applications";

            this.btnClose.FillColor = errorColor;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = Color.White;
            this.btnClose.HoverState.FillColor = Color.DarkRed;
            this.btnClose.Location = new System.Drawing.Point(1055, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(32, 28);
            this.btnClose.Text = "✕";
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
            this.lblMainTitle.Text = "International License Applications";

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
            this.cmbFilter.Size = new System.Drawing.Size(160, 36);

            this.txtFilter.FillColor = inputBg;
            this.txtFilter.FocusedState.BorderColor = accentColor;
            this.txtFilter.ForeColor = textColor;
            this.txtFilter.HoverState.BorderColor = accentColor;
            this.txtFilter.Location = new System.Drawing.Point(240, 5);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(200, 36);
            this.txtFilter.Visible = false;

            this.pnlFilter.Controls.Add(this.lblFilterBy);
            this.pnlFilter.Controls.Add(this.cmbFilter);
            this.pnlFilter.Controls.Add(this.txtFilter);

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
            this.cmsRowMenu.Size = new System.Drawing.Size(220, 100);
            this.cmsRowMenu.Renderer = new DarkContextMenuRenderer();
            this.cmsRowMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmiShowPersonDetails,
                this.tsmiShowLicenseDetails,
                this.toolStripSeparator1,
                this.tsmiShowLicenseHistory
            });

            this.tsmiShowPersonDetails.Text = "Show Person Details";
            this.tsmiShowPersonDetails.Image = CreateMenuIcon("person");
            this.tsmiShowPersonDetails.Click += new System.EventHandler(this.tsmiShowPersonDetails_Click);

            this.tsmiShowLicenseDetails.Text = "Show License Details";
            this.tsmiShowLicenseDetails.Image = CreateMenuIcon("license");
            this.tsmiShowLicenseDetails.Click += new System.EventHandler(this.tsmiShowLicenseDetails_Click);

            this.toolStripSeparator1.Size = new System.Drawing.Size(216, 6);

            this.tsmiShowLicenseHistory.Text = "Show Person License History";
            this.tsmiShowLicenseHistory.Image = CreateMenuIcon("history");
            this.tsmiShowLicenseHistory.Click += new System.EventHandler(this.tsmiShowLicenseHistory_Click);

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
                    if (type == "person")
                    {
                        // Person icon
                        g.DrawEllipse(pen, 6, 2, 8, 8);
                        g.DrawArc(pen, 3, 10, 14, 8, 0, 180);
                    }
                    else if (type == "license")
                    {
                        // License card icon
                        g.DrawRectangle(pen, 2, 4, 16, 12);
                        g.DrawEllipse(pen, 5, 7, 4, 4);
                        g.DrawLine(pen, 11, 8, 15, 8);
                        g.DrawLine(pen, 11, 11, 14, 11);
                    }
                    else if (type == "history")
                    {
                        // Two people + clock
                        g.DrawEllipse(pen, 2, 3, 6, 6);
                        g.DrawArc(pen, 0, 8, 10, 6, 0, 180);
                        g.DrawEllipse(pen, 10, 3, 6, 6);
                        g.DrawArc(pen, 8, 8, 10, 6, 0, 180);
                        g.DrawEllipse(pen, 12, 10, 6, 6);
                        g.DrawLine(pen, 15, 12, 15, 14);
                        g.DrawLine(pen, 15, 14, 17, 14);
                    }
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
        private System.Windows.Forms.DataGridView dgvApplications;
        private System.Windows.Forms.Label lblRecords;
        private System.Windows.Forms.ContextMenuStrip cmsRowMenu;
        private System.Windows.Forms.ToolStripMenuItem tsmiShowPersonDetails;
        private System.Windows.Forms.ToolStripMenuItem tsmiShowLicenseDetails;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem tsmiShowLicenseHistory;
    }
}