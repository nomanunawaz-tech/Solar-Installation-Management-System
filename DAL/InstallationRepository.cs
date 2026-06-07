using FinalProject_G29.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_G29.DAL
{
    public class InstallationRepository : BaseRepository<Installation>
    {
        public InstallationRepository(SimsDbContext context) : base(context) { }

        public List<Installation> GetByStatus(string status)
        {
            return Find(i => i.Status == status).ToList();
        }

        public List<Installation> GetByCustomer(int customerId)
        {
            return Find(i => i.CustomerId == customerId).ToList();
        }

        public List<Installation> GetByProperty(int propertyId)
        {
            return Find(i => i.PropertyId == propertyId).ToList();
        }

        public Installation? GetByProjectNumber(string projectNumber)
        {
            return Find(i => i.ProjectNumber == projectNumber).FirstOrDefault();
        }

        public List<Installation> GetCompleted()
        {
            return Find(i => i.Status == "Completed").ToList();
        }

        public List<Installation> GetOngoing()
        {
            return Find(i => i.Status != "Completed" && i.Status != "Cancelled").ToList();
        }

        public List<Installation> GetDueForCompletion()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            return Find(i => 
                i.Status != "Completed" && 
                i.EstimatedCompletionDate.HasValue && 
                i.EstimatedCompletionDate.Value < today
            ).ToList();
        }

        public Installation? GetWithDetails(int installationId)
        {
            return _context.Installations
                .Include(i => i.Customer)
                .Include(i => i.Property)
                .Include(i => i.InstallationItems)
                .Include(i => i.Inspections)
                .FirstOrDefault(i => i.InstallationId == installationId);
        }

        public List<Installation> GetByCapacityRange(decimal minKw, decimal maxKw)
        {
            return Find(i => 
                i.SystemCapacityKw >= minKw && 
                i.SystemCapacityKw <= maxKw
            ).ToList();
        }

        public decimal GetTotalCapacityInstalled()
        {
            var completed = GetCompleted();
            return completed.Sum(i => i.SystemCapacityKw);
        }

        public decimal GetAverageInstallationCost()
        {
            var installations = GetAll();
            return installations.Any() ? installations.Average(i => (double)i.TotalCost) : 0;
        }

        public List<Installation> GetWarrantyExpiringWithin(int daysFromNow)
        {
            var checkDate = DateOnly.FromDateTime(DateTime.Now.AddDays(daysFromNow));
            return Find(i => 
                i.WarrantyExpiryDate.HasValue && 
                i.WarrantyExpiryDate.Value <= checkDate
            ).ToList();
        }

        public int GetCompletedCount()
        {
            return Count(i => i.Status == "Completed");
        }

        public List<Installation> GetCreatedByUser(int userId)
        {
            return Find(i => i.CreatedBy == userId).ToList();
        }
    }
}
