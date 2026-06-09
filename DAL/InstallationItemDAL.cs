using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class InstallationItemDAL
    {
        public List<InstallationItem> GetAll()
        {
            var list = new List<InstallationItem>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public InstallationItem? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE item_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<InstallationItem> GetByInstallationId(int installationId)
        {
            var list = new List<InstallationItem>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE installation_id=@installation_id", conn);
            cmd.Parameters.AddWithValue("@installation_id", installationId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(InstallationItem item)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO installation_item (installation_id, product_id, quantity, serial_numbers, " +
                "unit_price, total_price) VALUES (@installation_id, @product_id, @quantity, @serial_numbers, " +
                "@unit_price, @total_price); SELECT LAST_INSERT_ID();", conn);
            cmd.Parameters.AddWithValue("@installation_id", item.InstallationId);
            cmd.Parameters.AddWithValue("@product_id", item.ProductId);
            cmd.Parameters.AddWithValue("@quantity", item.Quantity);
            cmd.Parameters.AddWithValue("@serial_numbers", DalHelper.DbValue(item.SerialNumbers));
            cmd.Parameters.AddWithValue("@unit_price", item.UnitPrice);
            cmd.Parameters.AddWithValue("@total_price", item.TotalPrice);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(InstallationItem item)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE installation_item SET installation_id=@installation_id, product_id=@product_id, " +
                "quantity=@quantity, serial_numbers=@serial_numbers, unit_price=@unit_price, " +
                "total_price=@total_price WHERE item_id=@item_id", conn);
            cmd.Parameters.AddWithValue("@item_id", item.ItemId);
            cmd.Parameters.AddWithValue("@installation_id", item.InstallationId);
            cmd.Parameters.AddWithValue("@product_id", item.ProductId);
            cmd.Parameters.AddWithValue("@quantity", item.Quantity);
            cmd.Parameters.AddWithValue("@serial_numbers", DalHelper.DbValue(item.SerialNumbers));
            cmd.Parameters.AddWithValue("@unit_price", item.UnitPrice);
            cmd.Parameters.AddWithValue("@total_price", item.TotalPrice);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM installation_item WHERE item_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private const string SelectSql =
            "SELECT item_id, installation_id, product_id, quantity, serial_numbers, unit_price, " +
            "total_price, allocated_date FROM installation_item";

        private static InstallationItem Map(MySqlDataReader r)
        {
            return new InstallationItem
            {
                ItemId = r.GetInt32("item_id"),
                InstallationId = r.GetInt32("installation_id"),
                ProductId = r.GetInt32("product_id"),
                Quantity = r.GetInt32("quantity"),
                SerialNumbers = DalHelper.ReadStringNull(r, "serial_numbers"),
                UnitPrice = r.GetDecimal("unit_price"),
                TotalPrice = r.GetDecimal("total_price"),
                AllocatedDate = r.GetDateTime("allocated_date")
            };
        }
    }
}
