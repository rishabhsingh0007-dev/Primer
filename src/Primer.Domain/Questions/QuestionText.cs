using System.Text.RegularExpressions;
using Primer.Domain.Common;

namespace Primer.Domain.Questions;

public static partial class QuestionText
{
    public const int MinimumLength = 10;

    public static string Normalise(string text)
    {
        var trimmed = Guard.RequiredText(text, "Question");
        var collapsed = Whitespace().Replace(trimmed, " ");
        return collapsed.ToLowerInvariant();
    }

    public static void EnsureLongEnough(string text)
    {
        if (Guard.RequiredText(text, "Question").Length < MinimumLength)
            throw new QuestionTooShortException();
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
