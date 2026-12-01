namespace Guardian.Scanner.Helpers;

public static class RuntimeVersionParser
{
    public static string ParseJavaVersion(
        string output)
    {
        var line =
            output.Split(
                Environment.NewLine,
                StringSplitOptions.RemoveEmptyEntries)
            .FirstOrDefault();

        if (string.IsNullOrWhiteSpace(line))
            return "Unknown";

        var start = line.IndexOf('"');
        var end = line.LastIndexOf('"');

        if (start >= 0 &&
            end > start)
        {
            return line.Substring(
                start + 1,
                end - start - 1);
        }

        return line;
    }

    public static string ParsePythonVersion(
    string output)
    {
        if (string.IsNullOrWhiteSpace(output))
            return "Unknown";

        return output
            .Replace("Python", "")
            .Trim();
    }

    public static string ParsePhpVersion(
    string output)
    {
        var firstLine =
            output.Split(
                Environment.NewLine,
                StringSplitOptions.RemoveEmptyEntries)
            .FirstOrDefault();

        if (string.IsNullOrWhiteSpace(firstLine))
            return "Unknown";

        // Example:
        // PHP 8.3.20 (cli)

        var parts =
            firstLine.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

        return parts.Length > 1
            ? parts[1]
            : "Unknown";
    }

    public static string ParseOpenSslVersion(
    string output)
    {
        if (string.IsNullOrWhiteSpace(output))
            return "Unknown";

        var parts = output.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries);

        return parts.Length > 1
            ? parts[1]
            : "Unknown";
    }
}