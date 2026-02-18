namespace DataForge.Core.Models;

public class AugmentationSettings
{
    // Geométricos
    public List<int> RotationAngles { get; set; } = new();
    public bool FlipHorizontal { get; set; }
    public bool FlipVertical { get; set; }

        // Pensar em futuras propriedadas adicionais

    // Vetor de presets fotométricos 
    public List<PhotometricPreset> PhotometricPresets { get; set; } = new();
}
