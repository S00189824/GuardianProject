using Guardian.Common.Extensions;
using Guardian.Common.Models;

namespace Guardian.Scanner.Comparison;

public class RuntimeComparer
{
    public List<Finding> Compare(
        long scanSessionId,
        List<RuntimeInventory> previousRuntimes,
        List<RuntimeInventory> currentRuntimes)
    {
        var findings =
            new List<Finding>();

        var previousByIdentity =
            BuildLookup(previousRuntimes);

        var currentByIdentity =
            BuildLookup(currentRuntimes);

        DetectAddedRuntimes(
            scanSessionId,
            findings,
            previousByIdentity,
            currentByIdentity);

        DetectRemovedRuntimes(
            scanSessionId,
            findings,
            previousByIdentity,
            currentByIdentity);

        DetectUpdatedRuntimes(
            scanSessionId,
            findings,
            previousByIdentity,
            currentByIdentity);

        return findings.RemoveDuplicates();
    }

    private static Dictionary<string, RuntimeInventory>
        BuildLookup(
            IEnumerable<RuntimeInventory> runtimes)
    {
        return runtimes
            .GroupBy(r => r.Identity)
            .ToDictionary(
                group => group.Key,
                group => group.First());
    }

    private static void DetectAddedRuntimes(
        long scanSessionId,
        List<Finding> findings,
        Dictionary<string, RuntimeInventory> previous,
        Dictionary<string, RuntimeInventory> current)
    {
        foreach (var currentRuntime in current.Values)
        {
            var key =
                currentRuntime.Identity;

            if (!previous.ContainsKey(key))
            {
                findings.Add(
                    new Finding
                    {
                        ScanSessionId = scanSessionId,
                        Severity = "Info",

                        FindingType = "Runtime Added",

                        Description =
                            $"{currentRuntime.RunTimeType} " +
                            $"{currentRuntime.Name} " +
                            $"{currentRuntime.Version}",

                        CreatedUtc = DateTime.UtcNow
                    });
            }
        }
    }

    private static void DetectRemovedRuntimes(
        long scanSessionId,
        List<Finding> findings,
        Dictionary<string, RuntimeInventory> previous,
        Dictionary<string, RuntimeInventory> current)
    {
        foreach (var previousRuntime in previous.Values)
        {
            var key =
                previousRuntime.Identity;

            if (!current.ContainsKey(key))
            {
                findings.Add(
                    new Finding
                    {
                        ScanSessionId = scanSessionId,
                        Severity = "Warning",

                        FindingType = "Runtime Removed",

                        Description =
                            $"{previousRuntime.RunTimeType} " +
                            $"{previousRuntime.Name} " +
                            $"{previousRuntime.Version}",

                        CreatedUtc = DateTime.UtcNow
                    });
            }
        }
    }

    private static void DetectUpdatedRuntimes(
        long scanSessionId,
        List<Finding> findings,
        Dictionary<string, RuntimeInventory> previous,
        Dictionary<string, RuntimeInventory> current)
    {
        foreach (var currentRuntime in current.Values)
        {
            var key =
                currentRuntime.Identity;

            if (!previous.TryGetValue(
                key,
                out var previousRuntime))
            {
                continue;
            }

            if (string.Equals(
                previousRuntime.Version,
                currentRuntime.Version,
                StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            findings.Add(
                new Finding
                {
                    ScanSessionId = scanSessionId,
                    Severity = "Info",

                    FindingType = "Runtime Updated",

                    Description =
                        $"{currentRuntime.RunTimeType} " +
                        $"{currentRuntime.Name} updated from " +
                        $"{previousRuntime.Version} to " +
                        $"{currentRuntime.Version}",

                    CreatedUtc = DateTime.UtcNow
                });
        }
    }
}