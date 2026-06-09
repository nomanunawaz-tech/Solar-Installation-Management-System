using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class WorkOrderDAL
    {
        public List<WorkOrder> GetAll()
        {
            var list = new List<WorkOrder>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public WorkOrder? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE work_order_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<WorkOrder> GetByInstallationId(int installationId)
        {
            var list = new List<WorkOrder>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE installation_id=@installation_id", conn);
            cmd.Parameters.AddWithValue("@installation_id", installationId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public List<WorkOrder> GetByTechnicianId(int technicianId)
        {
            var list = new List<WorkOrder>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE technician_id=@technician_id", conn);
            cmd.Parameters.AddWithValue("@technician_id", technicianId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(WorkOrder wo)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO work_order (work_order_number, installation_id, technician_id, work_type, " +
                "scheduled_date, scheduled_time, status, completed_date, priority, notes, completion_notes, created_by) " +
                "VALUES (@work_order_number, @installation_id, @technician_id, @work_type, @scheduled_date, " +
                "@scheduled_time, @status, @completed_date, @priority, @notes, @completion_notes, @created_by); " +
                "SELECT LAST_INSERT_ID();", conn);
            BindParams(cmd, wo);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(WorkOrder wo)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE work_order SET work_order_number=@work_order_number, installation_id=@installation_id, " +
                "technician_id=@technician_id, work_type=@work_type, scheduled_date=@scheduled_date, " +
                "scheduled_time=@scheduled_time, status=@status, completed_date=@completed_date, priority=@priority, " +
                "notes=@notes, completion_notes=@completion_notes, created_by=@created_by " +
                "WHERE work_order_id=@work_order_id", conn);
            cmd.Parameters.AddWithValue("@work_order_id", wo.WorkOrderId);
            BindParams(cmd, wo);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM work_order WHERE work_order_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private const string SelectSql =
            "SELECT work_order_id, work_order_number, installation_id, technician_id, work_type, scheduled_date, " +
            "scheduled_time, status, completed_date, priority, notes, completion_notes, created_by, created_at, " +
            "updated_at FROM work_order";

        private static void BindParams(MySqlCommand cmd, WorkOrder wo)
        {
            cmd.Parameters.AddWithValue("@work_order_number", wo.WorkOrderNumber);
            cmd.Parameters.AddWithValue("@installation_id", wo.InstallationId);
            cmd.Parameters.AddWithValue("@technician_id", DalHelper.DbValue(wo.TechnicianId));
            cmd.Parameters.AddWithValue("@work_type", wo.WorkType);
            cmd.Parameters.AddWithValue("@scheduled_date", DalHelper.DbValue(wo.ScheduledDate));
            cmd.Parameters.AddWithValue("@scheduled_time", wo.ScheduledTime.HasValue ? wo.ScheduledTime.Value.ToTimeSpan() : DBNull.Value);
            cmd.Parameters.AddWithValue("@status", wo.Status);
            cmd.Parameters.AddWithValue("@completed_date", DalHelper.DbValue(wo.CompletedDate));
            cmd.Parameters.AddWithValue("@priority", wo.Priority);
            cmd.Parameters.AddWithValue("@notes", DalHelper.DbValue(wo.Notes));
            cmd.Parameters.AddWithValue("@completion_notes", DalHelper.DbValue(wo.CompletionNotes));
            cmd.Parameters.AddWithValue("@created_by", DalHelper.DbValue(wo.CreatedBy));
        }

        private static WorkOrder Map(MySqlDataReader r)
        {
            return new WorkOrder
            {
                WorkOrderId = r.GetInt32("work_order_id"),
                WorkOrderNumber = r.GetString("work_order_number"),
                InstallationId = r.GetInt32("installation_id"),
                TechnicianId = DalHelper.ReadIntNull(r, "technician_id"),
                WorkType = r.GetString("work_type"),
                ScheduledDate = DalHelper.ReadDateOnlyNull(r, "scheduled_date"),
                ScheduledTime = DalHelper.ReadTimeOnlyNull(r, "scheduled_time"),
                Status = r.GetString("status"),
                CompletedDate = DalHelper.ReadDateTimeNull(r, "completed_date"),
                Priority = r.GetString("priority"),
                Notes = DalHelper.ReadStringNull(r, "notes"),
                CompletionNotes = DalHelper.ReadStringNull(r, "completion_notes"),
                CreatedBy = DalHelper.ReadIntNull(r, "created_by"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
        }
    }
}
