namespace DataForge.Core.Models.AnnotationModels;

public class CvatFullData
{
    public List<string> Labels { get; set; } = new();
    public List<CvatImageData> Images { get; set; } = new();
}