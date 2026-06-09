using FinalProject_G29.DAL;
using FinalProject_G29.Models;

namespace FinalProject_G29.BL
{
    public class InstallationBL
    {
        private readonly InstallationDAL _dal = new();

        public List<Installation> GetAll() => _dal.GetAll();

        public Installation? GetById(int id) => _dal.GetById(id);

        public List<Installation> GetByStatus(string status) => _dal.GetByStatus(status);

        public string? Validate(Installation i)
        {
            if (i.CustomerId <= 0) return "Select a customer.";
            if (i.PropertyId <= 0) return "Select a property.";
            return ValidationHelper.FirstError(
                ValidationHelper.RequireText(i.ProjectNumber, "Project number"),
                i.SystemCapacityKw <= 0 ? "System capacity must be greater than zero." : null,
                i.TotalCost <= 0 ? "Total cost must be greater than zero." : null);
        }

        public (bool ok, string msg) Save(Installation i)
        {
            var err = Validate(i);
            if (err != null) return (false, err);

            if (i.InstallationId == 0)
            {
                i.CreatedBy = AppSession.UserId;
                int id = _dal.Insert(i);
                i.InstallationId = id;
                return (true, "Installation saved.");
            }

            if (!_dal.Update(i))
                return (false, "Could not update installation.");
            return (true, "Installation updated.");
        }

        public (bool ok, string msg) Delete(int id)
        {
            if (id <= 0) return (false, "Invalid installation.");
            if (!_dal.Delete(id)) return (false, "Could not delete installation.");
            return (true, "Installation deleted.");
        }

        public string GenerateProjectNumber()
        {
            return "PROJ-" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }
    }
}
