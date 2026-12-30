using Primer.Domain.Common;

namespace Primer.Domain.Questions;

public sealed class AiDraft
{
    public Guid Id { get; private set; }
    public Guid QuestionId { get; private set; }
    public string Body { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    private AiDraft()
    {
    }

    public static AiDraft Create(Guid questionId, string body, string model, DateTimeOffset createdAt)
    {
        return new AiDraft
        {
            Id = Guid.CreateVersion7(),
            QuestionId = questionId,
            Body = Guard.RequiredText(body, "Draft"),
            Model = Guard.RequiredText(model, "Model"),
            CreatedAt = createdAt
        };
    }
}
