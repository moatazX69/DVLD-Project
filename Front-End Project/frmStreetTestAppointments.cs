using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmStreetTestAppointments : Form
    {
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color textGray = Color.FromArgb(148, 163, 184);
        private readonly Color cardBg = Color.FromArgb(30, 41, 59);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color titleRed = Color.FromArgb(180, 40, 40);

        private DataGridView dgvAppointmentsList;
        private Label lblRecordsCount;
        private Label lblPassedTestsCount;
        private Label lblDLAppID;
        private Label lblDrivingClass;
        private Label lblAppID;
        private Label lblStatus;
        private Label lblFees;
        private Label lblApplicant;
        private Label lblDate;
        private Label lblStatusDate;
        private Label lblCreatedBy;
        private Bitmap iconEdit;
        private Bitmap iconTakeTest;
        private ContextMenuStrip cmsAppointmentsMenu;
        private ToolStripMenuItem tsmiEdit;
        private ToolStripMenuItem tsmiTakeTest;

        private int _localDrivingLicenseApplicationID;
        private int _applicationID;
        private string _drivingClass;
        private string _applicantName;
        private string _nationalNo;

        private const int STREET_TEST_TYPE_ID = 3;

        public frmStreetTestAppointments(int localDrivingLicenseApplicationID, string drivingClass, string applicantName)
        {
            _localDrivingLicenseApplicationID = localDrivingLicenseApplicationID;
            _drivingClass = drivingClass;
            _applicantName = applicantName;
            this.Size = new Size(850, 720);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;
            CreateMenuIcons();
            InitializeCustomComponents();
            LoadDataFromDatabase();
        }

        private void LoadDataFromDatabase()
        {
            int passedTests = clsTestAppointments.GetPassedTestsCount(_localDrivingLicenseApplicationID);
            lblPassedTestsCount.Text = passedTests.ToString() + "/3";

            clsLocalDrivingLicenseApplications localApp = clsLocalDrivingLicenseApplications.FindByID(_localDrivingLicenseApplicationID);
            if (localApp != null)
            {
                _applicationID = localApp.ApplicationID;
                lblDLAppID.Text = _localDrivingLicenseApplicationID.ToString();
                lblAppID.Text = _applicationID.ToString();

                clsApplications app = clsApplications.FindByID(_applicationID);
                if (app != null)
                {
                    lblStatus.Text = GetStatusText(app.ApplicationStatus);
                    lblFees.Text = app.PaidFees.ToString("0");
                    lblDate.Text = app.ApplicationDate.ToString("dd/MM/yyyy");
                    lblStatusDate.Text = app.LastStatusDate.ToString("dd/MM/yyyy");

                    clsPeople person = clsPeople.FindPersonByID(app.ApplicantPersonID);
                    if (person != null)
                    {
                        _applicantName = person.FullName;
                        _nationalNo = person.NationalNo;
                        lblApplicant.Text = _applicantName;
                    }

                    clsGlobalUser user = clsGlobalUser.FindByID(app.CreatedByUserID);
                    lblCreatedBy.Text = user != null ? user.UserName : "Unknown";
                }
            }

            lblDrivingClass.Text = _drivingClass;
            LoadAppointmentsGrid();
        }

        private string GetStatusText(int status)
        {
            switch (status)
            {
                case 1: return "New";
                case 2: return "Cancelled";
                case 3: return "Completed";
                default: return "Unknown";
            }
        }

        private void LoadAppointmentsGrid()
        {
            dgvAppointmentsList.Rows.Clear();
            DataTable dt = clsTestAppointments.GetTestAppointments(_localDrivingLicenseApplicationID, STREET_TEST_TYPE_ID);
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    dgvAppointmentsList.Rows.Add(
                        row["Appointment ID"].ToString(),
                        Convert.ToDateTime(row["Appointment Date"]).ToString("dd/MM/yyyy hh:mm tt"),
                        Convert.ToDecimal(row["Paid Fees"]).ToString("F2"),
                        row["Is Locked"].ToString()
                    );
                }
            }
            lblRecordsCount.Text = "# Records: " + dgvAppointmentsList.Rows.Count.ToString();
        }

        private void CreateMenuIcons()
        {
            iconEdit = DrawIcon(16, 16, g =>
            {
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.DrawLine(pen, 12, 2, 14, 4);
                    g.DrawLine(pen, 3, 11, 5, 13);
                    g.DrawLine(pen, 5, 13, 14, 4);
                    g.DrawLine(pen, 3, 11, 2, 14);
                    g.DrawLine(pen, 2, 14, 5, 13);
                }
            });

            iconTakeTest = DrawIcon(16, 16, g =>
            {
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.DrawRectangle(pen, 2, 3, 12, 11);
                    g.DrawLine(pen, 5, 7, 11, 7);
                    g.DrawLine(pen, 5, 10, 9, 10);
                }
            });
        }

        private Bitmap DrawIcon(int width, int height, Action<Graphics> drawAction)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                drawAction(g);
            }
            return bmp;
        }

        private void InitializeCustomComponents()
        {
            Button btnHeaderClose = new Button
            {
                Text = "✕",
                Size = new Size(35, 30),
                Location = new Point(810, 5),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(255, 80, 80),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnHeaderClose.FlatAppearance.BorderSize = 0;
            btnHeaderClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnHeaderClose);

            PictureBox picStreetIcon = new PictureBox { Size = new Size(90, 80), Location = new Point(380, 20), BackColor = Color.Transparent, SizeMode = PictureBoxSizeMode.CenterImage };
            Bitmap streetBmp = new Bitmap(90, 80);
            using (Graphics g = Graphics.FromImage(streetBmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (Pen pen = new Pen(Color.FromArgb(120, 140, 160), 2f))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(40, 50, 70)))
                {
                    g.FillRectangle(brush, 20, 10, 40, 55);
                    g.DrawRectangle(pen, 20, 10, 40, 55);
                    g.DrawLine(pen, 28, 22, 38, 22);
                    g.DrawLine(pen, 28, 32, 38, 32);
                    g.DrawLine(pen, 28, 42, 38, 42);
                }
                using (Pen carPen = new Pen(Color.FromArgb(100, 200, 255), 2f))
                using (SolidBrush carBrush = new SolidBrush(Color.FromArgb(60, 100, 140)))
                {
                    g.FillRectangle(carBrush, 50, 35, 30, 18);
                    g.DrawRectangle(carPen, 50, 35, 30, 18);
                    g.FillRectangle(carBrush, 55, 27, 20, 10);
                    g.DrawRectangle(carPen, 55, 27, 20, 10);
                    g.DrawEllipse(carPen, 52, 50, 7, 7);
                    g.DrawEllipse(carPen, 70, 50, 7, 7);
                }
            }
            picStreetIcon.Image = streetBmp;
            this.Controls.Add(picStreetIcon);

            Label lblMainTitle = new Label
            {
                Text = "Street Test Appointments",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = titleRed,
                Location = new Point(200, 105),
                Size = new Size(450, 45),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblMainTitle);

            GroupBox gbAppInfo = CreateStyledGroupBox("Driving License Application Info", 20, 160, 800, 120);
            gbAppInfo.Controls.Add(CreateLabel("D.L.App ID:", 15, 30, accentColor, true));
            lblDLAppID = CreateLabel("", 120, 30, textColor, false);
            gbAppInfo.Controls.Add(lblDLAppID);

            LinkLabel llShowLicenseInfo = new LinkLabel
            {
                Text = "Show License Info",
                Location = new Point(120, 65),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                LinkColor = accentColor
            };
            gbAppInfo.Controls.Add(llShowLicenseInfo);

            gbAppInfo.Controls.Add(CreateLabel("Applied For License:", 300, 30, accentColor, true));
            lblDrivingClass = CreateLabel("", 460, 30, textColor, false);
            gbAppInfo.Controls.Add(lblDrivingClass);

            gbAppInfo.Controls.Add(CreateLabel("Passed Tests:", 300, 65, accentColor, true));
            lblPassedTestsCount = CreateLabel("0/3", 460, 65, textColor, true);
            gbAppInfo.Controls.Add(lblPassedTestsCount);
            this.Controls.Add(gbAppInfo);

            GroupBox gbBasicInfo = CreateStyledGroupBox("Application Basic Info", 20, 295, 800, 180);
            gbBasicInfo.Controls.Add(CreateLabel("ID:", 15, 25, accentColor, true));
            lblAppID = CreateLabel("", 120, 25, textColor, false);
            gbBasicInfo.Controls.Add(lblAppID);

            gbBasicInfo.Controls.Add(CreateLabel("Status:", 15, 55, accentColor, true));
            lblStatus = CreateLabel("", 120, 55, textColor, false);
            gbBasicInfo.Controls.Add(lblStatus);

            gbBasicInfo.Controls.Add(CreateLabel("Fees:", 15, 85, accentColor, true));
            lblFees = CreateLabel("", 120, 85, textColor, false);
            gbBasicInfo.Controls.Add(lblFees);

            gbBasicInfo.Controls.Add(CreateLabel("Applicant:", 15, 115, accentColor, true));
            lblApplicant = CreateLabel("", 120, 115, textColor, false);
            gbBasicInfo.Controls.Add(lblApplicant);

            gbBasicInfo.Controls.Add(CreateLabel("Date:", 380, 25, accentColor, true));
            lblDate = CreateLabel("", 480, 25, textColor, false);
            gbBasicInfo.Controls.Add(lblDate);

            gbBasicInfo.Controls.Add(CreateLabel("Status Date:", 380, 55, accentColor, true));
            lblStatusDate = CreateLabel("", 480, 55, textColor, false);
            gbBasicInfo.Controls.Add(lblStatusDate);

            gbBasicInfo.Controls.Add(CreateLabel("Created By:", 380, 85, accentColor, true));
            lblCreatedBy = CreateLabel("", 480, 85, textColor, false);
            gbBasicInfo.Controls.Add(lblCreatedBy);

            LinkLabel llViewPersonInfo = new LinkLabel
            {
                Text = "View Person Info.",
                Location = new Point(700, 130),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Regular),
                LinkColor = accentColor
            };
            gbBasicInfo.Controls.Add(llViewPersonInfo);
            this.Controls.Add(gbBasicInfo);

            Label lblAppointmentsTitle = new Label { Text = "Appointments:", Location = new Point(25, 495), AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = textColor };
            this.Controls.Add(lblAppointmentsTitle);

            Button btnAddAppointment = new Button { Text = "📅 +", Size = new Size(50, 30), Location = new Point(770, 490), FlatStyle = FlatStyle.Flat, ForeColor = accentColor, BackColor = cardBg, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            btnAddAppointment.FlatAppearance.BorderColor = borderColor;
            btnAddAppointment.Click += BtnAddAppointment_Click;
            this.Controls.Add(btnAddAppointment);

            // DataGridView - Styled to match Screen 1 (Main Applications Grid)
            dgvAppointmentsList = new DataGridView
            {
                Location = new Point(20, 530),
                Size = new Size(800, 130),
                BackgroundColor = darkBg,
                BorderStyle = BorderStyle.None,
                GridColor = borderColor,
                RowHeadersVisible = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
                CellBorderStyle = DataGridViewCellBorderStyle.Single,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 35,
                RowTemplate = { Height = 30 }
            };
            dgvAppointmentsList.ColumnHeadersDefaultCellStyle.BackColor = cardBg;
            dgvAppointmentsList.ColumnHeadersDefaultCellStyle.ForeColor = accentColor;
            dgvAppointmentsList.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvAppointmentsList.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvAppointmentsList.EnableHeadersVisualStyles = false;
            dgvAppointmentsList.DefaultCellStyle.BackColor = darkBg;
            dgvAppointmentsList.DefaultCellStyle.ForeColor = textColor;
            dgvAppointmentsList.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvAppointmentsList.DefaultCellStyle.SelectionBackColor = accentColor;
            dgvAppointmentsList.DefaultCellStyle.SelectionForeColor = darkBg;
            dgvAppointmentsList.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(22, 30, 50);
            dgvAppointmentsList.Columns.Add("AppointmentID", "Appointment ID");
            dgvAppointmentsList.Columns.Add("AppDate", "Appointment Date");
            dgvAppointmentsList.Columns.Add("PaidFees", "Paid Fees");
            dgvAppointmentsList.Columns.Add("IsLocked", "Is Locked");
            dgvAppointmentsList.MouseDown += dgvAppointmentsList_MouseDown;
            this.Controls.Add(dgvAppointmentsList);

            lblRecordsCount = new Label { Text = "# Records: 0", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = textGray, Location = new Point(20, 675), AutoSize = true };
            this.Controls.Add(lblRecordsCount);

            Button btnFormClose = new Button { Text = "Close", Size = new Size(110, 35), Location = new Point(710, 670), FlatStyle = FlatStyle.Flat, ForeColor = textColor, BackColor = cardBg, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            btnFormClose.FlatAppearance.BorderColor = borderColor;
            btnFormClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnFormClose);

            ConfigureCustomContextMenu();
        }

        private void ConfigureCustomContextMenu()
        {
            cmsAppointmentsMenu = new ContextMenuStrip
            {
                Renderer = new DarkMenuRenderer(),
                BackColor = cardBg,
                ForeColor = textColor,
                ShowImageMargin = true,
                ImageScalingSize = new Size(16, 16),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };

            tsmiEdit = new ToolStripMenuItem("Edit") { Image = iconEdit };
            tsmiTakeTest = new ToolStripMenuItem("Take Test") { Image = iconTakeTest };
            tsmiEdit.Padding = new Padding(6);
            tsmiTakeTest.Padding = new Padding(6);
            tsmiEdit.Click += TsmiEdit_Click;
            tsmiTakeTest.Click += TsmiTakeTest_Click;
            cmsAppointmentsMenu.Items.Add(tsmiEdit);
            cmsAppointmentsMenu.Items.Add(tsmiTakeTest);
            dgvAppointmentsList.ContextMenuStrip = cmsAppointmentsMenu;
        }

        private void dgvAppointmentsList_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hit = dgvAppointmentsList.HitTest(e.X, e.Y);
                if (hit.RowIndex >= 0)
                {
                    dgvAppointmentsList.ClearSelection();
                    dgvAppointmentsList.Rows[hit.RowIndex].Selected = true;
                    bool isLocked = dgvAppointmentsList.Rows[hit.RowIndex].Cells["IsLocked"].Value.ToString() == "True";
                    tsmiEdit.Enabled = !isLocked;
                    tsmiTakeTest.Enabled = !isLocked;
                }
            }
        }

        private void TsmiEdit_Click(object sender, EventArgs e)
        {
            if (dgvAppointmentsList.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvAppointmentsList.SelectedRows[0];
                int appointmentID = Convert.ToInt32(selectedRow.Cells["AppointmentID"].Value);
                clsTestAppointments appointment = clsTestAppointments.FindByID(appointmentID);
                if (appointment != null)
                {
                    frmScheduleStreetTest scheduleForm = new frmScheduleStreetTest(
                        _localDrivingLicenseApplicationID.ToString(), _drivingClass, _applicantName, appointmentID, false, 0
                    );
                    if (scheduleForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadAppointmentsGrid();
                    }
                }
            }
        }

        private void TsmiTakeTest_Click(object sender, EventArgs e)
        {
            if (dgvAppointmentsList.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgvAppointmentsList.SelectedRows[0];
                int appointmentID = Convert.ToInt32(selectedRow.Cells["AppointmentID"].Value);
                string appointmentDate = selectedRow.Cells["AppDate"].Value.ToString();
                string fees = selectedRow.Cells["PaidFees"].Value.ToString();

                clsTests existingTest = clsTests.FindByTestAppointmentID(appointmentID);
                if (existingTest != null)
                {
                    MessageBox.Show("This appointment already has a test result.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                frmTakeStreetTest takeTestForm = new frmTakeStreetTest(
                    _localDrivingLicenseApplicationID.ToString(), _drivingClass, _applicantName,
                    "0", appointmentDate, fees
                );
                takeTestForm.OnTestSaved += (isPassed, notes) =>
                {
                    int newTestID = clsTests.AddNewTest(appointmentID, isPassed, notes, clsGlobalUser.CurrentUser.UserID);
                    if (newTestID != -1)
                    {
                        clsTestAppointments.LockAppointment(appointmentID);
                        LoadAppointmentsGrid();
                        int passedTests = clsTestAppointments.GetPassedTestsCount(_localDrivingLicenseApplicationID);
                        lblPassedTestsCount.Text = passedTests.ToString() + "/3";
                        MessageBox.Show("Test saved successfully! Result: " + (isPassed ? "Pass" : "Fail"), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Failed to save test result.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };
                takeTestForm.ShowDialog();
            }
        }

        private void BtnAddAppointment_Click(object sender, EventArgs e)
        {
            if (clsTestAppointments.HasPassedTest(_localDrivingLicenseApplicationID, STREET_TEST_TYPE_ID))
            {
                MessageBox.Show("This person already passed the Street Test. You can only retake a failed test.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (clsTestAppointments.HasActiveAppointment(_localDrivingLicenseApplicationID, STREET_TEST_TYPE_ID))
            {
                MessageBox.Show("Person already has an active appointment for this test. You cannot add a new appointment.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsTestTypes testType = clsTestTypes.FindByID(STREET_TEST_TYPE_ID);
            decimal fees = testType != null ? testType.TestTypeFees : 30;

            frmScheduleStreetTest scheduleForm = new frmScheduleStreetTest(
                _localDrivingLicenseApplicationID.ToString(), _drivingClass, _applicantName, 0, false, 0
            );

            if (scheduleForm.ShowDialog() == DialogResult.OK && scheduleForm.SelectedDate != DateTime.MinValue)
            {
                int newAppointmentID = clsTestAppointments.AddNewTestAppointment(
                    STREET_TEST_TYPE_ID,
                    _localDrivingLicenseApplicationID,
                    scheduleForm.SelectedDate,
                    fees,
                    clsGlobalUser.CurrentUser.UserID
                );

                if (newAppointmentID != -1)
                {
                    MessageBox.Show("Street Test Appointment scheduled successfully! ID: " + newAppointmentID.ToString(), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAppointmentsGrid();
                }
                else
                {
                    MessageBox.Show("Failed to schedule appointment.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private GroupBox CreateStyledGroupBox(string title, int x, int y, int w, int h)
        {
            return new GroupBox { Text = title, Location = new Point(x, y), Size = new Size(w, h), ForeColor = accentColor, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
        }

        private Label CreateLabel(string text, int x, int y, Color color, bool isBold)
        {
            return new Label { Text = text, Location = new Point(x, y), ForeColor = color, Font = new Font("Segoe UI", 10, isBold ? FontStyle.Bold : FontStyle.Regular), AutoSize = true };
        }

        private class DarkMenuRenderer : ToolStripProfessionalRenderer
        {
            public DarkMenuRenderer() : base(new DarkMenuColorTable()) { }
            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);
                if (e.Item.Selected || e.Item.Pressed)
                {
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(51, 65, 85)))
                        e.Graphics.FillRectangle(brush, rect);
                    using (SolidBrush accentBrush = new SolidBrush(Color.FromArgb(100, 255, 218)))
                        e.Graphics.FillRectangle(accentBrush, 0, 0, 3, rect.Height);
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(30, 41, 59)))
                        e.Graphics.FillRectangle(brush, rect);
                }
            }
        }

        private class DarkMenuColorTable : ProfessionalColorTable
        {
            public override Color MenuBorder => Color.FromArgb(71, 85, 105);
            public override Color MenuItemBorder => Color.Transparent;
            public override Color MenuItemSelected => Color.FromArgb(51, 65, 85);
            public override Color ToolStripDropDownBackground => Color.FromArgb(30, 41, 59);
        }
    }
}