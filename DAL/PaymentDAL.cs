using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class PaymentDAL
    {
        public List<Payment> GetAll()
        {
            var list = new List<Payment>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public Payment? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE payment_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<Payment> GetByInvoiceId(int invoiceId)
        {
            var list = new List<Payment>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE invoice_id=@invoice_id", conn);
            cmd.Parameters.AddWithValue("@invoice_id", invoiceId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(Payment p)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO payment (invoice_id, payment_date, amount, payment_method, transaction_reference, " +
                "payment_milestone, notes, recorded_by) VALUES (@invoice_id, @payment_date, @amount, " +
                "@payment_method, @transaction_reference, @payment_milestone, @notes, @recorded_by); " +
                "SELECT LAST_INSERT_ID();", conn);
            BindParams(cmd, p);
            int paymentId = Convert.ToInt32(cmd.ExecuteScalar());
            UpdateInvoiceTotals(conn, p.InvoiceId);
            return paymentId;
        }

        public bool Update(Payment p)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE payment SET invoice_id=@invoice_id, payment_date=@payment_date, amount=@amount, " +
                "payment_method=@payment_method, transaction_reference=@transaction_reference, " +
                "payment_milestone=@payment_milestone, notes=@notes, recorded_by=@recorded_by " +
                "WHERE payment_id=@payment_id", conn);
            cmd.Parameters.AddWithValue("@payment_id", p.PaymentId);
            BindParams(cmd, p);
            bool ok = cmd.ExecuteNonQuery() > 0;
            if (ok)
                UpdateInvoiceTotals(conn, p.InvoiceId);
            return ok;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            int? invoiceId = null;
            using (var getCmd = new MySqlCommand("SELECT invoice_id FROM payment WHERE payment_id=@id", conn))
            {
                getCmd.Parameters.AddWithValue("@id", id);
                object? val = getCmd.ExecuteScalar();
                if (val != null)
                    invoiceId = Convert.ToInt32(val);
            }
            using var cmd = new MySqlCommand("DELETE FROM payment WHERE payment_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            bool ok = cmd.ExecuteNonQuery() > 0;
            if (ok && invoiceId.HasValue)
                UpdateInvoiceTotals(conn, invoiceId.Value);
            return ok;
        }

        private static void UpdateInvoiceTotals(MySqlConnection conn, int invoiceId)
        {
            using var cmd = new MySqlCommand(
                "UPDATE invoice SET amount_paid = (SELECT COALESCE(SUM(amount),0) FROM payment WHERE invoice_id=@invoice_id), " +
                "balance_due = total_amount - (SELECT COALESCE(SUM(amount),0) FROM payment WHERE invoice_id=@invoice_id), " +
                "status = CASE WHEN total_amount <= (SELECT COALESCE(SUM(amount),0) FROM payment WHERE invoice_id=@invoice_id) " +
                "THEN 'Paid' WHEN (SELECT COALESCE(SUM(amount),0) FROM payment WHERE invoice_id=@invoice_id) > 0 " +
                "THEN 'Partially Paid' ELSE status END WHERE invoice_id=@invoice_id", conn);
            cmd.Parameters.AddWithValue("@invoice_id", invoiceId);
            cmd.ExecuteNonQuery();
        }

        private const string SelectSql =
            "SELECT payment_id, invoice_id, payment_date, amount, payment_method, transaction_reference, " +
            "payment_milestone, notes, recorded_by, created_at, updated_at FROM payment";

        private static void BindParams(MySqlCommand cmd, Payment p)
        {
            cmd.Parameters.AddWithValue("@invoice_id", p.InvoiceId);
            cmd.Parameters.AddWithValue("@payment_date", p.PaymentDate);
            cmd.Parameters.AddWithValue("@amount", p.Amount);
            cmd.Parameters.AddWithValue("@payment_method", p.PaymentMethod);
            cmd.Parameters.AddWithValue("@transaction_reference", DalHelper.DbValue(p.TransactionReference));
            cmd.Parameters.AddWithValue("@payment_milestone", p.PaymentMilestone);
            cmd.Parameters.AddWithValue("@notes", DalHelper.DbValue(p.Notes));
            cmd.Parameters.AddWithValue("@recorded_by", DalHelper.DbValue(p.RecordedBy));
        }

        private static Payment Map(MySqlDataReader r)
        {
            return new Payment
            {
                PaymentId = r.GetInt32("payment_id"),
                InvoiceId = r.GetInt32("invoice_id"),
                PaymentDate = DalHelper.ReadDateOnly(r, "payment_date"),
                Amount = r.GetDecimal("amount"),
                PaymentMethod = r.GetString("payment_method"),
                TransactionReference = DalHelper.ReadStringNull(r, "transaction_reference"),
                PaymentMilestone = r.GetString("payment_milestone"),
                Notes = DalHelper.ReadStringNull(r, "notes"),
                RecordedBy = DalHelper.ReadIntNull(r, "recorded_by"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
        }
    }
}
