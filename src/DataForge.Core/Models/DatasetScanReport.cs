namespace DataForge.Core.Models;

public class DatasetScanReport
{
    public int TotalXmlFiles { get; set; }
    public int TotalImagesFound { get; set; }


    public List<string> MissingImages = new();
    public List<string> MissingAnnotations = new();
    public List<string> UnmappedClasses { get; set; } = new();
    public HashSet<string> DetectedClasses { get; set; } = new();

    public bool HasErrors() {
        return MissingImages.Any() || MissingAnnotations.Any() || UnmappedClasses.Any();
    }
}