using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("purchase_order")]
    public class PurchaseOrder
    {
        [Key]
        [Column("po_id")]
        public int PurchaseOrderId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("po_number")]
        public string PoNumber { get; set; } = null!;

        [Column("supplier_id")]
        public int SupplierId { get; set; }

        [Column("order_date")]
        public DateOnly OrderDate { get; set; }

        [Column("expected_delivery_date")]
        public DateOnly? ExpectedDeliveryDate { get; set; }

        [Column("actual_delivery_date")]
        public DateOnly? ActualDeliveryDate { get; set; }

        [StringLength(30)]
        [Column("status")]
        public string Status { get; set; } = "Draft";

        [Column("total_amount", TypeName = "decimal(12,2)")]
        public decimal TotalAmount { get; set; }

        [Column("notes", TypeName = "text")]
        public string? Notes { get; set; }

        [Column("created_by")]
        public int? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(SupplierId))]
        public virtual Supplier? Supplier { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public virtual User? CreatedByUser { get; set; }

        public virtual ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
    }
}
