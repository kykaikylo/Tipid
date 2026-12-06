namespace Tipid
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            pictureboxlogo = new PictureBox();
            panelwhite = new Panel();
            lblforgot = new LinkLabel();
            lblline1 = new Label();
            lblcontinuewith = new Label();
            btnlogin = new Button();
            txtpassword = new TextBox();
            lblpassword = new Label();
            txtusername = new TextBox();
            lblusername = new Label();
            lbllogin = new Label();
            lblwelcome = new Label();
            lbldescription = new Label();
            lblletsmake = new Label();
            label1 = new Label();
            lblline2 = new Label();
            lbldonthaveacc = new Label();
            linklblsignup = new LinkLabel();
            ((System.ComponentModel.ISupportInitialize)pictureboxlogo).BeginInit();
            panelwhite.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // pictureboxlogo
            // 
            button1.Location = new Point(246, 273);
            button1.Name = "button1";
            button1.Size = new Size(231, 29);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            pictureboxlogo.Location = new Point(12, 12);
            pictureboxlogo.Name = "pictureboxlogo";
            pictureboxlogo.Size = new Size(70, 54);
            pictureboxlogo.TabIndex = 1;
            pictureboxlogo.TabStop = false;
            pictureboxlogo.Click += pictureboxlogo_Click;
            // 
            // panelwhite
            // 
            panelwhite.BackColor = SystemColors.ControlLightLight;
            panelwhite.Controls.Add(linklblsignup);
            panelwhite.Controls.Add(lbldonthaveacc);
            panelwhite.Controls.Add(lblline2);
            panelwhite.Controls.Add(lblforgot);
            panelwhite.Controls.Add(lblline1);
            panelwhite.Controls.Add(lblcontinuewith);
            panelwhite.Controls.Add(btnlogin);
            panelwhite.Controls.Add(txtpassword);
            panelwhite.Controls.Add(lblpassword);
            panelwhite.Controls.Add(txtusername);
            panelwhite.Controls.Add(lblusername);
            panelwhite.Controls.Add(lbllogin);
            panelwhite.Location = new Point(585, 58);
            panelwhite.Name = "panelwhite";
            panelwhite.Size = new Size(403, 556);
            panelwhite.TabIndex = 2;
            panelwhite.Paint += panelwhite_Paint;
            // 
            // lblforgot
            // 
            lblforgot.AutoSize = true;
            lblforgot.Font = new Font("Segoe UI", 7.8F, FontStyle.Italic, GraphicsUnit.Point);
            lblforgot.LinkColor = Color.DeepSkyBlue;
            lblforgot.Location = new Point(155, 237);
            lblforgot.Name = "lblforgot";
            lblforgot.Size = new Size(106, 17);
            lblforgot.TabIndex = 9;
            lblforgot.TabStop = true;
            lblforgot.Text = "Forgot password?";
            lblforgot.LinkClicked += lblforgot_LinkClicked;
            // 
            // lblline1
            // 
            lblline1.AutoSize = true;
            lblline1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblline1.Location = new Point(35, 305);
            lblline1.Name = "lblline1";
            lblline1.Size = new Size(129, 20);
            lblline1.TabIndex = 8;
            lblline1.Text = "____________________";
            lblline1.Click += lblline1_Click;
            // 
            // lblcontinuewith
            // 
            lblcontinuewith.AutoSize = true;
            lblcontinuewith.Font = new Font("Segoe UI Semibold", 6F, FontStyle.Bold, GraphicsUnit.Point);
            lblcontinuewith.ForeColor = SystemColors.ControlDark;
            lblcontinuewith.Location = new Point(162, 315);
            lblcontinuewith.Name = "lblcontinuewith";
            lblcontinuewith.Size = new Size(83, 12);
            lblcontinuewith.TabIndex = 7;
            lblcontinuewith.Text = "or continue with";
            lblcontinuewith.Click += lblcontinuewith_Click;
            // 
            // btnlogin
            // 
            btnlogin.BackColor = SystemColors.ActiveCaptionText;
            btnlogin.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnlogin.ForeColor = SystemColors.ControlLightLight;
            btnlogin.Location = new Point(125, 264);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(172, 38);
            btnlogin.TabIndex = 6;
            btnlogin.Text = "Log In";
            btnlogin.UseVisualStyleBackColor = false;
            btnlogin.Click += btnlogin_Click;
            // 
            // txtpassword
            // 
            txtpassword.BackColor = SystemColors.ButtonFace;
            txtpassword.BorderStyle = BorderStyle.FixedSingle;
            txtpassword.Location = new Point(35, 195);
            txtpassword.Name = "txtpassword";
            txtpassword.Size = new Size(336, 27);
            txtpassword.TabIndex = 4;
            txtpassword.TextChanged += txtpassword_TextChanged;
            // 
            // lblpassword
            // 
            lblpassword.AutoSize = true;
            lblpassword.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblpassword.ForeColor = SystemColors.GrayText;
            lblpassword.Location = new Point(34, 174);
            lblpassword.Name = "lblpassword";
            lblpassword.Size = new Size(73, 20);
            lblpassword.TabIndex = 3;
            lblpassword.Text = "Password";
            // 
            // txtusername
            // 
            txtusername.BackColor = SystemColors.ButtonFace;
            txtusername.BorderStyle = BorderStyle.FixedSingle;
            txtusername.Location = new Point(34, 125);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(336, 27);
            txtusername.TabIndex = 2;
            txtusername.TextChanged += txtusername_TextChanged;
            // 
            // lblusername
            // 
            lblusername.AutoSize = true;
            lblusername.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblusername.ForeColor = SystemColors.GrayText;
            lblusername.Location = new Point(34, 103);
            lblusername.Name = "lblusername";
            lblusername.Size = new Size(140, 20);
            lblusername.TabIndex = 1;
            lblusername.Text = "Username or Gmail";
            lblusername.Click += lblusername_Click;
            // 
            // lbllogin
            // 
            lbllogin.AutoSize = true;
            lbllogin.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            lbllogin.Location = new Point(159, 30);
            lbllogin.Name = "lbllogin";
            lbllogin.Size = new Size(99, 38);
            lbllogin.TabIndex = 0;
            lbllogin.Text = "Log In";
            lbllogin.Click += lbllogin_Click;
            // 
            // lblwelcome
            // 
            lblwelcome.AutoSize = true;
            lblwelcome.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point);
            lblwelcome.Location = new Point(27, 172);
            lblwelcome.Name = "lblwelcome";
            lblwelcome.Size = new Size(312, 46);
            lblwelcome.TabIndex = 3;
            lblwelcome.Text = "Welcome to Tipid!";
            lblwelcome.Click += lblwelcome_Click;
            // 
            // lbldescription
            // 
            lbldescription.AutoSize = true;
            lbldescription.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            lbldescription.Location = new Point(-362, 659);
            lbldescription.Name = "lbldescription";
            lbldescription.Size = new Size(1306, 23);
            lbldescription.TabIndex = 4;
            lbldescription.Text = "Your personal financial management companion! Track your expenses, manage your budget, monitor your savings, and make smarter financial decisions—all in one place.";
            lbldescription.Click += lbldescription_Click;
            // 
            // lblletsmake
            // 
            lblletsmake.AutoSize = true;
            lblletsmake.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point);
            lblletsmake.Location = new Point(37, 305);
            lblletsmake.Name = "lblletsmake";
            lblletsmake.Size = new Size(242, 23);
            lblletsmake.TabIndex = 5;
            lblletsmake.Text = "Let's make every peso count!";
            lblletsmake.Click += lblletsmake_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 6;
            label1.Text = "label1";
            // 
            // lblline2
            // 
            lblline2.AutoSize = true;
            lblline2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblline2.Location = new Point(242, 305);
            lblline2.Name = "lblline2";
            lblline2.Size = new Size(129, 20);
            lblline2.TabIndex = 10;
            lblline2.Text = "____________________";
            lblline2.Click += lblline2_Click;
            // 
            // lbldonthaveacc
            // 
            lbldonthaveacc.AutoSize = true;
            lbldonthaveacc.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold, GraphicsUnit.Point);
            lbldonthaveacc.ForeColor = SystemColors.ControlDark;
            lbldonthaveacc.Location = new Point(112, 430);
            lbldonthaveacc.Name = "lbldonthaveacc";
            lbldonthaveacc.Size = new Size(150, 17);
            lbldonthaveacc.TabIndex = 11;
            lbldonthaveacc.Text = "Don't have an account?";
            lbldonthaveacc.Click += lbldonthaveacc_Click;
            // 
            // linklblsignup
            // 
            linklblsignup.AutoSize = true;
            linklblsignup.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point);
            linklblsignup.LinkColor = Color.DeepSkyBlue;
            linklblsignup.Location = new Point(261, 430);
            linklblsignup.Name = "linklblsignup";
            linklblsignup.Size = new Size(52, 17);
            linklblsignup.TabIndex = 12;
            linklblsignup.TabStop = true;
            linklblsignup.Text = "Sign up";
            linklblsignup.LinkClicked += linklblsignup_LinkClicked;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            BackColor = Color.PeachPuff;
            ClientSize = new Size(1038, 691);
            Controls.Add(label1);
            Controls.Add(lblletsmake);
            Controls.Add(lbldescription);
            Controls.Add(lblwelcome);
            Controls.Add(panelwhite);
            Controls.Add(pictureboxlogo);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureboxlogo).EndInit();
            panelwhite.ResumeLayout(false);
            panelwhite.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private PictureBox pictureboxlogo;
        private Panel panelwhite;
        private Label lblwelcome;
        private Label lbldescription;
        private Label lblletsmake;
        private Label lbllogin;
        private Label lblusername;
        private TextBox txtusername;
        private TextBox txtpassword;
        private Label lblpassword;
        private Button btnlogin;
        private Label lblline1;
        private Label lblcontinuewith;
        private Label label1;
        private LinkLabel lblforgot;
        private Label lblline2;
        private Label lbldonthaveacc;
        private LinkLabel linklblsignup;
    }
}