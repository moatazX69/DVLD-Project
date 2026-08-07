using System;
using System.Drawing;
using System.Windows.Forms;
using Back_End_Project;

namespace Front_End_Project
{
    public partial class frmUpdateTestType : Form
    {
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color inputBg = Color.FromArgb(30, 41, 59);

        private int _testID;
        private string _originalTitle;
        private string _originalDescription;
        private decimal _originalFees;

        public string UpdatedTitle { get; private set; }
        public string UpdatedDescription { get; private set; }
        public decimal UpdatedFees { get; private set; }
        public bool IsSaved { get; private set; } = false;

        public frmUpdateTestType(int id, string title, string description, decimal fees)
        {
            InitializeComponent();
            _testID = id;
            _originalTitle = title;
            _originalDescription = description;
            _originalFees = fees;

            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = darkBg;

            CustomizeUI();
            LoadData();
        }

        private void CustomizeUI()
        {
            lblFormTitle.BackColor = Color.Transparent;
            lblFormTitle.ForeColor = accentColor;
            lblFormTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);

            pnlHeader.BackColor = panelColor;

            lblTitle.ForeColor = Color.FromArgb(220, 50, 50);
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.BackColor = Color.Transparent;

            lblID.ForeColor = textColor;
            lblID.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblID.BackColor = Color.Transparent;

            lblTitleLabel.ForeColor = textColor;
            lblTitleLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTitleLabel.BackColor = Color.Transparent;

            lblDescriptionLabel.ForeColor = textColor;
            lblDescriptionLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblDescriptionLabel.BackColor = Color.Transparent;

            lblFeesLabel.ForeColor = textColor;
            lblFeesLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblFeesLabel.BackColor = Color.Transparent;

            lblIDValue.ForeColor = accentColor;
            lblIDValue.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblIDValue.BackColor = Color.Transparent;

            txtTitle.BackColor = inputBg;
            txtTitle.ForeColor = textColor;
            txtTitle.Font = new Font("Segoe UI", 10);
            txtTitle.BorderStyle = BorderStyle.FixedSingle;

            txtDescription.BackColor = inputBg;
            txtDescription.ForeColor = textColor;
            txtDescription.Font = new Font("Segoe UI", 10);
            txtDescription.BorderStyle = BorderStyle.FixedSingle;

            txtFees.BackColor = inputBg;
            txtFees.ForeColor = textColor;
            txtFees.Font = new Font("Segoe UI", 10);
            txtFees.BorderStyle = BorderStyle.FixedSingle;

            picIcon.Image = CreateUpdateIcon(100, 100);
            picIcon.BackColor = Color.Transparent;

            btnClose.FillColor = Color.Red;
            btnClose.ForeColor = Color.White;
            btnClose.Text = "Close";
            btnClose.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClose.BorderRadius = 5;
            btnClose.HoverState.FillColor = Color.DarkRed;
            btnClose.TextAlign = HorizontalAlignment.Center;

            btnSave.FillColor = Color.FromArgb(34, 197, 94);
            btnSave.ForeColor = Color.White;
            btnSave.Text = "Save";
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSave.BorderRadius = 5;
            btnSave.HoverState.FillColor = Color.FromArgb(22, 163, 74);
            btnSave.TextAlign = HorizontalAlignment.Center;
        }

        private Bitmap CreateUpdateIcon(int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                int cx = width / 2;
                int cy = height / 2;

                using (Pen pen = new Pen(Color.FromArgb(200, 180, 100), 2f))
                {
                    g.DrawRectangle(pen, cx - 25, cy - 30, 40, 50);
                    g.DrawLine(pen, cx - 15, cy - 30, cx - 15, cy - 38);
                    g.DrawLine(pen, cx + 5, cy - 30, cx + 5, cy - 38);
                    g.DrawLine(pen, cx - 15, cy - 38, cx + 5, cy - 38);
                }

                using (Pen redPen = new Pen(Color.FromArgb(239, 68, 68), 2f))
                {
                    g.DrawLine(redPen, cx - 18, cy - 4, cx - 8, cy + 6);
                    g.DrawLine(redPen, cx - 18, cy + 6, cx - 8, cy - 4);
                }

                using (Pen pen = new Pen(accentColor, 2f))
                {
                    int gx = cx + 18;
                    int gy = cy + 18;
                    g.DrawEllipse(pen, gx - 12, gy - 12, 24, 24);
                    g.DrawEllipse(pen, gx - 5, gy - 5, 10, 10);
                    for (int i = 0; i < 8; i++)
                    {
                        double angle = i * Math.PI / 4;
                        int x1 = (int)(gx + 8 * Math.Cos(angle));
                        int y1 = (int)(gy + 8 * Math.Sin(angle));
                        int x2 = (int)(gx + 12 * Math.Cos(angle));
                        int y2 = (int)(gy + 12 * Math.Sin(angle));
                        g.DrawLine(pen, x1, y1, x2, y2);
                    }
                }
            }
            return bmp;
        }

        private void LoadData()
        {
            lblIDValue.Text = _testID.ToString();
            txtTitle.Text = _originalTitle;
            txtDescription.Text = _originalDescription;
            txtFees.Text = _originalFees.ToString("0.000");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Title cannot be empty!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Description cannot be empty!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtFees.Text, out decimal fees))
            {
                MessageBox.Show("Please enter a valid fee amount!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string title = txtTitle.Text.Trim();
            string description = txtDescription.Text.Trim();

            // Call backend to update database
            bool success = clsTestTypes.UpdateTestType(_testID, title, description, fees);

            if (success)
            {
                UpdatedTitle = title;
                UpdatedDescription = description;
                UpdatedFees = fees;
                IsSaved = true;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to update test type. Please try again.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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