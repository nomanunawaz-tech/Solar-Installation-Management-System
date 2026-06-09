using FinalProject_G29.DAL;
using FinalProject_G29.Models;

namespace FinalProject_G29.BL
{
    public class SupplierBL
    {
        private readonly SupplierDAL _dal = new();

        public List<Supplier> GetAll() => _dal.GetAll();

        public Supplier? GetById(int id) => _dal.GetById(id);

        public string? Validate(Supplier s)
        {
            return ValidationHelper.RequireText(s.SupplierName, "Supplier name");
        }

        public (bool ok, string msg) Save(Supplier s)
        {
            var err = Validate(s);
            if (err != null) return (false, err);

            if (s.SupplierId == 0)
            {
                int id = _dal.Insert(s);
                s.SupplierId = id;
                return (true, "Supplier saved.");
            }

            if (!_dal.Update(s))
                return (false, "Could not update supplier.");
            return (true, "Supplier updated.");
        }

        public (bool ok, string msg) Delete(int id)
        {
            if (id <= 0) return (false, "Invalid supplier.");
            if (!_dal.Delete(id)) return (false, "Could not delete supplier.");
            return (true, "Supplier deleted.");
        }
    }
}
