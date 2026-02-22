using Noundry.Tuxedo.Contrib;
using Noundry.Tuxedo.Bowtie.Attributes;

namespace NoundryStarter.Web.Models;

[Table("notifications")]
[TableOrder(2)]
public class Notification
{
    [ExplicitKey]
    [Column("id")]
    [DefaultValue("gen_random_uuid()", IsRawSql = true)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [ForeignKey("users")]
    [Column("user_id")]
    [Index("ix_notifications_user_id")]
    public Guid UserId { get; set; }

    [Column("title", MaxLength = 255)]
    public string Title { get; set; } = string.Empty;

    [Column("message", TypeName = "text")]
    public string Message { get; set; } = string.Empty;

    [Column("type", MaxLength = 50)]
    [DefaultValue("info")]
    public string Type { get; set; } = "info";

    [Column("is_read")]
    [DefaultValue("false", IsRawSql = true)]
    public bool IsRead { get; set; }

    [Column("created_at")]
    [DefaultValue("NOW()", IsRawSql = true)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
