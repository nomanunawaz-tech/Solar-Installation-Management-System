using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class InstallationDAL
    {
        public List<Installation> GetAll()
        {
            var list = new List<Installation>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public Installation? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE installation_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<Installation> GetByCustomerId(int customerId)
        {
            var list = new List<Installation>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE customer_id=@customer_id", conn);
            cmd.Parameters.AddWithValue("@customer_id", customerId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public List<Installation> GetByStatus(string status)
        {
            var list = new List<Installation>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE status=@status", conn);
            cmd.Parameters.AddWithValue("@status", status);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(Installation i)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO installation (project_number, customer_id, property_id, quotation_id, " +
                "system_capacity_kw, total_cost, status, start_date, estimated_completion_date, " +
                "actual_completion_date, warranty_expiry_date, notes, created_by) VALUES (@project_number, " +
                "@customer_id, @property_id, @quotation_id, @system_capacity_kw, @total_cost, @status, " +
                "@start_date, @estimated_completion_date, @actual_completion_date, @warranty_expiry_date, " +
                "@notes, @created_by); SELECT LAST_INSERT_ID();", conn);
            BindParams(cmd, i);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(Installation i)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE installation SET project_number=@project_number, customer_id=@customer_id, " +
                "property_id=@property_id, quotation_id=@quotation_id, system_capacity_kw=@system_capacity_kw, " +
                "total_cost=@total_cost, status=@status, start_date=@start_date, " +
                "estimated_completion_date=@estimated_completion_date, actual_completion_date=@actual_completion_date, " +
                "warranty_expiry_date=@warranty_expiry_date, notes=@notes, created_by=@created_by " +
                "WHERE installation_id=@installation_id", conn);
            cmd.Parameters.AddWithValue("@installation_id", i.InstallationId);
            BindParams(cmd, i);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM installation WHERE installation_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private const string SelectSql =
            "SELECT installation_id, project_number, customer_id, property_id, quotation_id, system_capacity_kw, " +
            "total_cost, status, start_date, estimated_completion_date, actual_completion_date, warranty_expiry_date, " +
            "notes, created_by, created_at, updated_at FROM installation";

        private static void BindParams(MySqlCommand cmd, Installation i)
        {
            cmd.Parameters.AddWithValue("@project_number", i.ProjectNumber);
            cmd.Parameters.AddWithValue("@customer_id", i.CustomerId);
            cmd.Parameters.AddWithValue("@property_id", i.PropertyId);
            cmd.Parameters.AddWithValue("@quotation_id", DalHelper.DbValue(i.QuotationId));
            cmd.Parameters.AddWithValue("@system_capacity_kw", i.SystemCapacityKw);
            cmd.Parameters.AddWithValue("@total_cost", i.TotalCost);
            cmd.Parameters.AddWithValue("@status", i.Status);
            cmd.Parameters.AddWithValue("@start_date", DalHelper.DbValue(i.StartDate));
            cmd.Parameters.AddWithValue("@estimated_completion_date", DalHelper.DbValue(i.EstimatedCompletionDate));
            cmd.Parameters.AddWithValue("@actual_completion_date", DalHelper.DbValue(i.ActualCompletionDate));
            cmd.Parameters.AddWithValue("@warranty_expiry_date", DalHelper.DbValue(i.WarrantyExpiryDate));
            cmd.Parameters.AddWithValue("@notes", DalHelper.DbValue(i.Notes));
            cmd.Parameters.AddWithValue("@created_by", DalHelper.DbValue(i.CreatedBy));
        }

        private static Installation Map(MySqlDataReader r)
        {
            return new Installation
            {
                InstallationId = r.GetInt32("installation_id"),
                ProjectNumber = r.GetString("project_number"),
                CustomerId = r.GetInt32("customer_id"),
                PropertyId = r.GetInt32("property_id"),
                QuotationId = DalHelper.ReadIntNull(r, "quotation_id"),
                SystemCapacityKw = r.GetDecimal("system_capacity_kw"),
                TotalCost = r.GetDecimal("total_cost"),
                Status = r.GetString("status"),
                StartDate = DalHelper.ReadDateOnlyNull(r, "start_date"),
                EstimatedCompletionDate = DalHelper.ReadDateOnlyNull(r, "estimated_completion_date"),
                ActualCompletionDate = DalHelper.ReadDateOnlyNull(r, "actual_completion_date"),
                WarrantyExpiryDate = DalHelper.ReadDateOnlyNull(r, "warranty_expiry_date"),
                Notes = DalHelper.ReadStringNull(r, "notes"),
                CreatedBy = DalHelper.ReadIntNull(r, "created_by"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
        }
    }
}
