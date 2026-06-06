using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("property")]
    public class Property
    {
        [Key]
        [Column("property_id")]
        public int PropertyId { get; set; }

        [Column("customer_id")]
        public int CustomerId { get; set; }

        [StringLength(100)]
        [Column("property_name")]
        public string? PropertyName { get; set; }

        [Required]
        [Column("address", TypeName = "text")]
        public string Address { get; set; } = null!;

        [StringLength(50)]
        [Column("city")]
        public string? City { get; set; }

        [Column("latitude", TypeName = "decimal(10,8)")]
        public decimal? Latitude { get; set; }

        [Column("longitude", TypeName = "decimal(11,8)")]
        public decimal? Longitude { get; set; }

        [Required]
        [StringLength(20)]
        [Column("roof_type")]
        public string RoofType { get; set; } = null!;

        [Required]
        [Column("roof_area", TypeName = "decimal(10,2)")]
        public decimal RoofArea { get; set; }

        [Column("shading_analysis", TypeName = "text")]
        public string? ShadingAnalysis { get; set; }

        [Required]
        [StringLength(20)]
        [Column("grid_connection_type")]
        public string GridConnectionType { get; set; } = null!;

        [Column("monthly_electricity_usage", TypeName = "decimal(10,2)")]
        public decimal? MonthlyElectricityUsage { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; } = null!;

        public virtual ICollection<Installation> Installations { get; set; } = new List<Installation>();
        public virtual ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();
    }
}
