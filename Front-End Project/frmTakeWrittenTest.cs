using System;
using System.Drawing;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmTakeWrittenTest : Form
    {
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color cardBg = Color.FromArgb(30, 41, 59);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color titleRed = Color.FromArgb(220, 60, 60);

        private string _dlAppID;
        private string _drivingClass;
        private string _applicantName;
        private string _trial;
        private string _appointmentDate;
        private string _fees;
        private int _appointmentID;

        public event Action<bool, string> OnTestSaved;

        public frmTakeWrittenTest(string dlAppID, string drivingClass, string applicantName, string trial, string appointmentDate, string fees, int appointmentID = 0)
        {
            this._dlAppID = dlAppID;
            this._drivingClass = drivingClass;
            this._applicantName = applicantName;
            this._trial = trial;
            this._appointmentDate = appointmentDate;
            this._fees = fees;
            this._appointmentID = appointmentID;
            this.Size = new Size(500, 640);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            // Close button
            Button btnCloseTop = new Button
            {
                Text = "✕",
                Size = new Size(35, 30),
                Location = new Point(460, 5),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnCloseTop.FlatAppearance.BorderSize = 0;
            btnCloseTop.Click += (s, e) => this.Close();
            this.Controls.Add(btnCloseTop);

            // Written Test Icon
            PictureBox picWrittenIcon = new PictureBox { Size = new Size(90, 80), Location = new Point(205, 25), BackColor = Color.Transparent, SizeMode = PictureBoxSizeMode.CenterImage };
            Bitmap noteBmp = new Bitmap(90, 80);
            using (Graphics g = Graphics.FromImage(noteBmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (Pen pen = new Pen(Color.FromArgb(120, 140, 160), 2f))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(40, 50, 70)))
                {
                    g.FillRectangle(brush, 20, 5, 50, 65);
                    g.DrawRectangle(pen, 20, 5, 50, 65);
                    for (int i = 0; i < 6; i++) g.DrawEllipse(pen, 15, 8 + i * 10, 6, 6);
                    using (Pen redPen = new Pen(Color.FromArgb(220, 60, 60), 2f))
                    {
                        g.DrawLine(redPen, 30, 20, 40, 30);
                        g.DrawLine(redPen, 40, 20, 30, 30);
                        g.DrawEllipse(redPen, 45, 35, 15, 15);
                        g.DrawLine(redPen, 48, 38, 57, 47);
                        g.DrawLine(redPen, 57, 38, 48, 47);
                    }
                }
            }
            picWrittenIcon.Image = noteBmp;
            this.Controls.Add(picWrittenIcon);

            // Title
            Label lblTitle = new Label { Text = "Scheduled Test", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = titleRed, Location = new Point(50, 110), Size = new Size(400, 40), TextAlign = ContentAlignment.MiddleCenter };
            this.Controls.Add(lblTitle);

            // Subtitle
            Label lblSubtitle = new Label { Text = "Written Test", Font = new Font("Segoe UI", 10, FontStyle.Regular), ForeColor = accentColor, Location = new Point(25, 155), AutoSize = true };
            this.Controls.Add(lblSubtitle);

            int startY = 185;
            GroupBox gbDetails = new GroupBox { Text = "", Location = new Point(25, startY), Size = new Size(450, 260), ForeColor = accentColor, BackColor = darkBg, FlatStyle = FlatStyle.Flat };
            gbDetails.Controls.Add(CreateLabel("D.L.App.ID:", 20, 20, accentColor));
            gbDetails.Controls.Add(CreateLabel(_dlAppID, 150, 20, textColor));
            gbDetails.Controls.Add(CreateLabel("D. Class:", 20, 50, accentColor));
            gbDetails.Controls.Add(CreateLabel(_drivingClass, 150, 50, textColor));
            gbDetails.Controls.Add(CreateLabel("Name:", 20, 80, accentColor));
            gbDetails.Controls.Add(CreateLabel(_applicantName, 150, 80, textColor));
            gbDetails.Controls.Add(CreateLabel("Trial:", 20, 110, accentColor));
            gbDetails.Controls.Add(CreateLabel(_trial, 150, 110, textColor));
            gbDetails.Controls.Add(CreateLabel("Date:", 20, 140, accentColor));
            gbDetails.Controls.Add(CreateLabel(_appointmentDate, 150, 140, textColor));
            gbDetails.Controls.Add(CreateLabel("Fees:", 20, 170, accentColor));
            gbDetails.Controls.Add(CreateLabel(_fees, 150, 170, textColor));
            gbDetails.Controls.Add(CreateLabel("Test ID:", 20, 200, accentColor));
            gbDetails.Controls.Add(CreateLabel("Not Taken Yet", 150, 200, textColor));
            this.Controls.Add(gbDetails);

            // Result section
            Label lblResult = new Label { Text = "Result:", Location = new Point(50, startY + 270), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = accentColor };
            this.Controls.Add(lblResult);
            RadioButton rbPass = new RadioButton { Text = "Pass", Location = new Point(140, startY + 268), AutoSize = true, Checked = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = textColor, BackColor = darkBg };
            this.Controls.Add(rbPass);
            RadioButton rbFail = new RadioButton { Text = "Fail", Location = new Point(220, startY + 268), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = textColor, BackColor = darkBg };
            this.Controls.Add(rbFail);

            // Notes
            Label lblNotes = new Label { Text = "Notes:", Location = new Point(50, startY + 300), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = accentColor };
            this.Controls.Add(lblNotes);
            TextBox txtNotes = new TextBox { Location = new Point(50, startY + 325), Size = new Size(400, 60), Multiline = true, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10, FontStyle.Regular), BackColor = cardBg, ForeColor = textColor };
            this.Controls.Add(txtNotes);

            // Buttons
            Button btnClose = new Button { Text = "Close", Size = new Size(110, 40), Location = new Point(130, 580), FlatStyle = FlatStyle.Flat, ForeColor = textColor, BackColor = cardBg, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnClose.FlatAppearance.BorderColor = borderColor;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);

            Button btnSave = new Button { Text = "💾 Save", Size = new Size(110, 40), Location = new Point(260, 580), FlatStyle = FlatStyle.Flat, ForeColor = textColor, BackColor = cardBg, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnSave.FlatAppearance.BorderColor = borderColor;
            btnSave.Click += (s, e) =>
            {
                // Fire event — parent form handles DB save via clsTests.AddNewTest()
                OnTestSaved?.Invoke(rbPass.Checked, txtNotes.Text);
                this.Close();
            };
            this.Controls.Add(btnSave);
        }

        private Label CreateLabel(string text, int x, int y, Color color)
        {
            return new Label { Text = text, Location = new Point(x, y), ForeColor = color, AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        }
    }
}