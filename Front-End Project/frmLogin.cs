using Back_End_Project;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Front_End_Project
{
    public partial class frmLogin : Form
    {
        private readonly Color darkBg = Color.FromArgb(15, 23, 42);
        private readonly Color leftPanelColor = Color.FromArgb(30, 41, 59);
        private readonly Color accentColor = Color.FromArgb(100, 255, 218);
        private readonly string rememberMePath = @"D:\C#\DVLD Project\Front-End Project\RememberMe.txt";

        public frmLogin()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = darkBg;

            CustomizeUI();
            LoadLogo();
            LoadRememberMe();
        }

        private void CustomizeUI()
        {
            panelLeft.FillColor = leftPanelColor;
            panelRight.FillColor = darkBg;

            lblDVLDTitle.ForeColor = accentColor;
            lblDVLDTitle.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblSubTitle.ForeColor = Color.Gray;
            lblSubTitle.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            lblWelcome.ForeColor = accentColor;
            lblWelcome.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            lblSubWelcome.ForeColor = Color.Gray;
            lblSubWelcome.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            txtUsername.FillColor = Color.FromArgb(20, 30, 50);
            txtUsername.ForeColor = Color.White;
            txtUsername.BorderColor = Color.FromArgb(51, 65, 85);
            txtUsername.FocusedState.BorderColor = accentColor;
            txtUsername.PlaceholderText = "Username";
            txtUsername.Font = new Font("Segoe UI", 10F);

            txtPassword.FillColor = Color.FromArgb(20, 30, 50);
            txtPassword.ForeColor = Color.White;
            txtPassword.BorderColor = Color.FromArgb(51, 65, 85);
            txtPassword.FocusedState.BorderColor = accentColor;
            txtPassword.PlaceholderText = "Password";
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.PasswordChar = '●';

            chkRememberMe.ForeColor = Color.Gray;
            chkRememberMe.Font = new Font("Segoe UI", 9F);

            btnLogin.FillColor = accentColor;
            btnLogin.ForeColor = darkBg;
            btnLogin.Text = "LOGIN";
            btnLogin.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnLogin.BorderRadius = 8;
            btnLogin.HoverState.FillColor = Color.FromArgb(80, 230, 200);

            lblVersion.ForeColor = Color.Gray;
            lblVersion.Font = new Font("Segoe UI", 8F);

            // ========== CLOSE BUTTON (X) ==========
            btnClose.FillColor = Color.Red;
            btnClose.ForeColor = Color.White;
            btnClose.Text = "X";
            btnClose.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnClose.BorderRadius = 4;
            btnClose.Size = new Size(32, 28);
            btnClose.HoverState.FillColor = Color.DarkRed;
            btnClose.TextAlign = HorizontalAlignment.Center;

            // ========== MINIMIZE BUTTON (-) ==========
            btnMinimize.FillColor = Color.Transparent;
            btnMinimize.ForeColor = Color.White;
            btnMinimize.Text = "-";
            btnMinimize.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnMinimize.BorderRadius = 4;
            btnMinimize.Size = new Size(32, 28);
            btnMinimize.HoverState.FillColor = Color.FromArgb(51, 65, 85);
            btnMinimize.TextAlign = HorizontalAlignment.Center;
        }

        private void LoadLogo()
        {
            picLogo.Image = CreateDVLDLogo(150, 150);
        }

        private Bitmap CreateDVLDLogo(int width, int height)
        {
            Bitmap bmp = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                int centerX = width / 2;
                int centerY = height / 2;

                using (Pen pen = new Pen(accentColor, 3))
                    g.DrawEllipse(pen, 10, 10, width - 20, height - 20);

                using (Pen pen = new Pen(accentColor, 2))
                    g.DrawEllipse(pen, 25, 25, width - 50, height - 50);

                using (Pen pen = new Pen(accentColor, 2.5f))
                {
                    g.DrawEllipse(pen, centerX - 35, centerY - 35, 70, 70);
                    g.DrawEllipse(pen, centerX - 10, centerY - 10, 20, 20);
                    g.DrawLine(pen, centerX, centerY - 35, centerX, centerY - 10);
                    g.DrawLine(pen, centerX, centerY + 10, centerX, centerY + 35);
                    g.DrawLine(pen, centerX - 35, centerY, centerX - 10, centerY);
                    g.DrawLine(pen, centerX + 10, centerY, centerX + 35, centerY);
                }

                using (Pen pen = new Pen(accentColor, 1.5f))
                {
                    int carY = centerY + 50;
                    g.DrawArc(pen, centerX - 25, carY - 8, 50, 20, 0, 180);
                    g.DrawLine(pen, centerX - 25, carY, centerX - 25, carY + 8);
                    g.DrawLine(pen, centerX + 25, carY, centerX + 25, carY + 8);
                    g.DrawLine(pen, centerX - 25, carY + 8, centerX + 25, carY + 8);
                    g.DrawEllipse(pen, centerX - 20, carY + 5, 10, 10);
                    g.DrawEllipse(pen, centerX + 10, carY + 5, 10, 10);
                }
            }
            return bmp;
        }

        // ========== REMEMBER ME ==========
        private void LoadRememberMe()
        {
            try
            {
                if (File.Exists(rememberMePath))
                {
                    string[] lines = File.ReadAllLines(rememberMePath);
                    if (lines.Length >= 2)
                    {
                        txtUsername.Text = lines[0];
                        txtPassword.Text = lines[1];
                        chkRememberMe.Checked = true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading saved credentials: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveRememberMe()
        {
            try
            {
                string directory = Path.GetDirectoryName(rememberMePath);
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                File.WriteAllLines(rememberMePath, new string[] { txtUsername.Text, txtPassword.Text });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving credentials: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearRememberMe()
        {
            try
            {
                if (File.Exists(rememberMePath))
                    File.Delete(rememberMePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error clearing saved credentials: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========== EVENT HANDLERS ==========
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both Username and Password.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsUser user = new clsUser();

            if (user.ValidateLoginUser(username, password))
            {
                // Load all user info into the global singleton object
                if (!clsGlobalUser.Login(username))
                {
                    MessageBox.Show("Login succeeded but failed to load user data.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (chkRememberMe.Checked)
                    SaveRememberMe();
                else
                    ClearRememberMe();

                frmMain mainForm = new frmMain();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password, or account is inactive.",
                    "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => Application.Exit();

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        // Dragging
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

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void panelTop_MouseUp(object sender, MouseEventArgs e) { isDragging = false; }
    }
}