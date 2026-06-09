using FinalProject_G29.BL;
using FinalProject_G29.Models;

namespace FinalProject_G29.UI
{
    public class ProductCatalogUI : ModulePageForm
    {
        private readonly ProductCatalogueBL _bl = new();
        private ComboBox _cmbType = null!;
        private TextBox _txtManufacturer = null!;
        private TextBox _txtModel = null!;
        private ComboBox _cmbUnit = null!;
        private TextBox _txtPrice = null!;
        private TextBox _txtSpecs = null!;
        private ComboBox _filterType = null!;

        public ProductCatalogUI() : base("Product Catalog", "Manage products & equipment", "Products", "Add / Edit Product")
        {
            SearchBox.PlaceholderText = "Search products...";
            _filterType = AddFilterCombo("All Types", "Solar Panel", "Inverter", "Battery", "Mounting Structure", "Cable", "Other");
            _filterType.SelectedIndexChanged += (_, _) => RefreshGrid();

            SetGridColumns("ID", "Type", "Name", "Manufacturer", "Model", "Unit Price");

            _cmbType = SimUiHelper.CreateComboBox("-- Select Type --", "Solar Panel", "Inverter", "Battery", "Mounting Structure", "Cable", "Other");
            _txtManufacturer = SimUiHelper.CreateTextBox("");
            _txtModel = SimUiHelper.CreateTextBox("");
            _cmbUnit = SimUiHelper.CreateComboBox("piece", "meter", "kg", "set");
            _txtPrice = SimUiHelper.CreateTextBox("0");
            _txtSpecs = new TextBox { Multiline = true, Height = 70, Dock = DockStyle.Top };

            var table = BuildFormGrid(2, 4);
            PlaceField(table, 0, 0, "Category", _cmbType, true);
            PlaceField(table, 1, 0, "Manufacturer", _txtManufacturer);
            PlaceField(table, 0, 1, "Product Name", _txtModel, true, 2);
            PlaceField(table, 0, 2, "Unit", _cmbUnit);
            PlaceField(table, 1, 2, "Unit Price (PKR)", _txtPrice, true);
            PlaceField(table, 0, 3, "Specifications", _txtSpecs, colSpan: 2);
            FormContent.Controls.Add(table);

            WireCrud(SaveRecord, DeleteRecord, ClearForm);
        }

        protected override void RefreshGrid()
        {
            Grid.Rows.Clear();
            string q = SearchBox.Text.Trim().ToLower();
            string type = _filterType.Text;
            foreach (var p in _bl.GetAll())
            {
                if (type != "All Types" && p.Category != type) continue;
                if (q.Length > 0 && !p.ProductName.ToLower().Contains(q) && !(p.Manufacturer ?? "").ToLower().Contains(q))
                    continue;
                Grid.Rows.Add(p.ProductId, p.Category, p.ProductName, p.Manufacturer ?? "", p.Model ?? "", p.UnitPrice.ToString("N0"));
            }
            SimUiHelper.FillActionCells(Grid);
        }

        protected override void LoadRowToForm(int id)
        {
            var p = _bl.GetById(id);
            if (p == null) return;
            EditId = p.ProductId;
            _cmbType.Text = p.Category;
            _txtManufacturer.Text = p.Manufacturer ?? "";
            _txtModel.Text = p.ProductName;
            _cmbUnit.Text = p.Unit;
            _txtPrice.Text = p.UnitPrice.ToString("0");
            _txtSpecs.Text = p.Specifications ?? "";
        }

        private void SaveRecord()
        {
            if (ValidationHelper.RequireCombo(_cmbType, "category") is string cErr)
            {
                ShowMsg(cErr, false);
                return;
            }
            if (ValidationHelper.PositiveDecimal(_txtPrice.Text, "Unit price", out decimal price) is string pErr)
            {
                ShowMsg(pErr, false);
                return;
            }

            var item = new ProductCatalogue
            {
                ProductId = EditId,
                Category = _cmbType.Text,
                ProductName = _txtModel.Text.Trim(),
                Manufacturer = string.IsNullOrWhiteSpace(_txtManufacturer.Text) ? null : _txtManufacturer.Text.Trim(),
                Model = _txtModel.Text.Trim(),
                Unit = _cmbUnit.Text,
                UnitPrice = price,
                Specifications = string.IsNullOrWhiteSpace(_txtSpecs.Text) ? null : _txtSpecs.Text.Trim(),
                IsActive = true
            };

            var (ok, msg) = _bl.Save(item);
            ShowMsg(msg, ok);
            if (ok) { EditId = item.ProductId; RefreshGrid(); TabControl.SelectedTab = ListTab; }
        }

        private void DeleteRecord()
        {
            if (EditId <= 0) { ShowMsg("Select a product first.", false); return; }
            if (!ConfirmDelete()) return;
            var (ok, msg) = _bl.Delete(EditId);
            ShowMsg(msg, ok);
            if (ok) { ClearForm(); RefreshGrid(); }
        }

        protected override void ClearForm()
        {
            base.ClearForm();
            _cmbType.SelectedIndex = 0;
            _txtManufacturer.Clear();
            _txtModel.Clear();
            _txtPrice.Text = "0";
            _txtSpecs.Clear();
            _cmbUnit.SelectedIndex = 0;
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
