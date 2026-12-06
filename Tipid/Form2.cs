using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tipid
{
    public partial class Form2 : Form
    {
        private readonly AuthService _authService;

        public Form2()
        {
            InitializeComponent();

            string connStr = "Server=localhost;Port=3306;Database=tipid_db;Uid=root;Pwd=your_password;";
            _authService = new AuthService(connStr);
        }

        private void lblcreateaccount_Click(object sender, EventArgs e)
        {

        }

        private void panelwhite2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblname_Click(object sender, EventArgs e)
        {

        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblgmail_Click(object sender, EventArgs e)
        {

        }

        private void txtgmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblbirthdate_Click(object sender, EventArgs e)
        {

        }

        private void txtdate_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtyear_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblpassword_Click(object sender, EventArgs e)
        {

        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnsignin_Click(object sender, EventArgs e)
        {
            btnsignin.Enabled = false;
            try
            {
                var (success, message) = _authService.RegisterUser(
                    txtname.Text,
                    txtgmail.Text,
                    txtpassword.Text);

                MessageBox.Show(
                    message,
                    success ? "Tipid Sign Up" : "Registration Error",
                    MessageBoxButtons.OK,
                    success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

                if (success)
                {
                    txtname.Clear();
                    txtgmail.Clear();
                    txtpassword.Clear();
                    txtdate.Clear();
                    txtyear.Clear();

                    Form1 loginForm = new Form1();
                    loginForm.FormClosed += (s, args) => this.Close();
                    loginForm.Show();
                    this.Hide();
                }
            }
            finally
            {
                btnsignin.Enabled = true;
            }
        }

        private void lblcontinuewith_Click(object sender, EventArgs e)
        {

        }

        private void lblline1_Click(object sender, EventArgs e)
        {

        }

        private void lblline2_Click(object sender, EventArgs e)
        {

        }

        private void lblhaveanacc_Click(object sender, EventArgs e)
        {

        }

        private void linklbllogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.FormClosed += (s, args) => this.Close();
            loginForm.Show();
            this.Hide();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}