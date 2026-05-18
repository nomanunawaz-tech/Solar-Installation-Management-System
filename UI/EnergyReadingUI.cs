using System.Drawing;
using System.Windows.Forms;

namespace FinalProject_G29.UI
{
    public class EnergyReadingUI : ModulePageForm
    {
        public EnergyReadingUI() : base("Energy Readings", "Monitor energy generation data", "Readings List", "Add / Edit Reading")
        {
            SearchBox.PlaceholderText = "Search readings...";
            AddFilterCombo("All Installations", "IN-001", "IN-002");
            AddExportButton();

            SetGridColumns("#", "Installation", "Period Start", "Period End", "Generated (kWh)", "Exported (kWh)", "Consumed (kWh)", "CO₂ Saved (kg)");
            AddSampleRows(
                new[] { "ER-001", "IN-001", "2025-04-01", "2025-04-30", "1,220", "480", "740", "610" },
                new[] { "ER-002", "IN-002", "2025-04-01", "2025-04-30", "854", "310", "544", "427" }
            );

            var table = BuildFormGrid(2, 4);
            PlaceField(table, 0, 0, "Installation", SimUiHelper.CreateComboBox("-- Select Installation --", "IN-001: Ahmed Raza", "IN-002: Sara Khan"), true, 2);
            PlaceField(table, 0, 1, "Period Start", new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top }, true);
            PlaceField(table, 1, 1, "Period End", new DateTimePicker { Format = DateTimePickerFormat.Short, Dock = DockStyle.Top }, true);
            PlaceField(table, 0, 2, "kWh Generated", SimUiHelper.CreateTextBox("0.00"));
            PlaceField(table, 1, 2, "kWh Exported to Grid", SimUiHelper.CreateTextBox("0.00"));
            PlaceField(table, 0, 3, "kWh Consumed On-site", SimUiHelper.CreateTextBox("0.00"));
            var co2 = SimUiHelper.CreateTextBox("Auto-calculated");
            co2.ReadOnly = true;
            co2.BackColor = Color.FromArgb(244, 251, 247);
            PlaceField(table, 1, 3, "CO₂ Saved (kg)", co2);

            FormContent.Controls.Add(table);
        }
    }
}
