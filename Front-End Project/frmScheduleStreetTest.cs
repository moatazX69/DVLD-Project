using System;
using System.Drawing;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmScheduleStreetTest : Form
    {
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color cardBg = Color.FromArgb(30, 41, 59);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color titleRed = Color.FromArgb(220, 60, 60);

        private string _dlAppID;
        private int _appointmentID; // Added
        private string _applicantName;
        private DateTimePicker dtpAppointmentDate;

        public DateTime SelectedDate { get; private set; } = DateTime.MinValue;
        public event Action<DateTime, double> OnTestScheduled;

        private bool _isLocked;
        private int _trialCount;
        private bool _isRetakeMode;

        // Added appointmentID parameter
        public frmScheduleStreetTest(string dlAppID, string drivingClass, string applicantName, int appointmentID = 0, bool isLocked = false, int trialCount = 0, bool isRetakeMode = false)
        {
            this._dlAppID = dlAppID;
            this._appointmentID = appointmentID;
            this._applicantName = applicantName;
            this._isLocked = isLocked;
            this._trialCount = trialCount;
            this._isRetakeMode = isRetakeMode;

            this.Size = new Size(500, _isRetakeMode ? 640 : 540);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;

            InitializeCustomComponents(drivingClass, applicantName);
        }

        private void InitializeCustomComponents(string drivingClass, string applicantName)
        {
            Button btnCloseTop = new Button { Text = "", Size = new Size(35, 30), Location = new Point(460, 5), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(255, 80, 80), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnCloseTop.FlatAppearance.BorderSize = 0;
            btnCloseTop.Click += (s, e) => this.Close();
            this.Controls.Add(btnCloseTop);

            PictureBox picStreetIcon = new PictureBox { Size = new Size(90, 80), Location = new Point(205, 25), BackColor = Color.Transparent, SizeMode = PictureBoxSizeMode.CenterImage };
            Bitmap streetBmp = new Bitmap(90, 80);
            using (Graphics g = Graphics.FromImage(streetBmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (Pen pen = new Pen(Color.FromArgb(120, 140, 160), 2f)) using (SolidBrush brush = new SolidBrush(Color.FromArgb(40, 50, 70))) { g.FillRectangle(brush, 20, 10, 40, 55); g.DrawRectangle(pen, 20, 10, 40, 55); g.DrawLine(pen, 28, 22, 38, 22); g.DrawLine(pen, 28, 32, 38, 32); g.DrawLine(pen, 28, 42, 38, 42); using (Pen checkPen = new Pen(accentColor, 2f)) { g.DrawLine(checkPen, 40, 20, 43, 23); g.DrawLine(checkPen, 43, 23, 49, 17); } }
                using (Pen carPen = new Pen(Color.FromArgb(100, 200, 255), 2f)) using (SolidBrush carBrush = new SolidBrush(Color.FromArgb(60, 100, 140))) { g.FillRectangle(carBrush, 50, 35, 30, 18); g.DrawRectangle(carPen, 50, 35, 30, 18); g.FillRectangle(carBrush, 55, 27, 20, 10); g.DrawRectangle(carPen, 55, 27, 20, 10); g.DrawEllipse(carPen, 52, 50, 7, 7); g.DrawEllipse(carPen, 70, 50, 7, 7); }
            }
            picStreetIcon.Image = streetBmp;
            this.Controls.Add(picStreetIcon);

            Label lblTitle = new Label { Text = _isRetakeMode ? "Schedule Retake Test" : "Schedule Test", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = titleRed, Location = new Point(50, 110), Size = new Size(400, 40), TextAlign = ContentAlignment.MiddleCenter };
            this.Controls.Add(lblTitle);
            Label lblSubtitle = new Label { Text = "Street Test", Font = new Font("Segoe UI", 10, FontStyle.Regular), ForeColor = accentColor, Location = new Point(25, 155), AutoSize = true };
            this.Controls.Add(lblSubtitle);

            int startY = 185;
            GroupBox gbDetails = new GroupBox { Text = "", Location = new Point(25, startY), Size = new Size(450, _isRetakeMode ? 320 : 240), ForeColor = accentColor, BackColor = darkBg, FlatStyle = FlatStyle.Flat };

            gbDetails.Controls.Add(CreateLabel("D.L.App ID:", 20, 25, accentColor));
            gbDetails.Controls.Add(CreateLabel(_dlAppID, 150, 25, textColor));
            gbDetails.Controls.Add(CreateLabel("D. Class:", 20, 60, accentColor));
            gbDetails.Controls.Add(CreateLabel(drivingClass, 150, 60, textColor));
            gbDetails.Controls.Add(CreateLabel("Name:", 20, 95, accentColor));
            gbDetails.Controls.Add(CreateLabel(_applicantName, 150, 95, textColor));
            gbDetails.Controls.Add(CreateLabel("Trial:", 20, 130, accentColor));
            gbDetails.Controls.Add(CreateLabel(_trialCount.ToString(), 150, 130, textColor));
            gbDetails.Controls.Add(CreateLabel("Date:", 20, 165, accentColor));

            // Date Picker
            dtpAppointmentDate = new DateTimePicker { Location = new Point(150, 161), Width = 200, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Enabled = !_isLocked, BackColor = cardBg, ForeColor = textColor, MinDate = DateTime.Today };
            gbDetails.Controls.Add(dtpAppointmentDate);

            gbDetails.Controls.Add(CreateLabel("Fees:", 20, 200, accentColor));
            gbDetails.Controls.Add(CreateLabel("30", 150, 200, textColor));

            if (_isRetakeMode)
            {
                GroupBox gbRetakeInfo = new GroupBox { Text = "Retake Test Info", Location = new Point(20, 240), Size = new Size(410, 100), ForeColor = accentColor, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), BackColor = darkBg };
                gbDetails.Controls.Add(gbRetakeInfo);
                gbRetakeInfo.Controls.Add(CreateLabel("R.App.Fees:", 15, 30, accentColor));
                gbRetakeInfo.Controls.Add(CreateLabel("5", 130, 30, textColor));
                gbRetakeInfo.Controls.Add(CreateLabel("Total Fees:", 210, 30, accentColor));
                gbRetakeInfo.Controls.Add(CreateLabel("35", 320, 30, textColor));
            }
            this.Controls.Add(gbDetails);

            Button btnClose = new Button { Text = "Close", Size = new Size(110, 40), Location = new Point(130, this.Height - 80), FlatStyle = FlatStyle.Flat, ForeColor = textColor, BackColor = cardBg, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnClose.FlatAppearance.BorderColor = borderColor;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);

            Button btnSave = new Button { Text = "💾 Save", Size = new Size(110, 40), Location = new Point(260, this.Height - 80), FlatStyle = FlatStyle.Flat, ForeColor = _isLocked ? Color.Gray : textColor, BackColor = cardBg, Enabled = !_isLocked, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnSave.FlatAppearance.BorderColor = borderColor;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);
        }

        private Label CreateLabel(string text, int x, int y, Color color)
        {
            return new Label { Text = text, Location = new Point(x, y), ForeColor = color, AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (dtpAppointmentDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show("You cannot select a date in the past.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedDate = dtpAppointmentDate.Value;

            if (_appointmentID > 0)
            {
                // EDIT MODE
                bool success = clsTestAppointments.UpdateTestAppointmentDate(_appointmentID, SelectedDate);
                if (success)
                {
                    MessageBox.Show("Date updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to update date.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // ADD MODE
                double finalFees = _isRetakeMode ? 35.0 : 30.0;
                OnTestScheduled?.Invoke(SelectedDate, finalFees);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}