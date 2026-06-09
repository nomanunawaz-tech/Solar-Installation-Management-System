using FinalProject_G29.Models;
using MySqlConnector;

namespace FinalProject_G29.DAL
{
    public class InvoiceDAL
    {
        public List<Invoice> GetAll()
        {
            var list = new List<Invoice>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public Invoice? GetById(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE invoice_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public List<Invoice> GetByCustomerId(int customerId)
        {
            var list = new List<Invoice>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE customer_id=@customer_id", conn);
            cmd.Parameters.AddWithValue("@customer_id", customerId);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public List<Invoice> GetOverdue()
        {
            var list = new List<Invoice>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(SelectSql + " WHERE status='Overdue'", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public int Insert(Invoice inv)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO invoice (invoice_number, customer_id, installation_id, quotation_id, invoice_date, " +
                "due_date, subtotal, tax_amount, discount_amount, total_amount, amount_paid, balance_due, status, " +
                "payment_terms, notes, issued_by) VALUES (@invoice_number, @customer_id, @installation_id, " +
                "@quotation_id, @invoice_date, @due_date, @subtotal, @tax_amount, @discount_amount, @total_amount, " +
                "@amount_paid, @balance_due, @status, @payment_terms, @notes, @issued_by); SELECT LAST_INSERT_ID();", conn);
            BindParams(cmd, inv);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public bool Update(Invoice inv)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE invoice SET invoice_number=@invoice_number, customer_id=@customer_id, " +
                "installation_id=@installation_id, quotation_id=@quotation_id, invoice_date=@invoice_date, " +
                "due_date=@due_date, subtotal=@subtotal, tax_amount=@tax_amount, discount_amount=@discount_amount, " +
                "total_amount=@total_amount, amount_paid=@amount_paid, balance_due=@balance_due, status=@status, " +
                "payment_terms=@payment_terms, notes=@notes, issued_by=@issued_by WHERE invoice_id=@invoice_id", conn);
            cmd.Parameters.AddWithValue("@invoice_id", inv.InvoiceId);
            BindParams(cmd, inv);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM invoice WHERE invoice_id=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        private const string SelectSql =
            "SELECT invoice_id, invoice_number, customer_id, installation_id, quotation_id, invoice_date, due_date, " +
            "subtotal, tax_amount, discount_amount, total_amount, amount_paid, balance_due, status, payment_terms, " +
            "notes, issued_by, created_at, updated_at FROM invoice";

        private static void BindParams(MySqlCommand cmd, Invoice inv)
        {
            cmd.Parameters.AddWithValue("@invoice_number", inv.InvoiceNumber);
            cmd.Parameters.AddWithValue("@customer_id", inv.CustomerId);
            cmd.Parameters.AddWithValue("@installation_id", DalHelper.DbValue(inv.InstallationId));
            cmd.Parameters.AddWithValue("@quotation_id", DalHelper.DbValue(inv.QuotationId));
            cmd.Parameters.AddWithValue("@invoice_date", inv.InvoiceDate);
            cmd.Parameters.AddWithValue("@due_date", inv.DueDate);
            cmd.Parameters.AddWithValue("@subtotal", inv.Subtotal);
            cmd.Parameters.AddWithValue("@tax_amount", inv.TaxAmount);
            cmd.Parameters.AddWithValue("@discount_amount", inv.DiscountAmount);
            cmd.Parameters.AddWithValue("@total_amount", inv.TotalAmount);
            cmd.Parameters.AddWithValue("@amount_paid", inv.AmountPaid);
            cmd.Parameters.AddWithValue("@balance_due", inv.BalanceDue);
            cmd.Parameters.AddWithValue("@status", inv.Status);
            cmd.Parameters.AddWithValue("@payment_terms", DalHelper.DbValue(inv.PaymentTerms));
            cmd.Parameters.AddWithValue("@notes", DalHelper.DbValue(inv.Notes));
            cmd.Parameters.AddWithValue("@issued_by", DalHelper.DbValue(inv.IssuedBy));
        }

        private static Invoice Map(MySqlDataReader r)
        {
            return new Invoice
            {
                InvoiceId = r.GetInt32("invoice_id"),
                InvoiceNumber = r.GetString("invoice_number"),
                CustomerId = r.GetInt32("customer_id"),
                InstallationId = DalHelper.ReadIntNull(r, "installation_id"),
                QuotationId = DalHelper.ReadIntNull(r, "quotation_id"),
                InvoiceDate = DalHelper.ReadDateOnly(r, "invoice_date"),
                DueDate = DalHelper.ReadDateOnly(r, "due_date"),
                Subtotal = r.GetDecimal("subtotal"),
                TaxAmount = r.GetDecimal("tax_amount"),
                DiscountAmount = r.GetDecimal("discount_amount"),
                TotalAmount = r.GetDecimal("total_amount"),
                AmountPaid = r.GetDecimal("amount_paid"),
                BalanceDue = r.GetDecimal("balance_due"),
                Status = r.GetString("status"),
                PaymentTerms = DalHelper.ReadStringNull(r, "payment_terms"),
                Notes = DalHelper.ReadStringNull(r, "notes"),
                IssuedBy = DalHelper.ReadIntNull(r, "issued_by"),
                CreatedAt = r.GetDateTime("created_at"),
                UpdatedAt = r.GetDateTime("updated_at")
            };
        }
    }
}
