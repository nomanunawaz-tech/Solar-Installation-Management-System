using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("maintenance_request")]
    public class MaintenanceRequest
    {
        [Key]
        [Column("request_id")]
        public int RequestId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("request_number")]
        public string RequestNumber { get; set; } = null!;

        [Column("installation_id")]
        public int InstallationId { get; set; }

        [Column("customer_id")]
        public int CustomerId { get; set; }

        [Column("technician_id")]
        public int? TechnicianId { get; set; }

        [Required]
        [Column("request_date")]
        public DateOnly RequestDate { get; set; }

        [Required]
        [StringLength(30)]
        [Column("issue_category")]
        public string IssueCategory { get; set; } = null!;

        [Required]
        [Column("issue_description", TypeName = "text")]
        public string IssueDescription { get; set; } = null!;

        [StringLength(20)]
        [Column("priority")]
        public string Priority { get; set; } = "Medium";

        [StringLength(20)]
        [Column("status")]
        public string Status { get; set; } = "Open";

        [Column("scheduled_visit_date")]
        public DateOnly? ScheduledVisitDate { get; set; }

        [Column("resolution_date")]
        public DateOnly? ResolutionDate { get; set; }

        [Column("resolution_notes", TypeName = "text")]
        public string? ResolutionNotes { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(InstallationId))]
        public virtual Installation Installation { get; set; } = null!;

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; } = null!;

        [ForeignKey(nameof(TechnicianId))]
        public virtual Technician? Technician { get; set; }
    }
}
