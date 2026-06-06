using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("technician")]
    public class Technician
    {
        [Key]
        [Column("technician_id")]
        public int TechnicianId { get; set; }

        [Column("user_id")]
        public int? UserId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("full_name")]
        public string FullName { get; set; } = null!;

        [Required]
        [StringLength(20)]
        [Column("phone")]
        public string Phone { get; set; } = null!;

        [StringLength(100)]
        [Column("email")]
        public string? Email { get; set; }

        [StringLength(15)]
        [Column("cnic")]
        public string? Cnic { get; set; }

        [StringLength(100)]
        [Column("specialization")]
        public string? Specialization { get; set; }

        [StringLength(20)]
        [Column("certification_level")]
        public string CertificationLevel { get; set; } = "Junior";

        [Column("certifications", TypeName = "text")]
        public string? Certifications { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(UserId))]
        public virtual User? User { get; set; }

        public virtual ICollection<WorkOrder> WorkOrders { get; set; } = new List<WorkOrder>();
        public virtual ICollection<Inspection> Inspections { get; set; } = new List<Inspection>();
        public virtual ICollection<MaintenanceRequest> MaintenanceRequests { get; set; } = new List<MaintenanceRequest>();
    }
}
