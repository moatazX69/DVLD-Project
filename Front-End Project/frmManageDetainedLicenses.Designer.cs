using Guna.UI2.WinForms;
using System.Drawing;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using Label = System.Windows.Forms.Label; // resolves ambiguity with System.Web.UI.WebControls.Label
using BorderStyle = System.Windows.Forms.BorderStyle; // resolves ambiguity with System.Web.UI.WebControls.BorderStyle

namespace Front_End_Project
{
    // NOTE: no ": Form" here — the base class is declared once, in frmManageDetainedLicenses.cs.
    partial class frmManageDetainedLicenses
    {
        /// <summary>Required designer variable.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Clean up any resources being used.</summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private Guna2Panel pnlTitleBar;
        private Label lblTitleBarText;
        private Guna2Button btnHeaderClose;

        private Label lblFormTitle;

        private Guna2Panel pnlFilter;
        private Label lblFilterHeader;
        private Guna2ComboBox cmbFilterBy;
        private Guna2TextBox txtFilterValue;
        private Guna2Button btnApplyFilter;

        private Guna2Panel pnlGrid;
        private DataGridView dgvDetained;

        private Label lblRecordCount;
        private Guna2Button btnClose;

        /// <summary>Required method for Designer support - do not modify the contents with the code editor.</summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ---- Form ----
            this.Text = "Manage Detained Licenses";
            this.Name = "frmManageDetainedLicenses";
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(760, 600);
            this.BackColor = ColorFormBg;
            this.Font = new Font("Segoe UI", 9F);

            // ---- Custom title bar ----
            pnlTitleBar = new Guna2Panel
            {
                Dock = DockStyle.Top,
                Height = 34,
                FillColor = ColorFormBg
            };
            EnableDrag(pnlTitleBar);

            lblTitleBarText = new Label
            {
                Text = "Manage Detained Licenses",
                ForeColor = ColorLabel,
                Font = new Font("Segoe UI", 9F),
                AutoSize = true,
                Location = new Point(12, 8),
                BackColor = Color.Transparent
            };
            EnableDrag(lblTitleBarText);

            btnHeaderClose = new Guna2Button
            {
                Text = "✕",
                Size = new Size(28, 28),
                Location = new Point(760 - 36, 3),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FillColor = ColorClose,
                ForeColor = Color.White,
                BorderRadius = 4,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnHeaderClose.Click += new System.EventHandler(this.btnHeaderClose_Click);

            pnlTitleBar.Controls.Add(lblTitleBarText);
            pnlTitleBar.Controls.Add(btnHeaderClose);

            // ---- Big page title ----
            lblFormTitle = new Label
            {
                Text = "List Detained Licenses",
                ForeColor = ColorAccent,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            lblFormTitle.Location = new Point((760 - 340) / 2, 44);

            // ---- Filter panel ----
            pnlFilter = new Guna2Panel
            {
                Location = new Point(20, 90),
                Size = new Size(720, 56),
                FillColor = ColorPanelBg,
                BorderColor = ColorBorder,
                BorderThickness = 1,
                BorderRadius = 6
            };

            lblFilterHeader = new Label { Text = "Filter By:", ForeColor = ColorValue, Location = new Point(14, 18), AutoSize = true, BackColor = Color.Transparent };

            cmbFilterBy = new Guna2ComboBox
            {
                Location = new Point(90, 12),
                Size = new Size(180, 32),
                FillColor = Color.FromArgb(27, 36, 56),
                BorderColor = ColorBorder,
                ForeColor = ColorValue,
                DropDownStyle = ComboBoxStyle.DropDownList,
                ItemHeight = 18,
                Font = new Font("Segoe UI", 9F)
            };
            cmbFilterBy.Items.AddRange(new object[]
            {
                "None",
                "Detain ID",
                "Is Released",
                "National No.",
                "Full Name",
                "Release Application ID"
            });
            cmbFilterBy.SelectedIndex = 0;
            cmbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cmbFilterBy_SelectedIndexChanged);

            txtFilterValue = new Guna2TextBox
            {
                Location = new Point(286, 12),
                Size = new Size(300, 32),
                FillColor = Color.FromArgb(27, 36, 56),
                BorderColor = ColorBorder,
                ForeColor = ColorValue,
                PlaceholderText = "Enter value...",
                Enabled = false
            };
            txtFilterValue.DisabledState.FillColor = Color.FromArgb(20, 26, 40);
            txtFilterValue.DisabledState.BorderColor = ColorBorder;
            txtFilterValue.DisabledState.ForeColor = ColorDisabledText;
            txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);

            btnApplyFilter = new Guna2Button
            {
                Location = new Point(602, 10),
                Size = new Size(104, 34),
                Text = "🔍 Apply",
                FillColor = ColorAccent,
                ForeColor = ColorAccentDark,
                BorderRadius = 6,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btnApplyFilter.Click += new System.EventHandler(this.btnApplyFilter_Click);

            pnlFilter.Controls.Add(lblFilterHeader);
            pnlFilter.Controls.Add(cmbFilterBy);
            pnlFilter.Controls.Add(txtFilterValue);
            pnlFilter.Controls.Add(btnApplyFilter);

            // ---- Grid panel ----
            pnlGrid = new Guna2Panel
            {
                Location = new Point(20, 158),
                Size = new Size(720, 380),
                FillColor = ColorPanelBg,
                BorderColor = ColorBorder,
                BorderThickness = 1,
                BorderRadius = 6,
                Padding = new Padding(1)
            };

            dgvDetained = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = ColorPanelBg,
                BorderStyle = BorderStyle.None,
                GridColor = ColorBorder,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 34,
                RowTemplate = { Height = 30 },
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                EnableHeadersVisualStyles = false,
                Font = new Font("Segoe UI", 9F)
            };

            dgvDetained.ColumnHeadersDefaultCellStyle.BackColor = ColorFormBg;
            dgvDetained.ColumnHeadersDefaultCellStyle.ForeColor = ColorLabel;
            dgvDetained.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvDetained.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorFormBg;
            dgvDetained.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            dgvDetained.DefaultCellStyle.BackColor = ColorPanelBg;
            dgvDetained.DefaultCellStyle.ForeColor = ColorValue;
            dgvDetained.DefaultCellStyle.SelectionBackColor = ColorAccent;
            dgvDetained.DefaultCellStyle.SelectionForeColor = ColorAccentDark;
            dgvDetained.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

            dgvDetained.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(23, 31, 51);
            dgvDetained.AlternatingRowsDefaultCellStyle.ForeColor = ColorValue;
            dgvDetained.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColorAccent;
            dgvDetained.AlternatingRowsDefaultCellStyle.SelectionForeColor = ColorAccentDark;

            dgvDetained.Columns.Add("colDetainId", "D.ID");
            dgvDetained.Columns.Add("colLicenseId", "L.ID");
            dgvDetained.Columns.Add("colDetainDate", "D.Date");
            dgvDetained.Columns.Add("colIsReleased", "Is Released");
            dgvDetained.Columns.Add("colFineFees", "Fine Fees");
            dgvDetained.Columns.Add("colReleaseDate", "Release Date");
            dgvDetained.Columns.Add("colNationalNo", "N.No.");
            dgvDetained.Columns.Add("colFullName", "Full Name");
            dgvDetained.Columns.Add("colReleaseAppId", "Release App.ID");

            dgvDetained.Columns["colDetainId"].FillWeight = 60;
            dgvDetained.Columns["colLicenseId"].FillWeight = 60;
            dgvDetained.Columns["colDetainDate"].FillWeight = 110;
            dgvDetained.Columns["colIsReleased"].FillWeight = 80;
            dgvDetained.Columns["colFineFees"].FillWeight = 80;
            dgvDetained.Columns["colReleaseDate"].FillWeight = 110;
            dgvDetained.Columns["colNationalNo"].FillWeight = 70;
            dgvDetained.Columns["colFullName"].FillWeight = 160;
            dgvDetained.Columns["colReleaseAppId"].FillWeight = 90;

            dgvDetained.Columns["colIsReleased"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvDetained.Columns["colFineFees"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            pnlGrid.Controls.Add(dgvDetained);

            // ---- Bottom row ----
            lblRecordCount = new Label
            {
                Text = "# Records: 0",
                ForeColor = ColorLabel,
                Location = new Point(20, 552),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            btnClose = new Guna2Button
            {
                Text = "Close",
                Location = new Point(640, 544),
                Size = new Size(100, 34),
                FillColor = Color.FromArgb(51, 61, 82),
                ForeColor = ColorValue,
                BorderRadius = 6
            };
            btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // ---- Add everything to the form ----
            this.Controls.Add(lblFormTitle);
            this.Controls.Add(pnlFilter);
            this.Controls.Add(pnlGrid);
            this.Controls.Add(lblRecordCount);
            this.Controls.Add(btnClose);
            this.Controls.Add(pnlTitleBar);

            this.ResumeLayout(false);
        }

        #endregion
    }
}