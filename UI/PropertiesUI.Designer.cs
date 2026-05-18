namespace FinalProject_G29.UI
{
    partial class PropertiesUI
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            propertiestypecmb = new ComboBox();
            dataGridView1 = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            Customer = new DataGridViewTextBoxColumn();
            rooftype = new DataGridViewTextBoxColumn();
            area = new DataGridViewTextBoxColumn();
            connectiontype = new DataGridViewTextBoxColumn();
            location = new DataGridViewTextBoxColumn();
            actions = new DataGridViewTextBoxColumn();
            addpropertybtn = new Button();
            comboBox1 = new ComboBox();
            searchproperty = new TextBox();
            tabPage2 = new TabPage();
            roundedPanel2 = new RoundedPanel();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            roundedPanel1 = new RoundedPanel();
            panel1 = new Panel();
            pnlUpload = new Panel();
            label8 = new Label();
            label7 = new Label();
            radioButton4 = new RadioButton();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            label5 = new Label();
            label3 = new Label();
            comboBox2 = new ComboBox();
            label4 = new Label();
            comboBox3 = new ComboBox();
            label6 = new Label();
            panel2 = new Panel();
            textBox1 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            openFileDialog1 = new OpenFileDialog();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabPage2.SuspendLayout();
            roundedPanel2.SuspendLayout();
            roundedPanel1.SuspendLayout();
            panel1.SuspendLayout();
            pnlUpload.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.ItemSize = new Size(150, 40);
            tabControl1.Location = new Point(12, 79);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1458, 762);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.TabIndex = 7;
            tabControl1.Tag = "";
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(propertiestypecmb);
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Controls.Add(addpropertybtn);
            tabPage1.Controls.Add(comboBox1);
            tabPage1.Controls.Add(searchproperty);
            tabPage1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabPage1.ForeColor = Color.FromArgb(90, 122, 101);
            tabPage1.Location = new Point(4, 44);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1450, 714);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Property List";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // propertiestypecmb
            // 
            propertiestypecmb.FormattingEnabled = true;
            propertiestypecmb.Location = new Point(1114, 23);
            propertiestypecmb.Name = "propertiestypecmb";
            propertiestypecmb.Size = new Size(160, 28);
            propertiestypecmb.TabIndex = 9;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { id, Customer, rooftype, area, connectiontype, location, actions });
            dataGridView1.Location = new Point(20, 78);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1412, 409);
            dataGridView1.TabIndex = 8;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // id
            // 
            id.HeaderText = "#";
            id.MinimumWidth = 6;
            id.Name = "id";
            // 
            // Customer
            // 
            Customer.HeaderText = "CUSTOMER";
            Customer.MinimumWidth = 6;
            Customer.Name = "Customer";
            // 
            // rooftype
            // 
            rooftype.HeaderText = "ROOF TYPE";
            rooftype.MinimumWidth = 6;
            rooftype.Name = "rooftype";
            // 
            // area
            // 
            area.HeaderText = "ROOF AREA (m.sqr)";
            area.MinimumWidth = 6;
            area.Name = "area";
            // 
            // connectiontype
            // 
            connectiontype.HeaderText = "GRID CONNECTION";
            connectiontype.MinimumWidth = 6;
            connectiontype.Name = "connectiontype";
            // 
            // location
            // 
            location.HeaderText = "LOCATION";
            location.MinimumWidth = 6;
            location.Name = "location";
            // 
            // actions
            // 
            actions.HeaderText = "ACTIONS";
            actions.MinimumWidth = 6;
            actions.Name = "actions";
            // 
            // addpropertybtn
            // 
            addpropertybtn.BackColor = Color.FromArgb(26, 92, 56);
            addpropertybtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addpropertybtn.ForeColor = Color.White;
            addpropertybtn.Location = new Point(1303, 18);
            addpropertybtn.Name = "addpropertybtn";
            addpropertybtn.Size = new Size(129, 36);
            addpropertybtn.TabIndex = 7;
            addpropertybtn.Text = "Add Property";
            addpropertybtn.UseVisualStyleBackColor = false;
            // 
            // comboBox1
            // 
            comboBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.FormattingEnabled = true;
            comboBox1.ItemHeight = 20;
            comboBox1.Location = new Point(2266, 26);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(130, 28);
            comboBox1.TabIndex = 5;
            // 
            // searchproperty
            // 
            searchproperty.Location = new Point(20, 23);
            searchproperty.Name = "searchproperty";
            searchproperty.Size = new Size(265, 27);
            searchproperty.TabIndex = 4;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(242, 245, 243);
            tabPage2.Controls.Add(roundedPanel2);
            tabPage2.Controls.Add(roundedPanel1);
            tabPage2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabPage2.ForeColor = Color.FromArgb(90, 122, 101);
            tabPage2.Location = new Point(4, 44);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1450, 714);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Add/Edit Property";
            tabPage2.Click += tabPage2_Click;
            // 
            // roundedPanel2
            // 
            roundedPanel2.BackColor = Color.White;
            roundedPanel2.Controls.Add(button3);
            roundedPanel2.Controls.Add(button2);
            roundedPanel2.Controls.Add(button1);
            roundedPanel2.CornerRadius = 40;
            roundedPanel2.ForeColor = Color.White;
            roundedPanel2.Location = new Point(36, 568);
            roundedPanel2.Name = "roundedPanel2";
            roundedPanel2.Size = new Size(1385, 97);
            roundedPanel2.TabIndex = 1;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(26, 92, 56);
            button3.Location = new Point(1228, 35);
            button3.Name = "button3";
            button3.Size = new Size(143, 38);
            button3.TabIndex = 2;
            button3.Text = "Save Property";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Location = new Point(1100, 35);
            button2.Name = "button2";
            button2.Size = new Size(122, 38);
            button2.TabIndex = 1;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            button1.ForeColor = Color.FromArgb(26, 92, 56);
            button1.Location = new Point(981, 35);
            button1.Name = "button1";
            button1.Size = new Size(94, 38);
            button1.TabIndex = 0;
            button1.Text = "Reset";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // roundedPanel1
            // 
            roundedPanel1.Controls.Add(panel1);
            roundedPanel1.CornerRadius = 40;
            roundedPanel1.Location = new Point(30, 32);
            roundedPanel1.Name = "roundedPanel1";
            roundedPanel1.Size = new Size(1391, 516);
            roundedPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(pnlUpload);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(radioButton4);
            panel1.Controls.Add(radioButton3);
            panel1.Controls.Add(radioButton2);
            panel1.Controls.Add(radioButton1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(comboBox2);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(comboBox3);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1391, 516);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // pnlUpload
            // 
            pnlUpload.BackColor = Color.FromArgb(240, 248, 245);
            pnlUpload.Controls.Add(label8);
            pnlUpload.Cursor = Cursors.Hand;
            pnlUpload.Location = new Point(30, 464);
            pnlUpload.Name = "pnlUpload";
            pnlUpload.Size = new Size(450, 28);
            pnlUpload.TabIndex = 23;
            pnlUpload.Paint += pnlUpload_Paint;
            // 
            // label8
            // 
            label8.Dock = DockStyle.Fill;
            label8.Location = new Point(0, 0);
            label8.Name = "label8";
            label8.Size = new Size(450, 28);
            label8.TabIndex = 0;
            label8.Text = "Upload Attachment";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            label8.Click += label8_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F);
            label7.Location = new Point(20, 290);
            label7.Name = "label7";
            label7.Size = new Size(119, 20);
            label7.TabIndex = 22;
            label7.Text = "Connection Type";
            // 
            // radioButton4
            // 
            radioButton4.AutoSize = true;
            radioButton4.Font = new Font("Segoe UI", 8F);
            radioButton4.Location = new Point(30, 417);
            radioButton4.Name = "radioButton4";
            radioButton4.Size = new Size(71, 23);
            radioButton4.TabIndex = 21;
            radioButton4.TabStop = true;
            radioButton4.Text = "Hybrid";
            radioButton4.UseVisualStyleBackColor = true;
            radioButton4.CheckedChanged += radioButton4_CheckedChanged;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Font = new Font("Segoe UI", 8F);
            radioButton3.Location = new Point(30, 387);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(79, 23);
            radioButton3.TabIndex = 20;
            radioButton3.TabStop = true;
            radioButton3.Text = "Off Grid";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Font = new Font("Segoe UI", 8F);
            radioButton2.Location = new Point(30, 357);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(104, 23);
            radioButton2.TabIndex = 19;
            radioButton2.TabStop = true;
            radioButton2.Text = "Three Phase";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Font = new Font("Segoe UI", 8F);
            radioButton1.Location = new Point(30, 327);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(106, 23);
            radioButton1.TabIndex = 18;
            radioButton1.TabStop = true;
            radioButton1.Text = "Single Phase";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(0, 62, 41);
            label5.Location = new Point(13, 11);
            label5.Name = "label5";
            label5.Size = new Size(140, 23);
            label5.TabIndex = 15;
            label5.Text = "Property Details";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.Location = new Point(19, 55);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 13;
            label3.Text = "Customer";
            // 
            // comboBox2
            // 
            comboBox2.BackColor = Color.White;
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.FlatStyle = FlatStyle.Flat;
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(19, 89);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(397, 28);
            comboBox2.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F);
            label4.Location = new Point(19, 139);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 14;
            label4.Text = "Roof Type";
            label4.Click += label4_Click;
            // 
            // comboBox3
            // 
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.FlatStyle = FlatStyle.Flat;
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(13, 172);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(403, 28);
            comboBox3.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F);
            label6.Location = new Point(20, 213);
            label6.Name = "label6";
            label6.Size = new Size(156, 20);
            label6.TabIndex = 17;
            label6.Text = "Roof Area (Meter sqr.)";
            label6.Click += label6_Click;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(textBox1);
            panel2.Location = new Point(20, 246);
            panel2.Name = "panel2";
            panel2.Size = new Size(440, 30);
            panel2.TabIndex = 16;
            // 
            // textBox1
            // 
            textBox1.Dock = DockStyle.Fill;
            textBox1.Location = new Point(0, 0);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(438, 27);
            textBox1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkGreen;
            label2.Location = new Point(12, 40);
            label2.Name = "label2";
            label2.Size = new Size(187, 20);
            label2.TabIndex = 5;
            label2.Text = "Manage Property Records";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(125, 31);
            label1.TabIndex = 4;
            label1.Text = "Properties";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // PrpertiesUI
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1482, 853);
            Controls.Add(tabControl1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "PrpertiesUI";
            Text = "PrpertiesUI";
            Load += PrpertiesUI_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabPage2.ResumeLayout(false);
            roundedPanel2.ResumeLayout(false);
            roundedPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlUpload.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private DataGridView dataGridView1;
        private Button addpropertybtn;
        private ComboBox comboBox1;
        private TextBox searchproperty;
        private TabPage tabPage2;
        private Label label2;
        private Label label1;
        private ComboBox propertiestypecmb;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn Customer;
        private DataGridViewTextBoxColumn rooftype;
        private DataGridViewTextBoxColumn area;
        private DataGridViewTextBoxColumn connectiontype;
        private DataGridViewTextBoxColumn location;
        private DataGridViewTextBoxColumn actions;
        private RoundedPanel roundedPanel1;
        private Panel panel1;
        private Label label5;
        private Label label3;
        private Label label4;
        private Label label6;
        private Panel panel2;
        private TextBox textBox1;
        private RadioButton radioButton1;
        private ComboBox comboBox2;
        private ComboBox comboBox3;
        private RadioButton radioButton4;
        private RadioButton radioButton3;
        private RadioButton radioButton2;
        private Label label7;
        private OpenFileDialog openFileDialog1;
        private Panel pnlUpload;
        private Label label8;
        private RoundedPanel roundedPanel2;
        private Button button3;
        private Button button2;
        private Button button1;
    }
}