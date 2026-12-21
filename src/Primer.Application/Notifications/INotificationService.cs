namespace Primer.Application.Notifications;

public interface INotificationService
{
    Task NotifyAsync(NotificationMessage message, CancellationToken cancellationToken);
}

public sealed record NotificationMessage(Guid RecipientId, string Type, string Text);
