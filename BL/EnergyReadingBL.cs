using FinalProject_G29.DAL;
using FinalProject_G29.Models;

namespace FinalProject_G29.BL
{
    public class EnergyReadingBL
    {
        private readonly EnergyReadingDAL _dal = new();

        public List<EnergyReading> GetAll() => _dal.GetAll();

        public EnergyReading? GetById(long id) => _dal.GetById(id);

        public string? Validate(EnergyReading er)
        {
            if (er.InstallationId <= 0) return "Select an installation.";
            if (er.PeriodEnd < er.PeriodStart) return "Period end cannot be before period start.";
            if (er.KwhGenerated < 0) return "Generated kWh cannot be negative.";
            return null;
        }

        public (bool ok, string msg) Save(EnergyReading er)
        {
            var err = Validate(er);
            if (err != null) return (false, err);

            if (er.ReadingId == 0)
            {
                er.RecordedBy = AppSession.UserId;
                _dal.Insert(er);
                return (true, "Reading saved.");
            }

            if (!_dal.Update(er))
                return (false, "Could not update reading.");
            return (true, "Reading updated.");
        }

        public (bool ok, string msg) Delete(long id)
        {
            if (id <= 0) return (false, "Invalid reading.");
            if (!_dal.Delete(id)) return (false, "Could not delete reading.");
            return (true, "Reading deleted.");
        }
    }
}
