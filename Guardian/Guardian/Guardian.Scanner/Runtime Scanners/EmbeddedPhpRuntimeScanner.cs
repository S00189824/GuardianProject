using Guardian.Common.Configuration;
using Guardian.Common.Constants;
using Guardian.Common.Interfaces;
using Guardian.Common.Models;
using Guardian.Scanner.Helpers;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using static System.Diagnostics.FileVersionInfo;

namespace Guardian.Scanner.RuntimeScanners;

public class EmbeddedPhpRuntimeScanner : IRuntimeScanner
{
    private readonly ILogger<EmbeddedPhpRuntimeScanner> _logger;
    private readonly IProcessRunner _processRunner;

    public EmbeddedPhpRuntimeScanner(
        ILogger<EmbeddedPhpRuntimeScanner> logger,
        IProcessRunner processRunner)
    {
        _logger = logger;
        _processRunner = processRunner;
    }

    public async Task<List<RuntimeInventory>> ScanAsync()
    {
        var runtimes =
            new List<RuntimeInventory>();

        foreach (var root in GuardianSettings.RuntimeScanLocations)
        {
            if (!Directory.Exists(root))
                continue;

            _logger.LogInformation(
                "Scanning {Path} for embedded PHP runtimes",
                root);

            foreach (var indicator in RuntimeIndicators.PhpIndicators)
            {
                await ScanIndicator(
                    root,
                    indicator,
                    runtimes);
            }
        }

        return runtimes
            .GroupBy(r =>
                $"{r.RunTimeType}|{r.Version}|{r.path}")
            .Select(g => g.First())
            .ToList();
    }

    private async Task ScanIndicator(
    string root,
    string indicator,
    List<RuntimeInventory> runtimes)
    {
        try
        {
            var files =
                Directory.EnumerateFiles(
                    root,
                    indicator,
                    SearchOption.AllDirectories);

            foreach (var file in files)
            {
                try
                {
                    if (file.EndsWith(
                        ".exe",
                        StringComparison.OrdinalIgnoreCase))
                    {
                        await ProcessPhpExecutable(
                            file,
                            runtimes);
                    }
                    else
                    {
                        ProcessPhpDll(
                            file,
                            runtimes);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogDebug(
                        ex,
                        "Failed processing {File}",
                        file);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogDebug(
                ex,
                "Failed scanning indicator {Indicator}",
                indicator);
        }
    }

    private async Task ProcessPhpExecutable(
    string phpExe,
    List<RuntimeInventory> runtimes)
    {
        var result =
            await _processRunner.ExecuteAsync(
                phpExe,
                "-v");

        if (!result.Success)
            return;

        runtimes.Add(
            new RuntimeInventory
            {
                RunTimeType = "PHP",

                Name = "Embedded PHP",

                Version =
                    RuntimeVersionParser
                        .ParsePhpVersion(
                            result.StandardOutput),

                path = phpExe,

                ScanDate = DateTime.UtcNow
            });
    }

    private void ProcessPhpDll(
    string dllPath,
    List<RuntimeInventory> runtimes)
    {
        try
        {
            var versionInfo =
                FileVersionInfo.GetVersionInfo(
                    dllPath);

            runtimes.Add(
                new RuntimeInventory
                {
                    RunTimeType = "PHP",

                    Name = Path.GetFileName(
                        dllPath),

                    Version =
                        versionInfo.FileVersion ??
                        "Unknown",

                    path = dllPath,

                    ScanDate = DateTime.UtcNow
                });
        }
        catch
        {
            // Ignore malformed DLLs
        }
    }
}