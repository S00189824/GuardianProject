namespace Guardian.UI.Models;

public class DashboardSummary
{
    public int Applications { get; set; }

    public int Runtimes { get; set; }

    public int Dependencies { get; set; }

    public int Findings { get; set; }

    public int CriticalVulnerabilities { get; set; }
}