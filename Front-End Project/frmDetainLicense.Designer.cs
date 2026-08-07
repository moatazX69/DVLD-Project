using Guna.UI2.WinForms;
using System.Drawing;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using Label = System.Windows.Forms.Label; // resolves ambiguity with System.Web.UI.WebControls.Label

namespace Front_End_Project
{
    // NOTE: no ": Form" here — the base class is declared once, in frmDetainLicense.cs.
    // Declaring it in two partial files at once is what caused most of your errors.
    partial class frmDetainLicense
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
        private Label lblLicenseID;
        private Guna2TextBox txtLicenseID;
        private Guna2Button BtnSearch;

        private Guna2Panel pnlDriverInfo;
        private Label lblDriverInfoHeader;

        private Label lblClassIcon, lblClass, lblClassValue;
        private Label lblNameIcon, lblName, lblNameValue;
        private Label lblLicenseIdIcon, lblLicenseIdLbl, lblLicenseIdValue;
        private Label lblNationalNoIcon, lblNationalNo, lblNationalNoValue;
        private Label lblGenderIcon, lblGender, lblGenderValue;
        private Label lblIssueDateIcon, lblIssueDate, lblIssueDateValue;
        private Label lblIssueReasonIcon, lblIssueReason, lblIssueReasonValue;
        private Label lblNotesIcon, lblNotes, lblNotesValue;

        private Label lblIsActiveIcon, lblIsActive, lblIsActiveValue;
        private Label lblDobIcon, lblDob, lblDobValue;
        private Label lblDriverIdIcon, lblDriverId, lblDriverIdValue;
        private Label lblExpDateIcon, lblExpDate, lblExpDateValue;
        private Label lblIsDetainedIcon, lblIsDetained, lblIsDetainedValue;

        private Guna2Panel pnlPicFrame;
        private PictureBox picDriver;
        private Label lblPicPlaceholder;

        private Guna2Panel pnlDetainInfo;
        private Label lblDetainInfoHeader;

        private Label lblDetainIdIcon, lblDetainId, lblDetainIdValue;
        private Label lblDetainLicenseIdIcon, lblDetainLicenseId, lblDetainLicenseIdValue;
        private Label lblDetainDateIcon, lblDetainDate, lblDetainDateValue;
        private Label lblCreatedByIcon, lblCreatedBy, lblCreatedByValue;
        private Label lblFineFeesIcon, lblFineFees;
        private Guna2TextBox txtFineFees;

        private LinkLabel lnkShowLicenseHistory;
        private LinkLabel lnkShowDetainHistory;
        private Guna2Button btnClose;
        private Guna2Button BtnDetain;

        /// <summary>Required method for Designer support - do not modify the contents with the code editor.</summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ---- Form ----
            this.Text = "Detain License";
            this.Name = "frmDetainLicense";
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(700, 650);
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
                Text = "Detain License",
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
                Location = new Point(700 - 36, 3),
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
                Text = "Detain License",
                ForeColor = ColorAccent,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            lblFormTitle.Location = new Point((700 - 260) / 2, 44);

            // ---- Filter panel ----
            pnlFilter = new Guna2Panel
            {
                Location = new Point(20, 90),
                Size = new Size(660, 70),
                FillColor = ColorPanelBg,
                BorderColor = ColorBorder,
                BorderThickness = 1,
                BorderRadius = 6
            };

            lblFilterHeader = new Label { Text = "Filter", ForeColor = ColorLabel, Location = new Point(12, 6), AutoSize = true, BackColor = Color.Transparent };
            lblLicenseID = new Label { Text = "LicenseID:", ForeColor = ColorValue, Location = new Point(12, 34), AutoSize = true, BackColor = Color.Transparent };

            txtLicenseID = new Guna2TextBox
            {
                Location = new Point(90, 28),
                Size = new Size(430, 30),
                FillColor = Color.FromArgb(27, 36, 56),
                BorderColor = ColorBorder,
                ForeColor = ColorValue,
                PlaceholderText = "Enter License ID..."
            };
            txtLicenseID.KeyPress += new KeyPressEventHandler(this.AllowOnlyDigits_KeyPress);

            BtnSearch = new Guna2Button
            {
                Location = new Point(530, 26),
                Size = new Size(64, 34),
                Text = "🔍",
                FillColor = ColorAccent,
                ForeColor = ColorAccentDark,
                BorderRadius = 6,
                Font = new Font("Segoe UI", 11F)
            };
            BtnSearch.Click += new System.EventHandler(this.BtnSearch_Click);

            pnlFilter.Controls.Add(lblFilterHeader);
            pnlFilter.Controls.Add(lblLicenseID);
            pnlFilter.Controls.Add(txtLicenseID);
            pnlFilter.Controls.Add(BtnSearch);

            // ---- Driver License Info panel ----
            pnlDriverInfo = new Guna2Panel
            {
                Location = new Point(20, 172),
                Size = new Size(660, 300),
                FillColor = ColorPanelBg,
                BorderColor = ColorBorder,
                BorderThickness = 1,
                BorderRadius = 6
            };

            lblDriverInfoHeader = new Label { Text = "Driver License Info", ForeColor = ColorLabel, Location = new Point(12, 8), AutoSize = true, BackColor = Color.Transparent };

            int leftIconX = 12, leftTextX = 34, leftValueX = 150;
            int rightIconX = 330, rightTextX = 352, rightValueX = 470;
            int rowY = 40, rowH = 32;

            BuildRow(pnlDriverInfo, "🚗", "Class:", out lblClassIcon, out lblClass, out lblClassValue, leftIconX, leftTextX, leftValueX, rowY);
            BuildRow(pnlDriverInfo, "👤", "Name:", out lblNameIcon, out lblName, out lblNameValue, leftIconX, leftTextX, leftValueX, rowY += rowH, ColorAccent);
            BuildRow(pnlDriverInfo, "🪪", "License ID:", out lblLicenseIdIcon, out lblLicenseIdLbl, out lblLicenseIdValue, leftIconX, leftTextX, leftValueX, rowY += rowH);
            BuildRow(pnlDriverInfo, "🪪", "National No:", out lblNationalNoIcon, out lblNationalNo, out lblNationalNoValue, leftIconX, leftTextX, leftValueX, rowY += rowH);
            BuildRow(pnlDriverInfo, "⚧", "Gender:", out lblGenderIcon, out lblGender, out lblGenderValue, leftIconX, leftTextX, leftValueX, rowY += rowH);
            BuildRow(pnlDriverInfo, "📅", "Issue Date:", out lblIssueDateIcon, out lblIssueDate, out lblIssueDateValue, leftIconX, leftTextX, leftValueX, rowY += rowH);
            BuildRow(pnlDriverInfo, "📝", "Issue Reason:", out lblIssueReasonIcon, out lblIssueReason, out lblIssueReasonValue, leftIconX, leftTextX, leftValueX, rowY += rowH);
            BuildRow(pnlDriverInfo, "📝", "Notes:", out lblNotesIcon, out lblNotes, out lblNotesValue, leftIconX, leftTextX, leftValueX, rowY += rowH);

            int rowY2 = 40;
            BuildRow(pnlDriverInfo, "❓", "Is Active?", out lblIsActiveIcon, out lblIsActive, out lblIsActiveValue, rightIconX, rightTextX, rightValueX, rowY2);
            BuildRow(pnlDriverInfo, "📅", "Date Of Birth:", out lblDobIcon, out lblDob, out lblDobValue, rightIconX, rightTextX, rightValueX, rowY2 += rowH);
            BuildRow(pnlDriverInfo, "🪪", "Driver ID:", out lblDriverIdIcon, out lblDriverId, out lblDriverIdValue, rightIconX, rightTextX, rightValueX, rowY2 += rowH);
            BuildRow(pnlDriverInfo, "📅", "Expiration Date:", out lblExpDateIcon, out lblExpDate, out lblExpDateValue, rightIconX, rightTextX, rightValueX, rowY2 += rowH);
            BuildRow(pnlDriverInfo, "❓", "Is Detained?", out lblIsDetainedIcon, out lblIsDetained, out lblIsDetainedValue, rightIconX, rightTextX, rightValueX, rowY2 += rowH);

            // Driver photo placeholder — a bordered Guna2Panel "frame" containing a plain PictureBox.
            // (Guna2PictureBox doesn't expose BorderColor/BorderThickness, so we get the border from the panel instead.)
            pnlPicFrame = new Guna2Panel
            {
                Location = new Point(540, 40),
                Size = new Size(100, 120),
                FillColor = Color.FromArgb(27, 36, 56),
                BorderColor = ColorBorder,
                BorderThickness = 1,
                BorderRadius = 8
            };

            picDriver = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            lblPicPlaceholder = new Label
            {
                Text = "?",
                ForeColor = ColorDisabledText,
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            pnlPicFrame.Controls.Add(picDriver);
            pnlPicFrame.Controls.Add(lblPicPlaceholder);
            lblPicPlaceholder.BringToFront();

            pnlDriverInfo.Controls.Add(lblDriverInfoHeader);
            pnlDriverInfo.Controls.Add(pnlPicFrame);

            // ---- Detain Info panel ----
            pnlDetainInfo = new Guna2Panel
            {
                Location = new Point(20, 484),
                Size = new Size(660, 120),
                FillColor = ColorPanelBg,
                BorderColor = ColorBorder,
                BorderThickness = 1,
                BorderRadius = 6
            };

            lblDetainInfoHeader = new Label { Text = "Detain Info", ForeColor = ColorLabel, Location = new Point(12, 8), AutoSize = true, BackColor = Color.Transparent };

            BuildRow(pnlDetainInfo, "🪪", "Detain ID:", out lblDetainIdIcon, out lblDetainId, out lblDetainIdValue, 12, 34, 150, 40);
            BuildRow(pnlDetainInfo, "🪪", "License ID:", out lblDetainLicenseIdIcon, out lblDetainLicenseId, out lblDetainLicenseIdValue, 330, 352, 470, 40);
            BuildRow(pnlDetainInfo, "📅", "Detain Date:", out lblDetainDateIcon, out lblDetainDate, out lblDetainDateValue, 12, 34, 150, 72);
            BuildRow(pnlDetainInfo, "👤", "Created By:", out lblCreatedByIcon, out lblCreatedBy, out lblCreatedByValue, 330, 352, 470, 72);

            lblFineFeesIcon = new Label { Text = "💰", Location = new Point(12, 100), AutoSize = true, ForeColor = ColorValue, BackColor = Color.Transparent };
            lblFineFees = new Label { Text = "Fine Fees:", Location = new Point(34, 100), AutoSize = true, ForeColor = ColorValue, BackColor = Color.Transparent };
            txtFineFees = new Guna2TextBox
            {
                Location = new Point(150, 96),
                Size = new Size(150, 30),
                FillColor = Color.FromArgb(27, 36, 56),
                BorderColor = ColorBorder,
                ForeColor = ColorValue,
                PlaceholderText = "0",
                Enabled = false
            };
            txtFineFees.DisabledState.FillColor = Color.FromArgb(20, 26, 40);
            txtFineFees.DisabledState.BorderColor = ColorBorder;
            txtFineFees.DisabledState.ForeColor = ColorDisabledText;
            txtFineFees.KeyPress += new KeyPressEventHandler(this.AllowOnlyDigits_KeyPress);

            pnlDetainInfo.Controls.Add(lblDetainInfoHeader);
            pnlDetainInfo.Controls.Add(lblFineFeesIcon);
            pnlDetainInfo.Controls.Add(lblFineFees);
            pnlDetainInfo.Controls.Add(txtFineFees);

            // ---- Bottom action row ----
            lnkShowLicenseHistory = new LinkLabel
            {
                Text = "Show Licenses History",
                Location = new Point(20, 618),
                AutoSize = true,
                LinkColor = ColorAccent,
                ActiveLinkColor = ColorAccent,
                VisitedLinkColor = ColorAccent,
                BackColor = Color.Transparent
            };

            lnkShowDetainHistory = new LinkLabel
            {
                Text = "Show Detain History",
                Location = new Point(180, 618),
                AutoSize = true,
                LinkColor = ColorAccent,
                ActiveLinkColor = ColorAccent,
                VisitedLinkColor = ColorAccent,
                BackColor = Color.Transparent
            };

            btnClose = new Guna2Button
            {
                Text = "Close",
                Location = new Point(480, 610),
                Size = new Size(90, 32),
                FillColor = Color.FromArgb(51, 61, 82),
                ForeColor = ColorValue,
                BorderRadius = 6
            };
            btnClose.Click += new System.EventHandler(this.btnClose_Click);

            BtnDetain = new Guna2Button
            {
                Text = "Detain",
                Location = new Point(580, 610),
                Size = new Size(100, 32),
                FillColor = ColorDisabled,
                ForeColor = ColorDisabledText,
                BorderRadius = 6,
                Enabled = false
            };
            BtnDetain.Click += new System.EventHandler(this.BtnDetain_Click);

            // ---- Add everything to the form ----
            this.Controls.Add(lblFormTitle);
            this.Controls.Add(pnlFilter);
            this.Controls.Add(pnlDriverInfo);
            this.Controls.Add(pnlDetainInfo);
            this.Controls.Add(lnkShowLicenseHistory);
            this.Controls.Add(lnkShowDetainHistory);
            this.Controls.Add(btnClose);
            this.Controls.Add(BtnDetain);
            this.Controls.Add(pnlTitleBar);

            this.ResumeLayout(false);
        }

        /// <summary>Helper to build one "icon + label + value" row and return the three controls.</summary>
        private void BuildRow(Control parent, string icon, string text,
            out Label iconLbl, out Label textLbl, out Label valueLbl,
            int iconX, int textX, int valueX, int y, Color? valueColor = null)
        {
            iconLbl = new Label { Text = icon, Location = new Point(iconX, y), AutoSize = true, ForeColor = ColorValue, BackColor = Color.Transparent };
            textLbl = new Label { Text = text, Location = new Point(textX, y), AutoSize = true, ForeColor = ColorValue, Font = new Font("Segoe UI", 9F, FontStyle.Bold), BackColor = Color.Transparent };
            valueLbl = new Label { Text = Placeholder, Location = new Point(valueX, y), AutoSize = true, ForeColor = valueColor ?? ColorValue, BackColor = Color.Transparent };

            parent.Controls.Add(iconLbl);
            parent.Controls.Add(textLbl);
            parent.Controls.Add(valueLbl);
        }

        #endregion
    }
}