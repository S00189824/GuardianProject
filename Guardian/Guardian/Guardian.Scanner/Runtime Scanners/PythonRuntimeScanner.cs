using Guardian.Common.Interfaces;
using Guardian.Common.Models;
using Guardian.Scanner.Helpers;
using Microsoft.Extensions.Logging;

namespace Guardian.Scanner.RuntimeScanners;

public class PythonRuntimeScanner : IRuntimeScanner
{
    private readonly ILogger<PythonRuntimeScanner> _logger;
    private readonly IProcessRunner _processRunner;
    private readonly ISafeFileEnumerator _safeFileEnumerator;

    public PythonRuntimeScanner(
        ILogger<PythonRuntimeScanner> logger,
        IProcessRunner processRunner,
        ISafeFileEnumerator safeFileEnumerator)
    {
        _logger = logger;
        _processRunner = processRunner;
        _safeFileEnumerator = safeFileEnumerator;
    }

    public async Task<List<RuntimeInventory>> ScanAsync()
    {
        var runtimes = new List<RuntimeInventory>();

        runtimes.AddRange(
            await ScanPyLauncher());

        runtimes.AddRange(
            await ScanPythonCommand());

        runtimes.AddRange(
            await ScanInstallLocations());

        return runtimes
            .GroupBy(r =>
                $"{r.Name}|{r.Version}|{r.path}")
            .Select(g => g.First())
            .ToList();
    }

    private async Task<List<RuntimeInventory>>
        ScanPyLauncher()
    {
        var runtimes =
            new List<RuntimeInventory>();

        var result =
            await _processRunner.ExecuteAsync(
                "py",
                "--version");

        if (!result.Success)
            return runtimes;

        runtimes.Add(
            new RuntimeInventory
            {
                RunTimeType = "Python",
                Name = "Python Launcher",

                Version =
                    RuntimeVersionParser
                        .ParsePythonVersion(
                            result.StandardOutput),

                path = "PATH",

                ScanDate = DateTime.UtcNow
            });

        return runtimes;
    }

    private async Task<List<RuntimeInventory>>
        ScanPythonCommand()
    {
        var runtimes =
            new List<RuntimeInventory>();

        var result =
            await _processRunner.ExecuteAsync(
                "python",
                "--version");

        if (!result.Success)
            return runtimes;

        runtimes.Add(
            new RuntimeInventory
            {
                RunTimeType = "Python",
                Name = "Python",

                Version =
                    RuntimeVersionParser
                        .ParsePythonVersion(
                            result.StandardOutput),

                path = "PATH",

                ScanDate = DateTime.UtcNow
            });

        return runtimes;
    }

    private async Task<List<RuntimeInventory>>
        ScanInstallLocations()
    {
        var runtimes =
            new List<RuntimeInventory>();

        string[] roots =
        {
            @"C:\Program Files",
            @"C:\Program Files (x86)"
        };

        var localAppData =
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData);

        roots = roots
            .Append(
                Path.Combine(
                    localAppData,
                    "Programs"))
            .ToArray();

        foreach (var root in roots)
        {
            foreach (var folder in
                _safeFileEnumerator
                    .EnumerateDirectories(root))
            {
                if (!folder.Contains(
                        "Python",
                        StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var pythonExe =
                    Path.Combine(
                        folder,
                        "python.exe");

                if (!File.Exists(pythonExe))
                    continue;

                var runtime =
                    await CreateRuntimeInventory(
                        pythonExe,
                        folder);

                if (runtime != null)
                    runtimes.Add(runtime);
            }
        }

        return runtimes;
    }

    private async Task<RuntimeInventory?>
        CreateRuntimeInventory(
            string pythonExe,
            string installPath)
    {
        try
        {
            var result =
                await _processRunner.ExecuteAsync(
                    pythonExe,
                    "--version");

            if (!result.Success)
                return null;

            return new RuntimeInventory
            {
                RunTimeType = "Python",

                Name =
                    Path.GetFileName(
                        installPath),

                Version =
                    RuntimeVersionParser
                        .ParsePythonVersion(
                            result.StandardOutput),

                path = installPath,

                ScanDate = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Unable to inspect Python installation {Path}",
                installPath);

            return null;
        }
    }
}