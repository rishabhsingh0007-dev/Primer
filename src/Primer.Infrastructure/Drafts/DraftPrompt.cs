using System.Text;
using Primer.Application.Drafts;

namespace Primer.Infrastructure.Drafts;

internal static class DraftPrompt
{
    public static string Build(DraftRequest request)
    {
        var notes = new StringBuilder();
        if (request.PublishedNotes.Count == 0)
            notes.Append("No published notes are available for this cohort.");
        else
        {
            foreach (var note in request.PublishedNotes)
                notes.AppendLine(note);
        }

        return
            "You draft an answer for a mentee. Use only the cohort notes below. " +
            "If the question goes beyond the notes, say what the notes cover and what they do not. " +
            "This draft is not the official answer. A mentor will agree, correct it, or mark it out of scope.\n\n" +
            "Notes:\n" + notes + "\nQuestion:\n" + request.Question;
    }
}
