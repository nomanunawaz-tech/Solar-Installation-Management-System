using FinalProject_G29.DAL;
using FinalProject_G29.Models;

namespace FinalProject_G29.BL
{
    public class CustomerBL
    {
        private readonly CustomerDAL _dal = new();

        public List<Customer> GetAll() => _dal.GetAll();

        public List<Customer> GetByStatus(string status) => _dal.GetByStatus(status);

        public Customer? GetById(int id) => _dal.GetById(id);

        public string? Validate(Customer c)
        {
            return ValidationHelper.FirstError(
                ValidationHelper.RequireText(c.FullName, "Full name"),
                ValidationHelper.Phone(c.Phone),
                ValidationHelper.Email(c.Email),
                ValidationHelper.Cnic(c.Cnic));
        }

        public (bool ok, string msg) Save(Customer c)
        {
            var err = Validate(c);
            if (err != null) return (false, err);

            if (c.CustomerId == 0)
            {
                c.CreatedBy = AppSession.UserId;
                int id = _dal.Insert(c);
                c.CustomerId = id;
                return (true, "Customer added.");
            }

            if (!_dal.Update(c))
                return (false, "Could not update customer.");
            return (true, "Customer updated.");
        }

        public (bool ok, string msg) Delete(int id)
        {
            if (id <= 0) return (false, "Invalid customer.");
            if (!_dal.Delete(id)) return (false, "Could not delete customer.");
            return (true, "Customer deleted.");
        }
    }
}
