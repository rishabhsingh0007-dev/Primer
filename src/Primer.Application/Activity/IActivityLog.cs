namespace Primer.Application.Activity;

public interface IActivityLog
{
    Task AuditAsync(Guid userId, string action, string entity, CancellationToken cancellationToken);
    Task NotifyAsync(Guid userId, string type, string text, CancellationToken cancellationToken);
    Task<IReadOnlyList<NotificationView>> ListAsync(Guid userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<AuditView>> ListAuditAsync(CancellationToken cancellationToken);
}

public sealed record NotificationView(Guid Id, string Type, string Text, bool IsRead, DateTimeOffset CreatedAt);

public sealed record AuditView(Guid Id, Guid UserId, string Action, string Entity, DateTimeOffset CreatedAt);
