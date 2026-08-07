using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Front_End_Project
{
    public partial class frmDetainLicensesSubmenu : Form
    {
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color hoverBg = Color.FromArgb(15, 23, 42);
        private readonly Color iconBg = Color.FromArgb(30, 58, 95);

        private Bitmap iconManageDetained;
        private Bitmap iconDetain;
        private Bitmap iconRelease;

        private delegate void DrawGraphicsDelegate(Graphics g);

        public frmDetainLicensesSubmenu()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.BackColor = darkBg;
            this.Size = new Size(360, 228);
            this.ShowInTaskbar = false;

            CreateIcons();
            BuildMenu();
        }

        private void CreateIcons()
        {
            // Manage Detained Licenses icon (clipboard/list with a small lock)
            iconManageDetained = DrawIcon(24, 24, delegate (Graphics g)
            {
                using (Pen pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    // Document / list shape
                    g.DrawRectangle(pen, 4, 2, 16, 20);
                    g.DrawLine(pen, 7, 7, 17, 7);
                    g.DrawLine(pen, 7, 11, 17, 11);
                    g.DrawLine(pen, 7, 15, 13, 15);
                    // Small lock symbol at bottom-right
                    g.DrawRectangle(pen, 13, 16, 6, 5);
                    g.DrawArc(pen, 14, 14, 4, 4, 180, 180);
                }
            });

            // Detain License icon (closed padlock)
            iconDetain = DrawIcon(24, 24, delegate (Graphics g)
            {
                using (Pen pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    // Lock body
                    g.DrawRectangle(pen, 6, 10, 12, 12);
                    // Closed shackle
                    g.DrawArc(pen, 6, 4, 12, 10, 180, 180);
                    // Keyhole
                    g.FillEllipse(new SolidBrush(accentColor), 11, 14, 2, 2);
                    g.DrawLine(pen, 12, 16, 12, 18);
                }
            });

            // Release Detained License icon (open padlock)
            iconRelease = DrawIcon(24, 24, delegate (Graphics g)
            {
                using (Pen pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    // Lock body
                    g.DrawRectangle(pen, 6, 10, 12, 12);
                    // Open shackle (shifted left & up to show unlocked)
                    g.DrawArc(pen, 4, 3, 10, 10, 180, 180);
                    // Keyhole
                    g.FillEllipse(new SolidBrush(accentColor), 11, 14, 2, 2);
                    g.DrawLine(pen, 12, 16, 12, 18);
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
            lblHeader.Text = "Detain Licenses";
            lblHeader.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblHeader.ForeColor = accentColor;
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(16, 12);
            pnlHeader.Controls.Add(lblHeader);

            // Items container
            FlowLayoutPanel flpItems = new FlowLayoutPanel();
            flpItems.Dock = DockStyle.Fill;
            flpItems.FlowDirection = FlowDirection.TopDown;
            flpItems.WrapContents = false;
            flpItems.Padding = new Padding(0, 8, 0, 8);
            flpItems.BackColor = Color.Transparent;
            pnlMenu.Controls.Add(flpItems);
            flpItems.BringToFront();

            AddSubmenuItem(flpItems, "Manage Detained Licenses", iconManageDetained, "ManageDetained");
            AddSubmenuItem(flpItems, "Detain License", iconDetain, "DetainLicense");
            AddSubmenuItem(flpItems, "Release Detained License", iconRelease, "ReleaseLicense");
        }

        private void AddSubmenuItem(FlowLayoutPanel parent, string title, Bitmap icon, string tag)
        {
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
                if (tag == "ManageDetained")
                {
                    frmManageDetainedLicenses frm = new frmManageDetainedLicenses();
                    frm.ShowDialog();
                }
                else if (tag == "DetainLicense")
                {
                   frmDetainLicense frm= new frmDetainLicense();
                    frm.ShowDialog();
                }
                else if (tag == "ReleaseLicense")
                {
                    frmReleaseDetainLicense frm = new frmReleaseDetainLicense();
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

        private void frmDetainLicensesSubmenu_Load(object sender, EventArgs e)
        {

        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            iconManageDetained?.Dispose();
            iconDetain?.Dispose();
            iconRelease?.Dispose();
        }
    }
}