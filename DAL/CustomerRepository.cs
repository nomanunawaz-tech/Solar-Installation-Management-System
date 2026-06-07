using FinalProject_G29.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_G29.DAL
{
    public class CustomerRepository : BaseRepository<Customer>
    {
        public CustomerRepository(SimsDbContext context) : base(context) { }

        public List<Customer> GetByStatus(string status)
        {
            return Find(c => c.Status == status).ToList();
        }

        public List<Customer> GetByCity(string city)
        {
            return Find(c => c.City == city).ToList();
        }

        public Customer? GetByCnic(string cnic)
        {
            return Find(c => c.Cnic == cnic).FirstOrDefault();
        }

        public List<Customer> GetByPhoneNumber(string phone)
        {
            return Find(c => c.Phone == phone).ToList();
        }

        public List<Customer> GetLeads()
        {
            return Find(c => c.Status == "Lead").ToList();
        }

        public List<Customer> GetProspects()
        {
            return Find(c => c.Status == "Prospect").ToList();
        }

        public List<Customer> GetActiveCustomers()
        {
            return Find(c => c.Status == "Customer" || c.Status == "Prospect").ToList();
        }

        public int GetTotalCustomers()
        {
            return Count(c => c.Status == "Customer");
        }

        public List<Customer> SearchCustomers(string searchTerm)
        {
            return Find(c => 
                c.FullName.Contains(searchTerm) || 
                c.Email.Contains(searchTerm) || 
                c.Phone.Contains(searchTerm)
            ).ToList();
        }

        public Customer? GetWithProperties(int customerId)
        {
            return _context.Customers
                .Include(c => c.Properties)
                .FirstOrDefault(c => c.CustomerId == customerId);
        }

        public List<Customer> GetConvertedCustomersSince(DateTime date)
        {
            return Find(c => 
                c.ConvertedToCustomerDate.HasValue && 
                c.ConvertedToCustomerDate.Value.ToDateTime(TimeOnly.MinValue) >= date
            ).ToList();
        }
    }
}
