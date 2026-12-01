using Guardian.Common.Extensions;
using Guardian.Common.Models;

namespace Guardian.Scanner.Comparison;

public class SoftwareComparer
{
    public List<Finding> Compare(
        long scanSessionId,
        List<InstalledApplication> previousApps,
        List<InstalledApplication> currentApps)
    {
        var findings = new List<Finding>();

        var previousByIdentity =
            BuildLookup(previousApps);

        var currentByIdentity =
            BuildLookup(currentApps);

        DetectAddedApplications(
            scanSessionId,
            findings,
            previousByIdentity,
            currentByIdentity);

        DetectRemovedApplications(
            scanSessionId,
            findings,
            previousByIdentity,
            currentByIdentity);

        DetectUpdatedApplications(
            scanSessionId,
            findings,
            previousByIdentity,
            currentByIdentity);


        Console.WriteLine($"Generated {findings.Count} findings");
        return findings.RemoveDuplicates();
    }

    private static Dictionary<string, InstalledApplication>
        BuildLookup(
            IEnumerable<InstalledApplication> applications)
    {
        return applications
            .GroupBy(a => a.Identity)
            .ToDictionary(
                group => group.Key,
                group => group.First());
    }


    private static void DetectAddedApplications(
        long scanSessionId,
        List<Finding> findings,
        Dictionary<string, InstalledApplication> previous,
        Dictionary<string, InstalledApplication> current)
    {
        foreach (var currentApp in current.Values)
        {
            var key =
                currentApp.Identity;

            if (!previous.ContainsKey(key))
            {
                findings.Add(
                    new Finding
                    {
                        ScanSessionId = scanSessionId,
                        Severity = "Info",
                        FindingType = "Application Added",
                        Description =
                            $"{currentApp.Name} {currentApp.Version}",
                        CreatedUtc = DateTime.UtcNow
                    });
            }
        }
    }

    private static void DetectRemovedApplications(
        long scanSessionId,
        List<Finding> findings,
        Dictionary<string, InstalledApplication> previous,
        Dictionary<string, InstalledApplication> current)
    {
        foreach (var previousApp in previous.Values)
        {
            var key =
                previousApp.Identity;

            if (!current.ContainsKey(key))
            {
                findings.Add(
                    new Finding
                    {
                        ScanSessionId = scanSessionId,
                        Severity = "Warning",
                        FindingType = "Application Removed",
                        Description =
                            $"{previousApp.Name} {previousApp.Version}",
                        CreatedUtc = DateTime.UtcNow
                    });
            }
        }
    }

    private static void DetectUpdatedApplications(
        long scanSessionId,
        List<Finding> findings,
        Dictionary<string, InstalledApplication> previous,
        Dictionary<string, InstalledApplication> current)
    {
        foreach (var currentApp in current.Values)
        {
            var key =
                currentApp.Identity;

            if (!previous.TryGetValue(
                key,
                out var previousApp))
            {
                continue;
            }

            if (string.Equals(
                previousApp.Version,
                currentApp.Version,
                StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            findings.Add(
                new Finding
                {
                    ScanSessionId = scanSessionId,
                    Severity = "Info",
                    FindingType = "Application Updated",
                    Description =
                        $"{currentApp.Name} upgraded from " +
                        $"{previousApp.Version} to " +
                        $"{currentApp.Version}",
                    CreatedUtc = DateTime.UtcNow
                });
        }
    }
}