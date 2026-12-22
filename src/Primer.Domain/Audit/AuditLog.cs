namespace Primer.Domain.Audit;

public sealed class AuditLog
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string Entity { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    private AuditLog()
    {
    }

    public static AuditLog Record(Guid userId, string action, string entity, DateTimeOffset createdAt)
    {
        return new AuditLog
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            Action = action,
            Entity = entity,
            CreatedAt = createdAt
        };
    }
}
