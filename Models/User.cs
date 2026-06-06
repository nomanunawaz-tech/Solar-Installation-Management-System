using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject_G29.Models
{
    [Table("user")]
    public class User
    {
        [Key]
        [Column("user_id")]
        public int UserId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("full_name")]
        public string FullName { get; set; } = null!;

        [Required]
        [StringLength(100)]
        [Column("email")]
        public string Email { get; set; } = null!;

        [StringLength(20)]
        [Column("phone")]
        public string? Phone { get; set; }

        [Required]
        [StringLength(255)]
        [Column("password_hash")]
        public string PasswordHash { get; set; } = null!;

        [Required]
        [StringLength(20)]
        [Column("role")]
        public string Role { get; set; } = null!;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [Column("last_login")]
        public DateTime? LastLogin { get; set; }

        [Column("failed_login_attempts")]
        public int FailedLoginAttempts { get; set; } = 0;

        [Column("account_locked_until")]
        public DateTime? AccountLockedUntil { get; set; }

        public virtual ICollection<Customer> CreatedCustomers { get; set; } = new List<Customer>();
        public virtual ICollection<Installation> CreatedInstallations { get; set; } = new List<Installation>();
        public virtual ICollection<Invoice> IssuedInvoices { get; set; } = new List<Invoice>();
        public virtual ICollection<Payment> RecordedPayments { get; set; } = new List<Payment>();
        public virtual ICollection<PurchaseOrder> CreatedPurchaseOrders { get; set; } = new List<PurchaseOrder>();
        public virtual ICollection<Quotation> CreatedQuotations { get; set; } = new List<Quotation>();
        public virtual ICollection<Quotation> ApprovedQuotations { get; set; } = new List<Quotation>();
        public virtual ICollection<WorkOrder> CreatedWorkOrders { get; set; } = new List<WorkOrder>();
        public virtual ICollection<EnergyReading> RecordedEnergyReadings { get; set; } = new List<EnergyReading>();
        public virtual Technician? Technician { get; set; }
    }
}
