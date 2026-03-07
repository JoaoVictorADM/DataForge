namespace DataForge.Core.Models.AnnotationModels;

public class CvatImageData
{
    public string Name { get; set; } = string.Empty;
    public int Width { get; set; }
    public int Height { get; set; }
    public List<CvatPolygon> Polygons { get; set; } = new();
}