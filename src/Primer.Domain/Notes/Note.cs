using Primer.Domain.Common;

namespace Primer.Domain.Notes;

public sealed class Note
{
    public Guid Id { get; private set; }
    public Guid CohortId { get; private set; }
    public Guid MentorId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public NoteStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private Note()
    {
    }

    public static Note Create(Guid cohortId, Guid mentorId, string title, string body, DateTimeOffset createdAt)
    {
        return new Note
        {
            Id = Guid.CreateVersion7(),
            CohortId = cohortId,
            MentorId = mentorId,
            Title = Guard.RequiredText(title, "Note title"),
            Body = Guard.RequiredText(body, "Note body"),
            Status = NoteStatus.Draft,
            CreatedAt = createdAt
        };
    }

    public void Revise(string title, string body)
    {
        if (Status == NoteStatus.Archived)
            throw new NoteLifecycleException("An archived note cannot be edited.");

        Title = Guard.RequiredText(title, "Note title");
        Body = Guard.RequiredText(body, "Note body");
    }

    public void Publish()
    {
        if (Status == NoteStatus.Archived)
            throw new NoteLifecycleException("An archived note cannot be published.");

        Status = NoteStatus.Published;
    }

    public void Archive()
    {
        if (Status != NoteStatus.Published)
            throw new NoteLifecycleException("Only a published note can be archived.");

        Status = NoteStatus.Archived;
    }

    public bool IsInAiPack() => Status == NoteStatus.Published;
}
