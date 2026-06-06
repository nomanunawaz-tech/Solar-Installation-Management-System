using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("purchase_order_item")]
    public class PurchaseOrderItem
    {
        [Key]
        [Column("purchase_order_item_id")]
        public int PurchaseOrderItemId { get; set; }

        [Column("purchase_order_id")]
        public int PurchaseOrderId { get; set; }

        [Column("product_id")]
        public int ProductId { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("unit_price", TypeName = "decimal(12,2)")]
        public decimal UnitPrice { get; set; }

        [ForeignKey(nameof(PurchaseOrderId))]
        public virtual PurchaseOrder? PurchaseOrder { get; set; }

        [ForeignKey(nameof(ProductId))]
        public virtual ProductCatalogue? Product { get; set; }
    }
}
