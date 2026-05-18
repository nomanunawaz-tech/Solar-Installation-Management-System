using System.Windows.Forms;

namespace FinalProject_G29.UI
{
    public partial class CustomerUI : Form
    {
        public CustomerUI()
        {
            InitializeComponent();
            ApplyEmbeddedLayout();
        }

        private void ApplyEmbeddedLayout()
        {
            EmbeddedPageHelper.ApplyStandardLayout(
                this, tabControl1, "Customers", "Manage customer records",
                label1, label2, viewcustomers);

            tabPage1.Controls.Remove(dataGridView1);
            tabPage1.Controls.Remove(textBox1);
            tabPage1.Controls.Remove(comboBox1);
            tabPage1.Controls.Remove(button1);
            tabPage1.Controls.Remove(button2);

            if (dataGridView1.Columns.Contains("edit"))
                dataGridView1.Columns.Remove("edit");
            if (dataGridView1.Columns.Contains("del"))
                dataGridView1.Columns.Remove("del");

            var btnNew = SimUiHelper.CreateToolbarButton("+ New Customer", primary: true);
            btnNew.Click += (_, _) => tabControl1.SelectedIndex = 1;

            comboBox1.Width = 150;
            comboBox1.Margin = new Padding(0, 0, 8, 0);
            button1.Text = "Export";
            SimUiHelper.StyleSecondaryButton(button1, "Export");
            button1.Size = new Size(90, 34);
            button1.Margin = new Padding(0, 0, 8, 0);

            var btnExport = SimUiHelper.CreateToolbarButton("Export");
            EmbeddedPageHelper.SetupListTab(
                tabPage1, dataGridView1,
                new Control[] { comboBox1, btnNew, btnExport },
                tabControl1);
        }

        private void CustomerUI_Load(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                dataGridView1.Rows.Add("CU-001", "Ahmed Raza", "ahmed@email.com", "0321-1234567", "Lahore", "2", "Jan 2024");
                dataGridView1.Rows.Add("CU-002", "Sara Khan", "sara@email.com", "0333-9876543", "Karachi", "1", "Feb 2024");
            }
            SimUiHelper.FillActionCells(dataGridView1);
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void radioButton3_CheckedChanged(object sender, EventArgs e) { }
        private void tabPage2_Click(object sender, EventArgs e) { }
        private void label12_Click(object sender, EventArgs e) { }
    }
}
