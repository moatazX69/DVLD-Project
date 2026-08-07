using Guna.UI2.WinForms;
using System.Drawing;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using Label = System.Windows.Forms.Label; // resolves ambiguity with System.Web.UI.WebControls.Label

namespace Front_End_Project
{
    // NOTE: no ": Form" here — the base class is declared once, in frmReleaseDetainLicense.cs.
    partial class frmReleaseDetainLicense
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
        private Label lblDetainID;
        private Guna2TextBox txtDetainID;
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
        private Label lblFineFeesIcon, lblFineFees, lblFineFeesValue;

        private Guna2CheckBox chkFinesPaid;

        private Guna2Panel pnlReleaseInfo;
        private Label lblReleaseInfoHeader;
        private Label lblReleaseIdIcon, lblReleaseId, lblReleaseIdValue;
        private Label lblReleaseDateIcon, lblReleaseDate, lblReleaseDateValue;
        private Label lblReleasedByIcon, lblReleasedBy, lblReleasedByValue;

        private LinkLabel lnkShowLicenseHistory;
        private LinkLabel lnkShowReleaseHistory;
        private Guna2Button btnClose;
        private Guna2Button BtnRelease;

        /// <summary>Required method for Designer support - do not modify the contents with the code editor.</summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ---- Form ----
            this.Text = "Release Detained License";
            this.Name = "frmReleaseDetainLicense";
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(700, 800);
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
                Text = "Release Detained License",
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
                Text = "Release Detained License",
                ForeColor = ColorAccent,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            lblFormTitle.Location = new Point((700 - 420) / 2, 44);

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
            lblDetainID = new Label { Text = "DetainID:", ForeColor = ColorValue, Location = new Point(12, 34), AutoSize = true, BackColor = Color.Transparent };

            txtDetainID = new Guna2TextBox
            {
                Location = new Point(90, 28),
                Size = new Size(430, 30),
                FillColor = Color.FromArgb(27, 36, 56),
                BorderColor = ColorBorder,
                ForeColor = ColorValue,
                PlaceholderText = "Enter Detain ID..."
            };
            txtDetainID.KeyPress += new KeyPressEventHandler(this.AllowOnlyDigits_KeyPress);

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
            pnlFilter.Controls.Add(lblDetainID);
            pnlFilter.Controls.Add(txtDetainID);
            pnlFilter.Controls.Add(BtnSearch);

            // ---- Driver License Info panel (read-only, same layout as Detain screen) ----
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
            BuildRow(pnlDriverInfo, "❓", "Is Detained?", out lblIsDetainedIcon, out lblIsDetained, out lblIsDetainedValue, rightIconX, rightTextX, rightValueX, rowY2 += rowH, ColorClose);

            // Driver photo placeholder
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

            // ---- Detain Info panel (existing detain record — read-only, already happened) ----
            pnlDetainInfo = new Guna2Panel
            {
                Location = new Point(20, 484),
                Size = new Size(660, 150),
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

            // Fine Fees is a READ-ONLY value here (it was already set when the license was detained)
            BuildRow(pnlDetainInfo, "💰", "Fine Fees:", out lblFineFeesIcon, out lblFineFees, out lblFineFeesValue, 12, 34, 150, 104);

            // "Is Fines Paid?" confirmation — must be checked before Release is allowed
            chkFinesPaid = new Guna2CheckBox
            {
                Text = "Is Fines Paid?",
                Location = new Point(330, 104),
                AutoSize = true,
                CheckedState = { BorderColor = ColorAccent, FillColor = ColorAccent },
                UncheckedState = { BorderColor = ColorBorder, FillColor = Color.FromArgb(27, 36, 56) },
                ForeColor = ColorValue,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Enabled = false
            };

            pnlDetainInfo.Controls.Add(lblDetainInfoHeader);
            pnlDetainInfo.Controls.Add(chkFinesPaid);

            // ---- Release Info panel (Screen 3 — appears once Release is confirmed) ----
            pnlReleaseInfo = new Guna2Panel
            {
                Location = new Point(20, 646),
                Size = new Size(660, 90),
                FillColor = ColorPanelBg,
                BorderColor = ColorBorder,
                BorderThickness = 1,
                BorderRadius = 6
            };

            lblReleaseInfoHeader = new Label { Text = "Release Info", ForeColor = ColorLabel, Location = new Point(12, 8), AutoSize = true, BackColor = Color.Transparent };

            BuildRow(pnlReleaseInfo, "🪪", "Release ID:", out lblReleaseIdIcon, out lblReleaseId, out lblReleaseIdValue, 12, 34, 150, 40, ColorAccent);
            BuildRow(pnlReleaseInfo, "📅", "Release Date:", out lblReleaseDateIcon, out lblReleaseDate, out lblReleaseDateValue, 330, 352, 470, 40);
            BuildRow(pnlReleaseInfo, "👤", "Released By:", out lblReleasedByIcon, out lblReleasedBy, out lblReleasedByValue, 12, 34, 150, 66);

            pnlReleaseInfo.Controls.Add(lblReleaseInfoHeader);

            // ---- Bottom action row ----
            lnkShowLicenseHistory = new LinkLabel
            {
                Text = "Show Licenses History",
                Location = new Point(20, 750),
                AutoSize = true,
                LinkColor = ColorAccent,
                ActiveLinkColor = ColorAccent,
                VisitedLinkColor = ColorAccent,
                BackColor = Color.Transparent
            };

            lnkShowReleaseHistory = new LinkLabel
            {
                Text = "Show Release History",
                Location = new Point(180, 750),
                AutoSize = true,
                LinkColor = ColorAccent,
                ActiveLinkColor = ColorAccent,
                VisitedLinkColor = ColorAccent,
                BackColor = Color.Transparent
            };

            btnClose = new Guna2Button
            {
                Text = "Close",
                Location = new Point(480, 742),
                Size = new Size(90, 32),
                FillColor = Color.FromArgb(51, 61, 82),
                ForeColor = ColorValue,
                BorderRadius = 6
            };
            btnClose.Click += new System.EventHandler(this.btnClose_Click);

            BtnRelease = new Guna2Button
            {
                Text = "Release",
                Location = new Point(580, 742),
                Size = new Size(100, 32),
                FillColor = ColorDisabled,
                ForeColor = ColorDisabledText,
                BorderRadius = 6,
                Enabled = false
            };
            BtnRelease.Click += new System.EventHandler(this.BtnRelease_Click);

            // ---- Add everything to the form ----
            this.Controls.Add(lblFormTitle);
            this.Controls.Add(pnlFilter);
            this.Controls.Add(pnlDriverInfo);
            this.Controls.Add(pnlDetainInfo);
            this.Controls.Add(pnlReleaseInfo);
            this.Controls.Add(lnkShowLicenseHistory);
            this.Controls.Add(lnkShowReleaseHistory);
            this.Controls.Add(btnClose);
            this.Controls.Add(BtnRelease);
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