using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class MaintenanceRequestDAL
    {
        public List<MaintenanceRequest> GetAll()
        {
            var list = new List<MaintenanceRequest>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public MaintenanceRequest? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE request_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<MaintenanceRequest> GetByInstallationId(int installationId)
        {
            var list = new List<MaintenanceRequest>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE installation_id=@installation_id", conn);
            cmd.Parameters.AddWithValue("@installation_id", installationId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public List<MaintenanceRequest> GetByStatus(string status)
        {
            var list = new List<MaintenanceRequest>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE status=@status", conn);
            cmd.Parameters.AddWithValue("@status", status);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(MaintenanceRequest mr)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO maintenance_request (request_number, installation_id, customer_id, technician_id, " +
                "request_date, issue_category, issue_description, priority, status, scheduled_visit_date, " +
                "resolution_date, resolution_notes) VALUES (@request_number, @installation_id, @customer_id, " +
                "@technician_id, @request_date, @issue_category, @issue_description, @priority, @status, " +
                "@scheduled_visit_date, @resolution_date, @resolution_notes); SELECT LAST_INSERT_ID();", conn);
            BindParams(cmd, mr);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(MaintenanceRequest mr)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE maintenance_request SET request_number=@request_number, installation_id=@installation_id, " +
                "customer_id=@customer_id, technician_id=@technician_id, request_date=@request_date, " +
                "issue_category=@issue_category, issue_description=@issue_description, priority=@priority, " +
                "status=@status, scheduled_visit_date=@scheduled_visit_date, resolution_date=@resolution_date, " +
                "resolution_notes=@resolution_notes WHERE request_id=@request_id", conn);
            cmd.Parameters.AddWithValue("@request_id", mr.RequestId);
            BindParams(cmd, mr);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM maintenance_request WHERE request_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private const string SelectSql =
            "SELECT request_id, request_number, installation_id, customer_id, technician_id, request_date, " +
            "issue_category, issue_description, priority, status, scheduled_visit_date, resolution_date, " +
            "resolution_notes, created_at, updated_at FROM maintenance_request";

        private static void BindParams(MySqlCommand cmd, MaintenanceRequest mr)
        {
            cmd.Parameters.AddWithValue("@request_number", mr.RequestNumber);
            cmd.Parameters.AddWithValue("@installation_id", mr.InstallationId);
            cmd.Parameters.AddWithValue("@customer_id", mr.CustomerId);
            cmd.Parameters.AddWithValue("@technician_id", DalHelper.DbValue(mr.TechnicianId));
            cmd.Parameters.AddWithValue("@request_date", mr.RequestDate);
            cmd.Parameters.AddWithValue("@issue_category", mr.IssueCategory);
            cmd.Parameters.AddWithValue("@issue_description", mr.IssueDescription);
            cmd.Parameters.AddWithValue("@priority", mr.Priority);
            cmd.Parameters.AddWithValue("@status", mr.Status);
            cmd.Parameters.AddWithValue("@scheduled_visit_date", DalHelper.DbValue(mr.ScheduledVisitDate));
            cmd.Parameters.AddWithValue("@resolution_date", DalHelper.DbValue(mr.ResolutionDate));
            cmd.Parameters.AddWithValue("@resolution_notes", DalHelper.DbValue(mr.ResolutionNotes));
        }

        private static MaintenanceRequest Map(MySqlDataReader r)
        {
            return new MaintenanceRequest
            {
                RequestId = r.GetInt32("request_id"),
                RequestNumber = r.GetString("request_number"),
                InstallationId = r.GetInt32("installation_id"),
                CustomerId = r.GetInt32("customer_id"),
                TechnicianId = DalHelper.ReadIntNull(r, "technician_id"),
                RequestDate = DalHelper.ReadDateOnly(r, "request_date"),
                IssueCategory = r.GetString("issue_category"),
                IssueDescription = r.GetString("issue_description"),
                Priority = r.GetString("priority"),
                Status = r.GetString("status"),
                ScheduledVisitDate = DalHelper.ReadDateOnlyNull(r, "scheduled_visit_date"),
                ResolutionDate = DalHelper.ReadDateOnlyNull(r, "resolution_date"),
                ResolutionNotes = DalHelper.ReadStringNull(r, "resolution_notes"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
        }
    }
}
