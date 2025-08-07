namespace OilShop
{
    partial class frmAddSchudule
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddSchudule));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.amount1 = new System.Windows.Forms.TextBox();
            this.cname = new System.Windows.Forms.ComboBox();
            this.date1 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.amount2 = new System.Windows.Forms.TextBox();
            this.date2 = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.amount4 = new System.Windows.Forms.TextBox();
            this.date4 = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.amount3 = new System.Windows.Forms.TextBox();
            this.date3 = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.amount6 = new System.Windows.Forms.TextBox();
            this.date6 = new System.Windows.Forms.DateTimePicker();
            this.label8 = new System.Windows.Forms.Label();
            this.amount5 = new System.Windows.Forms.TextBox();
            this.date5 = new System.Windows.Forms.DateTimePicker();
            this.label11 = new System.Windows.Forms.Label();
            this.amount7 = new System.Windows.Forms.TextBox();
            this.date7 = new System.Windows.Forms.DateTimePicker();
            this.schudule = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.View = new System.Windows.Forms.DataGridViewImageColumn();
            this.btnclear = new System.Windows.Forms.Button();
            this.flat = new System.Windows.Forms.TextBox();
            this.floor = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.plan = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.Month = new System.Windows.Forms.TextBox();
            this.month5 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.duration5 = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.schudule)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Navy;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.pictureBox3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1091, 30);
            this.panel1.TabIndex = 9;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(12, 5);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(225, 28);
            this.label2.TabIndex = 6;
            this.label2.Text = "ADD CLIENT SCHEDULE";
            // 
            // pictureBox3
            // 
            this.pictureBox3.Dock = System.Windows.Forms.DockStyle.Right;
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(1059, 0);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(32, 30);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox3.TabIndex = 3;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Click += new System.EventHandler(this.pictureBox3_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.Navy;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(433, 548);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(80, 34);
            this.btnUpdate.TabIndex = 44;
            this.btnUpdate.Text = "EXIT";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Navy;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(233, 548);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(83, 34);
            this.btnSave.TabIndex = 43;
            this.btnSave.Text = "SAVE";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.Location = new System.Drawing.Point(33, 243);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(117, 23);
            this.label9.TabIndex = 42;
            this.label9.Text = "ON BOOKING";
            // 
            // amount1
            // 
            this.amount1.Location = new System.Drawing.Point(233, 235);
            this.amount1.Name = "amount1";
            this.amount1.Size = new System.Drawing.Size(320, 29);
            this.amount1.TabIndex = 41;
            this.amount1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.amount1_KeyDown);
            this.amount1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.amount1_KeyPress);
            // 
            // cname
            // 
            this.cname.FormattingEnabled = true;
            this.cname.Location = new System.Drawing.Point(233, 51);
            this.cname.MaxDropDownItems = 3;
            this.cname.Name = "cname";
            this.cname.Size = new System.Drawing.Size(320, 29);
            this.cname.TabIndex = 40;
            this.cname.SelectedIndexChanged += new System.EventHandler(this.cname_SelectedIndexChanged);
            this.cname.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cname_KeyDown);
            // 
            // date1
            // 
            this.date1.Checked = false;
            this.date1.CustomFormat = "dd/MM/yyyy";
            this.date1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.date1.Location = new System.Drawing.Point(858, 232);
            this.date1.MaxDate = new System.DateTime(2025, 12, 31, 0, 0, 0, 0);
            this.date1.Name = "date1";
            this.date1.Size = new System.Drawing.Size(189, 29);
            this.date1.TabIndex = 39;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(33, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 23);
            this.label1.TabIndex = 45;
            this.label1.Text = "CLIENT NAME";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(33, 286);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(141, 23);
            this.label3.TabIndex = 48;
            this.label3.Text = "ON ALLOCATION";
            // 
            // amount2
            // 
            this.amount2.Location = new System.Drawing.Point(233, 278);
            this.amount2.Name = "amount2";
            this.amount2.Size = new System.Drawing.Size(320, 29);
            this.amount2.TabIndex = 47;
            this.amount2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.amount2_KeyDown);
            this.amount2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.amount2_KeyPress);
            // 
            // date2
            // 
            this.date2.Checked = false;
            this.date2.CustomFormat = "dd/MM/yyyy";
            this.date2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.date2.Location = new System.Drawing.Point(858, 275);
            this.date2.MaxDate = new System.DateTime(2025, 12, 31, 0, 0, 0, 0);
            this.date2.Name = "date2";
            this.date2.Size = new System.Drawing.Size(189, 29);
            this.date2.TabIndex = 46;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(33, 373);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(214, 23);
            this.label5.TabIndex = 56;
            this.label5.Text = "MONTHLY INSTALLEMENT";
            // 
            // amount4
            // 
            this.amount4.Location = new System.Drawing.Point(233, 365);
            this.amount4.Name = "amount4";
            this.amount4.Size = new System.Drawing.Size(320, 29);
            this.amount4.TabIndex = 55;
            this.amount4.KeyDown += new System.Windows.Forms.KeyEventHandler(this.amount4_KeyDown);
            this.amount4.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.amount4_KeyPress);
            // 
            // date4
            // 
            this.date4.Checked = false;
            this.date4.CustomFormat = "dd/MM/yyyy";
            this.date4.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.date4.Location = new System.Drawing.Point(858, 362);
            this.date4.MaxDate = new System.DateTime(2025, 12, 31, 0, 0, 0, 0);
            this.date4.Name = "date4";
            this.date4.Size = new System.Drawing.Size(189, 29);
            this.date4.TabIndex = 54;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(33, 330);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(169, 23);
            this.label6.TabIndex = 53;
            this.label6.Text = "ON CONFIRMATION";
            // 
            // amount3
            // 
            this.amount3.Location = new System.Drawing.Point(233, 322);
            this.amount3.Name = "amount3";
            this.amount3.Size = new System.Drawing.Size(320, 29);
            this.amount3.TabIndex = 52;
            this.amount3.KeyDown += new System.Windows.Forms.KeyEventHandler(this.amount3_KeyDown);
            this.amount3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.amount3_KeyPress);
            // 
            // date3
            // 
            this.date3.Checked = false;
            this.date3.CustomFormat = "dd/MM/yyyy";
            this.date3.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.date3.Location = new System.Drawing.Point(858, 319);
            this.date3.MaxDate = new System.DateTime(2025, 12, 31, 0, 0, 0, 0);
            this.date3.Name = "date3";
            this.date3.Size = new System.Drawing.Size(189, 29);
            this.date3.TabIndex = 51;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(33, 459);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(125, 23);
            this.label7.TabIndex = 62;
            this.label7.Text = "ON FINISHING";
            // 
            // amount6
            // 
            this.amount6.Location = new System.Drawing.Point(233, 451);
            this.amount6.Name = "amount6";
            this.amount6.Size = new System.Drawing.Size(320, 29);
            this.amount6.TabIndex = 61;
            this.amount6.KeyDown += new System.Windows.Forms.KeyEventHandler(this.amount6_KeyDown);
            this.amount6.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.amount6_KeyPress);
            // 
            // date6
            // 
            this.date6.Checked = false;
            this.date6.CustomFormat = "dd/MM/yyyy";
            this.date6.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.date6.Location = new System.Drawing.Point(858, 448);
            this.date6.MaxDate = new System.DateTime(2025, 12, 31, 0, 0, 0, 0);
            this.date6.Name = "date6";
            this.date6.Size = new System.Drawing.Size(189, 29);
            this.date6.TabIndex = 60;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(33, 416);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(211, 23);
            this.label8.TabIndex = 59;
            this.label8.Text = "SIX MONTHLY PAYMENTS";
            // 
            // amount5
            // 
            this.amount5.Location = new System.Drawing.Point(233, 408);
            this.amount5.Name = "amount5";
            this.amount5.Size = new System.Drawing.Size(320, 29);
            this.amount5.TabIndex = 58;
            this.amount5.KeyDown += new System.Windows.Forms.KeyEventHandler(this.amount5_KeyDown);
            this.amount5.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.amount5_KeyPress);
            // 
            // date5
            // 
            this.date5.Checked = false;
            this.date5.CustomFormat = "dd/MM/yyyy";
            this.date5.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.date5.Location = new System.Drawing.Point(858, 405);
            this.date5.MaxDate = new System.DateTime(2025, 12, 31, 0, 0, 0, 0);
            this.date5.Name = "date5";
            this.date5.Size = new System.Drawing.Size(189, 29);
            this.date5.TabIndex = 57;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.Location = new System.Drawing.Point(33, 503);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(140, 23);
            this.label11.TabIndex = 65;
            this.label11.Text = "ON POSSEESION";
            // 
            // amount7
            // 
            this.amount7.Location = new System.Drawing.Point(233, 495);
            this.amount7.Name = "amount7";
            this.amount7.Size = new System.Drawing.Size(320, 29);
            this.amount7.TabIndex = 64;
            this.amount7.KeyDown += new System.Windows.Forms.KeyEventHandler(this.amount7_KeyDown);
            this.amount7.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.amount7_KeyPress);
            // 
            // date7
            // 
            this.date7.Checked = false;
            this.date7.CustomFormat = "dd/MM/yyyy";
            this.date7.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.date7.Location = new System.Drawing.Point(858, 492);
            this.date7.MaxDate = new System.DateTime(2025, 12, 31, 0, 0, 0, 0);
            this.date7.Name = "date7";
            this.date7.Size = new System.Drawing.Size(189, 29);
            this.date7.TabIndex = 63;
            // 
            // schudule
            // 
            this.schudule.AllowUserToAddRows = false;
            this.schudule.AllowUserToDeleteRows = false;
            this.schudule.BackgroundColor = System.Drawing.Color.White;
            this.schudule.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(38)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.schudule.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.schudule.ColumnHeadersHeight = 30;
            this.schudule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.schudule.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.View});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.LemonChiffon;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.schudule.DefaultCellStyle = dataGridViewCellStyle4;
            this.schudule.EnableHeadersVisualStyles = false;
            this.schudule.Location = new System.Drawing.Point(981, 54);
            this.schudule.Name = "schudule";
            this.schudule.ReadOnly = true;
            this.schudule.RowHeadersVisible = false;
            this.schudule.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.schudule.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.schudule.Size = new System.Drawing.Size(98, 528);
            this.schudule.TabIndex = 68;
            this.schudule.Visible = false;
            this.schudule.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.schudule_CellContentClick);
            // 
            // Column1
            // 
            this.Column1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Column1.HeaderText = "CLIENT NAME";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // View
            // 
            this.View.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.View.HeaderText = "View Detail";
            this.View.Image = ((System.Drawing.Image)(resources.GetObject("View.Image")));
            this.View.Name = "View";
            this.View.ReadOnly = true;
            this.View.Width = 99;
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.Navy;
            this.btnclear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnclear.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.ForeColor = System.Drawing.Color.White;
            this.btnclear.Location = new System.Drawing.Point(336, 548);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(80, 34);
            this.btnclear.TabIndex = 69;
            this.btnclear.Text = "CLEAR";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // flat
            // 
            this.flat.Location = new System.Drawing.Point(233, 190);
            this.flat.Name = "flat";
            this.flat.ReadOnly = true;
            this.flat.Size = new System.Drawing.Size(320, 29);
            this.flat.TabIndex = 72;
            this.flat.KeyDown += new System.Windows.Forms.KeyEventHandler(this.flat_KeyDown);
            // 
            // floor
            // 
            this.floor.Location = new System.Drawing.Point(233, 142);
            this.floor.Name = "floor";
            this.floor.ReadOnly = true;
            this.floor.Size = new System.Drawing.Size(320, 29);
            this.floor.TabIndex = 70;
            this.floor.KeyDown += new System.Windows.Forms.KeyEventHandler(this.floor_KeyDown);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(33, 193);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(36, 23);
            this.label12.TabIndex = 73;
            this.label12.Text = "NO";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(33, 98);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 23);
            this.label4.TabIndex = 50;
            this.label4.Text = "CATEGORY";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.Location = new System.Drawing.Point(33, 145);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(63, 23);
            this.label10.TabIndex = 71;
            this.label10.Text = "FLOOR";
            // 
            // plan
            // 
            this.plan.Location = new System.Drawing.Point(233, 95);
            this.plan.Name = "plan";
            this.plan.ReadOnly = true;
            this.plan.Size = new System.Drawing.Size(320, 29);
            this.plan.TabIndex = 74;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.Location = new System.Drawing.Point(568, 371);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(74, 23);
            this.label13.TabIndex = 76;
            this.label13.Text = "MONTH";
            // 
            // Month
            // 
            this.Month.Location = new System.Drawing.Point(631, 365);
            this.Month.Name = "Month";
            this.Month.Size = new System.Drawing.Size(69, 29);
            this.Month.TabIndex = 77;
            this.Month.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Month_KeyPress);
            // 
            // month5
            // 
            this.month5.Location = new System.Drawing.Point(631, 408);
            this.month5.Name = "month5";
            this.month5.Size = new System.Drawing.Size(69, 29);
            this.month5.TabIndex = 79;
            this.month5.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.month5_KeyPress);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.Location = new System.Drawing.Point(568, 414);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(74, 23);
            this.label14.TabIndex = 78;
            this.label14.Text = "MONTH";
            // 
            // duration5
            // 
            this.duration5.Location = new System.Drawing.Point(783, 408);
            this.duration5.Name = "duration5";
            this.duration5.Size = new System.Drawing.Size(69, 29);
            this.duration5.TabIndex = 81;
            this.duration5.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.duration5_KeyPress);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.Location = new System.Drawing.Point(706, 411);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(95, 23);
            this.label15.TabIndex = 80;
            this.label15.Text = "DURATION";
            // 
            // frmAddSchudule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1091, 628);
            this.ControlBox = false;
            this.Controls.Add(this.duration5);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.month5);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.Month);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.plan);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.flat);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.floor);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.schudule);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.amount7);
            this.Controls.Add(this.date7);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.amount6);
            this.Controls.Add(this.date6);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.amount5);
            this.Controls.Add(this.date5);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.amount4);
            this.Controls.Add(this.date4);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.amount3);
            this.Controls.Add(this.date3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.amount2);
            this.Controls.Add(this.date2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.amount1);
            this.Controls.Add(this.cname);
            this.Controls.Add(this.date1);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmAddSchudule";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmAddSchudule_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.schudule)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label9;
        public System.Windows.Forms.TextBox amount1;
        public System.Windows.Forms.ComboBox cname;
        public System.Windows.Forms.DateTimePicker date1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.TextBox amount2;
        public System.Windows.Forms.DateTimePicker date2;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.TextBox amount4;
        public System.Windows.Forms.DateTimePicker date4;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.TextBox amount3;
        public System.Windows.Forms.DateTimePicker date3;
        private System.Windows.Forms.Label label7;
        public System.Windows.Forms.TextBox amount6;
        public System.Windows.Forms.DateTimePicker date6;
        private System.Windows.Forms.Label label8;
        public System.Windows.Forms.TextBox amount5;
        public System.Windows.Forms.DateTimePicker date5;
        private System.Windows.Forms.Label label11;
        public System.Windows.Forms.TextBox amount7;
        public System.Windows.Forms.DateTimePicker date7;
        private System.Windows.Forms.DataGridView schudule;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.PictureBox pictureBox3;
        public System.Windows.Forms.TextBox flat;
        public System.Windows.Forms.TextBox floor;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label10;
        public System.Windows.Forms.TextBox plan;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewImageColumn View;
        private System.Windows.Forms.Label label13;
        public System.Windows.Forms.TextBox Month;
        public System.Windows.Forms.TextBox month5;
        private System.Windows.Forms.Label label14;
        public System.Windows.Forms.TextBox duration5;
        private System.Windows.Forms.Label label15;
    }
}