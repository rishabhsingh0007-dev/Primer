using Primer.Domain.Common;

namespace Primer.Domain.Notifications;

public sealed class Notification
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Type { get; private set; } = string.Empty;
    public string Text { get; private set; } = string.Empty;
    public bool IsRead { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private Notification()
    {
    }

    public static Notification Create(Guid userId, string type, string text, DateTimeOffset createdAt)
    {
        return new Notification
        {
            Id = Guid.CreateVersion7(),
            UserId = userId,
            Type = Guard.RequiredText(type, "Notification type"),
            Text = Guard.RequiredText(text, "Notification text"),
            CreatedAt = createdAt
        };
    }

    public void MarkRead()
    {
        IsRead = true;
    }
}
