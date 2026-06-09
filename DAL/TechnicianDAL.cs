using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class TechnicianDAL
    {
        public List<Technician> GetAll()
        {
            var list = new List<Technician>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public Technician? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE technician_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<Technician> GetActive()
        {
            var list = new List<Technician>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE is_active=1", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(Technician t)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO technician (user_id, full_name, phone, email, cnic, specialization, " +
                "certification_level, certifications, is_active) VALUES (@user_id, @full_name, @phone, @email, " +
                "@cnic, @specialization, @certification_level, @certifications, @is_active); SELECT LAST_INSERT_ID();", conn);
            BindParams(cmd, t);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(Technician t)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE technician SET user_id=@user_id, full_name=@full_name, phone=@phone, email=@email, " +
                "cnic=@cnic, specialization=@specialization, certification_level=@certification_level, " +
                "certifications=@certifications, is_active=@is_active WHERE technician_id=@technician_id", conn);
            cmd.Parameters.AddWithValue("@technician_id", t.TechnicianId);
            BindParams(cmd, t);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM technician WHERE technician_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private const string SelectSql =
            "SELECT technician_id, user_id, full_name, phone, email, cnic, specialization, certification_level, " +
            "certifications, is_active, created_at, updated_at FROM technician";

        private static void BindParams(MySqlCommand cmd, Technician t)
        {
            cmd.Parameters.AddWithValue("@user_id", DalHelper.DbValue(t.UserId));
            cmd.Parameters.AddWithValue("@full_name", t.FullName);
            cmd.Parameters.AddWithValue("@phone", t.Phone);
            cmd.Parameters.AddWithValue("@email", DalHelper.DbValue(t.Email));
            cmd.Parameters.AddWithValue("@cnic", DalHelper.DbValue(t.Cnic));
            cmd.Parameters.AddWithValue("@specialization", DalHelper.DbValue(t.Specialization));
            cmd.Parameters.AddWithValue("@certification_level", t.CertificationLevel);
            cmd.Parameters.AddWithValue("@certifications", DalHelper.DbValue(t.Certifications));
            cmd.Parameters.AddWithValue("@is_active", t.IsActive);
        }

        private static Technician Map(MySqlDataReader r)
        {
            return new Technician
            {
                TechnicianId = r.GetInt32("technician_id"),
                UserId = DalHelper.ReadIntNull(r, "user_id"),
                FullName = r.GetString("full_name"),
                Phone = r.GetString("phone"),
                Email = DalHelper.ReadStringNull(r, "email"),
                Cnic = DalHelper.ReadStringNull(r, "cnic"),
                Specialization = DalHelper.ReadStringNull(r, "specialization"),
                CertificationLevel = r.GetString("certification_level"),
                Certifications = DalHelper.ReadStringNull(r, "certifications"),
                IsActive = DalHelper.ReadBool(r, "is_active"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
        }
    }
}
