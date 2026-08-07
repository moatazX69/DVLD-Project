using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Front_End_Project
{
    public partial class frmMain : Form
    {
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color panelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly Color textColor = Color.White;
        private readonly Color hoverColor = Color.FromArgb(51, 65, 85);
        private readonly Color borderColor = Color.FromArgb(51, 65, 85);
        private readonly Color buttonBg = Color.FromArgb(45, 55, 75);
        private readonly Color buttonHover = Color.FromArgb(60, 75, 100);

        private Bitmap iconUserInfo;
        private Bitmap iconPassword;
        private Bitmap iconApplications;
        private Bitmap iconPeople;
        private Bitmap iconDrivers;
        private Bitmap iconUsers;
        private Bitmap iconAccount;
        private Bitmap iconDrivingServices;
        private Bitmap iconManageApps;
        private Bitmap iconDetainLicenses;
        private Bitmap iconAppTypes;
        private Bitmap iconTestTypes;

        private frmDrivingLicenseServices drivingServicesForm = null;

        public frmMain()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;
            this.Size = new Size(1200, 700);

            CreateMenuIcons();
            CreateNavIcons();
            CreateApplicationsMenuIcons();
            ApplyDarkTheme();
            SetupContextMenu();
            SetupApplicationsMenu();
        }

        private void ApplyDarkTheme()
        {
            this.BackColor = darkBg;
            panelTop.FillColor = panelColor;
            panelTop.BackColor = panelColor;

            lblAppName.ForeColor = accentColor;
            lblAppName.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblAppName.Text = "DVLD System";
            lblAppName.BackColor = Color.Transparent;
            lblAppName.AutoSize = true;

            // Nav Buttons Formatting (Sizes kept consistent for alignment)
            StyleNavButton(btnApplications, "Applications", iconApplications, 140);
            StyleNavButton(btnPeople, "People", iconPeople, 100);
            StyleNavButton(btnDrivers, "Drivers", iconDrivers, 100);
            StyleNavButton(btnUsers, "Users", iconUsers, 90);
            StyleNavButton(btnAccount, "Account Settings", iconAccount, 160);

            // Sign Out Button Formatting
            btnSignOut.FillColor = Color.FromArgb(220, 50, 50);
            btnSignOut.ForeColor = Color.White;
            btnSignOut.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnSignOut.BorderRadius = 8;
            btnSignOut.HoverState.FillColor = Color.FromArgb(180, 40, 40);
            btnSignOut.HoverState.ForeColor = Color.White;
            btnSignOut.Text = "Sign Out";
            btnSignOut.Size = new Size(90, 30);

            // Control Buttons Formatting (Minimize only, Exit is deleted)
            btnMinimize.FillColor = Color.Transparent;
            btnMinimize.ForeColor = textColor;
            btnMinimize.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnMinimize.Text = "−";
            btnMinimize.HoverState.FillColor = hoverColor;
            btnMinimize.HoverState.ForeColor = accentColor;
            btnMinimize.BorderRadius = 6;
            btnMinimize.Size = new Size(35, 30);

            panelContent.BackColor = darkBg;
            panelContent.Dock = DockStyle.Fill;
        }

        private void StyleNavButton(Guna.UI2.WinForms.Guna2Button btn, string text, Bitmap icon, int width)
        {
            btn.Size = new Size(width, 34);
            btn.FillColor = buttonBg;
            btn.ForeColor = textColor;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Text = text;
            btn.Image = icon;
            btn.ImageSize = new Size(16, 16);

            // Centering layout configuration (Fixed text-icon separation visual issues)
            btn.ImageAlign = HorizontalAlignment.Center;
            btn.TextAlign = HorizontalAlignment.Center;
            btn.ImageOffset = new Point(0, 0);
            btn.TextOffset = new Point(5, 0); // Adds a clean gap between centered icon and text

            btn.BorderRadius = 8;
            btn.BorderThickness = 1;
            btn.BorderColor = borderColor;

            btn.HoverState.FillColor = buttonHover;
            btn.HoverState.BorderColor = accentColor;
            btn.HoverState.ForeColor = accentColor;
            btn.HoverState.Image = icon;
        }

        private void CreateMenuIcons()
        {
            iconUserInfo = DrawIcon(16, 16, g =>
            {
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawRectangle(pen, 1, 3, 14, 10);
                    g.DrawEllipse(pen, 4, 5, 4, 4);
                    g.DrawArc(pen, 3, 9, 6, 4, 0, 180);
                    g.DrawLine(pen, 10, 6, 13, 6);
                    g.DrawLine(pen, 10, 9, 12, 9);
                }
            });

            iconPassword = DrawIcon(16, 16, g =>
            {
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawRectangle(pen, 3, 7, 10, 7);
                    g.DrawArc(pen, 5, 2, 6, 6, 180, 180);
                    g.FillEllipse(new SolidBrush(accentColor), 7, 10, 2, 2);
                    g.DrawLine(pen, 8, 11, 8, 13);
                }
            });
        }

        private void CreateNavIcons()
        {
            iconApplications = DrawIcon(20, 20, g =>
            {
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawRectangle(pen, 2, 6, 16, 11);
                    g.DrawLine(pen, 2, 6, 5, 2);
                    g.DrawLine(pen, 5, 2, 10, 2);
                    g.DrawLine(pen, 10, 2, 10, 6);
                }
            });

            iconPeople = DrawIcon(20, 20, g =>
            {
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawEllipse(pen, 5, 3, 5, 5);
                    g.DrawArc(pen, 3, 9, 9, 6, 0, 180);
                    g.DrawEllipse(pen, 11, 5, 4, 4);
                    g.DrawArc(pen, 10, 10, 6, 5, 0, 180);
                }
            });

            iconDrivers = DrawIcon(20, 20, g =>
            {
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawRectangle(pen, 1, 8, 18, 7);
                    g.DrawLine(pen, 5, 8, 7, 4);
                    g.DrawLine(pen, 7, 4, 13, 4);
                    g.DrawLine(pen, 13, 4, 15, 8);
                    g.DrawEllipse(pen, 3, 13, 4, 4);
                    g.DrawEllipse(pen, 13, 13, 4, 4);
                }
            });

            iconUsers = DrawIcon(20, 20, g =>
            {
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawEllipse(pen, 6, 2, 8, 8);
                    g.DrawArc(pen, 3, 10, 14, 9, 0, 180);
                }
            });

            iconAccount = DrawIcon(20, 20, g =>
            {
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawEllipse(pen, 4, 4, 12, 12);
                    g.FillEllipse(new SolidBrush(accentColor), 8, 8, 4, 4);
                    for (int i = 0; i < 8; i++)
                    {
                        double angle = i * Math.PI / 4;
                        int x1 = (int)(10 + 5 * Math.Cos(angle));
                        int y1 = (int)(10 + 5 * Math.Sin(angle));
                        int x2 = (int)(10 + 7 * Math.Cos(angle));
                        int y2 = (int)(10 + 7 * Math.Sin(angle));
                        g.DrawLine(pen, x1, y1, x2, y2);
                    }
                }
            });
        }

        private void CreateApplicationsMenuIcons()
        {
            iconDrivingServices = DrawIcon(16, 16, g =>
            {
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawEllipse(pen, 2, 2, 12, 12);
                    g.DrawLine(pen, 8, 2, 8, 14);
                    g.DrawLine(pen, 2, 8, 14, 8);
                    g.DrawEllipse(pen, 6, 6, 4, 4);
                }
            });

            iconManageApps = DrawIcon(16, 16, g =>
            {
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawRectangle(pen, 3, 4, 10, 11);
                    g.DrawLine(pen, 6, 4, 6, 2);
                    g.DrawLine(pen, 10, 4, 10, 2);
                    g.DrawLine(pen, 6, 2, 10, 2);
                    g.DrawLine(pen, 5, 8, 11, 8);
                    g.DrawLine(pen, 5, 11, 11, 11);
                }
            });

            iconDetainLicenses = DrawIcon(16, 16, g =>
            {
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawRectangle(pen, 5, 3, 6, 8);
                    g.DrawLine(pen, 5, 5, 3, 5);
                    g.DrawLine(pen, 5, 7, 3, 7);
                    g.DrawLine(pen, 5, 9, 3, 9);
                    g.DrawLine(pen, 8, 11, 8, 14);
                }
            });

            iconAppTypes = DrawIcon(16, 16, g =>
            {
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawRectangle(pen, 2, 2, 12, 12);
                    g.DrawLine(pen, 5, 5, 11, 5);
                    g.DrawLine(pen, 5, 8, 11, 8);
                    g.DrawLine(pen, 5, 11, 9, 11);
                    g.DrawRectangle(pen, 12, 2, 2, 3);
                }
            });

            iconTestTypes = DrawIcon(16, 16, g =>
            {
                using (var pen = new Pen(accentColor, 1.5f))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.DrawRectangle(pen, 2, 2, 12, 12);
                    g.DrawLine(pen, 5, 8, 7, 10);
                    g.DrawLine(pen, 7, 10, 11, 5);
                    g.DrawLine(pen, 5, 5, 9, 5);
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

        private void SetupContextMenu()
        {
            cmsAccountMenu.Renderer = new DarkMenuRenderer();
            cmsAccountMenu.BackColor = Color.FromArgb(40, 50, 70);
            cmsAccountMenu.ForeColor = Color.White;
            cmsAccountMenu.ShowImageMargin = true;
            cmsAccountMenu.ImageScalingSize = new Size(16, 16);

            miCurrentUserInfo.Image = iconUserInfo;
            miChangePassword.Image = iconPassword;

            foreach (ToolStripItem item in cmsAccountMenu.Items)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    menuItem.BackColor = Color.FromArgb(40, 50, 70);
                    menuItem.ForeColor = Color.White;
                    menuItem.Font = new Font("Segoe UI", 9F);
                    menuItem.Padding = new Padding(8, 6, 8, 6);
                }
            }
        }

        private void SetupApplicationsMenu()
        {
            cmsApplicationsMenu.Renderer = new DarkMenuRenderer();
            cmsApplicationsMenu.BackColor = Color.FromArgb(40, 50, 70);
            cmsApplicationsMenu.ForeColor = Color.White;
            cmsApplicationsMenu.ShowImageMargin = true;
            cmsApplicationsMenu.ImageScalingSize = new Size(16, 16);

            miDrivingLicensesServices.Image = iconDrivingServices;
            miManageApplications.Image = iconManageApps;
            miDetainLicenses.Image = iconDetainLicenses;
            miManageApplicationTypes.Image = iconAppTypes;
            miManageTestTypes.Image = iconTestTypes;

            foreach (ToolStripItem item in cmsApplicationsMenu.Items)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    menuItem.BackColor = Color.FromArgb(40, 50, 70);
                    menuItem.ForeColor = Color.White;
                    menuItem.Font = new Font("Segoe UI", 9F);
                    menuItem.Padding = new Padding(8, 6, 8, 6);
                }
            }
        }

        private class DarkMenuRenderer : ToolStripProfessionalRenderer
        {
            private readonly Color menuBack = Color.FromArgb(40, 50, 70);
            private readonly Color menuHover = Color.FromArgb(51, 65, 85);
            private readonly Color menuBorder = Color.FromArgb(60, 70, 90);
            private readonly Color accent = Color.FromArgb(100, 255, 218);

            public DarkMenuRenderer() : base(new DarkMenuColorTable()) { }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                if (e.Item.Selected || e.Item.Pressed)
                {
                    Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);
                    using (SolidBrush brush = new SolidBrush(menuHover))
                        e.Graphics.FillRectangle(brush, rect);
                    using (SolidBrush accentBrush = new SolidBrush(accent))
                        e.Graphics.FillRectangle(accentBrush, 0, 0, 3, rect.Height);
                }
                else
                {
                    base.OnRenderMenuItemBackground(e);
                }
            }

            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);
                using (Pen pen = new Pen(Color.FromArgb(60, 70, 90)))
                {
                    int y = rect.Height / 2;
                    e.Graphics.DrawLine(pen, 28, y, rect.Width - 5, y);
                }
            }

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                using (SolidBrush brush = new SolidBrush(menuBack))
                    e.Graphics.FillRectangle(brush, e.AffectedBounds);
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                using (Pen pen = new Pen(menuBorder))
                    e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            }

            protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
            {
                if (e.Image != null)
                {
                    if (e.Item.Selected)
                    {
                        using (SolidBrush bg = new SolidBrush(Color.FromArgb(30, 40, 60)))
                            e.Graphics.FillRectangle(bg, 2, 2, 22, e.Item.Height - 4);
                    }
                    e.Graphics.DrawImage(e.Image, e.ImageRectangle);
                }
            }

            protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
            {
                e.ArrowColor = Color.White;
                base.OnRenderArrow(e);
            }
        }

        private class DarkMenuColorTable : ProfessionalColorTable
        {
            public override Color MenuBorder => Color.FromArgb(60, 70, 90);
            public override Color MenuItemBorder => Color.Transparent;
            public override Color MenuItemSelected => Color.FromArgb(51, 65, 85);
            public override Color MenuItemSelectedGradientBegin => Color.FromArgb(51, 65, 85);
            public override Color MenuItemSelectedGradientEnd => Color.FromArgb(51, 65, 85);
            public override Color MenuItemPressedGradientBegin => Color.FromArgb(51, 65, 85);
            public override Color MenuItemPressedGradientEnd => Color.FromArgb(51, 65, 85);
            public override Color ToolStripDropDownBackground => Color.FromArgb(40, 50, 70);
            public override Color ImageMarginGradientBegin => Color.FromArgb(35, 45, 65);
            public override Color ImageMarginGradientMiddle => Color.FromArgb(35, 45, 65);
            public override Color ImageMarginGradientEnd => Color.FromArgb(35, 45, 65);
            public override Color SeparatorDark => Color.FromArgb(60, 70, 90);
            public override Color SeparatorLight => Color.FromArgb(60, 70, 90);
        }

        private void btnApplications_Click(object sender, EventArgs e)
        {
            cmsApplicationsMenu.Show(btnApplications, new Point(0, btnApplications.Height));
        }

        private void btnPeople_Click(object sender, EventArgs e)
        {
            frmManagePeople managePeopleForm = new frmManagePeople();
            managePeopleForm.ShowDialog();
        }

        private void btnDrivers_Click(object sender, EventArgs e) { }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            frmManageUsers usersForm = new frmManageUsers();
            usersForm.ShowDialog();
        }

        private void btnAccount_Click(object sender, EventArgs e)
        {
            cmsAccountMenu.Show(btnAccount, new Point(0, btnAccount.Height));
        }

        private void miDrivingLicensesServices_Click(object sender, EventArgs e)
        {
            ShowDrivingLicenseServices();
        }

        private void ShowDrivingLicenseServices()
        {
            if (drivingServicesForm != null && !drivingServicesForm.IsDisposed)
            {
                drivingServicesForm.Close();
                drivingServicesForm = null;
                return;
            }

            drivingServicesForm = new frmDrivingLicenseServices { Owner = this };
            Point screenPos = btnApplications.PointToScreen(new Point(0, btnApplications.Height));
            drivingServicesForm.Location = screenPos;
            drivingServicesForm.Show(this);
        }

        private void miManageApplications_Click(object sender, EventArgs e)
        {
            frmManageApplicationsSubmenu submenu = new frmManageApplicationsSubmenu();
            Point location = btnApplications.PointToScreen(new Point(0, btnApplications.Height));
            submenu.Location = location;
            submenu.ShowDialog();
        }

        private void miDetainLicenses_Click(object sender, EventArgs e)
        {
            frmDetainLicensesSubmenu submenu = new frmDetainLicensesSubmenu();
            Point location = btnApplications.PointToScreen(new Point(0, btnApplications.Height));
            submenu.Location = location;
            submenu.ShowDialog();
        }

        private void miManageApplicationTypes_Click(object sender, EventArgs e)
        {
            frmManageApplicationTypes appTypesForm = new frmManageApplicationTypes();
            appTypesForm.ShowDialog();
        }

        private void miManageTestTypes_Click(object sender, EventArgs e)
        {
            frmManageTestTypes testTypesForm = new frmManageTestTypes();
            testTypesForm.ShowDialog();
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to sign out?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Hide();
                frmLogin loginForm = new frmLogin();
                loginForm.Show();
            }
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void miCurrentUserInfo_Click(object sender, EventArgs e)
        {
            frmUserInfo userInfoForm = new frmUserInfo();
            userInfoForm.ShowDialog();
        }

        private void miChangePassword_Click(object sender, EventArgs e)
        {
            frmChangePassword changePasswordForm = new frmChangePassword();
            changePasswordForm.ShowDialog();
        }

        private bool isDragging = false;
        private Point dragCursorPoint, dragFormPoint;

        private void panelTop_MouseDown(object sender, MouseEventArgs e)
        {
            isDragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private void panelTop_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(dif));
            }
        }

        private void panelTop_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            iconUserInfo?.Dispose();
            iconPassword?.Dispose();
            iconApplications?.Dispose();
            iconPeople?.Dispose();
            iconDrivers?.Dispose();
            iconUsers?.Dispose();
            iconAccount?.Dispose();
            iconDrivingServices?.Dispose();
            iconManageApps?.Dispose();
            iconDetainLicenses?.Dispose();
            iconAppTypes?.Dispose();
            iconTestTypes?.Dispose();
        }
    }
}