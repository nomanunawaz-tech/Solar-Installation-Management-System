using FinalProject_G29.DAL;
using FinalProject_G29.Models;

namespace FinalProject_G29.BL
{
    public class ProductCatalogueBL
    {
        private readonly ProductCatalogueDAL _dal = new();

        public List<ProductCatalogue> GetAll() => _dal.GetAll();

        public List<ProductCatalogue> GetActive() => _dal.GetActive();

        public ProductCatalogue? GetById(int id) => _dal.GetById(id);

        public string? Validate(ProductCatalogue p)
        {
            return ValidationHelper.FirstError(
                ValidationHelper.RequireText(p.ProductName, "Product name"),
                ValidationHelper.RequireText(p.Category, "Category"),
                p.UnitPrice <= 0 ? "Unit price must be greater than zero." : null);
        }

        public (bool ok, string msg) Save(ProductCatalogue p)
        {
            var err = Validate(p);
            if (err != null) return (false, err);

            if (p.ProductId == 0)
            {
                int id = _dal.Insert(p);
                p.ProductId = id;
                return (true, "Product saved.");
            }

            if (!_dal.Update(p))
                return (false, "Could not update product.");
            return (true, "Product updated.");
        }

        public (bool ok, string msg) Delete(int id)
        {
            if (id <= 0) return (false, "Invalid product.");
            if (!_dal.Delete(id)) return (false, "Could not delete product.");
            return (true, "Product deleted.");
        }
    }
}
