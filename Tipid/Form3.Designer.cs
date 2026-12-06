namespace Tipid
{
    partial class Form3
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
            panelwhite = new Panel();
            panelrecenttransactions = new Panel();
            lblseptemberprice = new Label();
            lblseptemberpaycheckdate = new Label();
            lblseptemberpaycheck = new Label();
            lblmaynilad2price = new Label();
            lblmaynilad2date = new Label();
            lblmayniladwater2 = new Label();
            lblmeralco2price = new Label();
            lblmeralco2date = new Label();
            lblmeralco2 = new Label();
            lblartworkprice = new Label();
            lblartworkdate = new Label();
            lblartworkclothing = new Label();
            lbloctoberprice = new Label();
            lbloctoberpaycheckdate = new Label();
            lbloctoberpaycheck = new Label();
            lblmayniladprice = new Label();
            lblmayniladdate = new Label();
            lblmayniladwater = new Label();
            label1 = new Label();
            lblmeralcodate = new Label();
            lblmeralco = new Label();
            lblstarbucksprice = new Label();
            lblstarbucksdate = new Label();
            lblstarbuckscafe = new Label();
            lblshowingalltransactions = new Label();
            lblrecenttransactions = new Label();
            panelspendingbreakdown = new Panel();
            lblexpensedistributed = new Label();
            lblspendingbreakdown = new Label();
            paneltotalexpense = new Panel();
            lblexpense = new Label();
            lbl6expense = new Label();
            lbltotalexpense = new Label();
            paneltotalincome = new Panel();
            lblincome = new Label();
            lbl2income = new Label();
            lbltotalincome = new Label();
            paneltotalbalance = new Panel();
            lblbalance = new Label();
            lblnetavailable = new Label();
            lbltotalbalance = new Label();
            lbldashboard = new Label();
            lblbudget = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureboxlogo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureboxbrandname).BeginInit();
            panelwhite.SuspendLayout();
            panelrecenttransactions.SuspendLayout();
            panelspendingbreakdown.SuspendLayout();
            paneltotalexpense.SuspendLayout();
            paneltotalincome.SuspendLayout();
            paneltotalbalance.SuspendLayout();
            SuspendLayout();
            // 
            // pictureboxlogo
            // 
            pictureboxlogo.Image = Properties.Resources.tipid_logo;
            pictureboxlogo.Location = new Point(12, -4);
            pictureboxlogo.Name = "pictureboxlogo";
            pictureboxlogo.Size = new Size(136, 119);
            pictureboxlogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureboxlogo.TabIndex = 0;
            pictureboxlogo.TabStop = false;
            pictureboxlogo.Click += pictureboxlogo_Click;
            // 
            // pictureboxbrandname
            // 
            pictureboxbrandname.Image = Properties.Resources.tipid;
            pictureboxbrandname.Location = new Point(140, 10);
            pictureboxbrandname.Name = "pictureboxbrandname";
            pictureboxbrandname.Size = new Size(125, 74);
            pictureboxbrandname.SizeMode = PictureBoxSizeMode.Zoom;
            pictureboxbrandname.TabIndex = 1;
            pictureboxbrandname.TabStop = false;
            pictureboxbrandname.Click += pictureboxbrandname_Click;
            // 
            // panelwhite
            // 
            panelwhite.BackColor = SystemColors.ButtonFace;
            panelwhite.Controls.Add(panelrecenttransactions);
            panelwhite.Controls.Add(panelspendingbreakdown);
            panelwhite.Controls.Add(paneltotalexpense);
            panelwhite.Controls.Add(paneltotalincome);
            panelwhite.Controls.Add(paneltotalbalance);
            panelwhite.Location = new Point(40, 92);
            panelwhite.Name = "panelwhite";
            panelwhite.Size = new Size(1041, 596);
            panelwhite.TabIndex = 2;
            panelwhite.Paint += panelwhite_Paint;
            // 
            // panelrecenttransactions
            // 
            panelrecenttransactions.BackColor = SystemColors.ControlLightLight;
            panelrecenttransactions.BorderStyle = BorderStyle.FixedSingle;
            panelrecenttransactions.Controls.Add(lblseptemberprice);
            panelrecenttransactions.Controls.Add(lblseptemberpaycheckdate);
            panelrecenttransactions.Controls.Add(lblseptemberpaycheck);
            panelrecenttransactions.Controls.Add(lblmaynilad2price);
            panelrecenttransactions.Controls.Add(lblmaynilad2date);
            panelrecenttransactions.Controls.Add(lblmayniladwater2);
            panelrecenttransactions.Controls.Add(lblmeralco2price);
            panelrecenttransactions.Controls.Add(lblmeralco2date);
            panelrecenttransactions.Controls.Add(lblmeralco2);
            panelrecenttransactions.Controls.Add(lblartworkprice);
            panelrecenttransactions.Controls.Add(lblartworkdate);
            panelrecenttransactions.Controls.Add(lblartworkclothing);
            panelrecenttransactions.Controls.Add(lbloctoberprice);
            panelrecenttransactions.Controls.Add(lbloctoberpaycheckdate);
            panelrecenttransactions.Controls.Add(lbloctoberpaycheck);
            panelrecenttransactions.Controls.Add(lblmayniladprice);
            panelrecenttransactions.Controls.Add(lblmayniladdate);
            panelrecenttransactions.Controls.Add(lblmayniladwater);
            panelrecenttransactions.Controls.Add(label1);
            panelrecenttransactions.Controls.Add(lblmeralcodate);
            panelrecenttransactions.Controls.Add(lblmeralco);
            panelrecenttransactions.Controls.Add(lblstarbucksprice);
            panelrecenttransactions.Controls.Add(lblstarbucksdate);
            panelrecenttransactions.Controls.Add(lblstarbuckscafe);
            panelrecenttransactions.Controls.Add(lblshowingalltransactions);
            panelrecenttransactions.Controls.Add(lblrecenttransactions);
            panelrecenttransactions.Location = new Point(668, 160);
            panelrecenttransactions.Name = "panelrecenttransactions";
            panelrecenttransactions.Size = new Size(348, 410);
            panelrecenttransactions.TabIndex = 4;
            panelrecenttransactions.Paint += panelrecenttransactions_Paint;
            // 
            // lblseptemberprice
            // 
            lblseptemberprice.AutoSize = true;
            lblseptemberprice.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Regular, GraphicsUnit.Point);
            lblseptemberprice.ForeColor = Color.Lime;
            lblseptemberprice.Location = new Point(243, 357);
            lblseptemberprice.Name = "lblseptemberprice";
            lblseptemberprice.Size = new Size(84, 17);
            lblseptemberprice.TabIndex = 25;
            lblseptemberprice.Text = "+ ₱45,623.43";
            lblseptemberprice.Click += lblseptemberprice_Click;
            // 
            // lblseptemberpaycheckdate
            // 
            lblseptemberpaycheckdate.AutoSize = true;
            lblseptemberpaycheckdate.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point);
            lblseptemberpaycheckdate.ForeColor = SystemColors.ControlDark;
            lblseptemberpaycheckdate.Location = new Point(41, 366);
            lblseptemberpaycheckdate.Name = "lblseptemberpaycheckdate";
            lblseptemberpaycheckdate.Size = new Size(121, 12);
            lblseptemberpaycheckdate.TabIndex = 24;
            lblseptemberpaycheckdate.Text = "Income - October 02 2025";
            lblseptemberpaycheckdate.Click += lblseptemberpaycheckdate_Click;
            // 
            // lblseptemberpaycheck
            // 
            lblseptemberpaycheck.AutoSize = true;
            lblseptemberpaycheck.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblseptemberpaycheck.Location = new Point(41, 349);
            lblseptemberpaycheck.Name = "lblseptemberpaycheck";
            lblseptemberpaycheck.Size = new Size(134, 17);
            lblseptemberpaycheck.TabIndex = 23;
            lblseptemberpaycheck.Text = "September Paycheck";
            lblseptemberpaycheck.Click += lblseptemberpaycheck_Click;
            // 
            // lblmaynilad2price
            // 
            lblmaynilad2price.AutoSize = true;
            lblmaynilad2price.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Regular, GraphicsUnit.Point);
            lblmaynilad2price.ForeColor = Color.Red;
            lblmaynilad2price.Location = new Point(264, 316);
            lblmaynilad2price.Name = "lblmaynilad2price";
            lblmaynilad2price.Size = new Size(63, 17);
            lblmaynilad2price.TabIndex = 22;
            lblmaynilad2price.Text = "- ₱254.41";
            lblmaynilad2price.Click += lblmaynilad2price_Click;
            // 
            // lblmaynilad2date
            // 
            lblmaynilad2date.AutoSize = true;
            lblmaynilad2date.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point);
            lblmaynilad2date.ForeColor = SystemColors.ControlDark;
            lblmaynilad2date.Location = new Point(41, 326);
            lblmaynilad2date.Name = "lblmaynilad2date";
            lblmaynilad2date.Size = new Size(101, 12);
            lblmaynilad2date.TabIndex = 21;
            lblmaynilad2date.Text = "Bils - October 01 2025";
            lblmaynilad2date.Click += lblmaynilad2date_Click;
            // 
            // lblmayniladwater2
            // 
            lblmayniladwater2.AutoSize = true;
            lblmayniladwater2.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblmayniladwater2.Location = new Point(41, 309);
            lblmayniladwater2.Name = "lblmayniladwater2";
            lblmayniladwater2.Size = new Size(156, 17);
            lblmayniladwater2.TabIndex = 20;
            lblmayniladwater2.Text = "Maynilad Water Services";
            lblmayniladwater2.Click += lblmayniladwater2_Click;
            // 
            // lblmeralco2price
            // 
            lblmeralco2price.AutoSize = true;
            lblmeralco2price.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Regular, GraphicsUnit.Point);
            lblmeralco2price.ForeColor = Color.Red;
            lblmeralco2price.Location = new Point(254, 275);
            lblmeralco2price.Name = "lblmeralco2price";
            lblmeralco2price.Size = new Size(73, 17);
            lblmeralco2price.TabIndex = 19;
            lblmeralco2price.Text = "- ₱1,245.83";
            lblmeralco2price.Click += lblmeralco2price_Click;
            // 
            // lblmeralco2date
            // 
            lblmeralco2date.AutoSize = true;
            lblmeralco2date.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point);
            lblmeralco2date.ForeColor = SystemColors.ControlDark;
            lblmeralco2date.Location = new Point(41, 285);
            lblmeralco2date.Name = "lblmeralco2date";
            lblmeralco2date.Size = new Size(101, 12);
            lblmeralco2date.TabIndex = 18;
            lblmeralco2date.Text = "Bils - October 01 2025";
            lblmeralco2date.Click += lblmeralco2date_Click;
            // 
            // lblmeralco2
            // 
            lblmeralco2.AutoSize = true;
            lblmeralco2.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblmeralco2.Location = new Point(41, 268);
            lblmeralco2.Name = "lblmeralco2";
            lblmeralco2.Size = new Size(56, 17);
            lblmeralco2.TabIndex = 17;
            lblmeralco2.Text = "Meralco";
            lblmeralco2.Click += lblmeralco2_Click;
            // 
            // lblartworkprice
            // 
            lblartworkprice.AutoSize = true;
            lblartworkprice.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Regular, GraphicsUnit.Point);
            lblartworkprice.ForeColor = Color.Red;
            lblartworkprice.Location = new Point(264, 235);
            lblartworkprice.Name = "lblartworkprice";
            lblartworkprice.Size = new Size(63, 17);
            lblartworkprice.TabIndex = 16;
            lblartworkprice.Text = "- ₱678.43";
            lblartworkprice.Click += lblartworkprice_Click;
            // 
            // lblartworkdate
            // 
            lblartworkdate.AutoSize = true;
            lblartworkdate.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point);
            lblartworkdate.ForeColor = SystemColors.ControlDark;
            lblartworkdate.Location = new Point(41, 245);
            lblartworkdate.Name = "lblartworkdate";
            lblartworkdate.Size = new Size(130, 12);
            lblartworkdate.TabIndex = 15;
            lblartworkdate.Text = "Shopping - October 30 2025";
            lblartworkdate.Click += lblartworkdate_Click;
            // 
            // lblartworkclothing
            // 
            lblartworkclothing.AutoSize = true;
            lblartworkclothing.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblartworkclothing.Location = new Point(41, 228);
            lblartworkclothing.Name = "lblartworkclothing";
            lblartworkclothing.Size = new Size(202, 17);
            lblartworkclothing.TabIndex = 14;
            lblartworkclothing.Text = "Artwork Clothing SM Valenzuela";
            lblartworkclothing.Click += lblartworkclothing_Click;
            // 
            // lbloctoberprice
            // 
            lbloctoberprice.AutoSize = true;
            lbloctoberprice.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Regular, GraphicsUnit.Point);
            lbloctoberprice.ForeColor = Color.Lime;
            lbloctoberprice.Location = new Point(243, 194);
            lbloctoberprice.Name = "lbloctoberprice";
            lbloctoberprice.Size = new Size(84, 17);
            lbloctoberprice.TabIndex = 13;
            lbloctoberprice.Text = "+ ₱45,623.43";
            lbloctoberprice.Click += lbloctoberprice_Click;
            // 
            // lbloctoberpaycheckdate
            // 
            lbloctoberpaycheckdate.AutoSize = true;
            lbloctoberpaycheckdate.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point);
            lbloctoberpaycheckdate.ForeColor = SystemColors.ControlDark;
            lbloctoberpaycheckdate.Location = new Point(41, 205);
            lbloctoberpaycheckdate.Name = "lbloctoberpaycheckdate";
            lbloctoberpaycheckdate.Size = new Size(131, 12);
            lbloctoberpaycheckdate.TabIndex = 12;
            lbloctoberpaycheckdate.Text = "Income - November 02 2025";
            lbloctoberpaycheckdate.Click += lbloctoberpaycheckdate_Click;
            // 
            // lbloctoberpaycheck
            // 
            lbloctoberpaycheck.AutoSize = true;
            lbloctoberpaycheck.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold, GraphicsUnit.Point);
            lbloctoberpaycheck.Location = new Point(41, 188);
            lbloctoberpaycheck.Name = "lbloctoberpaycheck";
            lbloctoberpaycheck.Size = new Size(117, 17);
            lbloctoberpaycheck.TabIndex = 11;
            lbloctoberpaycheck.Text = "October Paycheck";
            lbloctoberpaycheck.Click += lbloctoberpaycheck_Click;
            // 
            // lblmayniladprice
            // 
            lblmayniladprice.AutoSize = true;
            lblmayniladprice.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Regular, GraphicsUnit.Point);
            lblmayniladprice.ForeColor = Color.Red;
            lblmayniladprice.Location = new Point(264, 153);
            lblmayniladprice.Name = "lblmayniladprice";
            lblmayniladprice.Size = new Size(63, 17);
            lblmayniladprice.TabIndex = 10;
            lblmayniladprice.Text = "- ₱385.01";
            lblmayniladprice.Click += lblmayniladprice_Click;
            // 
            // lblmayniladdate
            // 
            lblmayniladdate.AutoSize = true;
            lblmayniladdate.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point);
            lblmayniladdate.ForeColor = SystemColors.ControlDark;
            lblmayniladdate.Location = new Point(41, 164);
            lblmayniladdate.Name = "lblmayniladdate";
            lblmayniladdate.Size = new Size(111, 12);
            lblmayniladdate.TabIndex = 9;
            lblmayniladdate.Text = "Bils - November 01 2025";
            lblmayniladdate.Click += lblmayniladdate_Click;
            // 
            // lblmayniladwater
            // 
            lblmayniladwater.AutoSize = true;
            lblmayniladwater.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblmayniladwater.Location = new Point(41, 147);
            lblmayniladwater.Name = "lblmayniladwater";
            lblmayniladwater.Size = new Size(156, 17);
            lblmayniladwater.TabIndex = 8;
            lblmayniladwater.Text = "Maynilad Water Services";
            lblmayniladwater.Click += lblmayniladwater_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Regular, GraphicsUnit.Point);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(254, 113);
            label1.Name = "label1";
            label1.Size = new Size(73, 17);
            label1.TabIndex = 7;
            label1.Text = "- ₱1,385.50";
            // 
            // lblmeralcodate
            // 
            lblmeralcodate.AutoSize = true;
            lblmeralcodate.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point);
            lblmeralcodate.ForeColor = SystemColors.ControlDark;
            lblmeralcodate.Location = new Point(41, 124);
            lblmeralcodate.Name = "lblmeralcodate";
            lblmeralcodate.Size = new Size(113, 12);
            lblmeralcodate.TabIndex = 6;
            lblmeralcodate.Text = "Bills - November 01 2025";
            lblmeralcodate.Click += lblmeralcodate_Click;
            // 
            // lblmeralco
            // 
            lblmeralco.AutoSize = true;
            lblmeralco.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblmeralco.Location = new Point(41, 107);
            lblmeralco.Name = "lblmeralco";
            lblmeralco.Size = new Size(56, 17);
            lblmeralco.TabIndex = 5;
            lblmeralco.Text = "Meralco";
            lblmeralco.Click += lblmeralco_Click;
            // 
            // lblstarbucksprice
            // 
            lblstarbucksprice.AutoSize = true;
            lblstarbucksprice.Font = new Font("Segoe UI", 7.20000029F, FontStyle.Regular, GraphicsUnit.Point);
            lblstarbucksprice.ForeColor = Color.Red;
            lblstarbucksprice.Location = new Point(264, 71);
            lblstarbucksprice.Name = "lblstarbucksprice";
            lblstarbucksprice.Size = new Size(63, 17);
            lblstarbucksprice.TabIndex = 4;
            lblstarbucksprice.Text = "- ₱185.50";
            lblstarbucksprice.Click += lblstarbucksprice_Click;
            // 
            // lblstarbucksdate
            // 
            lblstarbucksdate.AutoSize = true;
            lblstarbucksdate.Font = new Font("Segoe UI", 6F, FontStyle.Regular, GraphicsUnit.Point);
            lblstarbucksdate.ForeColor = SystemColors.ControlDark;
            lblstarbucksdate.Location = new Point(41, 83);
            lblstarbucksdate.Name = "lblstarbucksdate";
            lblstarbucksdate.Size = new Size(120, 12);
            lblstarbucksdate.TabIndex = 3;
            lblstarbucksdate.Text = "Food - November 16 2025";
            lblstarbucksdate.Click += lblstarbucksdate_Click;
            // 
            // lblstarbuckscafe
            // 
            lblstarbuckscafe.AutoSize = true;
            lblstarbuckscafe.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblstarbuckscafe.Location = new Point(41, 66);
            lblstarbuckscafe.Name = "lblstarbuckscafe";
            lblstarbuckscafe.Size = new Size(192, 17);
            lblstarbuckscafe.TabIndex = 2;
            lblstarbuckscafe.Text = "Starbucks Cafe Malinta Branch";
            lblstarbuckscafe.Click += lblstarbuckscafe_Click;
            // 
            // lblshowingalltransactions
            // 
            lblshowingalltransactions.AutoSize = true;
            lblshowingalltransactions.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblshowingalltransactions.ForeColor = SystemColors.ControlDark;
            lblshowingalltransactions.Location = new Point(13, 30);
            lblshowingalltransactions.Name = "lblshowingalltransactions";
            lblshowingalltransactions.Size = new Size(155, 17);
            lblshowingalltransactions.TabIndex = 1;
            lblshowingalltransactions.Text = "Showing all transactions";
            lblshowingalltransactions.Click += lblshowingalltransactions_Click;
            // 
            // lblrecenttransactions
            // 
            lblrecenttransactions.AutoSize = true;
            lblrecenttransactions.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblrecenttransactions.Location = new Point(13, 12);
            lblrecenttransactions.Name = "lblrecenttransactions";
            lblrecenttransactions.Size = new Size(143, 20);
            lblrecenttransactions.TabIndex = 0;
            lblrecenttransactions.Text = "Recent Transactions";
            lblrecenttransactions.Click += lblrecenttransactions_Click;
            // 
            // panelspendingbreakdown
            // 
            panelspendingbreakdown.BackColor = SystemColors.ControlLightLight;
            panelspendingbreakdown.BorderStyle = BorderStyle.FixedSingle;
            panelspendingbreakdown.Controls.Add(lblexpensedistributed);
            panelspendingbreakdown.Controls.Add(lblspendingbreakdown);
            panelspendingbreakdown.Location = new Point(35, 160);
            panelspendingbreakdown.Name = "panelspendingbreakdown";
            panelspendingbreakdown.Size = new Size(615, 410);
            panelspendingbreakdown.TabIndex = 3;
            panelspendingbreakdown.Paint += panelspendingbreakdown_Paint;
            // 
            // lblexpensedistributed
            // 
            lblexpensedistributed.AutoSize = true;
            lblexpensedistributed.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold, GraphicsUnit.Point);
            lblexpensedistributed.ForeColor = SystemColors.ControlDark;
            lblexpensedistributed.Location = new Point(21, 30);
            lblexpensedistributed.Name = "lblexpensedistributed";
            lblexpensedistributed.Size = new Size(205, 17);
            lblexpensedistributed.TabIndex = 1;
            lblexpensedistributed.Text = "Expense distributed by category";
            lblexpensedistributed.Click += lblexpensedistributed_Click;
            // 
            // lblspendingbreakdown
            // 
            lblspendingbreakdown.AutoSize = true;
            lblspendingbreakdown.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblspendingbreakdown.Location = new Point(21, 12);
            lblspendingbreakdown.Name = "lblspendingbreakdown";
            lblspendingbreakdown.Size = new Size(155, 20);
            lblspendingbreakdown.TabIndex = 0;
            lblspendingbreakdown.Text = "Spending Breakdown";
            lblspendingbreakdown.Click += lblspendingbreakdown_Click;
            // 
            // paneltotalexpense
            // 
            paneltotalexpense.BackColor = SystemColors.ControlLightLight;
            paneltotalexpense.BorderStyle = BorderStyle.FixedSingle;
            paneltotalexpense.Controls.Add(lblexpense);
            paneltotalexpense.Controls.Add(lbl6expense);
            paneltotalexpense.Controls.Add(lbltotalexpense);
            paneltotalexpense.Location = new Point(675, 29);
            paneltotalexpense.Name = "paneltotalexpense";
            paneltotalexpense.Size = new Size(341, 110);
            paneltotalexpense.TabIndex = 2;
            paneltotalexpense.Paint += paneltotalexpense_Paint;
            // 
            // lblexpense
            // 
            lblexpense.AutoSize = true;
            lblexpense.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblexpense.Location = new Point(28, 43);
            lblexpense.Name = "lblexpense";
            lblexpense.Size = new Size(78, 20);
            lblexpense.TabIndex = 2;
            lblexpense.Text = "₱10,219.50";
            lblexpense.Click += lblexpense_Click;
            // 
            // lbl6expense
            // 
            lbl6expense.AutoSize = true;
            lbl6expense.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbl6expense.ForeColor = SystemColors.ControlDark;
            lbl6expense.Location = new Point(19, 73);
            lbl6expense.Name = "lbl6expense";
            lbl6expense.Size = new Size(193, 20);
            lbl6expense.TabIndex = 1;
            lbl6expense.Text = "6 expense entries recorded";
            lbl6expense.Click += lbl6expense_Click;
            // 
            // lbltotalexpense
            // 
            lbltotalexpense.AutoSize = true;
            lbltotalexpense.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbltotalexpense.ForeColor = SystemColors.ControlDark;
            lbltotalexpense.Location = new Point(19, 12);
            lbltotalexpense.Name = "lbltotalexpense";
            lbltotalexpense.Size = new Size(116, 20);
            lbltotalexpense.TabIndex = 0;
            lbltotalexpense.Text = "TOTAL EXPENSE";
            lbltotalexpense.Click += lbltotalexpense_Click;
            // 
            // paneltotalincome
            // 
            paneltotalincome.BackColor = SystemColors.ControlLightLight;
            paneltotalincome.BorderStyle = BorderStyle.FixedSingle;
            paneltotalincome.Controls.Add(lblincome);
            paneltotalincome.Controls.Add(lbl2income);
            paneltotalincome.Controls.Add(lbltotalincome);
            paneltotalincome.Location = new Point(365, 29);
            paneltotalincome.Name = "paneltotalincome";
            paneltotalincome.Size = new Size(293, 110);
            paneltotalincome.TabIndex = 1;
            paneltotalincome.Paint += paneltotalincome_Paint;
            // 
            // lblincome
            // 
            lblincome.AutoSize = true;
            lblincome.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblincome.Location = new Point(26, 43);
            lblincome.Name = "lblincome";
            lblincome.Size = new Size(82, 20);
            lblincome.TabIndex = 2;
            lblincome.Text = "₱60,500.50";
            lblincome.Click += lblincome_Click;
            // 
            // lbl2income
            // 
            lbl2income.AutoSize = true;
            lbl2income.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbl2income.ForeColor = SystemColors.ControlDark;
            lbl2income.Location = new Point(17, 73);
            lbl2income.Name = "lbl2income";
            lbl2income.Size = new Size(187, 20);
            lbl2income.TabIndex = 1;
            lbl2income.Text = "2 income entries recorded";
            lbl2income.Click += lbl2income_Click;
            // 
            // lbltotalincome
            // 
            lbltotalincome.AutoSize = true;
            lbltotalincome.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbltotalincome.ForeColor = SystemColors.ControlDark;
            lbltotalincome.Location = new Point(17, 12);
            lbltotalincome.Name = "lbltotalincome";
            lbltotalincome.Size = new Size(112, 20);
            lbltotalincome.TabIndex = 0;
            lbltotalincome.Text = "TOTAL INCOME";
            lbltotalincome.Click += lbltotalincome_Click;
            // 
            // paneltotalbalance
            // 
            paneltotalbalance.BackColor = SystemColors.ControlLightLight;
            paneltotalbalance.BorderStyle = BorderStyle.FixedSingle;
            paneltotalbalance.Controls.Add(lblbalance);
            paneltotalbalance.Controls.Add(lblnetavailable);
            paneltotalbalance.Controls.Add(lbltotalbalance);
            paneltotalbalance.Location = new Point(35, 29);
            paneltotalbalance.Name = "paneltotalbalance";
            paneltotalbalance.Size = new Size(309, 110);
            paneltotalbalance.TabIndex = 0;
            paneltotalbalance.Paint += paneltotalbalance_Paint;
            // 
            // lblbalance
            // 
            lblbalance.AutoSize = true;
            lblbalance.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblbalance.Location = new Point(21, 43);
            lblbalance.Name = "lblbalance";
            lblbalance.Size = new Size(82, 20);
            lblbalance.TabIndex = 2;
            lblbalance.Text = "₱50,280.50";
            lblbalance.Click += lblbalance_Click;
            // 
            // lblnetavailable
            // 
            lblnetavailable.AutoSize = true;
            lblnetavailable.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblnetavailable.ForeColor = SystemColors.ControlDark;
            lblnetavailable.Location = new Point(12, 73);
            lblnetavailable.Name = "lblnetavailable";
            lblnetavailable.Size = new Size(262, 20);
            lblnetavailable.TabIndex = 1;
            lblnetavailable.Text = "Net available funds across all records";
            lblnetavailable.Click += lblnetavailable_Click;
            // 
            // lbltotalbalance
            // 
            lbltotalbalance.AutoSize = true;
            lbltotalbalance.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbltotalbalance.ForeColor = SystemColors.ControlDark;
            lbltotalbalance.Location = new Point(12, 12);
            lbltotalbalance.Name = "lbltotalbalance";
            lbltotalbalance.Size = new Size(119, 20);
            lbltotalbalance.TabIndex = 0;
            lbltotalbalance.Text = "TOTAL BALANCE";
            lbltotalbalance.Click += lbltotalbalance_Click;
            // 
            // lbldashboard
            // 
            lbldashboard.AutoSize = true;
            lbldashboard.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lbldashboard.Location = new Point(273, 33);
            lbldashboard.Name = "lbldashboard";
            lbldashboard.Size = new Size(85, 20);
            lbldashboard.TabIndex = 3;
            lbldashboard.Text = "Dashboard";
            lbldashboard.Click += lbldashboard_Click;
            // 
            // lblbudget
            // 
            lblbudget.AutoSize = true;
            lblbudget.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblbudget.Location = new Point(377, 33);
            lblbudget.Name = "lblbudget";
            lblbudget.Size = new Size(60, 20);
            lblbudget.TabIndex = 4;
            lblbudget.Text = "Budget";
            lblbudget.Click += lblbudget_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PeachPuff;
            ClientSize = new Size(1110, 700);
            Controls.Add(lblbudget);
            Controls.Add(lbldashboard);
            Controls.Add(panelwhite);
            Controls.Add(pictureboxbrandname);
            Controls.Add(pictureboxlogo);
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
            ((System.ComponentModel.ISupportInitialize)pictureboxlogo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureboxbrandname).EndInit();
            panelwhite.ResumeLayout(false);
            panelrecenttransactions.ResumeLayout(false);
            panelrecenttransactions.PerformLayout();
            panelspendingbreakdown.ResumeLayout(false);
            panelspendingbreakdown.PerformLayout();
            paneltotalexpense.ResumeLayout(false);
            paneltotalexpense.PerformLayout();
            paneltotalincome.ResumeLayout(false);
            paneltotalincome.PerformLayout();
            paneltotalbalance.ResumeLayout(false);
            paneltotalbalance.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureboxlogo;
        private PictureBox pictureboxbrandname;
        private Panel panelwhite;
        private Panel paneltotalbalance;
        private Label lbldashboard;
        private Label lblbudget;
        private Label lbltotalbalance;
        private Label lblnetavailable;
        private Label lblbalance;
        private Panel paneltotalincome;
        private Label lbltotalincome;
        private Label lbl2income;
        private Label lblincome;
        private Panel paneltotalexpense;
        private Label lbltotalexpense;
        private Label lbl6expense;
        private Label lblexpense;
        private Panel panelspendingbreakdown;
        private Label lblspendingbreakdown;
        private Label lblexpensedistributed;
        private Panel panelrecenttransactions;
        private Label lblrecenttransactions;
        private Label lblshowingalltransactions;
        private Label lblstarbucksdate;
        private Label lblstarbuckscafe;
        private Label lblstarbucksprice;
        private Label lblmeralco;
        private Label lblmeralcodate;
        private Label lblmayniladwater;
        private Label label1;
        private Label lblmayniladdate;
        private Label lblmayniladprice;
        private Label lbloctoberpaycheck;
        private Label lbloctoberpaycheckdate;
        private Label lbloctoberprice;
        private Label lblartworkclothing;
        private Label lblartworkdate;
        private Label lblartworkprice;
        private Label lblmeralco2;
        private Label lblmeralco2date;
        private Label lblmayniladwater2;
        private Label lblmeralco2price;
        private Label lblmaynilad2date;
        private Label lblmaynilad2price;
        private Label lblseptemberpaycheck;
        private Label lblseptemberpaycheckdate;
        private Label lblseptemberprice;
    }
}