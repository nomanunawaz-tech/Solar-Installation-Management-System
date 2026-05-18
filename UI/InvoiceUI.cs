using System.Windows.Forms;

namespace FinalProject_G29.UI
{
    public class InvoiceUI : ModulePageForm
    {
        public InvoiceUI() : base("Invoices", "Manage billing & invoices", "Invoice List", "Add / Edit Invoice")
        {
            SearchBox.PlaceholderText = "Search invoices...";
            AddFilterCombo("All Statuses", "Paid", "Unpaid", "Overdue", "Draft");
            AddExportButton();

            SetGridColumns("#", "Customer", "Work Order", "Issued", "Due Date", "Amount (PKR)", "Status");
            AddSampleRows(
                new[] { "INV-188", "Ahmed Raza", "WO-041", "2025-04-01", "2025-04-15", "850,000", "Paid" },
                new[] { "INV-189", "Sara Khan", "WO-042", "2025-05-01", "2025-05-15", "600,000", "Unpaid" },
                new[] { "INV-190", "Zain Malik", "WO-043", "2025-04-10", "2025-04-25", "320,000", "Overdue" }
            );

            var table = BuildFormGrid(2, 5);
            PlaceField(table, 0, 0, "Customer", SimUiHelper.CreateComboBox("-- Select Customer --", "Ahmed Raza", "Sara Khan", "Zain Malik"), true);
            PlaceField(table, 1, 0, "Work Order", SimUiHelper.CreateComboBox("-- Link Work Order --", "WO-041: Installation", "WO-042: Maintenance"));
            PlaceField(table, 0, 1, "Issue Date", new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top, Value = DateTime.Today }, true);
            PlaceField(table, 1, 1, "Due Date", new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top }, true);
            PlaceField(table, 0, 2, "Amount (PKR)", SimUiHelper.CreateTextBox("0"), true);
            PlaceField(table, 1, 2, "Status", CreateInvoiceStatusGroup());
            PlaceField(table, 0, 3, "Invoice Notes", new TextBox { Multiline = true, Height = 70, Dock = DockStyle.Top, PlaceholderText = "Payment terms, bank details..." }, colSpan: 2);

            var methods = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, WrapContents = true };
            foreach (var (t, c) in new[] { ("Bank Transfer", true), ("Cash", true), ("EasyPaisa", false), ("JazzCash", false), ("Cheque", false) })
                methods.Controls.Add(new CheckBox { Text = t, AutoSize = true, Checked = c });
            PlaceField(table, 0, 4, "Payment Methods Accepted", methods, colSpan: 2);

            FormContent.Controls.Add(table);
        }

        private static FlowLayoutPanel CreateInvoiceStatusGroup()
        {
            var p = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, WrapContents = true };
            foreach (var s in new[] { "Draft", "Sent", "Paid", "Overdue" })
                p.Controls.Add(new RadioButton { Text = s, AutoSize = true, Checked = s == "Draft" });
            return p;
        }
    }
}
