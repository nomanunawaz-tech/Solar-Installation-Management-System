using System.Windows.Forms;

namespace FinalProject_G29.UI
{
    public class TechnicianUI : ModulePageForm
    {
        public TechnicianUI() : base("Technicians", "Manage field technicians", "Technician List", "Add / Edit Technician")
        {
            SearchBox.PlaceholderText = "Search technicians...";
            AddFilterCombo("All Specializations", "Installation", "Maintenance", "Inspection");
            AddExportButton();

            SetGridColumns("#", "Full Name", "Phone", "Email", "Certification", "Specialization", "Active Orders");
            AddSampleRows(
                new[] { "TEC-001", "Usman Ali", "0321-1111111", "usman@sims.com", "AEDB Certified", "Installation", "3" },
                new[] { "TEC-002", "Hamid Shah", "0333-2222222", "hamid@sims.com", "PEC Licensed", "Maintenance", "1" }
            );

            var table = BuildFormGrid(2, 6);
            PlaceField(table, 0, 0, "Full Name", SimUiHelper.CreateTextBox("e.g. Usman Ali"), true, 2);
            PlaceField(table, 0, 1, "Phone Number", SimUiHelper.CreateTextBox("0321-XXXXXXX"));
            PlaceField(table, 1, 1, "Email Address", SimUiHelper.CreateTextBox("tech@sims.com"));
            PlaceField(table, 0, 2, "Certification", SimUiHelper.CreateComboBox("-- Select --", "AEDB Certified", "PEC Licensed", "NEPRA Approved", "ISO Certified"));
            PlaceField(table, 1, 2, "Certification Expiry", new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top });

            var specPanel = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, WrapContents = true, Width = 400 };
            foreach (var s in new[] { "Panel Installation", "Inverter / Electrical", "Battery Systems", "Routine Maintenance", "Inspection & Audit" })
                specPanel.Controls.Add(new CheckBox { Text = s, AutoSize = true, ForeColor = SimUiHelper.TextMuted, Checked = s == "Panel Installation" });
            PlaceField(table, 0, 3, "Specialization", specPanel, colSpan: 2);

            var availPanel = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, FlowDirection = FlowDirection.TopDown };
            availPanel.Controls.Add(new RadioButton { Text = "Full-time", AutoSize = true, Checked = true });
            availPanel.Controls.Add(new RadioButton { Text = "Part-time", AutoSize = true });
            availPanel.Controls.Add(new RadioButton { Text = "On-call", AutoSize = true });
            PlaceField(table, 0, 4, "Availability", availPanel);
            PlaceField(table, 1, 4, "Notes / Bio", new TextBox { Multiline = true, Height = 80, Dock = DockStyle.Top, PlaceholderText = "Technician skills, experience notes..." });

            FormContent.Controls.Add(table);
        }
    }
}
