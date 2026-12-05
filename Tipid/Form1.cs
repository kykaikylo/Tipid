using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Tipid
{
    public partial class Form1 : Form
    {
        private RoundedInputBox txtUsername = null!;
        private RoundedInputBox txtPassword = null!;

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
            BuildLoginUi();
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (ClientRectangle.Width <= 0 || ClientRectangle.Height <= 0) return;
            using var brush = new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(205, 232, 213),
                Color.FromArgb(248, 207, 150),
                20f
            );
            e.Graphics.FillRectangle(brush, ClientRectangle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Paint TIPID logo directly on Form1 (no gray background panel)
            using var circleBrush = new SolidBrush(Color.FromArgb(24, 24, 27));
            e.Graphics.FillEllipse(circleBrush, 48, 34, 38, 38);

            using var barBrush = new SolidBrush(Color.FromArgb(250, 204, 21));
            e.Graphics.FillRectangle(barBrush, 48 + 9, 34 + 22, 4, 9);
            e.Graphics.FillRectangle(barBrush, 48 + 16, 34 + 17, 4, 14);
            e.Graphics.FillRectangle(barBrush, 48 + 23, 34 + 11, 4, 20);
        }

        private void BuildLoginUi()
        {
            Controls.Clear();

            var lblBrand = new Label
            {
                Text = "TIPID",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(96, 38)
            };

            var lblWelcome = new Label
            {
                Text = "Welcome to Tipid!",
                Font = new Font("Segoe UI", 28F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(64, 210)
            };

            var lblTagline = new Label
            {
                Text = "Your personal financial management companion! Track your expenses, manage your budget, monitor your savings, and make smarter financial decisions—all in one place.",
                Font = new Font("Segoe UI", 12.5F),
                ForeColor = Color.FromArgb(31, 41, 55),
                BackColor = Color.Transparent,
                Size = new Size(460, 110),
                Location = new Point(66, 275)
            };

            var lblPeso = new Label
            {
                Text = "Let's make every peso count!",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(66, 405)
            };

            var cardLogin = new RoundedPanel
            {
                Size = new Size(430, 560),
                Location = new Point(615, 60),
                BackColor = Color.White,
                BorderRadius = 22,
                BorderColor = Color.FromArgb(229, 231, 235),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            var lblTitle = new Label
            {
                Text = "Log In",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(370, 44),
                Location = new Point(30, 28)
            };

            var lblUserLabel = new Label
            {
                Text = "Username or Gmail",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(75, 85, 99),
                AutoSize = true,
                Location = new Point(42, 92)
            };

            txtUsername = new RoundedInputBox
            {
                Location = new Point(42, 116),
                Size = new Size(346, 42),
                Placeholder = "juan@tipid.ph"
            };

            var lblPassLabel = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(75, 85, 99),
                AutoSize = true,
                Location = new Point(42, 176)
            };

            txtPassword = new RoundedInputBox
            {
                Location = new Point(42, 200),
                Size = new Size(346, 42),
                Placeholder = "Enter password",
                IsPassword = true
            };

            var lnkForgot = new LinkLabel
            {
                Text = "Forgot password?",
                Font = new Font("Segoe UI", 9.5F),
                LinkColor = Color.FromArgb(14, 165, 233),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(346, 22),
                Location = new Point(42, 254)
            };
            lnkForgot.LinkClicked += lnkForgot_LinkClicked;

            var btnLogin = new RoundedButton
            {
                Text = "Log In",
                Size = new Size(210, 44),
                Location = new Point(110, 294),
                BorderRadius = 22
            };
            btnLogin.Click += btnLogin_Click;

            var lblOrContinue = new Label
            {
                Text = "────────   or continue   ────────",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(107, 114, 128),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(346, 24),
                Location = new Point(42, 356)
            };

            var btnFacebook = new RoundedButton
            {
                Text = "f",
                Size = new Size(48, 48),
                Location = new Point(118, 394),
                BorderRadius = 24,
                BackColor = Color.FromArgb(24, 119, 242),
                Font = new Font("Segoe UI", 16F, FontStyle.Bold)
            };
            btnFacebook.Click += SocialQuickLogin_Click;

            var btnGoogle = new RoundedButton
            {
                Text = "G",
                Size = new Size(48, 48),
                Location = new Point(191, 394),
                BorderRadius = 24,
                BackColor = Color.FromArgb(243, 244, 246),
                ForeColor = Color.FromArgb(17, 24, 39),
                BorderSize = 1,
                BorderColor = Color.FromArgb(209, 213, 219),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold)
            };
            btnGoogle.Click += SocialQuickLogin_Click;

            var btnApple = new RoundedButton
            {
                Text = "",
                Size = new Size(48, 48),
                Location = new Point(264, 394),
                BorderRadius = 24,
                BackColor = Color.FromArgb(17, 24, 39),
                Font = new Font("Segoe UI", 15F, FontStyle.Bold)
            };
            btnApple.Click += SocialQuickLogin_Click;

            var lblNoAccount = new Label
            {
                Text = "Don't have an account?",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(75, 85, 99),
                AutoSize = true,
                Location = new Point(112, 468)
            };

            var lnkSignUp = new LinkLabel
            {
                Text = "Sign up",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                LinkColor = Color.FromArgb(14, 165, 233),
                AutoSize = true,
                Location = new Point(256, 468)
            };
            lnkSignUp.LinkClicked += lnkSignUp_LinkClicked;

            var lblTerms = new Label
            {
                Text = "By continuing, you agree to Tipid's Terms of Use and Privacy Policy",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(107, 114, 128),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(360, 34),
                Location = new Point(35, 508)
            };

            cardLogin.Controls.AddRange(new Control[]
            {
                lblTitle, lblUserLabel, txtUsername, lblPassLabel, txtPassword,
                lnkForgot, btnLogin, lblOrContinue, btnFacebook, btnGoogle, btnApple,
                lblNoAccount, lnkSignUp, lblTerms
            });

            Controls.AddRange(new Control[]
            {
                lblBrand, lblWelcome, lblTagline, lblPeso, cardLogin
            });
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string identifier = txtUsername.TextValue.Trim();
            string password = txtPassword.TextValue;

            if (string.IsNullOrEmpty(identifier) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your username/Gmail and password.", "Tipid", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = DataStore.Authenticate(identifier, password);
            if (user == null)
            {
                MessageBox.Show(
                    "Invalid credentials. Try demo account:\njuan@tipid.ph / tipid1234",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            OpenMainApp();
        }

        private void lnkSignUp_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            Hide();
            using var signUp = new SignUpForm();
            var result = signUp.ShowDialog(this);
            if (result == DialogResult.OK && DataStore.CurrentUser != null)
            {
                OpenMainApp();
            }
            else
            {
                Show();
            }
        }

        private void lnkForgot_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(
                "Demo Account Credentials:\nEmail: juan@tipid.ph\nPassword: tipid1234",
                "Tipid Account Recovery",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void SocialQuickLogin_Click(object? sender, EventArgs e)
        {
            DataStore.CurrentUser = DataStore.Db.Users[0];
            OpenMainApp();
        }

        private void OpenMainApp()
        {
            Hide();
            var app = new MainAppForm();
            app.FormClosed += (s, args) =>
            {
                txtPassword.TextValue = string.Empty;
                Show();
            };
            app.Show();
        }
    }
}