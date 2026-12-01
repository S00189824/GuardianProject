using Guardian.Common.Interfaces;
using Guardian.Common.Models;

namespace Guardian.Scanner.Discovery;

public class DependencyDiscoveryService
    : IDependencyDiscoveryService
{
    public List<EmbeddedDependency> Discover(
        IEnumerable<RuntimeInventory> runtimes)
    {
        var dependencies =
            new List<EmbeddedDependency>();

        foreach (var runtime in runtimes)
        {
            if (string.IsNullOrWhiteSpace(
                runtime.path))
            {
                continue;
            }

            if (!Path.IsPathRooted(
                runtime.path))
            {
                continue;
            }

            dependencies.Add(
                new EmbeddedDependency
                {
                    ParentApplication =
                        GetParentApplication(
                            runtime.path),

                    DependencyType =
                        runtime.RunTimeType,

                    Name =
                        runtime.Name,

                    Version =
                        runtime.Version,

                    Path =
                        runtime.path,

                    ScanDate =
                        runtime.ScanDate
                });
        }

        return dependencies;
    }

    private static string GetParentApplication(
        string runtimePath)
    {
        try
        {
            var directory =
                Path.GetDirectoryName(
                    runtimePath);

            if (string.IsNullOrWhiteSpace(
                directory))
            {
                return "Unknown";
            }

            var parent =
                Directory
                    .GetParent(directory);

            return parent?.Name
                ?? Path.GetFileName(directory)
                ?? "Unknown";
        }
        catch
        {
            return "Unknown";
        }
    }
}