namespace Guardian.Common.Models;

public class EmbeddedDependency
{
    public string ParentApplication { get; set; } = string.Empty;

    public string DependencyType { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Version { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public DateTime ScanDate { get; set; }
}