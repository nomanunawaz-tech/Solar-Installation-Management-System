using FinalProject_G29.BL;
using FinalProject_G29.Models;

namespace FinalProject_G29.UI
{
    public class TechnicianUI : ModulePageForm
    {
        private readonly TechnicianBL _bl = new();
        private TextBox _txtName = null!;
        private TextBox _txtPhone = null!;
        private TextBox _txtEmail = null!;
        private ComboBox _cmbCert = null!;

        public TechnicianUI() : base("Technicians", "Manage field technicians", "Technician List", "Add / Edit Technician")
        {
            SearchBox.PlaceholderText = "Search technicians...";
            AddFilterCombo("All", "Junior", "Senior", "Lead", "Expert");

            SetGridColumns("ID", "Full Name", "Phone", "Email", "Level", "Specialization");

            _txtName = SimUiHelper.CreateTextBox("");
            _txtPhone = SimUiHelper.CreateTextBox("");
            _txtEmail = SimUiHelper.CreateTextBox("");
            _cmbCert = SimUiHelper.CreateComboBox("Junior", "Senior", "Lead", "Expert");

            var table = BuildFormGrid(2, 3);
            PlaceField(table, 0, 0, "Full Name", _txtName, true, 2);
            PlaceField(table, 0, 1, "Phone", _txtPhone, true);
            PlaceField(table, 1, 1, "Email", _txtEmail);
            PlaceField(table, 0, 2, "Certification Level", _cmbCert, true, 2);
            FormContent.Controls.Add(table);

            WireCrud(SaveRecord, DeleteRecord, ClearForm);
        }

        protected override void RefreshGrid()
        {
            Grid.Rows.Clear();
            string q = SearchBox.Text.Trim().ToLower();
            foreach (var t in _bl.GetAll())
            {
                if (q.Length > 0 && !t.FullName.ToLower().Contains(q) && !(t.Email ?? "").ToLower().Contains(q))
                    continue;
                Grid.Rows.Add(t.TechnicianId, t.FullName, t.Phone, t.Email ?? "", t.CertificationLevel, t.Specialization ?? "");
            }
            SimUiHelper.FillActionCells(Grid);
        }

        protected override void LoadRowToForm(int id)
        {
            var t = _bl.GetById(id);
            if (t == null) return;
            EditId = t.TechnicianId;
            _txtName.Text = t.FullName;
            _txtPhone.Text = t.Phone;
            _txtEmail.Text = t.Email ?? "";
            _cmbCert.Text = t.CertificationLevel;
        }

        private void SaveRecord()
        {
            var tech = new Technician
            {
                TechnicianId = EditId,
                FullName = _txtName.Text.Trim(),
                Phone = _txtPhone.Text.Trim(),
                Email = string.IsNullOrWhiteSpace(_txtEmail.Text) ? null : _txtEmail.Text.Trim(),
                CertificationLevel = _cmbCert.Text,
                IsActive = true
            };
            var (ok, msg) = _bl.Save(tech);
            ShowMsg(msg, ok);
            if (ok) { EditId = tech.TechnicianId; RefreshGrid(); TabControl.SelectedTab = ListTab; }
        }

        private void DeleteRecord()
        {
            if (EditId <= 0) { ShowMsg("Select a technician first.", false); return; }
            if (!ConfirmDelete()) return;
            var (ok, msg) = _bl.Delete(EditId);
            ShowMsg(msg, ok);
            if (ok) { ClearForm(); RefreshGrid(); }
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            _txtName.Clear();
            _txtPhone.Clear();
            _txtEmail.Clear();
            _cmbCert.SelectedIndex = 0;
        }

        protected override void DeleteById(int id)
        {
            var (ok, msg) = _bl.Delete(id);
            ShowMsg(msg, ok);
            if (ok) RefreshGrid();
        }

        protected override void ApplySearch() => RefreshGrid();
    }
}
