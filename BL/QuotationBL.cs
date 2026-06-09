using FinalProject_G29.DAL;
using FinalProject_G29.Models;

namespace FinalProject_G29.BL
{
    public class QuotationBL
    {
        private readonly QuotationDAL _dal = new();

        public List<Quotation> GetAll() => _dal.GetAll();

        public Quotation? GetById(int id) => _dal.GetById(id);

        public string? Validate(Quotation q)
        {
            if (q.CustomerId <= 0) return "Select a customer.";
            return ValidationHelper.FirstError(
                ValidationHelper.RequireText(q.QuotationNumber, "Quotation number"),
                q.SystemSizeKw <= 0 ? "System size must be greater than zero." : null,
                q.FinalAmount <= 0 ? "Final amount must be greater than zero." : null);
        }

        public (bool ok, string msg) Save(Quotation q)
        {
            var err = Validate(q);
            if (err != null) return (false, err);

            if (q.QuotationId == 0)
            {
                q.CreatedBy = AppSession.UserId;
                int id = _dal.Insert(q);
                q.QuotationId = id;
                return (true, "Quotation saved.");
            }

            if (!_dal.Update(q))
                return (false, "Could not update quotation.");
            return (true, "Quotation updated.");
        }

        public (bool ok, string msg) Delete(int id)
        {
            if (id <= 0) return (false, "Invalid quotation.");
            if (!_dal.Delete(id)) return (false, "Could not delete quotation.");
            return (true, "Quotation deleted.");
        }
    }
}
