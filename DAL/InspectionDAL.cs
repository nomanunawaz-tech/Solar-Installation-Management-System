using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class InspectionDAL
    {
        public List<Inspection> GetAll()
        {
            var list = new List<Inspection>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public Inspection? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE inspection_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<Inspection> GetByInstallationId(int installationId)
        {
            var list = new List<Inspection>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE installation_id=@installation_id", conn);
            cmd.Parameters.AddWithValue("@installation_id", installationId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(Inspection ins)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO inspection (installation_id, technician_id, inspection_date, inspection_type, " +
                "result, findings, recommendations, next_inspection_due, sign_off_date) VALUES (@installation_id, " +
                "@technician_id, @inspection_date, @inspection_type, @result, @findings, @recommendations, " +
                "@next_inspection_due, @sign_off_date); SELECT LAST_INSERT_ID();", conn);
            BindParams(cmd, ins);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(Inspection ins)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE inspection SET installation_id=@installation_id, technician_id=@technician_id, " +
                "inspection_date=@inspection_date, inspection_type=@inspection_type, result=@result, " +
                "findings=@findings, recommendations=@recommendations, next_inspection_due=@next_inspection_due, " +
                "sign_off_date=@sign_off_date WHERE inspection_id=@inspection_id", conn);
            cmd.Parameters.AddWithValue("@inspection_id", ins.InspectionId);
            BindParams(cmd, ins);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM inspection WHERE inspection_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private const string SelectSql =
            "SELECT inspection_id, installation_id, technician_id, inspection_date, inspection_type, result, " +
            "findings, recommendations, next_inspection_due, sign_off_date, created_at, updated_at FROM inspection";

        private static void BindParams(MySqlCommand cmd, Inspection ins)
        {
            cmd.Parameters.AddWithValue("@installation_id", ins.InstallationId);
            cmd.Parameters.AddWithValue("@technician_id", ins.TechnicianId);
            cmd.Parameters.AddWithValue("@inspection_date", ins.InspectionDate);
            cmd.Parameters.AddWithValue("@inspection_type", ins.InspectionType);
            cmd.Parameters.AddWithValue("@result", ins.Result);
            cmd.Parameters.AddWithValue("@findings", DalHelper.DbValue(ins.Findings));
            cmd.Parameters.AddWithValue("@recommendations", DalHelper.DbValue(ins.Recommendations));
            cmd.Parameters.AddWithValue("@next_inspection_due", DalHelper.DbValue(ins.NextInspectionDue));
            cmd.Parameters.AddWithValue("@sign_off_date", DalHelper.DbValue(ins.SignOffDate));
        }

        private static Inspection Map(MySqlDataReader r)
        {
            return new Inspection
            {
                InspectionId = r.GetInt32("inspection_id"),
                InstallationId = r.GetInt32("installation_id"),
                TechnicianId = r.GetInt32("technician_id"),
                InspectionDate = DalHelper.ReadDateOnly(r, "inspection_date"),
                InspectionType = r.GetString("inspection_type"),
                Result = r.GetString("result"),
                Findings = DalHelper.ReadStringNull(r, "findings"),
                Recommendations = DalHelper.ReadStringNull(r, "recommendations"),
                NextInspectionDue = DalHelper.ReadDateOnlyNull(r, "next_inspection_due"),
                SignOffDate = DalHelper.ReadDateOnlyNull(r, "sign_off_date"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
        }
    }
}
