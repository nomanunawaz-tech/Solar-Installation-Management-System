using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("customer")]
    public class Customer
    {
        [Key]
        [Column("customer_id")]
        public int CustomerId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("full_name")]
        public string FullName { get; set; } = null!;

        [StringLength(15)]
        [Column("cnic")]
        public string? Cnic { get; set; }

        [StringLength(100)]
        [Column("email")]
        public string? Email { get; set; }

        [Required]
        [StringLength(20)]
        [Column("phone")]
        public string Phone { get; set; } = null!;

        [Column("address", TypeName = "text")]
        public string? Address { get; set; }

        [StringLength(50)]
        [Column("city")]
        public string? City { get; set; }

        [StringLength(20)]
        [Column("status")]
        public string Status { get; set; } = "Lead";

        [StringLength(50)]
        [Column("lead_source")]
        public string? LeadSource { get; set; }

        [Column("converted_to_customer_date")]
        public DateOnly? ConvertedToCustomerDate { get; set; }

        [Column("created_by")]
        public int? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public virtual User? CreatedByUser { get; set; }

        public virtual ICollection<Property> Properties { get; set; } = new List<Property>();
        public virtual ICollection<Installation> Installations { get; set; } = new List<Installation>();
        public virtual ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
        public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
    }
}
