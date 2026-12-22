namespace ToirApi.Data.Models;

public partial class AuditLog
{
    public int Id { get; set; }

    public int CreatedBy { get; set; }

    public string EntityType { get; set; } = null!;

    public int EntityId { get; set; }

    public string ColumnName { get; set; } = null!;

    public string? OldValue { get; set; }

    public string? NewValue { get; set; }

    public string Action { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public virtual Worker CreatedByNavigation { get; set; } = null!;
}
