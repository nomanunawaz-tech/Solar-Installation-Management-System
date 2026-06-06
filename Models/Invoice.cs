using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("invoice")]
    public class Invoice
    {
        [Key]
        [Column("invoice_id")]
        public int InvoiceId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("invoice_number")]
        public string InvoiceNumber { get; set; } = null!;

        [Column("customer_id")]
        public int CustomerId { get; set; }

        [Column("installation_id")]
        public int? InstallationId { get; set; }

        [Column("quotation_id")]
        public int? QuotationId { get; set; }

        [Required]
        [Column("invoice_date")]
        public DateOnly InvoiceDate { get; set; }

        [Required]
        [Column("due_date")]
        public DateOnly DueDate { get; set; }

        [Required]
        [Column("subtotal", TypeName = "decimal(12,2)")]
        public decimal Subtotal { get; set; }

        [Column("tax_amount", TypeName = "decimal(12,2)")]
        public decimal TaxAmount { get; set; } = 0.00m;

        [Column("discount_amount", TypeName = "decimal(12,2)")]
        public decimal DiscountAmount { get; set; } = 0.00m;

        [Required]
        [Column("total_amount", TypeName = "decimal(12,2)")]
        public decimal TotalAmount { get; set; }

        [Column("amount_paid", TypeName = "decimal(12,2)")]
        public decimal AmountPaid { get; set; } = 0.00m;

        [Required]
        [Column("balance_due", TypeName = "decimal(12,2)")]
        public decimal BalanceDue { get; set; }

        [StringLength(20)]
        [Column("status")]
        public string Status { get; set; } = "Draft";

        [StringLength(100)]
        [Column("payment_terms")]
        public string? PaymentTerms { get; set; }

        [Column("notes", TypeName = "text")]
        public string? Notes { get; set; }

        [Column("issued_by")]
        public int? IssuedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; } = null!;

        [ForeignKey(nameof(InstallationId))]
        public virtual Installation? Installation { get; set; }

        [ForeignKey(nameof(QuotationId))]
        public virtual Quotation? Quotation { get; set; }

        [ForeignKey(nameof(IssuedBy))]
        public virtual User? IssuedByUser { get; set; }

        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
