using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class PurchaseOrderItemDAL
    {
        public List<PurchaseOrderItem> GetAll()
        {
            var list = new List<PurchaseOrderItem>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public PurchaseOrderItem? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE po_item_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<PurchaseOrderItem> GetByPurchaseOrderId(int poId)
        {
            var list = new List<PurchaseOrderItem>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE po_id=@po_id", conn);
            cmd.Parameters.AddWithValue("@po_id", poId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(PurchaseOrderItem item)
        {
            if (item.TotalPrice == 0)
                item.TotalPrice = item.Quantity * item.UnitPrice;

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO purchase_order_item (po_id, product_id, quantity, unit_price, total_price, " +
                "received_quantity) VALUES (@po_id, @product_id, @quantity, @unit_price, @total_price, " +
                "@received_quantity); SELECT LAST_INSERT_ID();", conn);
            BindParams(cmd, item);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(PurchaseOrderItem item)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE purchase_order_item SET po_id=@po_id, product_id=@product_id, quantity=@quantity, " +
                "unit_price=@unit_price, total_price=@total_price, received_quantity=@received_quantity " +
                "WHERE po_item_id=@po_item_id", conn);
            cmd.Parameters.AddWithValue("@po_item_id", item.PurchaseOrderItemId);
            BindParams(cmd, item);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM purchase_order_item WHERE po_item_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private const string SelectSql =
            "SELECT po_item_id, po_id, product_id, quantity, unit_price, total_price, received_quantity, " +
            "created_at FROM purchase_order_item";

        private static void BindParams(MySqlCommand cmd, PurchaseOrderItem item)
        {
            cmd.Parameters.AddWithValue("@po_id", item.PurchaseOrderId);
            cmd.Parameters.AddWithValue("@product_id", item.ProductId);
            cmd.Parameters.AddWithValue("@quantity", item.Quantity);
            cmd.Parameters.AddWithValue("@unit_price", item.UnitPrice);
            cmd.Parameters.AddWithValue("@total_price", item.TotalPrice);
            cmd.Parameters.AddWithValue("@received_quantity", item.ReceivedQuantity);
        }

        private static PurchaseOrderItem Map(MySqlDataReader r)
        {
            return new PurchaseOrderItem
            {
                PurchaseOrderItemId = r.GetInt32("po_item_id"),
                PurchaseOrderId = r.GetInt32("po_id"),
                ProductId = r.GetInt32("product_id"),
                Quantity = r.GetInt32("quantity"),
                UnitPrice = r.GetDecimal("unit_price"),
                TotalPrice = r.GetDecimal("total_price"),
                ReceivedQuantity = r.GetInt32("received_quantity"),
                CreatedAt = r.GetDateTime("created_at")
            };
        }
    }
}
