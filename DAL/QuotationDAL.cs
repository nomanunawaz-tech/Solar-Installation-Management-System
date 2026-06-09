using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class QuotationDAL
    {
        public List<Quotation> GetAll()
        {
            var list = new List<Quotation>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public Quotation? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE quotation_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<Quotation> GetByCustomerId(int customerId)
        {
            var list = new List<Quotation>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE customer_id=@customer_id", conn);
            cmd.Parameters.AddWithValue("@customer_id", customerId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(Quotation q)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO quotation (customer_id, property_id, quotation_number, system_size_kw, total_cost, " +
                "itemized_breakdown, discount_percent, tax_percent, final_amount, status, approved_by, approved_date, " +
                "rejection_reason, sent_to_customer_date, valid_until, created_by) VALUES (@customer_id, @property_id, " +
                "@quotation_number, @system_size_kw, @total_cost, @itemized_breakdown, @discount_percent, @tax_percent, " +
                "@final_amount, @status, @approved_by, @approved_date, @rejection_reason, @sent_to_customer_date, " +
                "@valid_until, @created_by); SELECT LAST_INSERT_ID();", conn);
            BindParams(cmd, q);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(Quotation q)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE quotation SET customer_id=@customer_id, property_id=@property_id, quotation_number=@quotation_number, " +
                "system_size_kw=@system_size_kw, total_cost=@total_cost, itemized_breakdown=@itemized_breakdown, " +
                "discount_percent=@discount_percent, tax_percent=@tax_percent, final_amount=@final_amount, status=@status, " +
                "approved_by=@approved_by, approved_date=@approved_date, rejection_reason=@rejection_reason, " +
                "sent_to_customer_date=@sent_to_customer_date, valid_until=@valid_until, created_by=@created_by " +
                "WHERE quotation_id=@quotation_id", conn);
            cmd.Parameters.AddWithValue("@quotation_id", q.QuotationId);
            BindParams(cmd, q);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM quotation WHERE quotation_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private const string SelectSql =
            "SELECT quotation_id, customer_id, property_id, quotation_number, system_size_kw, total_cost, " +
            "itemized_breakdown, discount_percent, tax_percent, final_amount, status, approved_by, approved_date, " +
            "rejection_reason, sent_to_customer_date, valid_until, created_by, created_at, updated_at FROM quotation";

        private static void BindParams(MySqlCommand cmd, Quotation q)
        {
            cmd.Parameters.AddWithValue("@customer_id", q.CustomerId);
            cmd.Parameters.AddWithValue("@property_id", DalHelper.DbValue(q.PropertyId));
            cmd.Parameters.AddWithValue("@quotation_number", q.QuotationNumber);
            cmd.Parameters.AddWithValue("@system_size_kw", q.SystemSizeKw);
            cmd.Parameters.AddWithValue("@total_cost", q.TotalCost);
            cmd.Parameters.AddWithValue("@itemized_breakdown", DalHelper.DbValue(q.ItemizedBreakdown));
            cmd.Parameters.AddWithValue("@discount_percent", q.DiscountPercent);
            cmd.Parameters.AddWithValue("@tax_percent", q.TaxPercent);
            cmd.Parameters.AddWithValue("@final_amount", q.FinalAmount);
            cmd.Parameters.AddWithValue("@status", q.Status);
            cmd.Parameters.AddWithValue("@approved_by", DalHelper.DbValue(q.ApprovedBy));
            cmd.Parameters.AddWithValue("@approved_date", DalHelper.DbValue(q.ApprovedDate));
            cmd.Parameters.AddWithValue("@rejection_reason", DalHelper.DbValue(q.RejectionReason));
            cmd.Parameters.AddWithValue("@sent_to_customer_date", DalHelper.DbValue(q.SentToCustomerDate));
            cmd.Parameters.AddWithValue("@valid_until", DalHelper.DbValue(q.ValidUntil));
            cmd.Parameters.AddWithValue("@created_by", DalHelper.DbValue(q.CreatedBy));
        }

        private static Quotation Map(MySqlDataReader r)
        {
            return new Quotation
            {
                QuotationId = r.GetInt32("quotation_id"),
                CustomerId = r.GetInt32("customer_id"),
                PropertyId = DalHelper.ReadIntNull(r, "property_id"),
                QuotationNumber = r.GetString("quotation_number"),
                SystemSizeKw = r.GetDecimal("system_size_kw"),
                TotalCost = r.GetDecimal("total_cost"),
                ItemizedBreakdown = DalHelper.ReadStringNull(r, "itemized_breakdown"),
                DiscountPercent = r.GetDecimal("discount_percent"),
                TaxPercent = r.GetDecimal("tax_percent"),
                FinalAmount = r.GetDecimal("final_amount"),
                Status = r.GetString("status"),
                ApprovedBy = DalHelper.ReadIntNull(r, "approved_by"),
                ApprovedDate = DalHelper.ReadDateTimeNull(r, "approved_date"),
                RejectionReason = DalHelper.ReadStringNull(r, "rejection_reason"),
                SentToCustomerDate = DalHelper.ReadDateTimeNull(r, "sent_to_customer_date"),
                ValidUntil = DalHelper.ReadDateOnlyNull(r, "valid_until"),
                CreatedBy = DalHelper.ReadIntNull(r, "created_by"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
        }
    }
}
