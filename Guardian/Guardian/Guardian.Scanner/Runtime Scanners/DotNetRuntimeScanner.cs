using Guardian.Common.Interfaces;
using Guardian.Common.Models;
using Microsoft.Extensions.Logging;

namespace Guardian.Scanner.RuntimeScanners;

public class DotNetRuntimeScanner : IRuntimeScanner
{
    private readonly ILogger<DotNetRuntimeScanner> _logger;
    private readonly IProcessRunner _processRunner;

    public DotNetRuntimeScanner(
        ILogger<DotNetRuntimeScanner> logger,
        IProcessRunner processRunner)
    {
        _logger = logger;
        _processRunner = processRunner;
    }

    public async Task<List<RuntimeInventory>> ScanAsync()
    {
        var runtimes =
            new List<RuntimeInventory>();

        try
        {
            var result =
                await _processRunner.ExecuteAsync(
                    "dotnet",
                    "--list-runtimes");

            if (result == null ||
                !result.Success)
            {
                return runtimes;
            }

            var lines =
                result.StandardOutput.Split(
                    Environment.NewLine,
                    StringSplitOptions.RemoveEmptyEntries);

            foreach (var line in lines)
            {
                var parts =
                    line.Split(
                        ' ',
                        StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length < 2)
                    continue;

                runtimes.Add(
                    new RuntimeInventory
                    {
                        RunTimeType = ".NET",

                        Name = parts[0],

                        Version = parts[1],

                        path = line,

                        ScanDate = DateTime.UtcNow
                    });
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Failed to scan .NET runtimes");
        }

        return runtimes
            .GroupBy(r =>
                $"{r.Name}|{r.Version}|{r.path}")
            .Select(g => g.First())
            .ToList();
    }
}