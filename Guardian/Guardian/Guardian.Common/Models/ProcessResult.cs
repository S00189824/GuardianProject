namespace Guardian.Common.Models;

public class ProcessResult
{
    public bool Success { get; set; }

    public int ExitCode { get; set; }

    public string StandardOutput { get; set; } = string.Empty;

    public string StandardError { get; set; } = string.Empty;
}