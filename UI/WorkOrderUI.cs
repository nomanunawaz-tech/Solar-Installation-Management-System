using FinalProject_G29.BL;
using FinalProject_G29.Models;

namespace FinalProject_G29.UI
{
    public class WorkOrderUI : ModulePageForm
    {
        private readonly WorkOrderBL _bl = new();
        private readonly InstallationBL _installBl = new();
        private readonly TechnicianBL _techBl = new();
        private ComboBox _cmbInstall = null!;
        private ComboBox _cmbTech = null!;
        private ComboBox _cmbType = null!;
        private ComboBox _cmbStatus = null!;
        private DateTimePicker _dtScheduled = null!;
        private TextBox _txtNotes = null!;

        public WorkOrderUI() : base("Work Orders", "Manage field work orders", "Work Orders", "Add / Edit Work Order")
        {
            SearchBox.PlaceholderText = "Search work orders...";
            AddFilterCombo("All Statuses", "Pending", "Scheduled", "In Progress", "Completed", "Cancelled");

            SetGridColumns("ID", "Number", "Installation", "Technician", "Type", "Scheduled", "Status");

            _cmbInstall = SimUiHelper.CreateComboBox("-- Select Installation --");
            _cmbTech = SimUiHelper.CreateComboBox("-- Assign Technician --");
            _cmbType = SimUiHelper.CreateComboBox("Installation", "Repair", "Maintenance", "Inspection", "Upgrade");
            _cmbStatus = SimUiHelper.CreateComboBox("Pending", "Scheduled", "In Progress", "Completed", "Cancelled");
            _dtScheduled = new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top };
            _txtNotes = new TextBox { Multiline = true, Height = 80, Dock = DockStyle.Top };

            var table = BuildFormGrid(2, 4);
            PlaceField(table, 0, 0, "Installation", _cmbInstall, true);
            PlaceField(table, 1, 0, "Technician", _cmbTech);
            PlaceField(table, 0, 1, "Work Type", _cmbType, true);
            PlaceField(table, 1, 1, "Status", _cmbStatus, true);
            PlaceField(table, 0, 2, "Scheduled Date", _dtScheduled, true);
            PlaceField(table, 0, 3, "Notes", _txtNotes, colSpan: 2);
            FormContent.Controls.Add(table);

            Load += (_, _) => LoadDropdowns();
            WireCrud(SaveRecord, DeleteRecord, ClearForm);
        }

        private void LoadDropdowns()
        {
            var installs = _installBl.GetAll()
                .Select(i => new UiComboItem { Id = i.InstallationId, Text = i.ProjectNumber })
                .ToList();
            UiCombo.Fill(_cmbInstall, installs, "-- Select Installation --");

            var techs = _techBl.GetActive()
                .Select(t => new UiComboItem { Id = t.TechnicianId, Text = t.FullName })
                .ToList();
            UiCombo.Fill(_cmbTech, techs, "-- Assign Technician --");
        }

        protected override void RefreshGrid()
        {
            Grid.Rows.Clear();
            var installs = _installBl.GetAll().ToDictionary(i => i.InstallationId, i => i.ProjectNumber);
            var techs = _techBl.GetAll().ToDictionary(t => t.TechnicianId, t => t.FullName);
            foreach (var w in _bl.GetAll())
            {
                string inst = installs.TryGetValue(w.InstallationId, out var n) ? n : "";
                string tech = w.TechnicianId.HasValue && techs.TryGetValue(w.TechnicianId.Value, out var tn) ? tn : "";
                Grid.Rows.Add(w.WorkOrderId, w.WorkOrderNumber, inst, tech, w.WorkType,
                    w.ScheduledDate?.ToString("yyyy-MM-dd") ?? "", w.Status);
            }
            SimUiHelper.FillActionCells(Grid);
        }

        protected override void LoadRowToForm(int id)
        {
            var w = _bl.GetById(id);
            if (w == null) return;
            EditId = w.WorkOrderId;
            UiCombo.SelectById(_cmbInstall, w.InstallationId);
            if (w.TechnicianId.HasValue) UiCombo.SelectById(_cmbTech, w.TechnicianId.Value);
            _cmbType.Text = w.WorkType;
            _cmbStatus.Text = w.Status;
            if (w.ScheduledDate.HasValue) _dtScheduled.Value = w.ScheduledDate.Value.ToDateTime(TimeOnly.MinValue);
            _txtNotes.Text = w.Notes ?? "";
        }

        private void SaveRecord()
        {
            if (ValidationHelper.RequireCombo(_cmbInstall, "installation") is string err)
            {
                ShowMsg(err, false);
                return;
            }

            int techId = UiCombo.SelectedId(_cmbTech);
            var wo = new WorkOrder
            {
                WorkOrderId = EditId,
                WorkOrderNumber = EditId == 0 ? _bl.GenerateNumber() : _bl.GetById(EditId)!.WorkOrderNumber,
                InstallationId = UiCombo.SelectedId(_cmbInstall),
                TechnicianId = techId > 0 ? techId : null,
                WorkType = _cmbType.Text,
                Status = _cmbStatus.Text,
                ScheduledDate = DateOnly.FromDateTime(_dtScheduled.Value),
                Notes = string.IsNullOrWhiteSpace(_txtNotes.Text) ? null : _txtNotes.Text.Trim()
            };

            var (ok, msg) = _bl.Save(wo);
            ShowMsg(msg, ok);
            if (ok) { EditId = wo.WorkOrderId; RefreshGrid(); TabControl.SelectedTab = ListTab; }
        }

        private void DeleteRecord()
        {
            if (EditId <= 0) { ShowMsg("Select a work order first.", false); return; }
            if (!ConfirmDelete()) return;
            var (ok, msg) = _bl.Delete(EditId);
            ShowMsg(msg, ok);
            if (ok) { ClearForm(); RefreshGrid(); }
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            _cmbInstall.SelectedIndex = 0;
            _cmbTech.SelectedIndex = 0;
            _cmbType.SelectedIndex = 0;
            _cmbStatus.SelectedIndex = 0;
            _txtNotes.Clear();
        }

        protected override void DeleteById(int id)
        {
            var (ok, msg) = _bl.Delete(id);
            ShowMsg(msg, ok);
            if (ok) RefreshGrid();
        }
    }
}
