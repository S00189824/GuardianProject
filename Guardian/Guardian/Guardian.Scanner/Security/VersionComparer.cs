namespace Guardian.Scanner.Security;

public static class VersionComparer
{
    public static int Compare(
        string left,
        string right)


    {
        if (string.IsNullOrWhiteSpace(left) ||
            string.IsNullOrWhiteSpace(right))
        {
            return 0;
        }

        try
        {
            var leftVersion =
                ParseVersion(left);

            var rightVersion =
                ParseVersion(right);

            return leftVersion
                .CompareTo(rightVersion);
        }
        catch
        {
            return string.Compare(
                left,
                right,
                StringComparison.OrdinalIgnoreCase);
        }
    }

    private static Version ParseVersion(
        string version)
    {
        var cleaned =
            version.Trim();

        var parts =
            cleaned.Split('.');

        while (parts.Length < 4)
        {
            cleaned += ".0";
            parts = cleaned.Split('.');
        }

        return Version.Parse(cleaned);
    }

    public static bool IsEqual(
    string left,
    string right)
    {
        return Compare(left, right) == 0;
    }

    public static bool IsGreaterThan(
        string left,
        string right)
    {
        return Compare(left, right) > 0;
    }

    public static bool IsLessThan(
        string left,
        string right)
    {
        return Compare(left, right) < 0;
    }
}