using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("permit")]
    public class Permit
    {
        [Key]
        [Column("permit_id")]
        public int PermitId { get; set; }

        [Column("installation_id")]
        public int InstallationId { get; set; }

        [Required]
        [StringLength(40)]
        [Column("permit_type")]
        public string PermitType { get; set; } = null!;

        [Required]
        [StringLength(100)]
        [Column("authority")]
        public string Authority { get; set; } = null!;

        [StringLength(50)]
        [Column("permit_number")]
        public string? PermitNumber { get; set; }

        [Column("application_date")]
        public DateOnly? ApplicationDate { get; set; }

        [Column("approval_date")]
        public DateOnly? ApprovalDate { get; set; }

        [Column("expiry_date")]
        public DateOnly? ExpiryDate { get; set; }

        [StringLength(20)]
        [Column("status")]
        public string Status { get; set; } = "Pending";

        [Column("notes", TypeName = "text")]
        public string? Notes { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(InstallationId))]
        public virtual Installation Installation { get; set; } = null!;
    }
}
