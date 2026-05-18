using System.Windows.Forms;

namespace FinalProject_G29.UI
{
    public class PaymentUI : ModulePageForm
    {
        public PaymentUI() : base("Payments", "Track payment records", "Payment List", "Record Payment")
        {
            SearchBox.PlaceholderText = "Search payments...";
            AddFilterCombo("All Methods", "Bank Transfer", "Cash", "EasyPaisa", "Cheque");
            AddExportButton();

            SetGridColumns("#", "Invoice", "Payment Date", "Amount (PKR)", "Method", "Transaction Ref");
            AddSampleRows(
                new[] { "PAY-001", "INV-188", "2025-04-14", "850,000", "Bank Transfer", "TXN-2025-00411" },
                new[] { "PAY-002", "INV-190", "2025-04-20", "160,000", "Cash", "CASH-20APR" }
            );

            var table = BuildFormGrid(2, 4);
            PlaceField(table, 0, 0, "Invoice", SimUiHelper.CreateComboBox("-- Select Invoice --", "INV-188: Ahmed / PKR 850,000", "INV-189: Sara / PKR 600,000"), true);
            PlaceField(table, 1, 0, "Payment Date", new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top, Value = DateTime.Today }, true);
            PlaceField(table, 0, 1, "Amount Paid (PKR)", SimUiHelper.CreateTextBox("0"), true);
            PlaceField(table, 1, 1, "Payment Method", CreatePayMethodGroup());
            PlaceField(table, 0, 2, "Transaction Reference", SimUiHelper.CreateTextBox("Bank reference, cheque number..."), colSpan: 2);

            FormContent.Controls.Add(table);
        }

        private static FlowLayoutPanel CreatePayMethodGroup()
        {
            var p = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, FlowDirection = FlowDirection.TopDown };
            foreach (var (text, chk) in new[] { ("Bank Transfer", true), ("Cash", false), ("EasyPaisa", false), ("JazzCash", false), ("Cheque", false) })
                p.Controls.Add(new RadioButton { Text = text, AutoSize = true, Checked = chk });
            return p;
        }
    }
}
