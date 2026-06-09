using FinalProject_G29.BL;
using FinalProject_G29.Models;

namespace FinalProject_G29.UI
{
    public class EnergyReadingUI : ModulePageForm
    {
        private readonly EnergyReadingBL _bl = new();
        private readonly InstallationBL _installBl = new();
        private ComboBox _cmbInstall = null!;
        private DateTimePicker _dtStart = null!;
        private DateTimePicker _dtEnd = null!;
        private TextBox _txtGen = null!;
        private TextBox _txtExport = null!;
        private TextBox _txtConsume = null!;

        public EnergyReadingUI() : base("Energy Readings", "Monitor energy generation data", "Readings List", "Add / Edit Reading")
        {
            SearchBox.PlaceholderText = "Search readings...";

            SetGridColumns("ID", "Installation", "Period Start", "Period End", "Generated", "Exported", "Consumed");

            _cmbInstall = SimUiHelper.CreateComboBox("-- Select Installation --");
            _dtStart = new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top };
            _dtEnd = new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top };
            _txtGen = SimUiHelper.CreateTextBox("0");
            _txtExport = SimUiHelper.CreateTextBox("0");
            _txtConsume = SimUiHelper.CreateTextBox("0");

            var table = BuildFormGrid(2, 4);
            PlaceField(table, 0, 0, "Installation", _cmbInstall, true, 2);
            PlaceField(table, 0, 1, "Period Start", _dtStart, true);
            PlaceField(table, 1, 1, "Period End", _dtEnd, true);
            PlaceField(table, 0, 2, "kWh Generated", _txtGen, true);
            PlaceField(table, 1, 2, "kWh Exported", _txtExport);
            PlaceField(table, 0, 3, "kWh Consumed", _txtConsume);
            FormContent.Controls.Add(table);

            Load += (_, _) =>
            {
                var items = _installBl.GetAll()
                    .Select(i => new UiComboItem { Id = i.InstallationId, Text = i.ProjectNumber })
                    .ToList();
                UiCombo.Fill(_cmbInstall, items, "-- Select Installation --");
            };
            WireCrud(SaveRecord, DeleteRecord, ClearForm);
        }

        protected override void RefreshGrid()
        {
            Grid.Rows.Clear();
            var installs = _installBl.GetAll().ToDictionary(i => i.InstallationId, i => i.ProjectNumber);
            foreach (var r in _bl.GetAll())
            {
                string inst = installs.TryGetValue(r.InstallationId, out var n) ? n : "";
                Grid.Rows.Add(r.ReadingId, inst,
                    r.PeriodStart.ToString("yyyy-MM-dd"), r.PeriodEnd.ToString("yyyy-MM-dd"),
                    r.KwhGenerated.ToString("0.##"), r.KwhExported?.ToString("0.##") ?? "",
                    r.KwhConsumed?.ToString("0.##") ?? "");
            }
            SimUiHelper.FillActionCells(Grid);
        }

        protected override void LoadRowToForm(int id)
        {
            var r = _bl.GetById(id);
            if (r == null) return;
            EditId = (int)r.ReadingId;
            UiCombo.SelectById(_cmbInstall, r.InstallationId);
            _dtStart.Value = r.PeriodStart;
            _dtEnd.Value = r.PeriodEnd;
            _txtGen.Text = r.KwhGenerated.ToString("0.##");
            _txtExport.Text = r.KwhExported?.ToString("0.##") ?? "0";
            _txtConsume.Text = r.KwhConsumed?.ToString("0.##") ?? "0";
        }

        private void SaveRecord()
        {
            if (ValidationHelper.RequireCombo(_cmbInstall, "installation") is string iErr)
            {
                ShowMsg(iErr, false);
                return;
            }
            if (ValidationHelper.DecimalValue(_txtGen.Text, "Generated kWh", out decimal gen) is string gErr)
            {
                ShowMsg(gErr, false);
                return;
            }
            if (_dtEnd.Value < _dtStart.Value)
            {
                ShowMsg("Period end cannot be before start.", false);
                return;
            }

            decimal.TryParse(_txtExport.Text, out decimal exp);
            decimal.TryParse(_txtConsume.Text, out decimal con);

            var reading = new EnergyReading
            {
                ReadingId = EditId,
                InstallationId = UiCombo.SelectedId(_cmbInstall),
                ReadingDate = DateOnly.FromDateTime(_dtStart.Value),
                PeriodStart = _dtStart.Value.Date,
                PeriodEnd = _dtEnd.Value.Date.AddHours(23).AddMinutes(59),
                KwhGenerated = gen,
                KwhExported = exp,
                KwhConsumed = con
            };

            var (ok, msg) = _bl.Save(reading);
            ShowMsg(msg, ok);
            if (ok) { RefreshGrid(); TabControl.SelectedTab = ListTab; ClearForm(); }
        }

        private void DeleteRecord()
        {
            if (EditId <= 0) { ShowMsg("Select a reading first.", false); return; }
            if (!ConfirmDelete()) return;
            var (ok, msg) = _bl.Delete(EditId);
            ShowMsg(msg, ok);
            if (ok) { ClearForm(); RefreshGrid(); }
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            _cmbInstall.SelectedIndex = 0;
            _txtGen.Text = "0";
            _txtExport.Text = "0";
            _txtConsume.Text = "0";
        }

        protected override void DeleteById(int id)
        {
            var (ok, msg) = _bl.Delete(id);
            ShowMsg(msg, ok);
            if (ok) RefreshGrid();
        }
    }
}
