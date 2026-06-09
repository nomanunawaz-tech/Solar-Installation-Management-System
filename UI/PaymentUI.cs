using FinalProject_G29.BL;
using FinalProject_G29.Models;

namespace FinalProject_G29.UI
{
    public class PaymentUI : ModulePageForm
    {
        private readonly PaymentBL _bl = new();
        private readonly InvoiceBL _invoiceBl = new();
        private ComboBox _cmbInvoice = null!;
        private DateTimePicker _dtPay = null!;
        private TextBox _txtAmount = null!;
        private FlowLayoutPanel _methodPanel = null!;
        private TextBox _txtRef = null!;

        public PaymentUI() : base("Payments", "Track payment records", "Payment List", "Record Payment")
        {
            SearchBox.PlaceholderText = "Search payments...";

            SetGridColumns("ID", "Invoice", "Date", "Amount", "Method", "Reference");

            _cmbInvoice = SimUiHelper.CreateComboBox("-- Select Invoice --");
            _dtPay = new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top, Value = DateTime.Today };
            _txtAmount = SimUiHelper.CreateTextBox("0");
            _methodPanel = CreatePayMethodGroup();
            _txtRef = SimUiHelper.CreateTextBox("");

            var table = BuildFormGrid(2, 3);
            PlaceField(table, 0, 0, "Invoice", _cmbInvoice, true);
            PlaceField(table, 1, 0, "Payment Date", _dtPay, true);
            PlaceField(table, 0, 1, "Amount (PKR)", _txtAmount, true);
            PlaceField(table, 1, 1, "Payment Method", _methodPanel, true);
            PlaceField(table, 0, 2, "Transaction Reference", _txtRef, colSpan: 2);
            FormContent.Controls.Add(table);

            Load += (_, _) => LoadInvoices();
            WireCrud(SaveRecord, DeleteRecord, ClearForm);
        }

        private static FlowLayoutPanel CreatePayMethodGroup()
        {
            var p = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, FlowDirection = FlowDirection.TopDown };
            foreach (var (text, chk) in new[] { ("Bank Transfer", true), ("Cash", false), ("Cheque", false), ("Online", false), ("Credit Card", false) })
                p.Controls.Add(new RadioButton { Text = text, AutoSize = true, Checked = chk });
            return p;
        }

        private void LoadInvoices()
        {
            var items = _invoiceBl.GetAll()
                .Select(i => new UiComboItem { Id = i.InvoiceId, Text = i.InvoiceNumber + " / PKR " + i.BalanceDue.ToString("N0") })
                .ToList();
            UiCombo.Fill(_cmbInvoice, items, "-- Select Invoice --");
        }

        protected override void RefreshGrid()
        {
            Grid.Rows.Clear();
            var invoices = _invoiceBl.GetAll().ToDictionary(i => i.InvoiceId, i => i.InvoiceNumber);
            foreach (var p in _bl.GetAll())
            {
                string num = invoices.TryGetValue(p.InvoiceId, out var n) ? n : "";
                Grid.Rows.Add(p.PaymentId, num, p.PaymentDate.ToString("yyyy-MM-dd"),
                    p.Amount.ToString("N0"), p.PaymentMethod, p.TransactionReference ?? "");
            }
            SimUiHelper.FillActionCells(Grid);
        }

        protected override void LoadRowToForm(int id)
        {
            var p = _bl.GetById(id);
            if (p == null) return;
            EditId = p.PaymentId;
            UiCombo.SelectById(_cmbInvoice, p.InvoiceId);
            _dtPay.Value = p.PaymentDate.ToDateTime(TimeOnly.MinValue);
            _txtAmount.Text = p.Amount.ToString("0");
            SetRadioText(_methodPanel, p.PaymentMethod);
            _txtRef.Text = p.TransactionReference ?? "";
        }

        private void SaveRecord()
        {
            if (ValidationHelper.RequireCombo(_cmbInvoice, "invoice") is string iErr)
            {
                ShowMsg(iErr, false);
                return;
            }
            if (ValidationHelper.PositiveDecimal(_txtAmount.Text, "Amount", out decimal amount) is string aErr)
            {
                ShowMsg(aErr, false);
                return;
            }
            string method = GetRadioText(_methodPanel);
            if (string.IsNullOrEmpty(method))
            {
                ShowMsg("Select payment method.", false);
                return;
            }

            var pay = new Payment
            {
                PaymentId = EditId,
                InvoiceId = UiCombo.SelectedId(_cmbInvoice),
                PaymentDate = DateOnly.FromDateTime(_dtPay.Value),
                Amount = amount,
                PaymentMethod = method,
                TransactionReference = string.IsNullOrWhiteSpace(_txtRef.Text) ? null : _txtRef.Text.Trim()
            };

            var (ok, msg) = _bl.Save(pay);
            ShowMsg(msg, ok);
            if (ok) { RefreshGrid(); LoadInvoices(); TabControl.SelectedTab = ListTab; ClearForm(); }
        }

        private void DeleteRecord()
        {
            if (EditId <= 0) { ShowMsg("Select a payment first.", false); return; }
            if (!ConfirmDelete()) return;
            var (ok, msg) = _bl.Delete(EditId);
            ShowMsg(msg, ok);
            if (ok) { ClearForm(); RefreshGrid(); LoadInvoices(); }
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            _cmbInvoice.SelectedIndex = 0;
            _txtAmount.Text = "0";
            SetRadioText(_methodPanel, "Bank Transfer");
            _txtRef.Clear();
        }

        protected override void DeleteById(int id)
        {
            var (ok, msg) = _bl.Delete(id);
            ShowMsg(msg, ok);
            if (ok) { RefreshGrid(); LoadInvoices(); }
        }
    }
}
