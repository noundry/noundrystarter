using Noundry.Tuxedo.Contrib;
using Noundry.Tuxedo.Bowtie.Attributes;

namespace NoundryStarter.Web.Models;

[Table("customers")]
[TableOrder(2)]
public class Customer
{
    [ExplicitKey]
    [Column("id")]
    [DefaultValue("gen_random_uuid()", IsRawSql = true)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("first_name", MaxLength = 100)]
    public string FirstName { get; set; } = string.Empty;

    [Column("last_name", MaxLength = 100)]
    public string LastName { get; set; } = string.Empty;

    [Column("email", MaxLength = 255)]
    [Index("ix_customers_email", IsUnique = true)]
    public string Email { get; set; } = string.Empty;

    [Column("phone", MaxLength = 20)]
    public string? Phone { get; set; }

    [Column("company", MaxLength = 200)]
    public string? Company { get; set; }

    [Column("status", MaxLength = 50)]
    [DefaultValue("Active")]
    public string Status { get; set; } = "Active";

    [Column("notes", TypeName = "text")]
    public string? Notes { get; set; }

    [ForeignKey("users")]
    [Column("created_by_user_id")]
    [Index("ix_customers_created_by")]
    public Guid? CreatedByUserId { get; set; }

    [Column("is_active")]
    [DefaultValue("true", IsRawSql = true)]
    public bool IsActive { get; set; } = true;

    [Column("created_at")]
    [DefaultValue("NOW()", IsRawSql = true)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }

    [Computed]
    public string FullName => $"{FirstName} {LastName}".Trim();
}
