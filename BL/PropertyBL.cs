using FinalProject_G29.DAL;
using FinalProject_G29.Models;

namespace FinalProject_G29.BL
{
    public class PropertyBL
    {
        private readonly PropertyDAL _dal = new();

        public List<Property> GetAll() => _dal.GetAll();

        public Property? GetById(int id) => _dal.GetById(id);

        public List<Property> GetByCustomerId(int customerId) => _dal.GetByCustomerId(customerId);

        public string? Validate(Property p)
        {
            if (p.CustomerId <= 0)
                return "Select a customer.";
            return ValidationHelper.FirstError(
                ValidationHelper.RequireText(p.Address, "Address"),
                ValidationHelper.RequireText(p.RoofType, "Roof type"),
                ValidationHelper.RequireText(p.GridConnectionType, "Grid connection type"),
                p.RoofArea <= 0 ? "Roof area must be greater than zero." : null);
        }

        public (bool ok, string msg) Save(Property p)
        {
            var err = Validate(p);
            if (err != null) return (false, err);

            if (p.PropertyId == 0)
            {
                int id = _dal.Insert(p);
                p.PropertyId = id;
                return (true, "Property saved.");
            }

            if (!_dal.Update(p))
                return (false, "Could not update property.");
            return (true, "Property updated.");
        }

        public (bool ok, string msg) Delete(int id)
        {
            if (id <= 0) return (false, "Invalid property.");
            if (!_dal.Delete(id)) return (false, "Could not delete property.");
            return (true, "Property deleted.");
        }
    }
}
