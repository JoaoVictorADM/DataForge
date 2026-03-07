namespace DataForge.Core.Models.Settings;

public class GenerationSettings
{
    public bool Resize { get; set; }
    public int ResizeWidth { get; set; }
    public int ResizeHeight { get; set; }
    public bool StandardSave { get; set; }
    public AugmentationSettings Augmentation { get; set; } = new();
}
