using FinalProject_G29.BL;
using FinalProject_G29.Models;

namespace FinalProject_G29.UI
{
    public class InspectionUI : Form
    {
        private readonly InspectionBL _bl = new();
        private readonly InstallationBL _installBl = new();
        private readonly TechnicianBL _techBl = new();
        private DataGridView _grid = null!;
        private TabControl _tabs = null!;
        private ComboBox _cmbInstall = null!;
        private ComboBox _cmbTech = null!;
        private DateTimePicker _dtInspect = null!;
        private DateTimePicker _dtNext = null!;
        private ComboBox _cmbResult = null!;
        private TextBox _txtFindings = null!;
        private Button _btnSave = null!;
        private int _editId;

        public InspectionUI()
        {
            EmbeddedPageHelper.PrepareForm(this);
            var (shell, contentArea) = SimUiHelper.CreatePageShell("Inspections", "Manage system inspections");

            _tabs = new TabControl();
            SimUiHelper.StyleTabControl(_tabs);
            _tabs.Dock = DockStyle.Fill;

            var listTab = new TabPage("Inspection List") { BackColor = SimUiHelper.Background };
            var formTab = new TabPage("Add / Edit Inspection") { BackColor = SimUiHelper.Background };

            _grid = new DataGridView();
            _grid.Columns.AddRange(
                new DataGridViewTextBoxColumn { HeaderText = "ID", Name = "colId" },
                new DataGridViewTextBoxColumn { HeaderText = "INSTALLATION", Name = "colInst" },
                new DataGridViewTextBoxColumn { HeaderText = "TECHNICIAN", Name = "colTech" },
                new DataGridViewTextBoxColumn { HeaderText = "DATE", Name = "colDate" },
                new DataGridViewTextBoxColumn { HeaderText = "RESULT", Name = "colResult" }
            );

            var btnNew = SimUiHelper.CreateToolbarButton("+ New", primary: true);
            btnNew.Click += (_, _) => { ClearForm(); _tabs.SelectedTab = formTab; };

            EmbeddedPageHelper.SetupListTab(listTab, _grid, new Control[] { btnNew }, _tabs);
            _grid.CellClick += Grid_CellClick;

            BuildForm(formTab);

            _tabs.TabPages.Add(listTab);
            _tabs.TabPages.Add(formTab);
            contentArea.Controls.Add(_tabs);
            Controls.Add(shell);

            Load += (_, _) => { LoadDropdowns(); RefreshGrid(); };
        }

        private void BuildForm(TabPage formTab)
        {
            _cmbInstall = SimUiHelper.CreateComboBox("-- Select --");
            _cmbTech = SimUiHelper.CreateComboBox("-- Select --");
            _dtInspect = new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top };
            _dtNext = new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top };
            _cmbResult = SimUiHelper.CreateComboBox("Pass", "Fail", "Conditional Pass");
            _txtFindings = new TextBox { Multiline = true, Height = 100, Dock = DockStyle.Top };

            var table = new TableLayoutPanel { ColumnCount = 2, Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(16) };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            void Add(int col, int row, string label, Control c, bool req = false)
            {
                var wrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(6) };
                var lbl = SimUiHelper.CreateFieldLabel(label, req);
                lbl.Dock = DockStyle.Top;
                c.Dock = DockStyle.Top;
                wrap.Controls.Add(c);
                wrap.Controls.Add(lbl);
                table.Controls.Add(wrap, col, row);
            }

            Add(0, 0, "Installation", _cmbInstall, true);
            Add(1, 0, "Technician", _cmbTech, true);
            Add(0, 1, "Inspection Date", _dtInspect, true);
            Add(1, 1, "Next Due Date", _dtNext);
            Add(0, 2, "Result", _cmbResult, true);
            Add(1, 2, "Findings", _txtFindings);

            _btnSave = new Button();
            var btnDelete = new Button();
            var btnReset = new Button();
            SimUiHelper.StylePrimaryButton(_btnSave, "Save");
            SimUiHelper.StyleDangerButton(btnDelete, "Delete");
            SimUiHelper.StyleSecondaryButton(btnReset, "Reset");
            _btnSave.Click += (_, _) => SaveRecord();
            btnDelete.Click += (_, _) => DeleteRecord();
            btnReset.Click += (_, _) => ClearForm();

            var card = SimUiHelper.CreateTableCard();
            var wrap = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12) };
            wrap.Controls.Add(SimUiHelper.CreateFormActions(_btnSave, btnDelete, btnReset));
            wrap.Controls.Add(table);
            card.Controls.Add(wrap);
            formTab.Padding = new Padding(12, 8, 12, 12);
            formTab.Controls.Add(card);
        }

        private void LoadDropdowns()
        {
            var installs = _installBl.GetAll()
                .Select(i => new UiComboItem { Id = i.InstallationId, Text = i.ProjectNumber })
                .ToList();
            UiCombo.Fill(_cmbInstall, installs, "-- Select --");

            var techs = _techBl.GetActive()
                .Select(t => new UiComboItem { Id = t.TechnicianId, Text = t.FullName })
                .ToList();
            UiCombo.Fill(_cmbTech, techs, "-- Select --");
        }

        private void RefreshGrid()
        {
            _grid.Rows.Clear();
            var installs = _installBl.GetAll().ToDictionary(i => i.InstallationId, i => i.ProjectNumber);
            var techs = _techBl.GetAll().ToDictionary(t => t.TechnicianId, t => t.FullName);
            foreach (var ins in _bl.GetAll())
            {
                string inst = installs.TryGetValue(ins.InstallationId, out var n) ? n : "";
                string tech = techs.TryGetValue(ins.TechnicianId, out var tn) ? tn : "";
                _grid.Rows.Add(ins.InspectionId, inst, tech, ins.InspectionDate.ToString("yyyy-MM-dd"), ins.Result);
            }
            SimUiHelper.FillActionCells(_grid);
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            int id = Convert.ToInt32(_grid.Rows[e.RowIndex].Cells["colId"].Value);
            string col = _grid.Columns[e.ColumnIndex].Name;
            if (col == "colEdit")
            {
                LoadToForm(id);
                _tabs.SelectedIndex = 1;
            }
            else if (col == "colDelete")
            {
                if (MessageBox.Show("Delete this inspection?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    var (ok, msg) = _bl.Delete(id);
                    MessageBox.Show(msg);
                    if (ok) RefreshGrid();
                }
            }
        }

        private void LoadToForm(int id)
        {
            var ins = _bl.GetById(id);
            if (ins == null) return;
            _editId = ins.InspectionId;
            UiCombo.SelectById(_cmbInstall, ins.InstallationId);
            UiCombo.SelectById(_cmbTech, ins.TechnicianId);
            _dtInspect.Value = ins.InspectionDate.ToDateTime(TimeOnly.MinValue);
            if (ins.NextInspectionDue.HasValue) _dtNext.Value = ins.NextInspectionDue.Value.ToDateTime(TimeOnly.MinValue);
            _cmbResult.Text = ins.Result;
            _txtFindings.Text = ins.Findings ?? "";
        }

        private void SaveRecord()
        {
            if (ValidationHelper.RequireCombo(_cmbInstall, "installation") is string iErr)
            {
                MessageBox.Show(iErr);
                return;
            }
            if (ValidationHelper.RequireCombo(_cmbTech, "technician") is string tErr)
            {
                MessageBox.Show(tErr);
                return;
            }

            var item = new Inspection
            {
                InspectionId = _editId,
                InstallationId = UiCombo.SelectedId(_cmbInstall),
                TechnicianId = UiCombo.SelectedId(_cmbTech),
                InspectionDate = DateOnly.FromDateTime(_dtInspect.Value),
                InspectionType = "Final",
                Result = _cmbResult.Text,
                Findings = string.IsNullOrWhiteSpace(_txtFindings.Text) ? null : _txtFindings.Text.Trim(),
                NextInspectionDue = DateOnly.FromDateTime(_dtNext.Value)
            };

            var (ok, msg) = _bl.Save(item);
            MessageBox.Show(msg);
            if (ok)
            {
                _editId = item.InspectionId;
                RefreshGrid();
                _tabs.SelectedIndex = 0;
            }
        }

        private void DeleteRecord()
        {
            if (_editId <= 0) { MessageBox.Show("Select an inspection first."); return; }
            if (MessageBox.Show("Delete this inspection?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            var (ok, msg) = _bl.Delete(_editId);
            MessageBox.Show(msg);
            if (ok) { ClearForm(); RefreshGrid(); }
        }

        private void ClearForm()
        {
            _editId = 0;
            _cmbInstall.SelectedIndex = 0;
            _cmbTech.SelectedIndex = 0;
            _cmbResult.SelectedIndex = 0;
            _txtFindings.Clear();
        }
    }
}
