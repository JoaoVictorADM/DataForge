namespace DataForge.Core.Models.AnnotationModels;

public class CvatPolygon
{
    public string Label { get; set; } = string.Empty;
    public List<PointD> Points { get; set; } = new();
}
