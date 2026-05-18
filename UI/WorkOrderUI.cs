using System.Windows.Forms;

namespace FinalProject_G29.UI
{
    public class WorkOrderUI : ModulePageForm
    {
        public WorkOrderUI() : base("Work Orders", "Manage field work orders", "Work Orders", "Add / Edit Work Order")
        {
            SearchBox.PlaceholderText = "Search work orders...";
            AddFilterCombo("All Types", "Installation", "Maintenance", "Repair", "Inspection");
            AddFilterCombo("All Statuses", "Draft", "Scheduled", "In Progress", "Completed");
            AddExportButton();

            SetGridColumns("#", "Installation", "Technician", "Type", "Scheduled", "Completed", "Status");
            AddSampleRows(
                new[] { "WO-041", "IN-001", "Usman Ali", "Installation", "2025-05-20", "—", "Pending" },
                new[] { "WO-042", "IN-002", "Hamid Shah", "Maintenance", "2025-05-18", "—", "Scheduled" }
            );

            var table = BuildFormGrid(2, 5);
            PlaceField(table, 0, 0, "Installation", SimUiHelper.CreateComboBox("-- Select Installation --", "IN-001: Ahmed Raza / Lahore", "IN-002: Sara Khan / Karachi"), true);
            PlaceField(table, 1, 0, "Assigned Technician", SimUiHelper.CreateComboBox("-- Assign Technician --", "Usman Ali (Installation)", "Hamid Shah (Maintenance)"), true);
            PlaceField(table, 0, 1, "Work Order Type", SimUiHelper.CreateComboBox("Installation", "Maintenance", "Repair", "Inspection", "Emergency"));
            PlaceField(table, 1, 1, "Priority", CreatePriorityGroup());
            PlaceField(table, 0, 2, "Scheduled Date", new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top }, true);
            PlaceField(table, 1, 2, "Completed Date", new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top });
            PlaceField(table, 0, 3, "Status", SimUiHelper.CreateComboBox("Draft", "Scheduled", "In Progress", "Completed", "Cancelled"), true);
            PlaceField(table, 0, 4, "Work Notes / Instructions", new TextBox { Multiline = true, Height = 100, Dock = DockStyle.Top, PlaceholderText = "Describe the work to be done..." }, colSpan: 2);

            FormContent.Controls.Add(table);
        }

        private static FlowLayoutPanel CreatePriorityGroup()
        {
            var p = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top };
            foreach (var (text, chk) in new[] { ("Low", false), ("Normal", true), ("High", false), ("Urgent", false) })
            {
                var rb = new RadioButton { Text = text, AutoSize = true, Checked = chk };
                p.Controls.Add(rb);
            }
            return p;
        }
    }
}
