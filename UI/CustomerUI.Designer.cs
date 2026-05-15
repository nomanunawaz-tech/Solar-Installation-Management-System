namespace FinalProject_G29.UI
{
    partial class CustomerUI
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
            label1 = new Label();
            label2 = new Label();
            viewcustomers = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            dataGridView1 = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            edit = new DataGridViewTextBoxColumn();
            del = new DataGridViewTextBoxColumn();
            name = new DataGridViewTextBoxColumn();
            email = new DataGridViewTextBoxColumn();
            phone = new DataGridViewTextBoxColumn();
            city = new DataGridViewTextBoxColumn();
            properties = new DataGridViewTextBoxColumn();
            time = new DataGridViewTextBoxColumn();
            button2 = new Button();
            button1 = new Button();
            comboBox1 = new ComboBox();
            textBox1 = new TextBox();
            tabPage2 = new TabPage();
            txtaddress = new TextBox();
            txtcontact = new TextBox();
            txtemail = new TextBox();
            txtLname = new TextBox();
            txtFname = new TextBox();
            savecustomer = new Button();
            delcustomer = new Button();
            reset = new Button();
            checkBox4 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox1 = new CheckBox();
            label12 = new Label();
            label11 = new Label();
            radioButton4 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            dateTimePicker2 = new DateTimePicker();
            comboBox2 = new ComboBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(15, 24);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(182, 38);
            label1.TabIndex = 0;
            label1.Text = "CUSTOMERS";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkGreen;
            label2.Location = new Point(15, 62);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(236, 25);
            label2.TabIndex = 1;
            label2.Text = "Manage Customer Records";
            // 
            // viewcustomers
            // 
            viewcustomers.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            viewcustomers.BackColor = Color.FromArgb(26, 92, 56);
            viewcustomers.ForeColor = SystemColors.Control;
            viewcustomers.Location = new Point(1629, 24);
            viewcustomers.Margin = new Padding(4, 4, 4, 4);
            viewcustomers.Name = "viewcustomers";
            viewcustomers.Size = new Size(209, 58);
            viewcustomers.TabIndex = 2;
            viewcustomers.Text = "All Customers";
            viewcustomers.UseVisualStyleBackColor = false;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.ItemSize = new Size(150, 40);
            tabControl1.Location = new Point(15, 111);
            tabControl1.Margin = new Padding(4, 4, 4, 4);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1822, 695);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.TabIndex = 3;
            tabControl1.Tag = "";
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Controls.Add(button2);
            tabPage1.Controls.Add(button1);
            tabPage1.Controls.Add(comboBox1);
            tabPage1.Controls.Add(textBox1);
            tabPage1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabPage1.ForeColor = Color.FromArgb(90, 122, 101);
            tabPage1.Location = new Point(4, 44);
            tabPage1.Margin = new Padding(4, 4, 4, 4);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(4, 4, 4, 4);
            tabPage1.Size = new Size(1814, 647);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Customer List";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { id, edit, del, name, email, phone, city, properties, time });
            dataGridView1.Location = new Point(25, 75);
            dataGridView1.Margin = new Padding(4, 4, 4, 4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1762, 540);
            dataGridView1.TabIndex = 8;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // id
            // 
            id.HeaderText = "#";
            id.MinimumWidth = 6;
            id.Name = "id";
            // 
            // edit
            // 
            edit.HeaderText = "Edit";
            edit.MinimumWidth = 6;
            edit.Name = "edit";
            // 
            // del
            // 
            del.HeaderText = "Delete";
            del.MinimumWidth = 6;
            del.Name = "del";
            // 
            // name
            // 
            name.HeaderText = "Name";
            name.MinimumWidth = 6;
            name.Name = "name";
            // 
            // email
            // 
            email.HeaderText = "Email";
            email.MinimumWidth = 6;
            email.Name = "email";
            // 
            // phone
            // 
            phone.HeaderText = "Phone";
            phone.MinimumWidth = 6;
            phone.Name = "phone";
            // 
            // city
            // 
            city.HeaderText = "City";
            city.MinimumWidth = 6;
            city.Name = "city";
            // 
            // properties
            // 
            properties.HeaderText = "Properties";
            properties.MinimumWidth = 6;
            properties.Name = "properties";
            // 
            // time
            // 
            time.HeaderText = "Since";
            time.MinimumWidth = 6;
            time.Name = "time";
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(1670, 20);
            button2.Margin = new Padding(4, 4, 4, 4);
            button2.Name = "button2";
            button2.Size = new Size(118, 45);
            button2.TabIndex = 7;
            button2.Text = "Export";
            button2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(26, 92, 56);
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(1461, 22);
            button1.Margin = new Padding(4, 4, 4, 4);
            button1.Name = "button1";
            button1.Size = new Size(201, 45);
            button1.TabIndex = 6;
            button1.Text = "New Customer";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.FormattingEnabled = true;
            comboBox1.ItemHeight = 25;
            comboBox1.Location = new Point(1274, 29);
            comboBox1.Margin = new Padding(4, 4, 4, 4);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(162, 33);
            comboBox1.TabIndex = 5;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(25, 29);
            textBox1.Margin = new Padding(4, 4, 4, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(155, 31);
            textBox1.TabIndex = 4;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(txtaddress);
            tabPage2.Controls.Add(txtcontact);
            tabPage2.Controls.Add(txtemail);
            tabPage2.Controls.Add(txtLname);
            tabPage2.Controls.Add(txtFname);
            tabPage2.Controls.Add(savecustomer);
            tabPage2.Controls.Add(delcustomer);
            tabPage2.Controls.Add(reset);
            tabPage2.Controls.Add(checkBox4);
            tabPage2.Controls.Add(checkBox2);
            tabPage2.Controls.Add(checkBox1);
            tabPage2.Controls.Add(label12);
            tabPage2.Controls.Add(label11);
            tabPage2.Controls.Add(radioButton4);
            tabPage2.Controls.Add(radioButton3);
            tabPage2.Controls.Add(radioButton2);
            tabPage2.Controls.Add(radioButton1);
            tabPage2.Controls.Add(dateTimePicker2);
            tabPage2.Controls.Add(comboBox2);
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(label4);
            tabPage2.Controls.Add(label3);
            tabPage2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabPage2.ForeColor = Color.FromArgb(90, 122, 101);
            tabPage2.Location = new Point(4, 44);
            tabPage2.Margin = new Padding(4, 4, 4, 4);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(4, 4, 4, 4);
            tabPage2.Size = new Size(1814, 647);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Add/Edit Customer";
            tabPage2.UseVisualStyleBackColor = true;
            tabPage2.Click += tabPage2_Click;
            // 
            // txtaddress
            // 
<<<<<<< HEAD
            txtaddress.Location = new Point(28, 171);
            txtaddress.Name = "txtaddress";
            txtaddress.Size = new Size(1339, 27);
=======
            txtaddress.Location = new Point(35, 214);
            txtaddress.Margin = new Padding(4, 4, 4, 4);
            txtaddress.Name = "txtaddress";
            txtaddress.Size = new Size(1673, 31);
>>>>>>> 09bb5081b2e0a811d54a43d84e4e8e8d9230fefd
            txtaddress.TabIndex = 35;
            // 
            // txtcontact
            // 
<<<<<<< HEAD
            txtcontact.Location = new Point(799, 107);
            txtcontact.Name = "txtcontact";
            txtcontact.Size = new Size(568, 27);
=======
            txtcontact.Location = new Point(999, 134);
            txtcontact.Margin = new Padding(4, 4, 4, 4);
            txtcontact.Name = "txtcontact";
            txtcontact.Size = new Size(709, 31);
>>>>>>> 09bb5081b2e0a811d54a43d84e4e8e8d9230fefd
            txtcontact.TabIndex = 34;
            // 
            // txtemail
            // 
<<<<<<< HEAD
            txtemail.Location = new Point(28, 107);
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(568, 27);
=======
            txtemail.Location = new Point(35, 134);
            txtemail.Margin = new Padding(4, 4, 4, 4);
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(709, 31);
>>>>>>> 09bb5081b2e0a811d54a43d84e4e8e8d9230fefd
            txtemail.TabIndex = 33;
            // 
            // txtLname
            // 
<<<<<<< HEAD
            txtLname.Location = new Point(799, 39);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(568, 27);
=======
            txtLname.Location = new Point(999, 49);
            txtLname.Margin = new Padding(4, 4, 4, 4);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(709, 31);
>>>>>>> 09bb5081b2e0a811d54a43d84e4e8e8d9230fefd
            txtLname.TabIndex = 32;
            // 
            // txtFname
            // 
<<<<<<< HEAD
            txtFname.Location = new Point(29, 39);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(568, 27);
=======
            txtFname.Location = new Point(36, 49);
            txtFname.Margin = new Padding(4, 4, 4, 4);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(709, 31);
>>>>>>> 09bb5081b2e0a811d54a43d84e4e8e8d9230fefd
            txtFname.TabIndex = 31;
            // 
            // savecustomer
            // 
            savecustomer.BackColor = Color.FromArgb(26, 92, 56);
            savecustomer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            savecustomer.ForeColor = Color.White;
            savecustomer.Location = new Point(1585, 554);
            savecustomer.Margin = new Padding(4, 4, 4, 4);
            savecustomer.Name = "savecustomer";
            savecustomer.Size = new Size(196, 52);
            savecustomer.TabIndex = 30;
            savecustomer.Text = "Save Customer";
            savecustomer.UseVisualStyleBackColor = false;
            // 
            // delcustomer
            // 
            delcustomer.BackColor = Color.FromArgb(192, 57, 43);
            delcustomer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            delcustomer.ForeColor = Color.White;
            delcustomer.Location = new Point(1441, 554);
            delcustomer.Margin = new Padding(4, 4, 4, 4);
            delcustomer.Name = "delcustomer";
            delcustomer.Size = new Size(136, 52);
            delcustomer.TabIndex = 29;
            delcustomer.Text = "Delete";
            delcustomer.UseVisualStyleBackColor = false;
            // 
            // reset
            // 
            reset.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            reset.Location = new Point(1316, 554);
            reset.Margin = new Padding(4, 4, 4, 4);
            reset.Name = "reset";
            reset.Size = new Size(118, 52);
            reset.TabIndex = 28;
            reset.Text = "Reset";
            reset.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Font = new Font("Segoe UI", 7F);
            checkBox4.Location = new Point(304, 492);
            checkBox4.Margin = new Padding(4, 4, 4, 4);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(97, 23);
            checkBox4.TabIndex = 27;
            checkBox4.Text = "Whatsapp";
            checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Font = new Font("Segoe UI", 7F);
            checkBox2.Location = new Point(55, 492);
            checkBox2.Margin = new Padding(4, 4, 4, 4);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(67, 23);
            checkBox2.TabIndex = 25;
            checkBox2.Text = "Email";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("Segoe UI", 7F);
            checkBox1.Location = new Point(184, 492);
            checkBox1.Margin = new Padding(4, 4, 4, 4);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(66, 23);
            checkBox1.TabIndex = 24;
            checkBox1.Text = "SMS ";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F);
            label12.Location = new Point(35, 451);
            label12.Margin = new Padding(4, 0, 4, 0);
            label12.Name = "label12";
            label12.Size = new Size(190, 25);
            label12.TabIndex = 23;
            label12.Text = "Notification Prefrences";
            label12.Click += label12_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F);
            label11.Location = new Point(35, 375);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(131, 25);
            label11.TabIndex = 22;
            label11.Text = "Customer Type";
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Font = new Font("Segoe UI", 7F);
            radioButton4.Location = new Point(506, 411);
            radioButton4.Margin = new Padding(4, 4, 4, 4);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(111, 23);
            radioButton4.TabIndex = 20;
            radioButton4.TabStop = true;
            radioButton4.Text = "Government";
            radioButton4.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Font = new Font("Segoe UI", 7F);
            radioButton3.Location = new Point(350, 411);
            radioButton3.Margin = new Padding(4, 4, 4, 4);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(91, 23);
            radioButton3.TabIndex = 19;
            radioButton3.TabStop = true;
            radioButton3.Text = "Industrial";
            radioButton3.UseVisualStyleBackColor = true;
            radioButton3.CheckedChanged += radioButton3_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("Segoe UI", 7F);
            radioButton2.Location = new Point(184, 411);
            radioButton2.Margin = new Padding(4, 4, 4, 4);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(106, 23);
            radioButton2.TabIndex = 18;
            radioButton2.TabStop = true;
            radioButton2.Text = "Commercial";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Segoe UI", 7F);
            radioButton1.Location = new Point(36, 411);
            radioButton1.Margin = new Padding(4, 4, 4, 4);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(99, 23);
            radioButton1.TabIndex = 17;
            radioButton1.TabStop = true;
            radioButton1.Text = "Residential";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(999, 316);
            dateTimePicker2.Margin = new Padding(4, 4, 4, 4);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(644, 31);
            dateTimePicker2.TabIndex = 16;
            dateTimePicker2.Value = new DateTime(2026, 5, 25, 23, 59, 59, 0);
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(36, 315);
            comboBox2.Margin = new Padding(4, 4, 4, 4);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(713, 33);
            comboBox2.TabIndex = 14;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(999, 271);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
<<<<<<< HEAD
            label9.Size = new Size(132, 20);
=======
            label9.Size = new Size(148, 25);
>>>>>>> 09bb5081b2e0a811d54a43d84e4e8e8d9230fefd
            label9.TabIndex = 13;
            label9.Text = "Registration Date";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(36, 271);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
<<<<<<< HEAD
            label8.Size = new Size(36, 20);
=======
            label8.Size = new Size(42, 25);
>>>>>>> 09bb5081b2e0a811d54a43d84e4e8e8d9230fefd
            label8.TabIndex = 12;
            label8.Text = "City";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(36, 185);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
<<<<<<< HEAD
            label7.Size = new Size(112, 20);
=======
            label7.Size = new Size(127, 25);
>>>>>>> 09bb5081b2e0a811d54a43d84e4e8e8d9230fefd
            label7.TabIndex = 11;
            label7.Text = "Street Address";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(999, 105);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
<<<<<<< HEAD
            label6.Size = new Size(115, 20);
=======
            label6.Size = new Size(132, 25);
>>>>>>> 09bb5081b2e0a811d54a43d84e4e8e8d9230fefd
            label6.TabIndex = 10;
            label6.Text = "Phone Number";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(40, 105);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
<<<<<<< HEAD
            label5.Size = new Size(108, 20);
=======
            label5.Size = new Size(124, 25);
>>>>>>> 09bb5081b2e0a811d54a43d84e4e8e8d9230fefd
            label5.TabIndex = 9;
            label5.Text = "Email Address";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(999, 20);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
<<<<<<< HEAD
            label4.Size = new Size(84, 20);
=======
            label4.Size = new Size(95, 25);
>>>>>>> 09bb5081b2e0a811d54a43d84e4e8e8d9230fefd
            label4.TabIndex = 8;
            label4.Text = "Last Name";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 20);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
<<<<<<< HEAD
            label3.Size = new Size(86, 20);
=======
            label3.Size = new Size(97, 25);
>>>>>>> 09bb5081b2e0a811d54a43d84e4e8e8d9230fefd
            label3.TabIndex = 7;
            label3.Text = "First Name";
            // 
            // CustomerUI
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1852, 1050);
            Controls.Add(tabControl1);
            Controls.Add(viewcustomers);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(4, 4, 4, 4);
            Name = "CustomerUI";
            Text = "CustomerUI";
            Load += CustomerUI_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Button viewcustomers;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TextBox textBox1;
        private Button button2;
        private Button button1;
        private ComboBox comboBox1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn edit;
        private DataGridViewTextBoxColumn del;
        private DataGridViewTextBoxColumn name;
        private DataGridViewTextBoxColumn email;
        private DataGridViewTextBoxColumn phone;
        private DataGridViewTextBoxColumn city;
        private DataGridViewTextBoxColumn properties;
        private DataGridViewTextBoxColumn time;
        private Label label4;
        private Label label3;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private DateTimePicker dateTimePicker2;
        private ComboBox comboBox2;
        private RadioButton radioButton4;
        private RadioButton radioButton3;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Label label11;
        private CheckBox checkBox4;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private Label label12;
        private Button savecustomer;
        private Button delcustomer;
        private Button reset;
        private TextBox txtaddress;
        private TextBox txtcontact;
        private TextBox txtemail;
        private TextBox txtLname;
        private TextBox txtFname;
    }
}