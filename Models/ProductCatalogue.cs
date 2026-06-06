using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("product_catalogue")]
    public class ProductCatalogue
    {
        [Key]
        [Column("product_id")]
        public int ProductId { get; set; }

        [Column("supplier_id")]
        public int? SupplierId { get; set; }

        [Required]
        [StringLength(150)]
        [Column("product_name")]
        public string ProductName { get; set; } = null!;

        [Required]
        [StringLength(30)]
        [Column("category")]
        public string Category { get; set; } = null!;

        [StringLength(100)]
        [Column("manufacturer")]
        public string? Manufacturer { get; set; }

        [StringLength(100)]
        [Column("model")]
        public string? Model { get; set; }

        [Column("specifications", TypeName = "text")]
        public string? Specifications { get; set; }

        [Required]
        [Column("unit_price", TypeName = "decimal(12,2)")]
        public decimal UnitPrice { get; set; }

        [StringLength(3)]
        [Column("currency")]
        public string Currency { get; set; } = "PKR";

        [Column("stock_quantity")]
        public int StockQuantity { get; set; } = 0;

        [Column("minimum_stock_level")]
        public int MinimumStockLevel { get; set; } = 10;

        [StringLength(20)]
        [Column("unit")]
        public string Unit { get; set; } = "piece";

        [Column("warranty_period")]
        public int? WarrantyPeriod { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(SupplierId))]
        public virtual Supplier? Supplier { get; set; }

        public virtual ICollection<InstallationItem> InstallationItems { get; set; } = new List<InstallationItem>();
        public virtual ICollection<PurchaseOrderItem> PurchaseOrderItems { get; set; } = new List<PurchaseOrderItem>();
    }
}
