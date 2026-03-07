namespace DataForge.Core.Models.Report;

public class DatasetScanReport
{
    public string RootPath { get; set; } = string.Empty;
    public List<string> DirectoriesWithXml { get; set; } = new();
    public List<FileIssue> XmlStructureIssues { get; set; } = new();
    public List<string> MissingImages { get; set; } = new();
    public HashSet<string> DetectedClasses { get; set; } = new();
    public int TotalImagesFound { get; set; }

    public bool HasErrors() => XmlStructureIssues.Any() || MissingImages.Any();
}