using Guardian.Common.Interfaces;
using Guardian.Common.Models;
using Guardian.Scanner.Helpers;
using Microsoft.Extensions.Logging;

namespace Guardian.Scanner.RuntimeScanners;

public class PhpRuntimeScanner : IRuntimeScanner
{
    private readonly ILogger<PhpRuntimeScanner> _logger;
    private readonly IProcessRunner _processRunner;

    public PhpRuntimeScanner(
        ILogger<PhpRuntimeScanner> logger,
        IProcessRunner processRunner)
    {
        _logger = logger;
        _processRunner = processRunner;
    }

    public async Task<List<RuntimeInventory>> ScanAsync()
    {
        var runtimes =
            new List<RuntimeInventory>();

        runtimes.AddRange(
            await ScanPhpFromPath());

        runtimes.AddRange(
            await ScanCommonLocations());

        return runtimes
            .GroupBy(
                r => $"{r.Name}|{r.Version}|{r.path}")
            .Select(
                g => g.First())
            .ToList();
    }

    private async Task<List<RuntimeInventory>>
        ScanPhpFromPath()
    {
        var runtimes =
            new List<RuntimeInventory>();

        try
        {
            var result =
                await _processRunner.ExecuteAsync(
                    "php",
                    "-v");

            if (!result.Success)
                return runtimes;

            runtimes.Add(
                new RuntimeInventory
                {
                    RunTimeType = "PHP",
                    Name = "PHP CLI",
                    Version =
                        RuntimeVersionParser
                            .ParsePhpVersion(
                                result.StandardOutput),
                    path = "PATH",
                    ScanDate = DateTime.UtcNow
                });
        }
        catch (Exception ex)
        {
            _logger.LogDebug(
                ex,
                "PHP not found on PATH");
        }

        return runtimes;
    }

    private async Task<List<RuntimeInventory>>
        ScanCommonLocations()
    {
        var runtimes =
            new List<RuntimeInventory>();

        string[] locations =
        {
            @"C:\PHP",
            @"C:\xampp\php",
            @"C:\laragon\bin\php"
        };

        foreach (var location in locations)
        {
            if (!Directory.Exists(location))
                continue;

            var phpExe =
                Path.Combine(
                    location,
                    "php.exe");

            if (!File.Exists(phpExe))
                continue;

            var result =
                await _processRunner.ExecuteAsync(
                    phpExe,
                    "-v");

            if (!result.Success)
                continue;

            runtimes.Add(
                new RuntimeInventory
                {
                    RunTimeType = "PHP",
                    Name = Path.GetFileName(location),
                    Version =
                        RuntimeVersionParser
                            .ParsePhpVersion(
                                result.StandardOutput),
                    path = location,
                    ScanDate = DateTime.UtcNow
                });
        }

        return runtimes;
    }
}