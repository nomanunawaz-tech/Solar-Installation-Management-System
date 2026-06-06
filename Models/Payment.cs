using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("payment")]
    public class Payment
    {
        [Key]
        [Column("payment_id")]
        public int PaymentId { get; set; }

        [Column("invoice_id")]
        public int InvoiceId { get; set; }

        [Required]
        [Column("payment_date")]
        public DateOnly PaymentDate { get; set; }

        [Required]
        [Column("amount", TypeName = "decimal(12,2)")]
        public decimal Amount { get; set; }

        [Required]
        [StringLength(20)]
        [Column("payment_method")]
        public string PaymentMethod { get; set; } = null!;

        [StringLength(100)]
        [Column("transaction_reference")]
        public string? TransactionReference { get; set; }

        [StringLength(20)]
        [Column("payment_milestone")]
        public string PaymentMilestone { get; set; } = "Other";

        [Column("notes", TypeName = "text")]
        public string? Notes { get; set; }

        [Column("recorded_by")]
        public int? RecordedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(InvoiceId))]
        public virtual Invoice Invoice { get; set; } = null!;

        [ForeignKey(nameof(RecordedBy))]
        public virtual User? RecordedByUser { get; set; }
    }
}
