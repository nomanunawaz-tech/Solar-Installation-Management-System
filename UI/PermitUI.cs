using FinalProject_G29.BL;
using FinalProject_G29.Models;

namespace FinalProject_G29.UI
{
    public class PermitUI : ModulePageForm
    {
        private readonly PermitBL _bl = new();
        private readonly InstallationBL _installBl = new();
        private ComboBox _cmbInstall = null!;
        private ComboBox _cmbAuthority = null!;
        private TextBox _txtNumber = null!;
        private ComboBox _cmbType = null!;
        private DateTimePicker _dtApp = null!;
        private DateTimePicker _dtExpiry = null!;
        private FlowLayoutPanel _statusPanel = null!;

        public PermitUI() : base("Permits", "Manage installation permits", "Permit List", "Add / Edit Permit")
        {
            SearchBox.PlaceholderText = "Search permits...";

            SetGridColumns("ID", "Installation", "Authority", "Number", "Type", "Status");

            _cmbInstall = SimUiHelper.CreateComboBox("-- Select Installation --");
            _cmbAuthority = SimUiHelper.CreateComboBox("-- Select Authority --", "WAPDA", "LESCO", "IESCO", "AEDB", "Municipal");
            _txtNumber = SimUiHelper.CreateTextBox("");
            _cmbType = SimUiHelper.CreateComboBox("Building Permit", "Electrical Permit", "Utility Interconnection", "Environmental Clearance");
            _dtApp = new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top };
            _dtExpiry = new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top };
            _statusPanel = CreateStatusGroup();

            var table = BuildFormGrid(2, 4);
            PlaceField(table, 0, 0, "Installation", _cmbInstall, true);
            PlaceField(table, 1, 0, "Authority", _cmbAuthority, true);
            PlaceField(table, 0, 1, "Permit Number", _txtNumber);
            PlaceField(table, 1, 1, "Permit Type", _cmbType, true);
            PlaceField(table, 0, 2, "Application Date", _dtApp);
            PlaceField(table, 1, 2, "Expiry Date", _dtExpiry);
            PlaceField(table, 0, 3, "Status", _statusPanel, colSpan: 2);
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

        private static FlowLayoutPanel CreateStatusGroup()
        {
            var p = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, WrapContents = true };
            foreach (var s in new[] { "Pending", "Approved", "Rejected", "Expired" })
                p.Controls.Add(new RadioButton { Text = s, AutoSize = true, Checked = s == "Pending" });
            return p;
        }

        protected override void RefreshGrid()
        {
            Grid.Rows.Clear();
            var installs = _installBl.GetAll().ToDictionary(i => i.InstallationId, i => i.ProjectNumber);
            foreach (var p in _bl.GetAll())
            {
                string inst = installs.TryGetValue(p.InstallationId, out var n) ? n : "";
                Grid.Rows.Add(p.PermitId, inst, p.Authority, p.PermitNumber ?? "", p.PermitType, p.Status);
            }
            SimUiHelper.FillActionCells(Grid);
        }

        protected override void LoadRowToForm(int id)
        {
            var p = _bl.GetById(id);
            if (p == null) return;
            EditId = p.PermitId;
            UiCombo.SelectById(_cmbInstall, p.InstallationId);
            _cmbAuthority.Text = p.Authority;
            _txtNumber.Text = p.PermitNumber ?? "";
            _cmbType.Text = p.PermitType;
            if (p.ApplicationDate.HasValue) _dtApp.Value = p.ApplicationDate.Value.ToDateTime(TimeOnly.MinValue);
            if (p.ExpiryDate.HasValue) _dtExpiry.Value = p.ExpiryDate.Value.ToDateTime(TimeOnly.MinValue);
            SetRadioText(_statusPanel, p.Status);
        }

        private void SaveRecord()
        {
            if (ValidationHelper.RequireCombo(_cmbInstall, "installation") is string iErr)
            {
                ShowMsg(iErr, false);
                return;
            }
            if (ValidationHelper.RequireCombo(_cmbAuthority, "authority") is string aErr)
            {
                ShowMsg(aErr, false);
                return;
            }

            var permit = new Permit
            {
                PermitId = EditId,
                InstallationId = UiCombo.SelectedId(_cmbInstall),
                Authority = _cmbAuthority.Text,
                PermitNumber = string.IsNullOrWhiteSpace(_txtNumber.Text) ? null : _txtNumber.Text.Trim(),
                PermitType = _cmbType.Text,
                ApplicationDate = DateOnly.FromDateTime(_dtApp.Value),
                ExpiryDate = DateOnly.FromDateTime(_dtExpiry.Value),
                Status = GetRadioText(_statusPanel)
            };

            var (ok, msg) = _bl.Save(permit);
            ShowMsg(msg, ok);
            if (ok) { EditId = permit.PermitId; RefreshGrid(); TabControl.SelectedTab = ListTab; }
        }

        private void DeleteRecord()
        {
            if (EditId <= 0) { ShowMsg("Select a permit first.", false); return; }
            if (!ConfirmDelete()) return;
            var (ok, msg) = _bl.Delete(EditId);
            ShowMsg(msg, ok);
            if (ok) { ClearForm(); RefreshGrid(); }
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            _cmbInstall.SelectedIndex = 0;
            _cmbAuthority.SelectedIndex = 0;
            _txtNumber.Clear();
            SetRadioText(_statusPanel, "Pending");
        }

        protected override void DeleteById(int id)
        {
            var (ok, msg) = _bl.Delete(id);
            ShowMsg(msg, ok);
            if (ok) RefreshGrid();
        }
    }
}
