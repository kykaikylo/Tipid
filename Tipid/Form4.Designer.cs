namespace Tipid
{
    partial class Form4
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureboxlogo = new PictureBox();
            pictureboxbrandname = new PictureBox();
            lbldashboard = new Label();
            lblbudget = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureboxlogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureboxbrandname).BeginInit();
            SuspendLayout();
            // 
            // pictureboxlogo
            // 
            pictureboxlogo.Image = Properties.Resources.tipid_logo;
            pictureboxlogo.Location = new Point(14, -3);
            pictureboxlogo.Name = "pictureboxlogo";
            pictureboxlogo.Size = new Size(136, 119);
            pictureboxlogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureboxlogo.TabIndex = 1;
            pictureboxlogo.TabStop = false;
            // 
            // pictureboxbrandname
            // 
            pictureboxbrandname.Image = Properties.Resources.tipid;
            pictureboxbrandname.Location = new Point(143, 15);
            pictureboxbrandname.Name = "pictureboxbrandname";
            pictureboxbrandname.Size = new Size(125, 74);
            pictureboxbrandname.SizeMode = PictureBoxSizeMode.Zoom;
            pictureboxbrandname.TabIndex = 2;
            pictureboxbrandname.TabStop = false;
            // 
            // lbldashboard
            // 
            lbldashboard.AutoSize = true;
            lbldashboard.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbldashboard.Location = new Point(274, 33);
            lbldashboard.Name = "lbldashboard";
            lbldashboard.Size = new Size(85, 20);
            lbldashboard.TabIndex = 4;
            lbldashboard.Text = "Dashboard";
            // 
            // lblbudget
            // 
            lblbudget.AutoSize = true;
            lblbudget.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblbudget.Location = new Point(376, 33);
            lblbudget.Name = "lblbudget";
            lblbudget.Size = new Size(60, 20);
            lblbudget.TabIndex = 5;
            lblbudget.Text = "Budget";
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PeachPuff;
            ClientSize = new Size(1102, 651);
            Controls.Add(lblbudget);
            Controls.Add(lbldashboard);
            Controls.Add(pictureboxbrandname);
            Controls.Add(pictureboxlogo);
            Name = "Form4";
            Text = "Form4";
            Load += Form4_Load;
            ((System.ComponentModel.ISupportInitialize)pictureboxlogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureboxbrandname).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureboxlogo;
        private PictureBox pictureboxbrandname;
        private Label lbldashboard;
        private Label lblbudget;
    }
}