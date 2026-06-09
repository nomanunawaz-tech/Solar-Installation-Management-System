using FinalProject_G29.DAL;
using FinalProject_G29.Models;

namespace FinalProject_G29.BL
{
    public class PermitBL
    {
        private readonly PermitDAL _dal = new();

        public List<Permit> GetAll() => _dal.GetAll();

        public Permit? GetById(int id) => _dal.GetById(id);

        public string? Validate(Permit p)
        {
            if (p.InstallationId <= 0) return "Select an installation.";
            return ValidationHelper.FirstError(
                ValidationHelper.RequireText(p.PermitType, "Permit type"),
                ValidationHelper.RequireText(p.Authority, "Authority"));
        }

        public (bool ok, string msg) Save(Permit p)
        {
            var err = Validate(p);
            if (err != null) return (false, err);

            if (p.PermitId == 0)
            {
                int id = _dal.Insert(p);
                p.PermitId = id;
                return (true, "Permit saved.");
            }

            if (!_dal.Update(p))
                return (false, "Could not update permit.");
            return (true, "Permit updated.");
        }

        public (bool ok, string msg) Delete(int id)
        {
            if (id <= 0) return (false, "Invalid permit.");
            if (!_dal.Delete(id)) return (false, "Could not delete permit.");
            return (true, "Permit deleted.");
        }
    }
}
