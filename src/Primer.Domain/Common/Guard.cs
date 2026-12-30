namespace Primer.Domain.Common;

public static class Guard
{
    public static string RequiredText(string? value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new RequiredTextException(name);

        return value.Trim();
    }
}
