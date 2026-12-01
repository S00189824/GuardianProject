using Guardian.Common.Interfaces;
using Guardian.Common.Models;
using System.Diagnostics;

namespace Guardian.Scanner.Services;

public class ProcessRunner : IProcessRunner
{
    public async Task<ProcessResult> ExecuteAsync(
        string fileName,
        string arguments = "")
    {
        try
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,

                RedirectStandardOutput = true,
                RedirectStandardError = true,

                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var process =
                Process.Start(startInfo);

            if (process == null)
            {
                return new ProcessResult
                {
                    Success = false
                };
            }

            string stdout =
                await process.StandardOutput
                    .ReadToEndAsync();

            string stderr =
                await process.StandardError
                    .ReadToEndAsync();

            await process.WaitForExitAsync();

            return new ProcessResult
            {
                Success = process.ExitCode == 0,
                ExitCode = process.ExitCode,
                StandardOutput = stdout,
                StandardError = stderr
            };
        }
        catch
        {
            return new ProcessResult
            {
                Success = false
            };
        }
    }
}