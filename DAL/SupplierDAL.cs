using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class SupplierDAL
    {
        public List<Supplier> GetAll()
        {
            var list = new List<Supplier>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public Supplier? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE supplier_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<Supplier> GetActive()
        {
            var list = new List<Supplier>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE is_active=1", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(Supplier s)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO supplier (supplier_name, contact_person, phone, email, city, address, " +
                "product_categories, is_active) VALUES (@supplier_name, @contact_person, @phone, @email, @city, " +
                "@address, @product_categories, @is_active); SELECT LAST_INSERT_ID();", conn);
            BindParams(cmd, s);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(Supplier s)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE supplier SET supplier_name=@supplier_name, contact_person=@contact_person, phone=@phone, " +
                "email=@email, city=@city, address=@address, product_categories=@product_categories, " +
                "is_active=@is_active WHERE supplier_id=@supplier_id", conn);
            cmd.Parameters.AddWithValue("@supplier_id", s.SupplierId);
            BindParams(cmd, s);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM supplier WHERE supplier_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private const string SelectSql =
            "SELECT supplier_id, supplier_name, contact_person, phone, email, city, address, product_categories, " +
            "is_active, created_at, updated_at FROM supplier";

        private static void BindParams(MySqlCommand cmd, Supplier s)
        {
            cmd.Parameters.AddWithValue("@supplier_name", s.SupplierName);
            cmd.Parameters.AddWithValue("@contact_person", DalHelper.DbValue(s.ContactPerson));
            cmd.Parameters.AddWithValue("@phone", DalHelper.DbValue(s.Phone));
            cmd.Parameters.AddWithValue("@email", DalHelper.DbValue(s.Email));
            cmd.Parameters.AddWithValue("@city", DalHelper.DbValue(s.City));
            cmd.Parameters.AddWithValue("@address", DalHelper.DbValue(s.Address));
            cmd.Parameters.AddWithValue("@product_categories", DalHelper.DbValue(s.ProductCategories));
            cmd.Parameters.AddWithValue("@is_active", s.IsActive);
        }

        private static Supplier Map(MySqlDataReader r)
        {
            return new Supplier
            {
                SupplierId = r.GetInt32("supplier_id"),
                SupplierName = r.GetString("supplier_name"),
                ContactPerson = DalHelper.ReadStringNull(r, "contact_person"),
                Phone = DalHelper.ReadStringNull(r, "phone"),
                Email = DalHelper.ReadStringNull(r, "email"),
                City = DalHelper.ReadStringNull(r, "city"),
                Address = DalHelper.ReadStringNull(r, "address"),
                ProductCategories = DalHelper.ReadStringNull(r, "product_categories"),
                IsActive = DalHelper.ReadBool(r, "is_active"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
        }
    }
}
