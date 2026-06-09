using FinalProject_G29.BL;
using FinalProject_G29.Models;

namespace FinalProject_G29.UI
{
    public class InvoiceUI : ModulePageForm
    {
        private readonly InvoiceBL _bl = new();
        private readonly CustomerBL _customerBl = new();
        private readonly InstallationBL _installBl = new();
        private ComboBox _cmbCustomer = null!;
        private ComboBox _cmbInstall = null!;
        private DateTimePicker _dtIssue = null!;
        private DateTimePicker _dtDue = null!;
        private TextBox _txtAmount = null!;
        private FlowLayoutPanel _statusPanel = null!;
        private TextBox _txtNotes = null!;

        public InvoiceUI() : base("Invoices", "Manage billing & invoices", "Invoice List", "Add / Edit Invoice")
        {
            SearchBox.PlaceholderText = "Search invoices...";
            AddFilterCombo("All Statuses", "Draft", "Sent", "Partially Paid", "Paid", "Overdue", "Cancelled");

            SetGridColumns("ID", "Number", "Customer", "Issue Date", "Due Date", "Amount", "Status");

            _cmbCustomer = SimUiHelper.CreateComboBox("-- Select Customer --");
            _cmbInstall = SimUiHelper.CreateComboBox("-- Optional Installation --");
            _dtIssue = new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top, Value = DateTime.Today };
            _dtDue = new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top, Value = DateTime.Today.AddDays(15) };
            _txtAmount = SimUiHelper.CreateTextBox("0");
            _statusPanel = CreateStatusGroup();
            _txtNotes = new TextBox { Multiline = true, Height = 70, Dock = DockStyle.Top };

            var table = BuildFormGrid(2, 4);
            PlaceField(table, 0, 0, "Customer", _cmbCustomer, true);
            PlaceField(table, 1, 0, "Installation", _cmbInstall);
            PlaceField(table, 0, 1, "Issue Date", _dtIssue, true);
            PlaceField(table, 1, 1, "Due Date", _dtDue, true);
            PlaceField(table, 0, 2, "Amount (PKR)", _txtAmount, true);
            PlaceField(table, 1, 2, "Status", _statusPanel);
            PlaceField(table, 0, 3, "Notes", _txtNotes, colSpan: 2);
            FormContent.Controls.Add(table);

            Load += (_, _) => LoadDropdowns();
            WireCrud(SaveRecord, DeleteRecord, ClearForm);
        }

        private static FlowLayoutPanel CreateStatusGroup()
        {
            var p = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, WrapContents = true };
            foreach (var s in new[] { "Draft", "Sent", "Partially Paid", "Paid", "Overdue" })
                p.Controls.Add(new RadioButton { Text = s, AutoSize = true, Checked = s == "Draft" });
            return p;
        }

        private void LoadDropdowns()
        {
            var customers = _customerBl.GetAll()
                .Select(c => new UiComboItem { Id = c.CustomerId, Text = c.FullName })
                .ToList();
            UiCombo.Fill(_cmbCustomer, customers, "-- Select Customer --");

            var installs = _installBl.GetAll()
                .Select(i => new UiComboItem { Id = i.InstallationId, Text = i.ProjectNumber })
                .ToList();
            UiCombo.Fill(_cmbInstall, installs, "-- Optional Installation --");
        }

        protected override void RefreshGrid()
        {
            Grid.Rows.Clear();
            var customers = _customerBl.GetAll().ToDictionary(c => c.CustomerId, c => c.FullName);
            foreach (var inv in _bl.GetAll())
            {
                string name = customers.TryGetValue(inv.CustomerId, out var n) ? n : "";
                Grid.Rows.Add(inv.InvoiceId, inv.InvoiceNumber, name,
                    inv.InvoiceDate.ToString("yyyy-MM-dd"), inv.DueDate.ToString("yyyy-MM-dd"),
                    inv.TotalAmount.ToString("N0"), inv.Status);
            }
            SimUiHelper.FillActionCells(Grid);
        }

        protected override void LoadRowToForm(int id)
        {
            var inv = _bl.GetById(id);
            if (inv == null) return;
            EditId = inv.InvoiceId;
            UiCombo.SelectById(_cmbCustomer, inv.CustomerId);
            if (inv.InstallationId.HasValue) UiCombo.SelectById(_cmbInstall, inv.InstallationId.Value);
            _dtIssue.Value = inv.InvoiceDate.ToDateTime(TimeOnly.MinValue);
            _dtDue.Value = inv.DueDate.ToDateTime(TimeOnly.MinValue);
            _txtAmount.Text = inv.TotalAmount.ToString("0");
            SetRadioText(_statusPanel, inv.Status);
            _txtNotes.Text = inv.Notes ?? "";
        }

        private void SaveRecord()
        {
            if (ValidationHelper.RequireCombo(_cmbCustomer, "customer") is string cErr)
            {
                ShowMsg(cErr, false);
                return;
            }
            if (ValidationHelper.PositiveDecimal(_txtAmount.Text, "Amount", out decimal amount) is string aErr)
            {
                ShowMsg(aErr, false);
                return;
            }
            if (_dtDue.Value.Date < _dtIssue.Value.Date)
            {
                ShowMsg("Due date cannot be before issue date.", false);
                return;
            }

            int installId = UiCombo.SelectedId(_cmbInstall);
            var inv = new Invoice
            {
                InvoiceId = EditId,
                InvoiceNumber = EditId == 0 ? _bl.GenerateNumber() : _bl.GetById(EditId)!.InvoiceNumber,
                CustomerId = UiCombo.SelectedId(_cmbCustomer),
                InstallationId = installId > 0 ? installId : null,
                InvoiceDate = DateOnly.FromDateTime(_dtIssue.Value),
                DueDate = DateOnly.FromDateTime(_dtDue.Value),
                Subtotal = amount,
                TotalAmount = amount,
                BalanceDue = amount,
                Status = GetRadioText(_statusPanel),
                Notes = string.IsNullOrWhiteSpace(_txtNotes.Text) ? null : _txtNotes.Text.Trim()
            };

            var (ok, msg) = _bl.Save(inv);
            ShowMsg(msg, ok);
            if (ok) { EditId = inv.InvoiceId; RefreshGrid(); TabControl.SelectedTab = ListTab; }
        }

        private void DeleteRecord()
        {
            if (EditId <= 0) { ShowMsg("Select an invoice first.", false); return; }
            if (!ConfirmDelete()) return;
            var (ok, msg) = _bl.Delete(EditId);
            ShowMsg(msg, ok);
            if (ok) { ClearForm(); RefreshGrid(); }
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            _cmbCustomer.SelectedIndex = 0;
            _cmbInstall.SelectedIndex = 0;
            _txtAmount.Text = "0";
            SetRadioText(_statusPanel, "Draft");
            _txtNotes.Clear();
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
