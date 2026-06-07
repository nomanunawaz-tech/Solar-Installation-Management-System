using FinalProject_G29.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProject_G29.DAL
{
    public class InvoiceRepository : BaseRepository<Invoice>
    {
        public InvoiceRepository(SimsDbContext context) : base(context) { }

        public Invoice? GetByInvoiceNumber(string invoiceNumber)
        {
            return Find(i => i.InvoiceNumber == invoiceNumber).FirstOrDefault();
        }

        public List<Invoice> GetByStatus(string status)
        {
            return Find(i => i.Status == status).ToList();
        }

        public List<Invoice> GetByCustomer(int customerId)
        {
            return Find(i => i.CustomerId == customerId).ToList();
        }

        public List<Invoice> GetOverdue()
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            return Find(i => 
                i.Status != "Paid" && 
                i.DueDate < today
            ).ToList();
        }

        public List<Invoice> GetUnpaid()
        {
            return Find(i => 
                i.Status == "Sent" || 
                i.Status == "Partially Paid" || 
                i.Status == "Overdue"
            ).ToList();
        }

        public List<Invoice> GetByDateRange(DateOnly startDate, DateOnly endDate)
        {
            return Find(i => 
                i.InvoiceDate >= startDate && 
                i.InvoiceDate <= endDate
            ).ToList();
        }

        public Invoice? GetWithDetails(int invoiceId)
        {
            return _context.Invoices
                .Include(i => i.Customer)
                .Include(i => i.Installation)
                .FirstOrDefault(i => i.InvoiceId == invoiceId);
        }

        public decimal GetTotalRevenueByStatus(string status)
        {
            var invoices = Find(i => i.Status == status);
            return invoices.Sum(i => i.TotalAmount);
        }

        public decimal GetTotalOutstanding()
        {
            var unpaid = GetUnpaid();
            return unpaid.Sum(i => i.BalanceDue);
        }

        public decimal GetTotalAmountPaid()
        {
            var allInvoices = GetAll();
            return allInvoices.Sum(i => i.AmountPaid);
        }

        public List<Invoice> GetByInstallation(int installationId)
        {
            return Find(i => i.InstallationId == installationId).ToList();
        }

        public List<Invoice> GetDraftInvoices()
        {
            return Find(i => i.Status == "Draft").ToList();
        }

        public void UpdateInvoiceStatus(int invoiceId, string newStatus)
        {
            var invoice = GetById(invoiceId);
            if (invoice != null)
            {
                invoice.Status = newStatus;
                Update(invoice);
            }
        }

        public int GetInvoiceCountByStatus(string status)
        {
            return Count(i => i.Status == status);
        }

        public List<Invoice> SearchInvoices(string searchTerm)
        {
            return Find(i => 
                i.InvoiceNumber.Contains(searchTerm) || 
                i.Customer.FullName.Contains(searchTerm)
            ).ToList();
        }
    }
}
