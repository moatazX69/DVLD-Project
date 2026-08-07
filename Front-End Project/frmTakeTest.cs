using System;
using System.Drawing;
using System.Windows.Forms;

namespace Front_End_Project
{
    public partial class frmTakeTest : Form
    {
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color textGray = Color.FromArgb(148, 163, 184);
        private readonly Color cardBg = Color.FromArgb(30, 41, 59);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);

        public delegate void DataBackEventHandler(bool isPassed, string notes);
        public event DataBackEventHandler OnTestSaved;

        private string _dlAppID;
        private string _drivingClass;
        private string _applicantName;
        private string _trial;
        private string _date;
        private string _fees;

        private RadioButton rbPass;
        private RadioButton rbFail;
        private TextBox txtNotes;
        private Button btnSave;

        public frmTakeTest(string dlAppID, string drivingClass, string applicantName, string trial, string date, string fees)
        {
            this._dlAppID = dlAppID;
            this._drivingClass = drivingClass;
            this._applicantName = applicantName;
            this._trial = trial;
            this._date = date;
            this._fees = fees;

            this.Size = new Size(530, 680);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;

            InitializeComponentControls();
        }

        private void InitializeComponentControls()
        {
            // Close Window Header Button
            Button btnCloseHeader = new Button
            {
                Text = "✕",
                Size = new Size(35, 30),
                Location = new Point(490, 5),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnCloseHeader.FlatAppearance.BorderSize = 0;
            btnCloseHeader.Click += (s, e) => this.Close();
            this.Controls.Add(btnCloseHeader);

            // Inner Styled Group Box
            GroupBox gbVisionTest = new GroupBox
            {
                Text = "Vision Test",
                Location = new Point(20, 40),
                Size = new Size(490, 450),
                ForeColor = accentColor,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            this.Controls.Add(gbVisionTest);

            // Programmatic Eye Icon
            PictureBox picEyeIcon = new PictureBox
            {
                Size = new Size(120, 80),
                Location = new Point(185, 25),
                BackColor = Color.Transparent
            };
            Bitmap eyeBmp = new Bitmap(120, 80);
            using (Graphics g = Graphics.FromImage(eyeBmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (Pen p = new Pen(accentColor, 3.5f))
                {
                    g.DrawEllipse(p, 20, 15, 80, 50);
                    g.DrawEllipse(p, 45, 25, 30, 30);
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(51, 65, 85)))
                        g.FillEllipse(b, 53, 33, 14, 14);
                }
            }
            picEyeIcon.Image = eyeBmp;
            gbVisionTest.Controls.Add(picEyeIcon);

            Label lblTitle = new Label
            {
                Text = "Scheduled Test",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 40, 40),
                Location = new Point(20, 115),
                Size = new Size(450, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };
            gbVisionTest.Controls.Add(lblTitle);

            // Meta Info Fields
            int startY = 175;
            int spaceY = 36;

            gbVisionTest.Controls.Add(CreateLabel("D.L.App.ID:", 40, startY, accentColor));
            gbVisionTest.Controls.Add(CreateLabel(_dlAppID, 180, startY, textColor));

            gbVisionTest.Controls.Add(CreateLabel("D. Class:", 40, startY + spaceY, accentColor));
            gbVisionTest.Controls.Add(CreateLabel(_drivingClass, 180, startY + spaceY, textColor));

            gbVisionTest.Controls.Add(CreateLabel("Name:", 40, startY + (spaceY * 2), accentColor));
            gbVisionTest.Controls.Add(CreateLabel(_applicantName, 180, startY + (spaceY * 2), textColor));

            gbVisionTest.Controls.Add(CreateLabel("Trial:", 40, startY + (spaceY * 3), accentColor));
            gbVisionTest.Controls.Add(CreateLabel(_trial, 180, startY + (spaceY * 3), textColor));

            gbVisionTest.Controls.Add(CreateLabel("Date:", 40, startY + (spaceY * 4), accentColor));
            gbVisionTest.Controls.Add(CreateLabel(_date, 180, startY + (spaceY * 4), textColor));

            gbVisionTest.Controls.Add(CreateLabel("Fees:", 40, startY + (spaceY * 5), accentColor));
            gbVisionTest.Controls.Add(CreateLabel(_fees, 180, startY + (spaceY * 5), textColor));

            gbVisionTest.Controls.Add(CreateLabel("Test ID:", 40, startY + (spaceY * 6), accentColor));
            gbVisionTest.Controls.Add(CreateLabel("Not Taken Yet", 180, startY + (spaceY * 6), textGray));

            // Result Control Selection Row
            Label lblResult = CreateLabel("Result:", 60, 510, accentColor);
            this.Controls.Add(lblResult);

            rbPass = new RadioButton
            {
                Text = "Pass",
                ForeColor = textColor,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(160, 508),
                AutoSize = true,
                Checked = true
            };
            rbFail = new RadioButton
            {
                Text = "Fail",
                ForeColor = textColor,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(240, 508),
                AutoSize = true
            };
            this.Controls.Add(rbPass);
            this.Controls.Add(rbFail);

            // Notes Section
            Label lblNotes = CreateLabel("Notes:", 60, 550, accentColor);
            this.Controls.Add(lblNotes);

            txtNotes = new TextBox
            {
                Multiline = true,
                Location = new Point(160, 550),
                Size = new Size(330, 65),
                BackColor = cardBg,
                ForeColor = textColor,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };
            this.Controls.Add(txtNotes);

            // Actions Buttons Footer Layout
            Button btnClose = new Button
            {
                Text = "Close",
                Size = new Size(100, 35),
                Location = new Point(280, 630),
                FlatStyle = FlatStyle.Flat,
                ForeColor = textColor,
                BackColor = cardBg,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnClose.FlatAppearance.BorderColor = borderColor;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);

            btnSave = new Button
            {
                Text = "Save",
                Size = new Size(100, 35),
                Location = new Point(390, 630),
                FlatStyle = FlatStyle.Flat,
                ForeColor = accentColor,
                BackColor = cardBg,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnSave.FlatAppearance.BorderColor = borderColor;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Just fire the event and close. The parent form will handle the success message.
            OnTestSaved?.Invoke(rbPass.Checked, txtNotes.Text);
            this.Close();
        }

        private Label CreateLabel(string text, int x, int y, Color color)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                ForeColor = color,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true
            };
        }
    }
}