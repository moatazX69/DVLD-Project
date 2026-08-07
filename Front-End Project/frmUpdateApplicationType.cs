using System;
using System.Drawing;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmUpdateApplicationType : Form
    {
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color inputBg = Color.FromArgb(30, 41, 59);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);

        private int _applicationTypeID;
        public string UpdatedTitle { get; private set; }
        public decimal UpdatedFees { get; private set; }
        public bool IsSaved { get; private set; } = false;

        public frmUpdateApplicationType(int id, string title, decimal fees)
        {
            InitializeComponent();
            _applicationTypeID = id;
            UpdatedTitle = title;
            UpdatedFees = fees;

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = darkBg;

            CustomizeUI();
            LoadData();
        }

        private void LoadData()
        {
            txtID.Text = _applicationTypeID.ToString();
            txtTitle.Text = UpdatedTitle;
            txtFees.Text = UpdatedFees.ToString("0.000");
        }

        private void CustomizeUI()
        {
            lblFormTitle.BackColor = Color.Transparent;
            lblFormTitle.ForeColor = accentColor;
            lblFormTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            lblTitle.ForeColor = Color.FromArgb(220, 50, 50);
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.BackColor = Color.Transparent;

            // ID Label
            lblID.ForeColor = Color.Gray;
            lblID.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblID.BackColor = Color.Transparent;

            // Title Label
            lblTitleLabel.ForeColor = Color.Gray;
            lblTitleLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTitleLabel.BackColor = Color.Transparent;

            // Fees Label
            lblFeesLabel.ForeColor = Color.Gray;
            lblFeesLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblFeesLabel.BackColor = Color.Transparent;

            // ID TextBox (ReadOnly)
            txtID.BackColor = Color.FromArgb(20, 30, 50);
            txtID.ForeColor = Color.Gray;
            txtID.Font = new Font("Segoe UI", 10);
            txtID.BorderStyle = BorderStyle.FixedSingle;
            txtID.ReadOnly = true;

            // Title TextBox
            txtTitle.BackColor = inputBg;
            txtTitle.ForeColor = textColor;
            txtTitle.Font = new Font("Segoe UI", 10);
            txtTitle.BorderStyle = BorderStyle.FixedSingle;

            // Fees TextBox
            txtFees.BackColor = inputBg;
            txtFees.ForeColor = textColor;
            txtFees.Font = new Font("Segoe UI", 10);
            txtFees.BorderStyle = BorderStyle.FixedSingle;

            // Save Button
            btnSave.FillColor = accentColor;
            btnSave.ForeColor = darkBg;
            btnSave.Text = "Save";
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.BorderRadius = 5;
            btnSave.HoverState.FillColor = Color.FromArgb(80, 230, 190);
            btnSave.TextAlign = HorizontalAlignment.Center;

            // Close Button
            btnClose.FillColor = Color.Red;
            btnClose.ForeColor = Color.White;
            btnClose.Text = "Close";
            btnClose.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClose.BorderRadius = 5;
            btnClose.HoverState.FillColor = Color.DarkRed;
            btnClose.TextAlign = HorizontalAlignment.Center;

            picIcon.Image = CreateEditIcon(80, 80);
            picIcon.BackColor = Color.Transparent;
        }

        private Bitmap CreateEditIcon(int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                int cx = width / 2;
                int cy = height / 2;

                using (Pen pen = new Pen(accentColor, 3f))
                {
                    // Pencil body
                    g.DrawLine(pen, cx - 20, cy + 15, cx - 5, cy);
                    g.DrawLine(pen, cx - 5, cy, cx + 15, cy - 20);
                    g.DrawLine(pen, cx + 15, cy - 20, cx + 20, cy - 25);
                    g.DrawLine(pen, cx + 20, cy - 25, cx + 22, cy - 23);
                    g.DrawLine(pen, cx + 22, cy - 23, cx + 17, cy - 18);
                    g.DrawLine(pen, cx + 17, cy - 18, cx - 3, cy + 2);
                    g.DrawLine(pen, cx - 3, cy + 2, cx - 20, cy + 15);

                    // Pencil tip
                    g.DrawLine(pen, cx - 20, cy + 15, cx - 23, cy + 18);
                    g.DrawLine(pen, cx - 23, cy + 18, cx - 18, cy + 20);
                    g.DrawLine(pen, cx - 18, cy + 20, cx - 15, cy + 17);
                }
            }
            return bmp;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please enter a valid title.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return;
            }

            if (!decimal.TryParse(txtFees.Text, out decimal fees))
            {
                MessageBox.Show("Please enter a valid fee amount.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFees.Focus();
                return;
            }

            string title = txtTitle.Text.Trim();

            // Call backend to update database
            bool success = clsApplicationTypes.UpdateApplicationType(_applicationTypeID, title, fees);

            if (success)
            {
                UpdatedTitle = title;
                UpdatedFees = fees;
                IsSaved = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to update application type. Please try again.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool isDragging = false;
        private Point dragCursorPoint, dragFormPoint;

        private void pnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            isDragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private void pnlHeader_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(dif));
            }
        }

        private void pnlHeader_MouseUp(object sender, MouseEventArgs e) { isDragging = false; }
    }
}