using FinalProject_G29.BL;
using FinalProject_G29.Models;

namespace FinalProject_G29.UI
{
    public partial class CustomerUI : Form
    {
        private readonly CustomerBL _bl = new();
        private int _editId;

        public CustomerUI()
        {
            InitializeComponent();
            ApplyEmbeddedLayout();
            comboBox1.Items.AddRange(new object[] { "All", "Lead", "Prospect", "Customer", "Inactive" });
            comboBox1.SelectedIndex = 0;
            comboBox1.SelectedIndexChanged += (_, _) => LoadGrid();
            comboBox2.Items.AddRange(new object[] { "Lahore", "Karachi", "Islamabad", "Rawalpindi", "Faisalabad" });
            savecustomer.Click += (_, _) => SaveRecord();
            delcustomer.Click += (_, _) => DeleteRecord();
            reset.Click += (_, _) => ClearForm();
            dataGridView1.CellClick += Grid_CellClick;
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
            btnNew.Click += (_, _) => { ClearForm(); tabControl1.SelectedIndex = 1; };

            comboBox1.Width = 150;
            comboBox1.Margin = new Padding(0, 0, 8, 0);

            EmbeddedPageHelper.SetupListTab(
                tabPage1, dataGridView1,
                new Control[] { comboBox1, btnNew },
                tabControl1);
        }

        private void CustomerUI_Load(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void LoadGrid()
        {
            dataGridView1.Rows.Clear();
            var list = comboBox1.Text == "All" ? _bl.GetAll() : _bl.GetByStatus(comboBox1.Text);
            foreach (var c in list)
            {
                dataGridView1.Rows.Add(
                    c.CustomerId,
                    c.FullName,
                    c.Email ?? "",
                    c.Phone,
                    c.City ?? "",
                    c.Status,
                    c.CreatedAt.ToString("MMM yyyy"));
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
                if (MessageBox.Show("Delete this customer?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    var (ok, msg) = _bl.Delete(id);
                    MessageBox.Show(msg, ok ? "Done" : "Error");
                    if (ok) LoadGrid();
                }
            }
        }

        private void LoadToForm(int id)
        {
            var c = _bl.GetById(id);
            if (c == null) return;
            _editId = c.CustomerId;
            var parts = c.FullName.Split(' ', 2);
            txtFname.Text = parts[0];
            txtLname.Text = parts.Length > 1 ? parts[1] : "";
            txtemail.Text = c.Email ?? "";
            txtcontact.Text = c.Phone;
            txtaddress.Text = c.Address ?? "";
            if (!string.IsNullOrEmpty(c.City) && comboBox2.Items.Contains(c.City))
                comboBox2.Text = c.City;
            dateTimePicker2.Value = c.CreatedAt;
        }

        private Customer BuildFromForm()
        {
            string name = (txtFname.Text.Trim() + " " + txtLname.Text.Trim()).Trim();
            string status = "Lead";
            if (radioButton2.Checked) status = "Prospect";
            if (radioButton3.Checked || radioButton4.Checked) status = "Customer";

            return new Customer
            {
                CustomerId = _editId,
                FullName = name,
                Email = string.IsNullOrWhiteSpace(txtemail.Text) ? null : txtemail.Text.Trim(),
                Phone = txtcontact.Text.Trim(),
                Address = string.IsNullOrWhiteSpace(txtaddress.Text) ? null : txtaddress.Text.Trim(),
                City = comboBox2.Text,
                Status = status,
                LeadSource = radioButton1.Checked ? "Residential" :
                    radioButton2.Checked ? "Commercial" :
                    radioButton3.Checked ? "Industrial" : "Government",
                CreatedBy = AppSession.UserId
            };
        }

        private void SaveRecord()
        {
            var c = BuildFromForm();
            var (ok, msg) = _bl.Save(c);
            MessageBox.Show(msg, ok ? "Done" : "Validation", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (ok)
            {
                _editId = c.CustomerId;
                LoadGrid();
                tabControl1.SelectedIndex = 0;
            }
        }

        private void DeleteRecord()
        {
            if (_editId <= 0)
            {
                MessageBox.Show("Select a customer first.");
                return;
            }
            if (MessageBox.Show("Delete this customer?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            var (ok, msg) = _bl.Delete(_editId);
            MessageBox.Show(msg);
            if (ok)
            {
                ClearForm();
                LoadGrid();
            }
        }

        private void ClearForm()
        {
            _editId = 0;
            txtFname.Clear();
            txtLname.Clear();
            txtemail.Clear();
            txtcontact.Clear();
            txtaddress.Clear();
            comboBox2.SelectedIndex = -1;
            radioButton1.Checked = true;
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
