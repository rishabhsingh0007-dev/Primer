namespace Primer.Domain.Notes;

public sealed class NoteLifecycleException : Common.DomainException
{
    public NoteLifecycleException(string message) : base(message)
    {
    }
}
