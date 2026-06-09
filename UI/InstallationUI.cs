using FinalProject_G29.BL;
using FinalProject_G29.Models;

namespace FinalProject_G29.UI
{
    public partial class InstallationUI : Form
    {
        private readonly InstallationBL _installBl = new();
        private readonly PropertyBL _propertyBl = new();
        private readonly CustomerBL _customerBl = new();
        private int _editId;

        public InstallationUI()
        {
            InitializeComponent();
            ApplyEmbeddedLayout();
            SetupListGrid();
            SetupForm();
            AddSaveButtons();
        }

        private void ApplyEmbeddedLayout()
        {
            EmbeddedPageHelper.ApplyStandardLayout(
                this, tabControl1, "Installations", "Manage solar installation records",
                label1, label2);

            panel2.Dispose();
            List.Controls.Remove(dataGridView1);

            var btnNew = SimUiHelper.CreateToolbarButton("+ New", primary: true);
            btnNew.Click += (_, _) => { ClearForm(); tabControl1.SelectedIndex = 1; };

            var statusFilter = SimUiHelper.CreateComboBox("All Statuses", "Planned", "Completed", "On Hold", "Cancelled");
            statusFilter.Width = 140;
            statusFilter.Margin = new Padding(0, 0, 8, 0);
            statusFilter.SelectedIndexChanged += (_, _) => LoadGrid();

            EmbeddedPageHelper.SetupListTab(
                List, dataGridView1,
                new Control[] { statusFilter, btnNew },
                tabControl1);

            dataGridView1.CellClick += Grid_CellClick;
            Load += (_, _) => { LoadProperties(); LoadGrid(); };
        }

        private void SetupForm()
        {
            comboBox2.Items.AddRange(new object[]
            {
                "Planned", "Site Survey", "Material Delivery", "Mounting", "Wiring",
                "Inverter Setup", "Testing", "Completed", "On Hold", "Cancelled"
            });
            comboBox2.SelectedIndex = 0;
        }

        private void AddSaveButtons()
        {
            var bar = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 56,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(12, 10, 12, 10),
                BackColor = Color.FromArgb(250, 252, 250)
            };
            var btnSave = new Button();
            var btnDelete = new Button();
            var btnReset = new Button();
            SimUiHelper.StylePrimaryButton(btnSave, "Save");
            SimUiHelper.StyleDangerButton(btnDelete, "Delete");
            SimUiHelper.StyleSecondaryButton(btnReset, "Reset");
            btnSave.Click += (_, _) => SaveRecord();
            btnDelete.Click += (_, _) => DeleteRecord();
            btnReset.Click += (_, _) => ClearForm();
            bar.Controls.Add(btnSave);
            bar.Controls.Add(btnDelete);
            bar.Controls.Add(btnReset);
            tabPage1.Controls.Add(bar);
        }

        private void LoadProperties()
        {
            var items = new List<UiComboItem>();
            foreach (var p in _propertyBl.GetAll())
            {
                string cust = _customerBl.GetById(p.CustomerId)?.FullName ?? "";
                items.Add(new UiComboItem { Id = p.PropertyId, Text = cust + " / " + p.RoofType });
            }
            UiCombo.Fill(comboBox1, items, "-- Select Property --");
        }

        private void SetupListGrid()
        {
            dataGridView1.Columns.Clear();
            dataGridView1.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "ID", Name = "colId" },
                new DataGridViewTextBoxColumn { HeaderText = "PROJECT", Name = "colProj" },
                new DataGridViewTextBoxColumn { HeaderText = "CAPACITY", Name = "colCap" },
                new DataGridViewTextBoxColumn { HeaderText = "COST", Name = "colCost" },
                new DataGridViewTextBoxColumn { HeaderText = "START", Name = "colStart" },
                new DataGridViewTextBoxColumn { HeaderText = "STATUS", Name = "colStatus" }
            );
            List.Text = "Installation List";
            tabPage1.Text = "Add / Edit Installation";
        }

        private void LoadGrid()
        {
            dataGridView1.Rows.Clear();
            foreach (var i in _installBl.GetAll())
            {
                dataGridView1.Rows.Add(
                    i.InstallationId,
                    i.ProjectNumber,
                    i.SystemCapacityKw.ToString("0.##"),
                    i.TotalCost.ToString("N0"),
                    i.StartDate?.ToString("yyyy-MM-dd") ?? "",
                    i.Status);
            }
            SimUiHelper.FillActionCells(dataGridView1);
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["colId"].Value);
            string col = dataGridView1.Columns[e.ColumnIndex].Name;
            if (col == "colEdit")
            {
                LoadToForm(id);
                tabControl1.SelectedIndex = 1;
            }
            else if (col == "colDelete")
            {
                if (MessageBox.Show("Delete this installation?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    var (ok, msg) = _installBl.Delete(id);
                    MessageBox.Show(msg);
                    if (ok) LoadGrid();
                }
            }
        }

        private void LoadToForm(int id)
        {
            var i = _installBl.GetById(id);
            if (i == null) return;
            _editId = i.InstallationId;
            UiCombo.SelectById(comboBox1, i.PropertyId);
            textBox1.Text = i.SystemCapacityKw.ToString("0.##");
            textBox2.Text = i.TotalCost.ToString("0");
            comboBox2.Text = i.Status;
            if (i.StartDate.HasValue) dateTimePicker1.Value = i.StartDate.Value.ToDateTime(TimeOnly.MinValue);
            if (i.WarrantyExpiryDate.HasValue) dateTimePicker2.Value = i.WarrantyExpiryDate.Value.ToDateTime(TimeOnly.MinValue);
        }

        private void SaveRecord()
        {
            int propertyId = UiCombo.SelectedId(comboBox1);
            if (propertyId <= 0)
            {
                MessageBox.Show("Select a property.");
                return;
            }

            var prop = _propertyBl.GetById(propertyId);
            if (prop == null)
            {
                MessageBox.Show("Invalid property.");
                return;
            }

            if (!decimal.TryParse(textBox1.Text.Trim(), out decimal kw) || kw <= 0)
            {
                MessageBox.Show("Enter valid system capacity.");
                return;
            }
            if (!decimal.TryParse(textBox2.Text.Trim().Replace(",", ""), out decimal cost) || cost <= 0)
            {
                MessageBox.Show("Enter valid total cost.");
                return;
            }

            var inst = new Installation
            {
                InstallationId = _editId,
                ProjectNumber = _editId == 0 ? _installBl.GenerateProjectNumber() : _installBl.GetById(_editId)!.ProjectNumber,
                CustomerId = prop.CustomerId,
                PropertyId = propertyId,
                SystemCapacityKw = kw,
                TotalCost = cost,
                Status = comboBox2.Text,
                StartDate = DateOnly.FromDateTime(dateTimePicker1.Value),
                WarrantyExpiryDate = DateOnly.FromDateTime(dateTimePicker2.Value)
            };

            var (ok, msg) = _installBl.Save(inst);
            MessageBox.Show(msg, ok ? "Done" : "Validation");
            if (ok)
            {
                _editId = inst.InstallationId;
                LoadGrid();
                tabControl1.SelectedIndex = 0;
            }
        }

        private void DeleteRecord()
        {
            if (_editId <= 0) { MessageBox.Show("Select an installation first."); return; }
            if (MessageBox.Show("Delete this installation?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            var (ok, msg) = _installBl.Delete(_editId);
            MessageBox.Show(msg);
            if (ok) { ClearForm(); LoadGrid(); }
        }

        private void ClearForm()
        {
            _editId = 0;
            comboBox1.SelectedIndex = 0;
            textBox1.Clear();
            textBox2.Clear();
            comboBox2.SelectedIndex = 0;
        }

        private void panel2_Paint(object sender, PaintEventArgs e) { }
    }
}
