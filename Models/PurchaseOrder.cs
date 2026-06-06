using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("purchase_order")]
    public class PurchaseOrder
    {
        [Key]
        [Column("purchase_order_id")]
        public int PurchaseOrderId { get; set; }

        [Column("supplier_id")]
        public int SupplierId { get; set; }

        [Column("created_by_user_id")]
        public int? CreatedByUserId { get; set; }

        [Column("order_date")]
        public DateTime OrderDate { get; set; }

        [StringLength(30)]
        [Column("status")]
        public string Status { get; set; } = "Draft";

        [Column("total_amount", TypeName = "decimal(12,2)")]
        public decimal TotalAmount { get; set; }

        [ForeignKey(nameof(SupplierId))]
        public virtual Supplier? Supplier { get; set; }

        [ForeignKey(nameof(CreatedByUserId))]
        public virtual User? CreatedByUser { get; set; }

        public virtual ICollection<PurchaseOrderItem> Items { get; set; } = new List<PurchaseOrderItem>();
    }
}
