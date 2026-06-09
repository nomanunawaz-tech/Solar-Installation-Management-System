using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class CustomerDAL
    {
        public List<Customer> GetAll()
        {
            var list = new List<Customer>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT customer_id, full_name, cnic, email, phone, address, city, status, " +
                "lead_source, converted_to_customer_date, created_by, created_at, updated_at FROM customer", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public Customer? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT customer_id, full_name, cnic, email, phone, address, city, status, " +
                "lead_source, converted_to_customer_date, created_by, created_at, updated_at " +
                "FROM customer WHERE customer_id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<Customer> GetByStatus(string status)
        {
            var list = new List<Customer>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "SELECT customer_id, full_name, cnic, email, phone, address, city, status, " +
                "lead_source, converted_to_customer_date, created_by, created_at, updated_at " +
                "FROM customer WHERE status = @status", conn);
            cmd.Parameters.AddWithValue("@status", status);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(Customer c)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO customer (full_name, cnic, email, phone, address, city, status, lead_source, " +
                "converted_to_customer_date, created_by) VALUES (@full_name, @cnic, @email, @phone, @address, " +
                "@city, @status, @lead_source, @converted_to_customer_date, @created_by); SELECT LAST_INSERT_ID();", conn);
            AddParams(cmd, c);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(Customer c)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE customer SET full_name=@full_name, cnic=@cnic, email=@email, phone=@phone, " +
                "address=@address, city=@city, status=@status, lead_source=@lead_source, " +
                "converted_to_customer_date=@converted_to_customer_date, created_by=@created_by " +
                "WHERE customer_id=@customer_id", conn);
            cmd.Parameters.AddWithValue("@customer_id", c.CustomerId);
            AddParams(cmd, c);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM customer WHERE customer_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private static void AddParams(MySqlCommand cmd, Customer c)
        {
            cmd.Parameters.AddWithValue("@full_name", c.FullName);
            cmd.Parameters.AddWithValue("@cnic", DalHelper.DbValue(c.Cnic));
            cmd.Parameters.AddWithValue("@email", DalHelper.DbValue(c.Email));
            cmd.Parameters.AddWithValue("@phone", c.Phone);
            cmd.Parameters.AddWithValue("@address", DalHelper.DbValue(c.Address));
            cmd.Parameters.AddWithValue("@city", DalHelper.DbValue(c.City));
            cmd.Parameters.AddWithValue("@status", c.Status);
            cmd.Parameters.AddWithValue("@lead_source", DalHelper.DbValue(c.LeadSource));
            cmd.Parameters.AddWithValue("@converted_to_customer_date", DalHelper.DbValue(c.ConvertedToCustomerDate));
            cmd.Parameters.AddWithValue("@created_by", DalHelper.DbValue(c.CreatedBy));
        }

        private static Customer Map(MySqlDataReader r)
        {
            return new Customer
            {
                CustomerId = r.GetInt32("customer_id"),
                FullName = r.GetString("full_name"),
                Cnic = DalHelper.ReadStringNull(r, "cnic"),
                Email = DalHelper.ReadStringNull(r, "email"),
                Phone = r.GetString("phone"),
                Address = DalHelper.ReadStringNull(r, "address"),
                City = DalHelper.ReadStringNull(r, "city"),
                Status = r.GetString("status"),
                LeadSource = DalHelper.ReadStringNull(r, "lead_source"),
                ConvertedToCustomerDate = DalHelper.ReadDateOnlyNull(r, "converted_to_customer_date"),
                CreatedBy = DalHelper.ReadIntNull(r, "created_by"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
        }
    }
}
