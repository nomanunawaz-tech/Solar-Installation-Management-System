using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("quotation")]
    public class Quotation
    {
        [Key]
        [Column("quotation_id")]
        public int QuotationId { get; set; }

        [Column("customer_id")]
        public int CustomerId { get; set; }

        [Column("property_id")]
        public int? PropertyId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("quotation_number")]
        public string QuotationNumber { get; set; } = null!;

        [Required]
        [Column("system_size_kw", TypeName = "decimal(8,2)")]
        public decimal SystemSizeKw { get; set; }

        [Required]
        [Column("total_cost", TypeName = "decimal(12,2)")]
        public decimal TotalCost { get; set; }

        [Column("itemized_breakdown", TypeName = "text")]
        public string? ItemizedBreakdown { get; set; }

        [Column("discount_percent", TypeName = "decimal(5,2)")]
        public decimal DiscountPercent { get; set; } = 0.00m;

        [Column("tax_percent", TypeName = "decimal(5,2)")]
        public decimal TaxPercent { get; set; } = 0.00m;

        [Required]
        [Column("final_amount", TypeName = "decimal(12,2)")]
        public decimal FinalAmount { get; set; }

        [StringLength(30)]
        [Column("status")]
        public string Status { get; set; } = "Draft";

        [Column("approved_by")]
        public int? ApprovedBy { get; set; }

        [Column("approved_date")]
        public DateTime? ApprovedDate { get; set; }

        [Column("rejection_reason", TypeName = "text")]
        public string? RejectionReason { get; set; }

        [Column("sent_to_customer_date")]
        public DateTime? SentToCustomerDate { get; set; }

        [Column("valid_until")]
        public DateOnly? ValidUntil { get; set; }

        [Column("created_by")]
        public int? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; } = null!;

        [ForeignKey(nameof(PropertyId))]
        public virtual Property? Property { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public virtual User? CreatedByUser { get; set; }

        [ForeignKey(nameof(ApprovedBy))]
        public virtual User? ApprovedByUser { get; set; }

        public virtual ICollection<Installation> Installations { get; set; } = new List<Installation>();
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
