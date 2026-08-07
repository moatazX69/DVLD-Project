using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Front_End_Project
{
    public partial class frmManageApplicationsSubmenu : Form
    {
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color hoverBg = Color.FromArgb(15, 23, 42);
        private readonly Color iconBg = Color.FromArgb(30, 58, 95);

        private Bitmap iconLocal;
        private Bitmap iconInternational;

        private delegate void DrawGraphicsDelegate(Graphics g);

        public frmManageApplicationsSubmenu()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.BackColor = darkBg;
            this.Size = new Size(360, 180);  // INCREASED WIDTH from 280 to 360
            this.ShowInTaskbar = false;

            CreateIcons();
            BuildMenu();
        }

        private void CreateIcons()
        {
            // Local License icon (document)
            iconLocal = DrawIcon(24, 24, delegate (Graphics g)
            {
                using (Pen pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    // Document shape
                    g.DrawRectangle(pen, 4, 2, 16, 20);
                    g.DrawLine(pen, 7, 7, 17, 7);
                    g.DrawLine(pen, 7, 11, 17, 11);
                    g.DrawLine(pen, 7, 15, 13, 15);
                    // Small car icon at bottom
                    g.DrawEllipse(pen, 14, 16, 3, 3);
                    g.DrawLine(pen, 13, 18, 18, 18);
                }
            });

            // International icon (globe)
            iconInternational = DrawIcon(24, 24, delegate (Graphics g)
            {
                using (Pen pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawEllipse(pen, 2, 2, 20, 20);
                    g.DrawArc(pen, 2, 8, 20, 8, 0, 180);
                    g.DrawArc(pen, 2, 8, 20, 8, 180, 180);
                    g.DrawLine(pen, 12, 2, 12, 22);
                    g.DrawArc(pen, 6, 2, 12, 20, 90, 180);
                }
            });
        }

        private Bitmap DrawIcon(int width, int height, DrawGraphicsDelegate drawAction)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                drawAction(g);
            }
            return bmp;
        }

        private void BuildMenu()
        {
            Guna.UI2.WinForms.Guna2Panel pnlMenu = new Guna.UI2.WinForms.Guna2Panel();
            pnlMenu.Dock = DockStyle.Fill;
            pnlMenu.FillColor = panelColor;
            pnlMenu.BorderColor = borderColor;
            pnlMenu.BorderThickness = 1;
            pnlMenu.BorderRadius = 10;
            pnlMenu.Padding = new Padding(0);
            this.Controls.Add(pnlMenu);

            // Header
            Guna.UI2.WinForms.Guna2Panel pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 44;
            pnlHeader.FillColor = darkBg;
            pnlHeader.BorderColor = borderColor;
            pnlHeader.BorderThickness = 0;
            pnlHeader.BorderRadius = 10;
            pnlMenu.Controls.Add(pnlHeader);

            Label lblHeader = new Label();
            lblHeader.Text = "Manage Applications";
            lblHeader.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblHeader.ForeColor = accentColor;
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(16, 12);
            pnlHeader.Controls.Add(lblHeader);

            // Items
            FlowLayoutPanel flpItems = new FlowLayoutPanel();
            flpItems.Dock = DockStyle.Fill;
            flpItems.FlowDirection = FlowDirection.TopDown;
            flpItems.WrapContents = false;
            flpItems.Padding = new Padding(0, 8, 0, 8);
            flpItems.BackColor = Color.Transparent;
            pnlMenu.Controls.Add(flpItems);
            flpItems.BringToFront();

            AddSubmenuItem(flpItems, "Local Driving License Applications", iconLocal, "LocalApplications");
            AddSubmenuItem(flpItems, "International License Applications", iconInternational, "InternationalApplications");
        }

        private void AddSubmenuItem(FlowLayoutPanel parent, string title, Bitmap icon, string tag)
        {
            // INCREASED WIDTH from 256 to 336 to match new form width
            Guna.UI2.WinForms.Guna2Panel pnlItem = new Guna.UI2.WinForms.Guna2Panel();
            pnlItem.Size = new Size(336, 48);
            pnlItem.FillColor = Color.Transparent;
            pnlItem.BorderColor = Color.Transparent;
            pnlItem.BorderThickness = 0;
            pnlItem.BorderRadius = 0;
            pnlItem.Margin = new Padding(0);
            pnlItem.Cursor = Cursors.Hand;
            pnlItem.Tag = tag;

            Panel pnlAccent = new Panel();
            pnlAccent.Size = new Size(3, 48);
            pnlAccent.Location = new Point(0, 0);
            pnlAccent.BackColor = accentColor;
            pnlAccent.Visible = false;
            pnlItem.Controls.Add(pnlAccent);

            pnlItem.MouseEnter += (s, e) =>
            {
                pnlItem.FillColor = hoverBg;
                pnlAccent.Visible = true;
                pnlAccent.BringToFront();
            };
            pnlItem.MouseLeave += (s, e) =>
            {
                pnlItem.FillColor = Color.Transparent;
                pnlAccent.Visible = false;
            };
            pnlItem.Click += (s, e) =>
            {
                if (tag == "LocalApplications")
                {
                    frmManageLocalLicenseApplications frm = new frmManageLocalLicenseApplications();
                    frm.ShowDialog();
                }
                else if (tag == "InternationalApplications")
                {
                    frmManageInternationalLicenseApplications frm = new frmManageInternationalLicenseApplications();
                    frm.ShowDialog();
                }
                this.Close();
            };

            Guna.UI2.WinForms.Guna2Panel pnlIcon = new Guna.UI2.WinForms.Guna2Panel();
            pnlIcon.Size = new Size(28, 28);
            pnlIcon.Location = new Point(14, 10);
            pnlIcon.FillColor = iconBg;
            pnlIcon.BorderRadius = 6;
            pnlItem.Controls.Add(pnlIcon);

            PictureBox picIcon = new PictureBox();
            picIcon.Size = new Size(18, 18);
            picIcon.Location = new Point(5, 5);
            picIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picIcon.BackColor = Color.Transparent;
            picIcon.Image = icon;
            pnlIcon.Controls.Add(picIcon);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTitle.ForeColor = textColor;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(50, 14);
            pnlItem.Controls.Add(lblTitle);

            parent.Controls.Add(pnlItem);
        }

        private void frmManageApplicationsSubmenu_Load(object sender, EventArgs e)
        {

        }
    }
}