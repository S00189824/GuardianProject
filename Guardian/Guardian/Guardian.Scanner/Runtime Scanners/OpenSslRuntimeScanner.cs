using Guardian.Common.Interfaces;
using Guardian.Common.Models;
using Guardian.Scanner.Helpers;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Guardian.Scanner.RuntimeScanners;

public class OpenSslRuntimeScanner : IRuntimeScanner
{
    private readonly ILogger<OpenSslRuntimeScanner> _logger;
    private readonly IProcessRunner _processRunner;
    private readonly ISafeFileEnumerator _safeFileEnumerator;

    public OpenSslRuntimeScanner(
        ILogger<OpenSslRuntimeScanner> logger,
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
            await ScanPath());

        runtimes.AddRange(
            ScanEmbeddedLibraries());

        return runtimes
            .GroupBy(r =>
                $"{r.Name}|{r.Version}|{r.path}")
            .Select(g => g.First())
            .ToList();
    }

    private async Task<List<RuntimeInventory>>
        ScanPath()
    {
        var runtimes =
            new List<RuntimeInventory>();

        var result =
    await _processRunner.ExecuteAsync(
        "openssl",
        "version");

        if (result == null || !result.Success)
            return runtimes;

        runtimes.Add(
            new RuntimeInventory
            {
                RunTimeType = "OpenSSL",
                Name = "OpenSSL",

                Version =
                    RuntimeVersionParser
                        .ParseOpenSslVersion(
                            result.StandardOutput),

                path = "PATH",

                ScanDate = DateTime.UtcNow
            });

        return runtimes;
    }

    private List<RuntimeInventory>
        ScanEmbeddedLibraries()
    {
        var runtimes =
            new List<RuntimeInventory>();

        string[] roots =
        {
            @"C:\Program Files",
            @"C:\Program Files (x86)"
        };

        foreach (var root in roots)
        {
            ScanDirectory(
                root,
                runtimes);
        }

        return runtimes;
    }

    private void ScanDirectory(
        string directory,
        List<RuntimeInventory> runtimes)
    {
        foreach (var folder in
            _safeFileEnumerator
                .EnumerateDirectories(directory))
        {
            try
            {
                foreach (var file in
                    _safeFileEnumerator
                        .EnumerateFiles(
                            folder,
                            "libssl*.dll"))
                {
                    runtimes.Add(
                        CreateEmbeddedRuntime(
                            file));
                }

                foreach (var file in
                    _safeFileEnumerator
                        .EnumerateFiles(
                            folder,
                            "libcrypto*.dll"))
                {
                    runtimes.Add(
                        CreateEmbeddedRuntime(
                            file));
                }

                ScanDirectory(
                    folder,
                    runtimes);
            }
            catch
            {
                continue;
            }
        }
    }

    private RuntimeInventory
        CreateEmbeddedRuntime(
            string filePath)
    {
        return new RuntimeInventory
        {
            RunTimeType = "OpenSSL",

            Name =
        Path.GetFileName(
            filePath),

            Version =
        FileVersionInfo
            .GetVersionInfo(filePath)
            .ProductVersion
        ??
        FileVersionInfo
            .GetVersionInfo(filePath)
            .FileVersion
        ??
        "Unknown",

            path = filePath,

            ScanDate = DateTime.UtcNow
        };

    }
}
