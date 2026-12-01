using Guardian.Common.Models;

namespace Guardian.Common.Extensions;

public static class FindingExtensions
{
    public static List<Finding> RemoveDuplicates(
        this IEnumerable<Finding> findings)
    {
        return findings
            .GroupBy(
                f => f.Fingerprint)
            .Select(
                g => g.First())
            .ToList();
    }
}