namespace FinalProject_G29.UI
{
    partial class InstallationUI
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
            panel2 = new Panel();
            label1 = new Label();
            label2 = new Label();
            tabControl1 = new TabControl();
            List = new TabPage();
            dataGridView1 = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            edit = new DataGridViewTextBoxColumn();
            del = new DataGridViewTextBoxColumn();
            name = new DataGridViewTextBoxColumn();
            email = new DataGridViewTextBoxColumn();
            phone = new DataGridViewTextBoxColumn();
            city = new DataGridViewImageColumn();
            tabPage1 = new TabPage();
            panel3 = new Panel();
            panel6 = new Panel();
            label15 = new Label();
            label16 = new Label();
            panel5 = new Panel();
            label13 = new Label();
            label14 = new Label();
            panel4 = new Panel();
            label12 = new Label();
            label11 = new Label();
            panel1 = new Panel();
            checkBox6 = new CheckBox();
            checkBox5 = new CheckBox();
            checkBox4 = new CheckBox();
            checkBox3 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox1 = new CheckBox();
            label10 = new Label();
            radioButton3 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            label9 = new Label();
            comboBox2 = new ComboBox();
            dateTimePicker2 = new DateTimePicker();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            comboBox1 = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            panel2.SuspendLayout();
            tabControl1.SuspendLayout();
            List.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabPage1.SuspendLayout();
            panel3.SuspendLayout();
            panel6.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(label1);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1852, 127);
            panel2.TabIndex = 4;
            panel2.Paint += panel2_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 35);
            label1.Name = "label1";
            label1.Size = new Size(154, 32);
            label1.TabIndex = 0;
            label1.Text = "Installations";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(26, 92, 56);
            label2.Location = new Point(12, 79);
            label2.Name = "label2";
            label2.Size = new Size(273, 25);
            label2.TabIndex = 1;
            label2.Text = "Manage solar installation records";
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(List);
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 127);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1852, 923);
            tabControl1.TabIndex = 5;
            // 
            // List
            // 
            List.BackColor = Color.White;
            List.Controls.Add(dataGridView1);
            List.Location = new Point(4, 34);
            List.Name = "List";
            List.Padding = new Padding(3);
            List.Size = new Size(1844, 885);
            List.TabIndex = 1;
            List.Text = "List";
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeight = 40;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { id, edit, del, name, email, phone, city });
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(0, 4);
            dataGridView1.Margin = new Padding(4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1762, 540);
            dataGridView1.TabIndex = 9;
            // 
            // id
            // 
            id.HeaderText = "#";
            id.MinimumWidth = 6;
            id.Name = "id";
            // 
            // edit
            // 
            edit.HeaderText = "PROPERTY";
            edit.MinimumWidth = 6;
            edit.Name = "edit";
            // 
            // del
            // 
            del.HeaderText = "CAPACITY";
            del.MinimumWidth = 6;
            del.Name = "del";
            // 
            // name
            // 
            name.HeaderText = "TOTAL COST";
            name.MinimumWidth = 6;
            name.Name = "name";
            // 
            // email
            // 
            email.HeaderText = "WARRANTY EXPIRY";
            email.MinimumWidth = 6;
            email.Name = "email";
            // 
            // phone
            // 
            phone.HeaderText = "STATUS";
            phone.MinimumWidth = 6;
            phone.Name = "phone";
            // 
            // city
            // 
            city.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
            city.HeaderText = "ACTIONS";
            city.Image = Properties.Resources.eye;
            city.ImageLayout = DataGridViewImageCellLayout.Zoom;
            city.MinimumWidth = 6;
            city.Name = "city";
            city.Resizable = DataGridViewTriState.True;
            city.SortMode = DataGridViewColumnSortMode.Automatic;
            city.Width = 122;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(panel3);
            tabPage1.Controls.Add(panel1);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1844, 885);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Add / Edit Installations";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(panel6);
            panel3.Controls.Add(panel5);
            panel3.Controls.Add(panel4);
            panel3.Location = new Point(974, 46);
            panel3.Name = "panel3";
            panel3.Size = new Size(633, 540);
            panel3.TabIndex = 5;
            // 
            // panel6
            // 
            panel6.BackColor = Color.FromArgb(244, 246, 243);
            panel6.Controls.Add(label15);
            panel6.Controls.Add(label16);
            panel6.Location = new Point(114, 331);
            panel6.Name = "panel6";
            panel6.Size = new Size(405, 104);
            panel6.TabIndex = 2;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.FromArgb(214, 137, 16);
            label15.Location = new Point(14, 50);
            label15.Name = "label15";
            label15.Size = new Size(140, 32);
            label15.TabIndex = 5;
            label15.Text = "~ 3.9 years";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.ForeColor = Color.FromArgb(26, 92, 56);
            label16.Location = new Point(14, 13);
            label16.Name = "label16";
            label16.Size = new Size(131, 25);
            label16.TabIndex = 4;
            label16.Text = "Payback Period";
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(244, 246, 243);
            panel5.Controls.Add(label13);
            panel5.Controls.Add(label14);
            panel5.Location = new Point(114, 202);
            panel5.Name = "panel5";
            panel5.Size = new Size(405, 104);
            panel5.TabIndex = 1;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.FromArgb(30, 132, 73);
            label13.Location = new Point(14, 50);
            label13.Name = "label13";
            label13.Size = new Size(159, 32);
            label13.TabIndex = 5;
            label13.Text = "PKR 219,000";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.ForeColor = Color.FromArgb(26, 92, 56);
            label14.Location = new Point(14, 13);
            label14.Name = "label14";
            label14.Size = new Size(165, 25);
            label14.TabIndex = 4;
            label14.Text = "Est. Annual Savings";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(244, 246, 243);
            panel4.Controls.Add(label12);
            panel4.Controls.Add(label11);
            panel4.Location = new Point(112, 77);
            panel4.Name = "panel4";
            panel4.Size = new Size(405, 104);
            panel4.TabIndex = 0;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.ForeColor = Color.FromArgb(26, 92, 56);
            label12.Location = new Point(14, 50);
            label12.Name = "label12";
            label12.Size = new Size(173, 32);
            label12.TabIndex = 5;
            label12.Text = "~ 14,600 kWh";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.ForeColor = Color.FromArgb(26, 92, 56);
            label11.Location = new Point(14, 13);
            label11.Name = "label11";
            label11.Size = new Size(190, 25);
            label11.TabIndex = 4;
            label11.Text = "Est. Annual Generation";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(checkBox6);
            panel1.Controls.Add(checkBox5);
            panel1.Controls.Add(checkBox4);
            panel1.Controls.Add(checkBox3);
            panel1.Controls.Add(checkBox2);
            panel1.Controls.Add(checkBox1);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(radioButton3);
            panel1.Controls.Add(radioButton2);
            panel1.Controls.Add(radioButton1);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(comboBox2);
            panel1.Controls.Add(dateTimePicker2);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Location = new Point(3, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(901, 628);
            panel1.TabIndex = 4;
            // 
            // checkBox6
            // 
            checkBox6.AutoSize = true;
            checkBox6.Location = new Point(702, 578);
            checkBox6.Name = "checkBox6";
            checkBox6.Size = new Size(193, 29);
            checkBox6.TabIndex = 24;
            checkBox6.Text = "Remote Monitoring";
            checkBox6.UseVisualStyleBackColor = true;
            // 
            // checkBox5
            // 
            checkBox5.AutoSize = true;
            checkBox5.Location = new Point(546, 578);
            checkBox5.Name = "checkBox5";
            checkBox5.Size = new Size(142, 29);
            checkBox5.TabIndex = 23;
            checkBox5.Text = "Net Metering";
            checkBox5.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Location = new Point(389, 578);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(159, 29);
            checkBox4.TabIndex = 22;
            checkBox4.Text = "Battery Storage";
            checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Location = new Point(230, 578);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(149, 29);
            checkBox3.TabIndex = 21;
            checkBox3.Text = "Inverter Setup";
            checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Location = new Point(9, 578);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(170, 29);
            checkBox2.TabIndex = 20;
            checkBox2.Text = "Panel Installation";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(0, 0);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(121, 29);
            checkBox1.TabIndex = 19;
            checkBox1.Text = "checkBox1";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.ForeColor = Color.FromArgb(26, 92, 56);
            label10.Location = new Point(9, 522);
            label10.Name = "label10";
            label10.Size = new Size(148, 25);
            label10.TabIndex = 18;
            label10.Text = "Included Services";
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(377, 450);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(91, 29);
            radioButton3.TabIndex = 17;
            radioButton3.TabStop = true;
            radioButton3.Text = "Hybrid";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(210, 450);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(103, 29);
            radioButton2.TabIndex = 16;
            radioButton2.TabStop = true;
            radioButton2.Text = "Off-Grid";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(55, 450);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(101, 29);
            radioButton1.TabIndex = 15;
            radioButton1.TabStop = true;
            radioButton1.Text = "On-Grid";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.FromArgb(26, 92, 56);
            label9.Location = new Point(9, 410);
            label9.Name = "label9";
            label9.Size = new Size(140, 25);
            label9.TabIndex = 14;
            label9.Text = "Installation Type";
            // 
            // comboBox2
            // 
            comboBox2.Font = new Font("Segoe UI", 9F);
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(532, 321);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(341, 33);
            comboBox2.TabIndex = 13;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Font = new Font("Segoe UI", 9F);
            dateTimePicker2.Location = new Point(8, 323);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(448, 31);
            dateTimePicker2.TabIndex = 12;
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 9F);
            textBox2.Location = new Point(532, 180);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(341, 31);
            textBox2.TabIndex = 11;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 9F);
            textBox1.Location = new Point(8, 180);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(448, 31);
            textBox1.TabIndex = 10;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Segoe UI", 9F);
            dateTimePicker1.Location = new Point(532, 68);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(341, 31);
            dateTimePicker1.TabIndex = 9;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 9F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(8, 68);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(448, 33);
            comboBox1.TabIndex = 8;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.FromArgb(26, 92, 56);
            label8.Location = new Point(532, 271);
            label8.Name = "label8";
            label8.Size = new Size(73, 25);
            label8.TabIndex = 7;
            label8.Text = "Status *";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.FromArgb(26, 92, 56);
            label7.Location = new Point(8, 271);
            label7.Name = "label7";
            label7.Size = new Size(135, 25);
            label7.TabIndex = 6;
            label7.Text = "Warranty Expiry";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(26, 92, 56);
            label6.Location = new Point(531, 146);
            label6.Name = "label6";
            label6.Size = new Size(136, 25);
            label6.TabIndex = 5;
            label6.Text = "Total Cost (PKR)";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(26, 92, 56);
            label5.Location = new Point(8, 146);
            label5.Name = "label5";
            label5.Size = new Size(196, 25);
            label5.TabIndex = 4;
            label5.Text = "System Capacity (KW) *";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(26, 92, 56);
            label4.Location = new Point(531, 30);
            label4.Name = "label4";
            label4.Size = new Size(153, 25);
            label4.TabIndex = 3;
            label4.Text = "Installation Date *";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(26, 92, 56);
            label3.Location = new Point(8, 30);
            label3.Name = "label3";
            label3.Size = new Size(93, 25);
            label3.TabIndex = 2;
            label3.Text = "Property *";
            // 
            // InstallationUI
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1852, 1050);
            Controls.Add(tabControl1);
            Controls.Add(panel2);
            Name = "InstallationUI";
            Text = "temporary";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tabControl1.ResumeLayout(false);
            List.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabPage1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Label label1;
        private Label label2;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage List;
        private Panel panel1;
        private CheckBox checkBox6;
        private CheckBox checkBox5;
        private CheckBox checkBox4;
        private CheckBox checkBox3;
        private CheckBox checkBox2;
        private CheckBox checkBox1;
        private Label label10;
        private RadioButton radioButton3;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Label label9;
        private ComboBox comboBox2;
        private DateTimePicker dateTimePicker2;
        private TextBox textBox2;
        private TextBox textBox1;
        private DateTimePicker dateTimePicker1;
        private ComboBox comboBox1;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Panel panel3;
        private Panel panel6;
        private Label label15;
        private Label label16;
        private Panel panel5;
        private Label label13;
        private Label label14;
        private Panel panel4;
        private Label label12;
        private Label label11;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn edit;
        private DataGridViewTextBoxColumn del;
        private DataGridViewTextBoxColumn name;
        private DataGridViewTextBoxColumn email;
        private DataGridViewTextBoxColumn phone;
        private DataGridViewImageColumn city;
    }
}