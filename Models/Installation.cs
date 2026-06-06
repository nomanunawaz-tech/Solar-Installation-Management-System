using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("installation")]
    public class Installation
    {
        [Key]
        [Column("installation_id")]
        public int InstallationId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("project_number")]
        public string ProjectNumber { get; set; } = null!;

        [Column("customer_id")]
        public int CustomerId { get; set; }

        [Column("property_id")]
        public int PropertyId { get; set; }

        [Column("quotation_id")]
        public int? QuotationId { get; set; }

        [Required]
        [Column("system_capacity_kw", TypeName = "decimal(8,2)")]
        public decimal SystemCapacityKw { get; set; }

        [Required]
        [Column("total_cost", TypeName = "decimal(12,2)")]
        public decimal TotalCost { get; set; }

        [StringLength(30)]
        [Column("status")]
        public string Status { get; set; } = "Planned";

        [Column("start_date")]
        public DateOnly? StartDate { get; set; }

        [Column("estimated_completion_date")]
        public DateOnly? EstimatedCompletionDate { get; set; }

        [Column("actual_completion_date")]
        public DateOnly? ActualCompletionDate { get; set; }

        [Column("warranty_expiry_date")]
        public DateOnly? WarrantyExpiryDate { get; set; }

        [Column("notes", TypeName = "text")]
        public string? Notes { get; set; }

        [Column("created_by")]
        public int? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; } = null!;

        [ForeignKey(nameof(PropertyId))]
        public virtual Property Property { get; set; } = null!;

        [ForeignKey(nameof(QuotationId))]
        public virtual Quotation? Quotation { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public virtual User? CreatedByUser { get; set; }

        public virtual ICollection<InstallationItem> InstallationItems { get; set; } = new List<InstallationItem>();
        public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
        public virtual ICollection<Inspection> Inspections { get; set; } = new List<Inspection>();
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
        public virtual ICollection<EnergyReading> EnergyReadings { get; set; } = new List<EnergyReading>();
        public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
        public virtual ICollection<Permit> Permits { get; set; } = new List<Permit>();
    }
}
