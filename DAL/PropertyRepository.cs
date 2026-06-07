using FinalProject_G29.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_G29.DAL
{
    public class PropertyRepository : BaseRepository<Property>
    {
        public PropertyRepository(SimsDbContext context) : base(context) { }

        public List<Property> GetByCustomer(int customerId)
        {
            return Find(p => p.CustomerId == customerId).ToList();
        }

        public List<Property> GetByCity(string city)
        {
            return Find(p => p.City == city).ToList();
        }

        public List<Property> GetByRoofType(string roofType)
        {
            return Find(p => p.RoofType == roofType).ToList();
        }

        public List<Property> GetByGridConnection(string gridType)
        {
            return Find(p => p.GridConnectionType == gridType).ToList();
        }

        public List<Property> GetPropertiesWithSufficientRoofArea(decimal minArea)
        {
            return Find(p => p.RoofArea >= minArea).ToList();
        }

        public Property? GetWithInstallations(int propertyId)
        {
            return _context.Properties
                .Include(p => p.Installations)
                .FirstOrDefault(p => p.PropertyId == propertyId);
        }

        public Property? GetWithCustomer(int propertyId)
        {
            return _context.Properties
                .Include(p => p.Customer)
                .FirstOrDefault(p => p.PropertyId == propertyId);
        }

        public List<Property> GetWithHighElectricityUsage(decimal minUsage)
        {
            return Find(p => 
                p.MonthlyElectricityUsage.HasValue && 
                p.MonthlyElectricityUsage.Value >= minUsage
            ).ToList();
        }

        public List<Property> SearchProperties(string searchTerm)
        {
            return Find(p => 
                p.PropertyName.Contains(searchTerm) || 
                p.Address.Contains(searchTerm) || 
                p.City.Contains(searchTerm)
            ).ToList();
        }

        public decimal GetAverageRoofArea()
        {
            var properties = GetAll();
            return properties.Any() ? properties.Average(p => (double)p.RoofArea) : 0;
        }
    }
}
