using FinalProject_G29.DAL;
using FinalProject_G29.Models;

namespace FinalProject_G29.BL
{
    public class InvoiceBL
    {
        private readonly InvoiceDAL _dal = new();

        public List<Invoice> GetAll() => _dal.GetAll();

        public Invoice? GetById(int id) => _dal.GetById(id);

        public string? Validate(Invoice inv)
        {
            if (inv.CustomerId <= 0) return "Select a customer.";
            return ValidationHelper.FirstError(
                ValidationHelper.RequireText(inv.InvoiceNumber, "Invoice number"),
                inv.Subtotal <= 0 ? "Amount must be greater than zero." : null,
                inv.DueDate < inv.InvoiceDate ? "Due date cannot be before issue date." : null);
        }

        public (bool ok, string msg) Save(Invoice inv)
        {
            var err = Validate(inv);
            if (err != null) return (false, err);

            if (inv.TotalAmount == 0)
                inv.TotalAmount = inv.Subtotal + inv.TaxAmount - inv.DiscountAmount;
            if (inv.BalanceDue == 0)
                inv.BalanceDue = inv.TotalAmount - inv.AmountPaid;

            if (inv.InvoiceId == 0)
            {
                inv.IssuedBy = AppSession.UserId;
                int id = _dal.Insert(inv);
                inv.InvoiceId = id;
                return (true, "Invoice saved.");
            }

            if (!_dal.Update(inv))
                return (false, "Could not update invoice.");
            return (true, "Invoice updated.");
        }

        public (bool ok, string msg) Delete(int id)
        {
            if (id <= 0) return (false, "Invalid invoice.");
            if (!_dal.Delete(id)) return (false, "Could not delete invoice.");
            return (true, "Invoice deleted.");
        }

        public string GenerateNumber()
        {
            return "INV-" + DateTime.Now.ToString("yyyyMMddHHmmss");
        }
    }
}
