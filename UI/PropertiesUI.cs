using FinalProject_G29.BL;
using FinalProject_G29.Models;

namespace FinalProject_G29.UI
{
    public partial class PropertiesUI : Form
    {
        private readonly PropertyBL _propertyBl = new();
        private readonly CustomerBL _customerBl = new();
        private int _editId;

        public PropertiesUI()
        {
            InitializeComponent();
            ApplyEmbeddedLayout();
            comboBox3.Items.AddRange(new object[] { "Flat", "Sloped", "Metal", "Concrete", "Tile" });
            propertiestypecmb.Items.AddRange(new object[] { "All", "Flat", "Sloped", "Metal", "Concrete", "Tile" });
            propertiestypecmb.SelectedIndex = 0;
            propertiestypecmb.SelectedIndexChanged += (_, _) => LoadGrid();
            searchproperty.TextChanged += (_, _) => LoadGrid();
            button2.Click += (_, _) => DeleteRecord();
            dataGridView1.CellClick += Grid_CellClick;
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
            btnNew.Click += (_, _) => { ClearForm(); tabControl1.SelectedIndex = 1; };

            propertiestypecmb.Width = 160;
            propertiestypecmb.Margin = new Padding(0, 0, 8, 0);

            EmbeddedPageHelper.SetupListTab(
                tabPage1, dataGridView1,
                new Control[] { propertiestypecmb, btnNew },
                tabControl1);
        }

        private void PrpertiesUI_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadGrid();
        }

        private void LoadCustomers()
        {
            var items = _customerBl.GetAll()
                .Select(c => new UiComboItem { Id = c.CustomerId, Text = c.FullName })
                .ToList();
            UiCombo.Fill(comboBox2, items, "-- Select Customer --");
        }

        private void LoadGrid()
        {
            dataGridView1.Rows.Clear();
            string search = searchproperty.Text.Trim().ToLower();
            string roofFilter = propertiestypecmb.Text;
            var customers = _customerBl.GetAll().ToDictionary(c => c.CustomerId, c => c.FullName);

            foreach (var p in _propertyBl.GetAll())
            {
                if (roofFilter != "All" && p.RoofType != roofFilter) continue;
                string custName = customers.TryGetValue(p.CustomerId, out var n) ? n : "";
                if (search.Length > 0 &&
                    !custName.ToLower().Contains(search) &&
                    !p.Address.ToLower().Contains(search))
                    continue;

                dataGridView1.Rows.Add(
                    p.PropertyId,
                    custName,
                    p.RoofType,
                    p.RoofArea.ToString("0"),
                    p.GridConnectionType,
                    p.City ?? p.Address);
            }
            SimUiHelper.FillActionCells(dataGridView1);
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string col = dataGridView1.Columns[e.ColumnIndex].Name;
            int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id"].Value);
            if (col == "colEdit")
            {
                LoadToForm(id);
                tabControl1.SelectedIndex = 1;
            }
            else if (col == "colDelete")
            {
                if (MessageBox.Show("Delete this property?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    var (ok, msg) = _propertyBl.Delete(id);
                    MessageBox.Show(msg);
                    if (ok) LoadGrid();
                }
            }
        }

        private void LoadToForm(int id)
        {
            var p = _propertyBl.GetById(id);
            if (p == null) return;
            _editId = p.PropertyId;
            UiCombo.SelectById(comboBox2, p.CustomerId);
            comboBox3.Text = p.RoofType;
            textBox1.Text = p.RoofArea.ToString("0");
            if (p.GridConnectionType == "On-Grid") radioButton1.Checked = true;
            else if (p.GridConnectionType == "Off-Grid") radioButton3.Checked = true;
            else radioButton4.Checked = true;
        }

        private Property BuildFromForm()
        {
            string grid = radioButton3.Checked ? "Off-Grid" :
                radioButton4.Checked ? "Hybrid" : "On-Grid";

            decimal.TryParse(textBox1.Text.Trim(), out decimal area);
            int customerId = UiCombo.SelectedId(comboBox2);
            string custName = UiCombo.SelectedText(comboBox2);

            return new Property
            {
                PropertyId = _editId,
                CustomerId = customerId,
                Address = custName + " - " + comboBox3.Text + " roof site",
                RoofType = comboBox3.Text,
                RoofArea = area,
                GridConnectionType = grid,
                City = null
            };
        }

        private void SaveRecord()
        {
            var p = BuildFromForm();
            var (ok, msg) = _propertyBl.Save(p);
            MessageBox.Show(msg, ok ? "Done" : "Validation", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (ok)
            {
                _editId = p.PropertyId;
                LoadGrid();
                tabControl1.SelectedIndex = 0;
            }
        }

        private void DeleteRecord()
        {
            if (_editId <= 0) { MessageBox.Show("Select a property first."); return; }
            if (MessageBox.Show("Delete this property?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            var (ok, msg) = _propertyBl.Delete(_editId);
            MessageBox.Show(msg);
            if (ok) { ClearForm(); LoadGrid(); }
        }

        private void ClearForm()
        {
            _editId = 0;
            comboBox2.SelectedIndex = 0;
            comboBox3.SelectedIndex = -1;
            textBox1.Clear();
            radioButton1.Checked = true;
        }

        private void label2_Click(object sender, EventArgs e) { }
        private void tabPage2_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void radioButton4_CheckedChanged(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void pnlUpload_Paint(object sender, PaintEventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void button3_Click(object sender, EventArgs e) => SaveRecord();
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}
