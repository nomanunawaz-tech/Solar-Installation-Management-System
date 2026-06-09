using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class PurchaseOrderDAL
    {
        public List<PurchaseOrder> GetAll()
        {
            var list = new List<PurchaseOrder>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public PurchaseOrder? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE po_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<PurchaseOrder> GetBySupplierId(int supplierId)
        {
            var list = new List<PurchaseOrder>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE supplier_id=@supplier_id", conn);
            cmd.Parameters.AddWithValue("@supplier_id", supplierId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(PurchaseOrder po)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO purchase_order (po_number, supplier_id, order_date, expected_delivery_date, " +
                "actual_delivery_date, status, total_amount, notes, created_by) VALUES (@po_number, @supplier_id, " +
                "@order_date, @expected_delivery_date, @actual_delivery_date, @status, @total_amount, @notes, " +
                "@created_by); SELECT LAST_INSERT_ID();", conn);
            BindParams(cmd, po);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(PurchaseOrder po)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE purchase_order SET po_number=@po_number, supplier_id=@supplier_id, order_date=@order_date, " +
                "expected_delivery_date=@expected_delivery_date, actual_delivery_date=@actual_delivery_date, " +
                "status=@status, total_amount=@total_amount, notes=@notes, created_by=@created_by WHERE po_id=@po_id", conn);
            cmd.Parameters.AddWithValue("@po_id", po.PurchaseOrderId);
            BindParams(cmd, po);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM purchase_order WHERE po_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private const string SelectSql =
            "SELECT po_id, po_number, supplier_id, order_date, expected_delivery_date, actual_delivery_date, status, " +
            "total_amount, notes, created_by, created_at, updated_at FROM purchase_order";

        private static void BindParams(MySqlCommand cmd, PurchaseOrder po)
        {
            cmd.Parameters.AddWithValue("@po_number", po.PoNumber);
            cmd.Parameters.AddWithValue("@supplier_id", po.SupplierId);
            cmd.Parameters.AddWithValue("@order_date", po.OrderDate);
            cmd.Parameters.AddWithValue("@expected_delivery_date", DalHelper.DbValue(po.ExpectedDeliveryDate));
            cmd.Parameters.AddWithValue("@actual_delivery_date", DalHelper.DbValue(po.ActualDeliveryDate));
            cmd.Parameters.AddWithValue("@status", po.Status);
            cmd.Parameters.AddWithValue("@total_amount", po.TotalAmount);
            cmd.Parameters.AddWithValue("@notes", DalHelper.DbValue(po.Notes));
            cmd.Parameters.AddWithValue("@created_by", DalHelper.DbValue(po.CreatedBy));
        }

        private static PurchaseOrder Map(MySqlDataReader r)
        {
            return new PurchaseOrder
            {
                PurchaseOrderId = r.GetInt32("po_id"),
                PoNumber = r.GetString("po_number"),
                SupplierId = r.GetInt32("supplier_id"),
                OrderDate = DalHelper.ReadDateOnly(r, "order_date"),
                ExpectedDeliveryDate = DalHelper.ReadDateOnlyNull(r, "expected_delivery_date"),
                ActualDeliveryDate = DalHelper.ReadDateOnlyNull(r, "actual_delivery_date"),
                Status = r.GetString("status"),
                TotalAmount = r.GetDecimal("total_amount"),
                Notes = DalHelper.ReadStringNull(r, "notes"),
                CreatedBy = DalHelper.ReadIntNull(r, "created_by"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
        }
    }
}
