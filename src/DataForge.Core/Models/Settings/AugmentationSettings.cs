namespace DataForge.Core.Models.Settings;

public class AugmentationSettings
{
    public List<int> RotationAngles { get; set; } = new();
    public bool FlipHorizontal { get; set; }
    public bool FlipVertical { get; set; }
    public List<PhotometricPreset> PhotometricPresets { get; set; } = new();
}