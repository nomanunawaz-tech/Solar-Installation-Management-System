using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("inspection")]
    public class Inspection
    {
        [Key]
        [Column("inspection_id")]
        public int InspectionId { get; set; }

        [Column("installation_id")]
        public int InstallationId { get; set; }

        [Column("technician_id")]
        public int TechnicianId { get; set; }

        [Required]
        [Column("inspection_date")]
        public DateOnly InspectionDate { get; set; }

        [Required]
        [StringLength(30)]
        [Column("inspection_type")]
        public string InspectionType { get; set; } = null!;

        [Required]
        [StringLength(20)]
        [Column("result")]
        public string Result { get; set; } = null!;

        [Column("findings", TypeName = "text")]
        public string? Findings { get; set; }

        [Column("recommendations", TypeName = "text")]
        public string? Recommendations { get; set; }

        [Column("next_inspection_due")]
        public DateOnly? NextInspectionDue { get; set; }

        [Column("sign_off_date")]
        public DateOnly? SignOffDate { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(InstallationId))]
        public virtual Installation Installation { get; set; } = null!;

        [ForeignKey(nameof(TechnicianId))]
        public virtual Technician Technician { get; set; } = null!;
    }
}
