using FinalProject_G29.DAL;
using FinalProject_G29.Models;

namespace FinalProject_G29.BL
{
    public class TechnicianBL
    {
        private readonly TechnicianDAL _dal = new();

        public List<Technician> GetAll() => _dal.GetAll();

        public List<Technician> GetActive() => _dal.GetActive();

        public Technician? GetById(int id) => _dal.GetById(id);

        public string? Validate(Technician t)
        {
            return ValidationHelper.FirstError(
                ValidationHelper.RequireText(t.FullName, "Full name"),
                ValidationHelper.Phone(t.Phone),
                ValidationHelper.Email(t.Email),
                ValidationHelper.Cnic(t.Cnic));
        }

        public (bool ok, string msg) Save(Technician t)
        {
            var err = Validate(t);
            if (err != null) return (false, err);

            if (t.TechnicianId == 0)
            {
                int id = _dal.Insert(t);
                t.TechnicianId = id;
                return (true, "Technician saved.");
            }

            if (!_dal.Update(t))
                return (false, "Could not update technician.");
            return (true, "Technician updated.");
        }

        public (bool ok, string msg) Delete(int id)
        {
            if (id <= 0) return (false, "Invalid technician.");
            if (!_dal.Delete(id)) return (false, "Could not delete technician.");
            return (true, "Technician deleted.");
        }
    }
}
