using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Tipid
{
    public class SignUpForm : Form
    {
        private RoundedPanel cardSignUp = null!;
        private RoundedInputBox txtName = null!;
        private RoundedInputBox txtEmail = null!;
        private RoundedInputBox txtMonth = null!;
        private RoundedInputBox txtDay = null!;
        private RoundedInputBox txtYear = null!;
        private RoundedInputBox txtPassword = null!;

        public SignUpForm()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using var brush = new LinearGradientBrush(
                ClientRectangle,
                Color.FromArgb(205, 232, 213),
                Color.FromArgb(248, 207, 150),
                20f
            );
            e.Graphics.FillRectangle(brush, ClientRectangle);
        }

        private void InitializeComponent()
        {
            ClientSize = new Size(1120, 680);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tipid — Create an Account";

            var lblBrand = new Label
            {
                Text = "TIPID",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(48, 36)
            };

            cardSignUp = new RoundedPanel
            {
                Size = new Size(440, 580),
                Location = new Point((ClientSize.Width - 440) / 2, 50),
                BackColor = Color.White,
                BorderRadius = 22
            };

            var lblTitle = new Label
            {
                Text = "Create an Account",
                Font = new Font("Segoe UI", 21F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(380, 42),
                Location = new Point(30, 26)
            };

            var lblName = new Label { Text = "Name", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(75, 85, 99), AutoSize = true, Location = new Point(45, 82) };
            txtName = new RoundedInputBox { Location = new Point(45, 104), Size = new Size(350, 40), Placeholder = "Juan Dela Cruz" };

            var lblEmail = new Label { Text = "Gmail", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(75, 85, 99), AutoSize = true, Location = new Point(45, 154) };
            txtEmail = new RoundedInputBox { Location = new Point(45, 176), Size = new Size(350, 40), Placeholder = "example@gmail.com" };

            var lblBirth = new Label { Text = "Birthdate", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(75, 85, 99), AutoSize = true, Location = new Point(45, 226) };
            txtMonth = new RoundedInputBox { Location = new Point(45, 248), Size = new Size(106, 40), Placeholder = "mm" };
            txtDay = new RoundedInputBox { Location = new Point(167, 248), Size = new Size(106, 40), Placeholder = "dd" };
            txtYear = new RoundedInputBox { Location = new Point(289, 248), Size = new Size(106, 40), Placeholder = "yyyy" };

            var lblPass = new Label { Text = "Password", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = Color.FromArgb(75, 85, 99), AutoSize = true, Location = new Point(45, 298) };
            txtPassword = new RoundedInputBox { Location = new Point(45, 320), Size = new Size(350, 40), Placeholder = "at least 8 characters", IsPassword = true };

            var btnCreate = new RoundedButton
            {
                Text = "Sign In",
                Size = new Size(210, 44),
                Location = new Point(115, 382),
                BorderRadius = 22
            };
            btnCreate.Click += (s, e) =>
            {
                string dob = $"{txtMonth.TextValue.Trim()}/{txtDay.TextValue.Trim()}/{txtYear.TextValue.Trim()}";
                if (!DataStore.RegisterUser(txtName.TextValue, txtEmail.TextValue, dob, txtPassword.TextValue, out string error))
                {
                    MessageBox.Show(error, "Sign Up", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            };

            var lblHave = new Label { Text = "Have an Account?", Font = new Font("Segoe UI", 9.5F), ForeColor = Color.FromArgb(75, 85, 99), AutoSize = true, Location = new Point(135, 456) };
            var lnkLogin = new LinkLabel { Text = "Log In", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), LinkColor = Color.FromArgb(14, 165, 233), AutoSize = true, Location = new Point(246, 456) };
            lnkLogin.LinkClicked += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            var lblTerms = new Label
            {
                Text = "By continuing, you agree to Tipid's Terms of Use and Privacy Policy",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(107, 114, 128),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(360, 34),
                Location = new Point(40, 505)
            };

            cardSignUp.Controls.AddRange(new Control[]
            {
                lblTitle, lblName, txtName, lblEmail, txtEmail,
                lblBirth, txtMonth, txtDay, txtYear, lblPass, txtPassword,
                btnCreate, lblHave, lnkLogin, lblTerms
            });

            Controls.AddRange(new Control[] { lblBrand, cardSignUp });
        }
    }
}