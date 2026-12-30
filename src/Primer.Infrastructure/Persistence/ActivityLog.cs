using Microsoft.EntityFrameworkCore;
using Primer.Application.Activity;
using Primer.Application.Common;
using Primer.Domain.Audit;
using Primer.Domain.Notifications;

namespace Primer.Infrastructure.Persistence;

public sealed class ActivityLog : IActivityLog
{
    private readonly PrimerDbContext _db;
    private readonly IClock _clock;

    public ActivityLog(PrimerDbContext db, IClock clock)
    {
        _db = db;
        _clock = clock;
    }

    public async Task AuditAsync(Guid userId, string action, string entity, CancellationToken cancellationToken)
    {
        _db.AuditLogs.Add(AuditLog.Record(userId, action, entity, _clock.UtcNow));
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task NotifyAsync(Guid userId, string type, string text, CancellationToken cancellationToken)
    {
        _db.Notifications.Add(Notification.Create(userId, type, text, _clock.UtcNow));
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<NotificationView>> ListAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _db.Notifications
            .Where(notification => notification.UserId == userId)
            .OrderByDescending(notification => notification.CreatedAt)
            .Select(notification => new NotificationView(notification.Id, notification.Type, notification.Text, notification.IsRead, notification.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AuditView>> ListAuditAsync(CancellationToken cancellationToken)
    {
        return await _db.AuditLogs
            .OrderByDescending(log => log.CreatedAt)
            .Select(log => new AuditView(log.Id, log.UserId, log.Action, log.Entity, log.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}
