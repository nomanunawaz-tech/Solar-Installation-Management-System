using System.Windows.Forms;

namespace FinalProject_G29.UI
{
    public class ProductCatalogUI : ModulePageForm
    {
        public ProductCatalogUI() : base("Product Catalog", "Manage products & equipment", "Products", "Add / Edit Product")
        {
            SearchBox.PlaceholderText = "Search products...";
            AddFilterCombo("All Types", "Panel", "Inverter", "Battery", "Mounting", "Cabling");
            AddExportButton();

            SetGridColumns("#", "Type", "Manufacturer", "Model", "Unit", "Unit Price (PKR)");
            AddSampleRows(
                new[] { "PRD-001", "Panel", "Jinko Solar", "Tiger Neo 550W", "Piece", "12,000" },
                new[] { "PRD-002", "Inverter", "Growatt", "MIN 10000TL-X", "Piece", "180,000" },
                new[] { "PRD-003", "Battery", "Pylontech", "US3000C 3.5kWh", "Unit", "95,000" }
            );

            var table = BuildFormGrid(2, 5);
            PlaceField(table, 0, 0, "Product Type", SimUiHelper.CreateComboBox("-- Select Type --", "Solar Panel", "Inverter", "Battery", "Mounting Structure", "DC/AC Cabling", "Monitoring Device"), true);
            PlaceField(table, 1, 0, "Manufacturer", SimUiHelper.CreateTextBox("e.g. Jinko Solar"), true);
            PlaceField(table, 0, 1, "Model Name / Number", SimUiHelper.CreateTextBox("e.g. Tiger Neo 550W"), true, 2);
            PlaceField(table, 0, 2, "Unit of Measurement", SimUiHelper.CreateComboBox("Piece", "Unit", "Meter", "Kg", "Set"));
            PlaceField(table, 1, 2, "Unit Price (PKR)", SimUiHelper.CreateTextBox("0"), true);

            var features = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, WrapContents = true };
            foreach (var (t, c) in new[] { ("In Stock", false), ("Available for Installation", true), ("Warranty Included", false), ("Import", false) })
                features.Controls.Add(new CheckBox { Text = t, AutoSize = true, Checked = c });
            PlaceField(table, 0, 3, "Product Features", features, colSpan: 2);
            PlaceField(table, 0, 4, "Description / Specifications", new TextBox { Multiline = true, Height = 80, Dock = DockStyle.Top, PlaceholderText = "Technical specifications..." }, colSpan: 2);

            FormContent.Controls.Add(table);
        }
    }
}
