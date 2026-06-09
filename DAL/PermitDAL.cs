using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class PermitDAL
    {
        public List<Permit> GetAll()
        {
            var list = new List<Permit>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public Permit? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE permit_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<Permit> GetByInstallationId(int installationId)
        {
            var list = new List<Permit>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE installation_id=@installation_id", conn);
            cmd.Parameters.AddWithValue("@installation_id", installationId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(Permit p)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO permit (installation_id, permit_type, authority, permit_number, application_date, " +
                "approval_date, expiry_date, status, notes) VALUES (@installation_id, @permit_type, @authority, " +
                "@permit_number, @application_date, @approval_date, @expiry_date, @status, @notes); " +
                "SELECT LAST_INSERT_ID();", conn);
            BindParams(cmd, p);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(Permit p)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE permit SET installation_id=@installation_id, permit_type=@permit_type, authority=@authority, " +
                "permit_number=@permit_number, application_date=@application_date, approval_date=@approval_date, " +
                "expiry_date=@expiry_date, status=@status, notes=@notes WHERE permit_id=@permit_id", conn);
            cmd.Parameters.AddWithValue("@permit_id", p.PermitId);
            BindParams(cmd, p);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM permit WHERE permit_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private const string SelectSql =
            "SELECT permit_id, installation_id, permit_type, authority, permit_number, application_date, " +
            "approval_date, expiry_date, status, notes, created_at, updated_at FROM permit";

        private static void BindParams(MySqlCommand cmd, Permit p)
        {
            cmd.Parameters.AddWithValue("@installation_id", p.InstallationId);
            cmd.Parameters.AddWithValue("@permit_type", p.PermitType);
            cmd.Parameters.AddWithValue("@authority", p.Authority);
            cmd.Parameters.AddWithValue("@permit_number", DalHelper.DbValue(p.PermitNumber));
            cmd.Parameters.AddWithValue("@application_date", DalHelper.DbValue(p.ApplicationDate));
            cmd.Parameters.AddWithValue("@approval_date", DalHelper.DbValue(p.ApprovalDate));
            cmd.Parameters.AddWithValue("@expiry_date", DalHelper.DbValue(p.ExpiryDate));
            cmd.Parameters.AddWithValue("@status", p.Status);
            cmd.Parameters.AddWithValue("@notes", DalHelper.DbValue(p.Notes));
        }

        private static Permit Map(MySqlDataReader r)
        {
            return new Permit
            {
                PermitId = r.GetInt32("permit_id"),
                InstallationId = r.GetInt32("installation_id"),
                PermitType = r.GetString("permit_type"),
                Authority = r.GetString("authority"),
                PermitNumber = DalHelper.ReadStringNull(r, "permit_number"),
                ApplicationDate = DalHelper.ReadDateOnlyNull(r, "application_date"),
                ApprovalDate = DalHelper.ReadDateOnlyNull(r, "approval_date"),
                ExpiryDate = DalHelper.ReadDateOnlyNull(r, "expiry_date"),
                Status = r.GetString("status"),
                Notes = DalHelper.ReadStringNull(r, "notes"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
        }
    }
}
