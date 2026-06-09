using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class EnergyReadingDAL
    {
        public List<EnergyReading> GetAll()
        {
            var list = new List<EnergyReading>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public EnergyReading? GetById(long id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE reading_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<EnergyReading> GetByInstallationId(int installationId)
        {
            var list = new List<EnergyReading>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                SelectSql + " WHERE installation_id=@installation_id ORDER BY reading_date DESC", conn);
            cmd.Parameters.AddWithValue("@installation_id", installationId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public long Insert(EnergyReading er)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO energy_reading (installation_id, reading_date, period_start, period_end, " +
                "kwh_generated, kwh_consumed, kwh_exported, kwh_imported, reading_source, notes, recorded_by) " +
                "VALUES (@installation_id, @reading_date, @period_start, @period_end, @kwh_generated, " +
                "@kwh_consumed, @kwh_exported, @kwh_imported, @reading_source, @notes, @recorded_by); " +
                "SELECT LAST_INSERT_ID();", conn);
            BindParams(cmd, er);
            return Convert.ToInt64(cmd.ExecuteScalar());
        }

        public bool Update(EnergyReading er)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE energy_reading SET installation_id=@installation_id, reading_date=@reading_date, " +
                "period_start=@period_start, period_end=@period_end, kwh_generated=@kwh_generated, " +
                "kwh_consumed=@kwh_consumed, kwh_exported=@kwh_exported, kwh_imported=@kwh_imported, " +
                "reading_source=@reading_source, notes=@notes, recorded_by=@recorded_by " +
                "WHERE reading_id=@reading_id", conn);
            cmd.Parameters.AddWithValue("@reading_id", er.ReadingId);
            BindParams(cmd, er);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(long id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM energy_reading WHERE reading_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private const string SelectSql =
            "SELECT reading_id, installation_id, reading_date, period_start, period_end, kwh_generated, " +
            "kwh_consumed, kwh_exported, kwh_imported, reading_source, notes, recorded_by, created_at " +
            "FROM energy_reading";

        private static void BindParams(MySqlCommand cmd, EnergyReading er)
        {
            cmd.Parameters.AddWithValue("@installation_id", er.InstallationId);
            cmd.Parameters.AddWithValue("@reading_date", er.ReadingDate);
            cmd.Parameters.AddWithValue("@period_start", er.PeriodStart);
            cmd.Parameters.AddWithValue("@period_end", er.PeriodEnd);
            cmd.Parameters.AddWithValue("@kwh_generated", er.KwhGenerated);
            cmd.Parameters.AddWithValue("@kwh_consumed", DalHelper.DbValue(er.KwhConsumed));
            cmd.Parameters.AddWithValue("@kwh_exported", DalHelper.DbValue(er.KwhExported));
            cmd.Parameters.AddWithValue("@kwh_imported", DalHelper.DbValue(er.KwhImported));
            cmd.Parameters.AddWithValue("@reading_source", er.ReadingSource);
            cmd.Parameters.AddWithValue("@notes", DalHelper.DbValue(er.Notes));
            cmd.Parameters.AddWithValue("@recorded_by", DalHelper.DbValue(er.RecordedBy));
        }

        private static EnergyReading Map(MySqlDataReader r)
        {
            return new EnergyReading
            {
                ReadingId = r.GetInt64("reading_id"),
                InstallationId = r.GetInt32("installation_id"),
                ReadingDate = DalHelper.ReadDateOnly(r, "reading_date"),
                PeriodStart = r.GetDateTime("period_start"),
                PeriodEnd = r.GetDateTime("period_end"),
                KwhGenerated = r.GetDecimal("kwh_generated"),
                KwhConsumed = DalHelper.ReadDecimalNull(r, "kwh_consumed"),
                KwhExported = DalHelper.ReadDecimalNull(r, "kwh_exported"),
                KwhImported = DalHelper.ReadDecimalNull(r, "kwh_imported"),
                ReadingSource = r.GetString("reading_source"),
                Notes = DalHelper.ReadStringNull(r, "notes"),
                RecordedBy = DalHelper.ReadIntNull(r, "recorded_by"),
                CreatedAt = r.GetDateTime("created_at")
            };
        }
    }
}
