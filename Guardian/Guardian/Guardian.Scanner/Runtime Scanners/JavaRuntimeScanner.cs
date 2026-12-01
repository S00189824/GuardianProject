using Guardian.Common.Interfaces;
using Guardian.Common.Models;
using Guardian.Scanner.Helpers;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Guardian.Scanner.RuntimeScanners;

public class JavaRuntimeScanner : IRuntimeScanner
{
    private readonly ILogger<JavaRuntimeScanner> _logger;

    private readonly IProcessRunner _processRunner;
    private readonly ISafeFileEnumerator _safeFileEnumerator;

    public JavaRuntimeScanner(
    ILogger<JavaRuntimeScanner> logger,
    IProcessRunner processRunner,
    ISafeFileEnumerator safeFileEnumerator)
    {
        _logger = logger;
        _processRunner = processRunner;
        _safeFileEnumerator = safeFileEnumerator;
    }

    public async Task<List<RuntimeInventory>> ScanAsync()
    {
        var runtimes =
            new List<RuntimeInventory>();

        runtimes.AddRange(
            await ScanJavaHome());

        runtimes.AddRange(
            await ScanJavaDirectories());

        runtimes.AddRange(
            await ScanPath());

        return runtimes
            .GroupBy(r => $"{r.Name}|{r.Version}|{r.path}")
            .Select(g => g.First())
            .ToList();
    }

    private async Task<List<RuntimeInventory>>
        ScanJavaHome()
    {
        var runtimes =
            new List<RuntimeInventory>();

        var javaHome =
            Environment.GetEnvironmentVariable(
                "JAVA_HOME");

        if (string.IsNullOrWhiteSpace(javaHome))
            return runtimes;

        var javaExe =
            Path.Combine(
                javaHome,
                "bin",
                "java.exe");

        if (!File.Exists(javaExe))
            return runtimes;

        var runtime =
            await CreateRuntimeInventory(
                javaExe,
                javaHome);

        if (runtime != null)
            runtimes.Add(runtime);

        return runtimes;
    }

    private async Task<List<RuntimeInventory>>
        ScanJavaDirectories()
    {
        var runtimes =
            new List<RuntimeInventory>();

        string[] searchPaths =
        {
            @"C:\Program Files\Java",
            @"C:\Program Files (x86)\Java"
        };

        foreach (var root in searchPaths)
        {
            if (!Directory.Exists(root))
                continue;

            foreach (var folder in _safeFileEnumerator.EnumerateDirectories(root))
            {
                var javaExe =
                    Path.Combine(
                        folder,
                        "bin",
                        "java.exe");

                if (!File.Exists(javaExe))
                    continue;

                var runtime =
                    await CreateRuntimeInventory(
                        javaExe,
                        folder);

                if (runtime != null)
                    runtimes.Add(runtime);
            }
        }

        return runtimes;
    }

    private async Task<List<RuntimeInventory>>
    ScanPath()
    {
        var runtimes =
            new List<RuntimeInventory>();

        var result =
            await _processRunner.ExecuteAsync(
                "java",
                "-version");

        if (!result.Success)
            return runtimes;

        runtimes.Add(
    new RuntimeInventory
    {
        RunTimeType = "Java",
        Name = "Java Runtime",
        Version =
            RuntimeVersionParser
                .ParseJavaVersion(
                    result.StandardError),
        path = "PATH",
        ScanDate = DateTime.UtcNow
    });


        return runtimes;
    }


    private async Task<RuntimeInventory?>
        CreateRuntimeInventory(
            string javaExe,
            string installPath)
    {
        var result =
    await _processRunner.ExecuteAsync(
        javaExe,
        "-version");

        if (!result.Success)
            return null;

        return new RuntimeInventory
        {
            RunTimeType = "Java",

            Name = Path.GetFileName(
        installPath),

            Version =
        RuntimeVersionParser
            .ParseJavaVersion(
                result.StandardError),

            path = installPath,

            ScanDate = DateTime.UtcNow
        };
    }

    private static string ExtractVersion(string output)
    {
        var line =
            output.Split(
                Environment.NewLine,
                StringSplitOptions.RemoveEmptyEntries)
            .FirstOrDefault();

        if (string.IsNullOrWhiteSpace(line))
            return "Unknown";

        var parts = line.Split(' ');

        return parts.Length > 1
            ? parts[1].Replace("\"", "")
            : line;
    }
}