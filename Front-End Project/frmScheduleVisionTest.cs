using System;
using System.Drawing;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmScheduleVisionTest : Form
    {
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color cardBg = Color.FromArgb(30, 41, 59);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color titleRed = Color.FromArgb(220, 60, 60);

        private string _dlAppID;
        private int _appointmentID; // Track if editing
        private DateTimePicker dtpAppointmentDate;

        public DateTime SelectedDate { get; private set; } = DateTime.MinValue;
        public event Action<DateTime, double> OnTestScheduled;

        private bool _isLocked;
        private int _trialCount;
        private bool _isRetakeMode;

        // Added appointmentID parameter
        public frmScheduleVisionTest(string dlAppID, string drivingClass, string applicantName, int appointmentID = 0, bool isLocked = false, int trialCount = 0, bool isRetakeMode = false)
        {
            this._dlAppID = dlAppID;
            this._appointmentID = appointmentID;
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
            // Close button
            Button btnCloseTop = new Button { Text = "✕", Size = new Size(35, 30), Location = new Point(460, 5), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(255, 80, 80), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnCloseTop.FlatAppearance.BorderSize = 0;
            btnCloseTop.Click += (s, e) => this.Close();
            this.Controls.Add(btnCloseTop);

            // Icon
            PictureBox picEyeIcon = new PictureBox { Size = new Size(90, 60), Location = new Point(205, 25), BackColor = Color.Transparent };
            Bitmap eyeBmp = new Bitmap(90, 60);
            using (Graphics g = Graphics.FromImage(eyeBmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (Pen p = new Pen(accentColor, 3f)) { g.DrawEllipse(p, 20, 10, 50, 40); g.DrawEllipse(p, 35, 20, 20, 20); }
            }
            picEyeIcon.Image = eyeBmp;
            this.Controls.Add(picEyeIcon);

            // Title
            Label lblTitle = new Label { Text = _isRetakeMode ? "Schedule Retake Test" : "Schedule Test", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = titleRed, Location = new Point(50, 95), Size = new Size(400, 40), TextAlign = ContentAlignment.MiddleCenter };
            this.Controls.Add(lblTitle);

            if (_isLocked)
            {
                Label lblLockNotice = new Label { Text = "Person already sat for the test, appointment locked.", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(239, 68, 68), Location = new Point(25, 140), Size = new Size(450, 20), TextAlign = ContentAlignment.MiddleCenter };
                this.Controls.Add(lblLockNotice);
            }

            int startY = _isLocked ? 170 : 155;
            GroupBox gbDetails = new GroupBox { Text = "Vision Test", Location = new Point(25, startY), Size = new Size(450, _isRetakeMode ? 380 : 290), ForeColor = accentColor, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

            gbDetails.Controls.Add(CreateLabel("D.L.App ID:", 20, 35, accentColor));
            gbDetails.Controls.Add(CreateLabel(_dlAppID, 150, 35, textColor));
            gbDetails.Controls.Add(CreateLabel("D. Class:", 20, 70, accentColor));
            gbDetails.Controls.Add(CreateLabel(drivingClass, 150, 70, textColor));
            gbDetails.Controls.Add(CreateLabel("Name:", 20, 105, accentColor));
            gbDetails.Controls.Add(CreateLabel(applicantName, 150, 105, textColor));
            gbDetails.Controls.Add(CreateLabel("Trial:", 20, 140, accentColor));
            gbDetails.Controls.Add(CreateLabel(_trialCount.ToString(), 150, 140, textColor));
            gbDetails.Controls.Add(CreateLabel("Date:", 20, 175, accentColor));

            // Date Picker: Enabled if NOT locked. MinDate prevents past dates.
            dtpAppointmentDate = new DateTimePicker
            {
                Location = new Point(150, 171),
                Width = 200,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Enabled = !_isLocked,
                MinDate = DateTime.Today
            };
            gbDetails.Controls.Add(dtpAppointmentDate);

            gbDetails.Controls.Add(CreateLabel("Fees:", 20, 210, accentColor));
            gbDetails.Controls.Add(CreateLabel("10", 150, 210, textColor));

            if (_isRetakeMode)
            {
                GroupBox gbRetakeInfo = new GroupBox { Text = "Retake Test Info", Location = new Point(20, 250), Size = new Size(410, 110), ForeColor = accentColor, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
                gbDetails.Controls.Add(gbRetakeInfo);
                gbRetakeInfo.Controls.Add(CreateLabel("R.App.Fees:", 15, 30, accentColor));
                gbRetakeInfo.Controls.Add(CreateLabel("5", 130, 30, textColor));
                gbRetakeInfo.Controls.Add(CreateLabel("Total Fees:", 210, 30, accentColor));
                gbRetakeInfo.Controls.Add(CreateLabel("15", 320, 30, textColor));
            }
            this.Controls.Add(gbDetails);

            // Buttons
            Button btnClose = new Button { Text = "Close", Size = new Size(110, 40), Location = new Point(230, this.Height - 65), FlatStyle = FlatStyle.Flat, ForeColor = textColor, BackColor = cardBg, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnClose.FlatAppearance.BorderColor = borderColor;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);

            Button btnSave = new Button { Text = "💾 Save", Size = new Size(110, 40), Location = new Point(355, this.Height - 65), FlatStyle = FlatStyle.Flat, ForeColor = _isLocked ? Color.Gray : textColor, BackColor = cardBg, Enabled = !_isLocked, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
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
            // Validate Date
            if (dtpAppointmentDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show("You cannot select a date in the past.", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedDate = dtpAppointmentDate.Value;

            if (_appointmentID > 0)
            {
                // EDIT MODE: Update Database
                bool success = clsTestAppointments.UpdateTestAppointmentDate(_appointmentID, SelectedDate);
                if (success)
                {
                    MessageBox.Show("Appointment date updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to update appointment.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                // ADD MODE
                double finalFees = _isRetakeMode ? 15.0 : 10.0;
                OnTestScheduled?.Invoke(SelectedDate, finalFees);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}