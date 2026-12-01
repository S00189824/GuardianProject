namespace Guardian.Common.Models;

public class Finding
{
    public long Id { get; set; }

    public long ScanSessionId { get; set; }

    public string Severity { get; set; } = string.Empty;

    public string FindingType { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime CreatedUtc { get; set; }
    public string Fingerprint => $"{FindingType}|{Description}";
}