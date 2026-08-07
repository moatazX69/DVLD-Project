using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Front_End_Project
{
    public partial class frmDrivingLicenseServices : Form
    {
        // Dark Theme Colors
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color labelGray = Color.FromArgb(150, 160, 180);
        private readonly Color hoverBg = Color.FromArgb(15, 23, 42);
        private readonly Color iconBg = Color.FromArgb(30, 58, 95);

        // Icons
        private Bitmap iconNewLicense;
        private Bitmap iconRenew;
        private Bitmap iconReplace;
        private Bitmap iconRelease;
        private Bitmap iconRetake;
        private Bitmap iconHeader;

        // Submenu reference
        private frmNewLicenseSubmenu submenuForm = null;
        private Timer hideTimer = null;
        private Guna.UI2.WinForms.Guna2Panel pnlNewLicenseItem = null;

        // Custom delegate
        private delegate void DrawGraphicsDelegate(Graphics g);

        public frmDrivingLicenseServices()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.Manual;
            this.BackColor = darkBg;
            this.Size = new Size(340, 380);
            this.ShowInTaskbar = false;

            CreateIcons();
            SetupHideTimer();
            BuildMenu();
        }

        private void SetupHideTimer()
        {
            hideTimer = new Timer();
            hideTimer.Interval = 150;
            hideTimer.Tick += HideTimer_Tick;
        }

        private void HideTimer_Tick(object sender, EventArgs e)
        {
            hideTimer.Stop();

            if (this.IsDisposed || this.Disposing)
                return;

            bool overParentItem = pnlNewLicenseItem != null &&
                                  !pnlNewLicenseItem.IsDisposed &&
                                  pnlNewLicenseItem.ClientRectangle.Contains(
                                      pnlNewLicenseItem.PointToClient(Cursor.Position));

            bool overSubmenu = submenuForm != null && !submenuForm.IsDisposed &&
                               submenuForm.ClientRectangle.Contains(
                                   submenuForm.PointToClient(Cursor.Position));

            if (!overParentItem && !overSubmenu)
            {
                if (submenuForm != null && !submenuForm.IsDisposed)
                {
                    submenuForm.Close();
                    submenuForm = null;
                }
                if (pnlNewLicenseItem != null && !pnlNewLicenseItem.IsDisposed)
                {
                    pnlNewLicenseItem.FillColor = Color.Transparent;
                    var accent = pnlNewLicenseItem.Controls["accentBar"];
                    if (accent != null) accent.Visible = false;
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (hideTimer != null)
            {
                hideTimer.Stop();
                hideTimer.Dispose();
                hideTimer = null;
            }

            if (submenuForm != null && !submenuForm.IsDisposed)
            {
                submenuForm.Close();
                submenuForm = null;
            }

            base.OnFormClosing(e);
        }

        // ========== DRAW ALL ICONS ==========
        private void CreateIcons()
        {
            iconHeader = DrawIcon(24, 24, delegate (Graphics g)
            {
                using (Pen pen = new Pen(accentColor, 1.8f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawEllipse(pen, 2, 2, 20, 20);
                    g.DrawLine(pen, 12, 2, 12, 22);
                    g.DrawLine(pen, 2, 12, 22, 12);
                    g.DrawEllipse(pen, 8, 8, 8, 8);
                }
            });

            iconNewLicense = DrawIcon(24, 24, delegate (Graphics g)
            {
                using (Pen pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawRectangle(pen, 4, 2, 14, 18);
                    g.DrawLine(pen, 4, 6, 18, 6);
                    g.DrawLine(pen, 11, 10, 11, 16);
                    g.DrawLine(pen, 8, 13, 14, 13);
                    g.DrawLine(pen, 7, 18, 15, 18);
                }
            });

            iconRenew = DrawIcon(24, 24, delegate (Graphics g)
            {
                using (Pen pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawArc(pen, 3, 3, 18, 18, 30, 270);
                    g.DrawLine(pen, 18, 4, 21, 7);
                    g.DrawLine(pen, 18, 4, 15, 7);
                    g.DrawLine(pen, 6, 20, 3, 17);
                    g.DrawLine(pen, 6, 20, 9, 17);
                }
            });

            iconReplace = DrawIcon(24, 24, delegate (Graphics g)
            {
                using (Pen pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawArc(pen, 4, 2, 16, 12, 180, 180);
                    g.DrawLine(pen, 4, 8, 4, 16);
                    g.DrawLine(pen, 20, 8, 20, 16);
                    g.DrawArc(pen, 4, 12, 16, 8, 0, 180);
                    g.DrawLine(pen, 8, 8, 16, 16);
                    g.DrawLine(pen, 16, 8, 8, 16);
                }
            });

            iconRelease = DrawIcon(24, 24, delegate (Graphics g)
            {
                using (Pen pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawArc(pen, 6, 2, 12, 10, 180, 180);
                    g.DrawRectangle(pen, 5, 10, 14, 10);
                    g.DrawEllipse(pen, 10, 13, 4, 4);
                    g.DrawLine(pen, 12, 17, 12, 19);
                }
            });

            iconRetake = DrawIcon(24, 24, delegate (Graphics g)
            {
                using (Pen pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawRectangle(pen, 4, 4, 16, 16);
                    g.DrawRectangle(pen, 9, 2, 6, 4);
                    g.DrawLine(pen, 8, 12, 11, 15);
                    g.DrawLine(pen, 11, 15, 16, 9);
                    g.DrawLine(pen, 7, 18, 17, 18);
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

        // ========== BUILD MENU ==========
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
            pnlHeader.Height = 52;
            pnlHeader.FillColor = darkBg;
            pnlHeader.BorderColor = borderColor;
            pnlHeader.BorderThickness = 0;
            pnlHeader.BorderRadius = 10;
            pnlMenu.Controls.Add(pnlHeader);

            PictureBox picHeaderIcon = new PictureBox();
            picHeaderIcon.Size = new Size(28, 28);
            picHeaderIcon.Location = new Point(16, 12);
            picHeaderIcon.BackColor = Color.Transparent;
            picHeaderIcon.Image = iconHeader;
            picHeaderIcon.SizeMode = PictureBoxSizeMode.Zoom;
            pnlHeader.Controls.Add(picHeaderIcon);

            Label lblHeader = new Label();
            lblHeader.Text = "Driving Licenses Services";
            lblHeader.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            lblHeader.ForeColor = accentColor;
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(52, 14);
            pnlHeader.Controls.Add(lblHeader);

            // Items Container
            FlowLayoutPanel flpItems = new FlowLayoutPanel();
            flpItems.Dock = DockStyle.Fill;
            flpItems.FlowDirection = FlowDirection.TopDown;
            flpItems.WrapContents = false;
            flpItems.AutoScroll = true;
            flpItems.Padding = new Padding(0, 8, 0, 8);
            flpItems.BackColor = Color.Transparent;
            pnlMenu.Controls.Add(flpItems);
            flpItems.BringToFront();

            // "New Driving License" with submenu
            pnlNewLicenseItem = AddMenuItemWithSubmenu(flpItems, "New Driving License",
                "Issue a new local license", iconNewLicense);

            // ========== RENEW DRIVING LICENSE (CUSTOM WITH FORM OPEN) ==========
            Guna.UI2.WinForms.Guna2Panel pnlRenewItem = new Guna.UI2.WinForms.Guna2Panel();
            pnlRenewItem.Size = new Size(316, 58);
            pnlRenewItem.FillColor = Color.Transparent;
            pnlRenewItem.BorderColor = Color.Transparent;
            pnlRenewItem.BorderThickness = 0;
            pnlRenewItem.BorderRadius = 0;
            pnlRenewItem.Margin = new Padding(0);
            pnlRenewItem.Cursor = Cursors.Hand;

            Panel pnlRenewAccent = new Panel();
            pnlRenewAccent.Name = "accentBar";
            pnlRenewAccent.Size = new Size(3, 58);
            pnlRenewAccent.Location = new Point(0, 0);
            pnlRenewAccent.BackColor = accentColor;
            pnlRenewAccent.Visible = false;
            pnlRenewItem.Controls.Add(pnlRenewAccent);

            pnlRenewItem.MouseEnter += (s, e) =>
            {
                pnlRenewItem.FillColor = hoverBg;
                pnlRenewAccent.Visible = true;
                pnlRenewAccent.BringToFront();
            };
            pnlRenewItem.MouseLeave += (s, e) =>
            {
                pnlRenewItem.FillColor = Color.Transparent;
                pnlRenewAccent.Visible = false;
            };
            pnlRenewItem.Click += (s, e) =>
            {
                frmRenewLicenseApplication frm = new frmRenewLicenseApplication();
                frm.ShowDialog();
            };

            Guna.UI2.WinForms.Guna2Panel pnlRenewIcon = new Guna.UI2.WinForms.Guna2Panel();
            pnlRenewIcon.Size = new Size(32, 32);
            pnlRenewIcon.Location = new Point(16, 13);
            pnlRenewIcon.FillColor = iconBg;
            pnlRenewIcon.BorderRadius = 8;
            pnlRenewItem.Controls.Add(pnlRenewIcon);

            PictureBox picRenewIcon = new PictureBox();
            picRenewIcon.Size = new Size(20, 20);
            picRenewIcon.Location = new Point(6, 6);
            picRenewIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picRenewIcon.BackColor = Color.Transparent;
            picRenewIcon.Image = iconRenew;
            pnlRenewIcon.Controls.Add(picRenewIcon);

            Label lblRenewTitle = new Label();
            lblRenewTitle.Text = "Renew Driving License";
            lblRenewTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblRenewTitle.ForeColor = textColor;
            lblRenewTitle.AutoSize = true;
            lblRenewTitle.Location = new Point(58, 10);
            pnlRenewItem.Controls.Add(lblRenewTitle);

            Label lblRenewDesc = new Label();
            lblRenewDesc.Text = "Extend existing license validity";
            lblRenewDesc.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblRenewDesc.ForeColor = labelGray;
            lblRenewDesc.AutoSize = true;
            lblRenewDesc.Location = new Point(58, 30);
            pnlRenewItem.Controls.Add(lblRenewDesc);

            flpItems.Controls.Add(pnlRenewItem);

            // Other menu items
            // Replacement for Lost/Damaged — opens the new form
            Guna.UI2.WinForms.Guna2Panel pnlReplaceItem = new Guna.UI2.WinForms.Guna2Panel();
            pnlReplaceItem.Size = new Size(316, 58);
            pnlReplaceItem.FillColor = Color.Transparent;
            pnlReplaceItem.BorderColor = Color.Transparent;
            pnlReplaceItem.BorderThickness = 0;
            pnlReplaceItem.BorderRadius = 0;
            pnlReplaceItem.Margin = new Padding(0);
            pnlReplaceItem.Cursor = Cursors.Hand;

            Panel pnlReplaceAccent = new Panel();
            pnlReplaceAccent.Name = "accentBar";
            pnlReplaceAccent.Size = new Size(3, 58);
            pnlReplaceAccent.Location = new Point(0, 0);
            pnlReplaceAccent.BackColor = accentColor;
            pnlReplaceAccent.Visible = false;
            pnlReplaceItem.Controls.Add(pnlReplaceAccent);

            pnlReplaceItem.MouseEnter += (s, e) =>
            {
                pnlReplaceItem.FillColor = hoverBg;
                pnlReplaceAccent.Visible = true;
                pnlReplaceAccent.BringToFront();
            };
            pnlReplaceItem.MouseLeave += (s, e) =>
            {
                pnlReplaceItem.FillColor = Color.Transparent;
                pnlReplaceAccent.Visible = false;
            };
            pnlReplaceItem.Click += (s, e) =>
            {
                frmReplaceLicense frm = new frmReplaceLicense();
                frm.ShowDialog();
            };

            Guna.UI2.WinForms.Guna2Panel pnlReplaceIcon = new Guna.UI2.WinForms.Guna2Panel();
            pnlReplaceIcon.Size = new Size(32, 32);
            pnlReplaceIcon.Location = new Point(16, 13);
            pnlReplaceIcon.FillColor = iconBg;
            pnlReplaceIcon.BorderRadius = 8;
            pnlReplaceItem.Controls.Add(pnlReplaceIcon);

            PictureBox picReplaceIcon = new PictureBox();
            picReplaceIcon.Size = new Size(20, 20);
            picReplaceIcon.Location = new Point(6, 6);
            picReplaceIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picReplaceIcon.BackColor = Color.Transparent;
            picReplaceIcon.Image = iconReplace;
            pnlReplaceIcon.Controls.Add(picReplaceIcon);

            Label lblReplaceTitle = new Label();
            lblReplaceTitle.Text = "Replacement for Lost/Damaged";
            lblReplaceTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblReplaceTitle.ForeColor = textColor;
            lblReplaceTitle.AutoSize = true;
            lblReplaceTitle.Location = new Point(58, 10);
            pnlReplaceItem.Controls.Add(lblReplaceTitle);

            Label lblReplaceDesc = new Label();
            lblReplaceDesc.Text = "Request a duplicate license";
            lblReplaceDesc.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblReplaceDesc.ForeColor = labelGray;
            lblReplaceDesc.AutoSize = true;
            lblReplaceDesc.Location = new Point(58, 30);
            pnlReplaceItem.Controls.Add(lblReplaceDesc);

            flpItems.Controls.Add(pnlReplaceItem);
            AddMenuItem(flpItems, "Release Detained License",
                "Clear holds and reactivate", iconRelease, false);
            AddMenuItem(flpItems, "Retake Test",
                "Schedule a new test appointment", iconRetake, false);

            // Footer
            Guna.UI2.WinForms.Guna2Panel pnlFooter = new Guna.UI2.WinForms.Guna2Panel();
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Height = 36;
            pnlFooter.FillColor = darkBg;
            pnlFooter.BorderColor = borderColor;
            pnlFooter.BorderThickness = 0;
            pnlFooter.BorderRadius = 10;
            pnlMenu.Controls.Add(pnlFooter);

            Label lblFooter = new Label();
            lblFooter.Text = "DVLD System v1.0";
            lblFooter.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblFooter.ForeColor = Color.FromArgb(100, 116, 139);
            lblFooter.AutoSize = true;
            lblFooter.Location = new Point(120, 10);
            pnlFooter.Controls.Add(lblFooter);
        }

        // ========== STANDARD MENU ITEM ==========
        private void AddMenuItem(FlowLayoutPanel parent, string title, string desc, Bitmap icon, bool hasSubmenu)
        {
            Guna.UI2.WinForms.Guna2Panel pnlItem = new Guna.UI2.WinForms.Guna2Panel();
            pnlItem.Size = new Size(316, 58);
            pnlItem.FillColor = Color.Transparent;
            pnlItem.BorderColor = Color.Transparent;
            pnlItem.BorderThickness = 0;
            pnlItem.BorderRadius = 0;
            pnlItem.Margin = new Padding(0);
            pnlItem.Cursor = Cursors.Hand;
            pnlItem.Tag = title;

            Panel pnlAccent = new Panel();
            pnlAccent.Name = "accentBar";
            pnlAccent.Size = new Size(3, 58);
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
            pnlItem.Click += (s, e) => OnMenuItemClick(title);

            Guna.UI2.WinForms.Guna2Panel pnlIcon = new Guna.UI2.WinForms.Guna2Panel();
            pnlIcon.Size = new Size(32, 32);
            pnlIcon.Location = new Point(16, 13);
            pnlIcon.FillColor = iconBg;
            pnlIcon.BorderRadius = 8;
            pnlItem.Controls.Add(pnlIcon);

            PictureBox picIcon = new PictureBox();
            picIcon.Size = new Size(20, 20);
            picIcon.Location = new Point(6, 6);
            picIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picIcon.BackColor = Color.Transparent;
            picIcon.Image = icon;
            pnlIcon.Controls.Add(picIcon);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTitle.ForeColor = textColor;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(58, 10);
            pnlItem.Controls.Add(lblTitle);

            Label lblDesc = new Label();
            lblDesc.Text = desc;
            lblDesc.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblDesc.ForeColor = labelGray;
            lblDesc.AutoSize = true;
            lblDesc.Location = new Point(58, 30);
            pnlItem.Controls.Add(lblDesc);

            if (hasSubmenu)
            {
                Label lblArrow = new Label();
                lblArrow.Text = "›";
                lblArrow.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                lblArrow.ForeColor = accentColor;
                lblArrow.AutoSize = true;
                lblArrow.Location = new Point(290, 16);
                pnlItem.Controls.Add(lblArrow);
            }

            parent.Controls.Add(pnlItem);
        }

        // ========== MENU ITEM WITH SUBMENU ==========
        private Guna.UI2.WinForms.Guna2Panel AddMenuItemWithSubmenu(FlowLayoutPanel parent,
            string title, string desc, Bitmap icon)
        {
            Guna.UI2.WinForms.Guna2Panel pnlItem = new Guna.UI2.WinForms.Guna2Panel();
            pnlItem.Size = new Size(316, 58);
            pnlItem.FillColor = Color.Transparent;
            pnlItem.BorderColor = Color.Transparent;
            pnlItem.BorderThickness = 0;
            pnlItem.BorderRadius = 0;
            pnlItem.Margin = new Padding(0);
            pnlItem.Cursor = Cursors.Hand;
            pnlItem.Tag = title;

            Panel pnlAccent = new Panel();
            pnlAccent.Name = "accentBar";
            pnlAccent.Size = new Size(3, 58);
            pnlAccent.Location = new Point(0, 0);
            pnlAccent.BackColor = accentColor;
            pnlAccent.Visible = false;
            pnlItem.Controls.Add(pnlAccent);

            Label lblArrow = new Label();
            lblArrow.Text = "›";
            lblArrow.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblArrow.ForeColor = accentColor;
            lblArrow.AutoSize = true;
            lblArrow.Location = new Point(290, 16);
            pnlItem.Controls.Add(lblArrow);

            // MOUSE ENTER: show submenu, highlight item
            pnlItem.MouseEnter += (s, e) =>
            {
                pnlItem.FillColor = hoverBg;
                pnlAccent.Visible = true;
                pnlAccent.BringToFront();
                ShowSubmenu(pnlItem);
            };

            // MOUSE LEAVE: start hide timer
            pnlItem.MouseLeave += (s, e) =>
            {
                hideTimer.Stop();
                hideTimer.Start();
            };

            pnlItem.Click += (s, e) => ShowSubmenu(pnlItem);

            // Icon
            Guna.UI2.WinForms.Guna2Panel pnlIcon = new Guna.UI2.WinForms.Guna2Panel();
            pnlIcon.Size = new Size(32, 32);
            pnlIcon.Location = new Point(16, 13);
            pnlIcon.FillColor = iconBg;
            pnlIcon.BorderRadius = 8;
            pnlItem.Controls.Add(pnlIcon);

            PictureBox picIcon = new PictureBox();
            picIcon.Size = new Size(20, 20);
            picIcon.Location = new Point(6, 6);
            picIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picIcon.BackColor = Color.Transparent;
            picIcon.Image = icon;
            pnlIcon.Controls.Add(picIcon);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblTitle.ForeColor = textColor;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(58, 10);
            pnlItem.Controls.Add(lblTitle);

            Label lblDesc = new Label();
            lblDesc.Text = desc;
            lblDesc.Font = new Font("Segoe UI", 9, FontStyle.Regular);
            lblDesc.ForeColor = labelGray;
            lblDesc.AutoSize = true;
            lblDesc.Location = new Point(58, 30);
            pnlItem.Controls.Add(lblDesc);

            parent.Controls.Add(pnlItem);
            return pnlItem;
        }

        // ========== SHOW SUBMENU ==========
        private void ShowSubmenu(Control parentItem)
        {
            if (submenuForm != null && !submenuForm.IsDisposed)
            {
                submenuForm.BringToFront();
                return;
            }

            submenuForm = new frmNewLicenseSubmenu();
            submenuForm.Owner = this;

            Point screenPos = parentItem.PointToScreen(new Point(parentItem.Width + 4, 0));
            submenuForm.Location = screenPos;

            submenuForm.FormClosed += (s, e) =>
            {
                submenuForm = null;
            };

            submenuForm.MouseLeave += (s, e) =>
            {
                hideTimer.Stop();
                hideTimer.Start();
            };

            submenuForm.Show();
        }

        private void OnMenuItemClick(string itemName)
        {
            MessageBox.Show($"Selected: {itemName}", "Menu Click",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}