using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("installation_item")]
    public class InstallationItem
    {
        [Key]
        [Column("item_id")]
        public int ItemId { get; set; }

        [Column("installation_id")]
        public int InstallationId { get; set; }

        [Column("product_id")]
        public int ProductId { get; set; }

        [Required]
        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("serial_numbers", TypeName = "text")]
        public string? SerialNumbers { get; set; }

        [Required]
        [Column("unit_price", TypeName = "decimal(12,2)")]
        public decimal UnitPrice { get; set; }

        [Required]
        [Column("total_price", TypeName = "decimal(12,2)")]
        public decimal TotalPrice { get; set; }

        [Column("allocated_date")]
        public DateTime AllocatedDate { get; set; }

        [ForeignKey(nameof(InstallationId))]
        public virtual Installation Installation { get; set; } = null!;

        [ForeignKey(nameof(ProductId))]
        public virtual ProductCatalogue Product { get; set; } = null!;
    }
}
