using System.Windows.Forms;

namespace FinalProject_G29.UI
{
    public class PermitUI : ModulePageForm
    {
        public PermitUI() : base("Permits", "Manage installation permits", "Permit List", "Add / Edit Permit")
        {
            SearchBox.PlaceholderText = "Search permits...";
            AddFilterCombo("All Statuses", "Approved", "Pending", "Expired", "Rejected");
            AddExportButton();

            SetGridColumns("#", "Installation", "Authority", "Permit Number", "Type", "Issued", "Expiry", "Status");
            AddSampleRows(
                new[] { "PM-001", "IN-001", "LESCO", "LESC-2024-001", "Net Metering", "2024-01-20", "2029-01-20", "Approved" },
                new[] { "PM-002", "IN-002", "AEDB", "AEDB-2024-055", "Grid Connection", "2024-03-22", "2027-03-22", "Pending" }
            );

            var table = BuildFormGrid(2, 5);
            PlaceField(table, 0, 0, "Installation", SimUiHelper.CreateComboBox("-- Select Installation --", "IN-001: Ahmed Raza", "IN-002: Sara Khan"), true);
            PlaceField(table, 1, 0, "Issuing Authority", SimUiHelper.CreateComboBox("-- Select Authority --", "LESCO", "IESCO", "KESC", "AEDB", "NEPRA", "Local Municipal"), true);
            PlaceField(table, 0, 1, "Permit Number", SimUiHelper.CreateTextBox("e.g. LESC-2024-001"));
            PlaceField(table, 1, 1, "Permit Type", SimUiHelper.CreateComboBox("Net Metering", "Grid Connection", "Building Approval", "Environmental"));
            PlaceField(table, 0, 2, "Issue Date", new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top });
            PlaceField(table, 1, 2, "Expiry Date", new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top });
            PlaceField(table, 0, 3, "Status", CreateStatusGroup(), colSpan: 2);

            FormContent.Controls.Add(table);
        }

        private static FlowLayoutPanel CreateStatusGroup()
        {
            var p = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, WrapContents = true };
            foreach (var s in new[] { "Pending", "Approved", "Rejected", "Expired", "Under Review" })
                p.Controls.Add(new RadioButton { Text = s, AutoSize = true, Checked = s == "Pending" });
            return p;
        }
    }
}
