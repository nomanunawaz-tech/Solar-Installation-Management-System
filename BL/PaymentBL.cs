using FinalProject_G29.DAL;
using FinalProject_G29.Models;

namespace FinalProject_G29.BL
{
    public class PaymentBL
    {
        private readonly PaymentDAL _dal = new();

        public List<Payment> GetAll() => _dal.GetAll();

        public Payment? GetById(int id) => _dal.GetById(id);

        public string? Validate(Payment p)
        {
            if (p.InvoiceId <= 0) return "Select an invoice.";
            return ValidationHelper.FirstError(
                ValidationHelper.RequireText(p.PaymentMethod, "Payment method"),
                p.Amount <= 0 ? "Amount must be greater than zero." : null);
        }

        public (bool ok, string msg) Save(Payment p)
        {
            var err = Validate(p);
            if (err != null) return (false, err);

            if (p.PaymentId == 0)
            {
                p.RecordedBy = AppSession.UserId;
                _dal.Insert(p);
                return (true, "Payment recorded.");
            }

            if (!_dal.Update(p))
                return (false, "Could not update payment.");
            return (true, "Payment updated.");
        }

        public (bool ok, string msg) Delete(int id)
        {
            if (id <= 0) return (false, "Invalid payment.");
            if (!_dal.Delete(id)) return (false, "Could not delete payment.");
            return (true, "Payment deleted.");
        }
    }
}
