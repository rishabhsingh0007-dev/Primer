namespace Primer.Application.Common;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
