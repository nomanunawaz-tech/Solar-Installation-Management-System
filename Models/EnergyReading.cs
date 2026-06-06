using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("energy_reading")]
    public class EnergyReading
    {
        [Key]
        [Column("reading_id")]
        public long ReadingId { get; set; }

        [Column("installation_id")]
        public int InstallationId { get; set; }

        [Required]
        [Column("reading_date")]
        public DateOnly ReadingDate { get; set; }

        [Required]
        [Column("period_start")]
        public DateTime PeriodStart { get; set; }

        [Required]
        [Column("period_end")]
        public DateTime PeriodEnd { get; set; }

        [Required]
        [Column("kwh_generated", TypeName = "decimal(10,2)")]
        public decimal KwhGenerated { get; set; }

        [Column("kwh_consumed", TypeName = "decimal(10,2)")]
        public decimal? KwhConsumed { get; set; }

        [Column("kwh_exported", TypeName = "decimal(10,2)")]
        public decimal? KwhExported { get; set; }

        [Column("kwh_imported", TypeName = "decimal(10,2)")]
        public decimal? KwhImported { get; set; }

        [StringLength(20)]
        [Column("reading_source")]
        public string ReadingSource { get; set; } = "Manual";

        [Column("notes", TypeName = "text")]
        public string? Notes { get; set; }

        [Column("recorded_by")]
        public int? RecordedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [ForeignKey(nameof(InstallationId))]
        public virtual Installation Installation { get; set; } = null!;

        [ForeignKey(nameof(RecordedBy))]
        public virtual User? RecordedByUser { get; set; }
    }
}
