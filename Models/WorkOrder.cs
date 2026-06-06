using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("work_order")]
    public class WorkOrder
    {
        [Key]
        [Column("work_order_id")]
        public int WorkOrderId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("work_order_number")]
        public string WorkOrderNumber { get; set; } = null!;

        [Column("installation_id")]
        public int InstallationId { get; set; }

        [Column("technician_id")]
        public int? TechnicianId { get; set; }

        [Required]
        [StringLength(20)]
        [Column("work_type")]
        public string WorkType { get; set; } = null!;

        [Column("scheduled_date")]
        public DateOnly? ScheduledDate { get; set; }

        [Column("scheduled_time")]
        public TimeOnly? ScheduledTime { get; set; }

        [StringLength(20)]
        [Column("status")]
        public string Status { get; set; } = "Pending";

        [Column("completed_date")]
        public DateTime? CompletedDate { get; set; }

        [StringLength(20)]
        [Column("priority")]
        public string Priority { get; set; } = "Medium";

        [Column("notes", TypeName = "text")]
        public string? Notes { get; set; }

        [Column("completion_notes", TypeName = "text")]
        public string? CompletionNotes { get; set; }

        [Column("created_by")]
        public int? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(InstallationId))]
        public virtual Installation Installation { get; set; } = null!;

        [ForeignKey(nameof(TechnicianId))]
        public virtual Technician? Technician { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public virtual User? CreatedByUser { get; set; }
    }
}
