using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("supplier")]
    public class Supplier
    {
        [Key]
        [Column("supplier_id")]
        public int SupplierId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("supplier_name")]
        public string SupplierName { get; set; } = null!;

        [StringLength(100)]
        [Column("contact_person")]
        public string? ContactPerson { get; set; }

        [StringLength(20)]
        [Column("phone")]
        public string? Phone { get; set; }

        [StringLength(100)]
        [Column("email")]
        public string? Email { get; set; }

        [StringLength(50)]
        [Column("city")]
        public string? City { get; set; }

        [Column("address", TypeName = "text")]
        public string? Address { get; set; }

        [StringLength(200)]
        [Column("product_categories")]
        public string? ProductCategories { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        public virtual ICollection<ProductCatalogue> Products { get; set; } = new List<ProductCatalogue>();
        public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();
    }
}
