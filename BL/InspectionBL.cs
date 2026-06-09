using FinalProject_G29.DAL;
using FinalProject_G29.Models;

namespace FinalProject_G29.BL
{
    public class InspectionBL
    {
        private readonly InspectionDAL _dal = new();

        public List<Inspection> GetAll() => _dal.GetAll();

        public Inspection? GetById(int id) => _dal.GetById(id);

        public string? Validate(Inspection i)
        {
            if (i.InstallationId <= 0) return "Select an installation.";
            if (i.TechnicianId <= 0) return "Select a technician.";
            return ValidationHelper.FirstError(
                ValidationHelper.RequireText(i.InspectionType, "Inspection type"),
                ValidationHelper.RequireText(i.Result, "Result"));
        }

        public (bool ok, string msg) Save(Inspection i)
        {
            var err = Validate(i);
            if (err != null) return (false, err);

            if (i.InspectionId == 0)
            {
                int id = _dal.Insert(i);
                i.InspectionId = id;
                return (true, "Inspection saved.");
            }

            if (!_dal.Update(i))
                return (false, "Could not update inspection.");
            return (true, "Inspection updated.");
        }

        public (bool ok, string msg) Delete(int id)
        {
            if (id <= 0) return (false, "Invalid inspection.");
            if (!_dal.Delete(id)) return (false, "Could not delete inspection.");
            return (true, "Inspection deleted.");
        }
    }
}
