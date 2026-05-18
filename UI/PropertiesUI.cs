using System.Windows.Forms;

namespace FinalProject_G29.UI
{
    public partial class PropertiesUI : Form
    {
        string selectedFilePath = "";

        public PropertiesUI()
        {
            InitializeComponent();
            ApplyEmbeddedLayout();
        }

        private void ApplyEmbeddedLayout()
        {
            EmbeddedPageHelper.ApplyStandardLayout(
                this, tabControl1, "Properties", "Manage property records",
                label1, label2);

            tabPage1.Controls.Remove(dataGridView1);
            tabPage1.Controls.Remove(searchproperty);
            tabPage1.Controls.Remove(comboBox1);
            tabPage1.Controls.Remove(addpropertybtn);
            tabPage1.Controls.Remove(propertiestypecmb);

            if (dataGridView1.Columns.Contains("actions"))
                dataGridView1.Columns.Remove("actions");

            var btnNew = SimUiHelper.CreateToolbarButton("+ Add Property", primary: true);
            btnNew.Click += (_, _) => tabControl1.SelectedIndex = 1;

            propertiestypecmb.Width = 160;
            propertiestypecmb.Margin = new Padding(0, 0, 8, 0);
            SimUiHelper.StylePrimaryButton(addpropertybtn, "+ Add Property");
            addpropertybtn.Size = new Size(120, 34);
            addpropertybtn.Margin = new Padding(0, 0, 8, 0);
            addpropertybtn.Click += (_, _) => tabControl1.SelectedIndex = 1;

            EmbeddedPageHelper.SetupListTab(
                tabPage1, dataGridView1,
                new Control[] { propertiestypecmb, btnNew },
                tabControl1);
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void tabPage2_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void radioButton4_CheckedChanged(object sender, EventArgs e) { }

        private void label8_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Documents (*.pdf;*.jpg;*.png)|*.pdf;*.jpg;*.png"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = ofd.FileName;
                label8.Text = "📄 " + Path.GetFileName(selectedFilePath);
                label8.ForeColor = Color.DarkGreen;
            }
        }

        private void pnlUpload_Paint(object sender, PaintEventArgs e)
        {
            using var p = new Pen(Color.FromArgb(0, 62, 41), 1);
            p.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            e.Graphics.DrawRectangle(p, 0, 0, pnlUpload.Width - 1, pnlUpload.Height - 1);
        }

        private void button1_Click(object sender, EventArgs e) { }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath)) return;
            string folder = Path.Combine(Application.StartupPath, "Uploads");
            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
            string destFile = Path.Combine(folder, Path.GetFileName(selectedFilePath));
            File.Copy(selectedFilePath, destFile, true);
            MessageBox.Show("Property saved and file uploaded to: " + folder);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void PrpertiesUI_Load(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                dataGridView1.Rows.Add("PR-001", "Ahmed Raza", "Flat", "120", "Single Phase", "31.5204, 74.3587");
                dataGridView1.Rows.Add("PR-002", "Sara Khan", "Pitched", "85", "Three Phase", "24.8607, 67.0011");
            }
            SimUiHelper.FillActionCells(dataGridView1);
        }
    }
}
