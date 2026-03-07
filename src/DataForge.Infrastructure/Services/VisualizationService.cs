using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using DataForge.Core.Models;

namespace DataForge.Infrastructure.Services;

public class VisualizationService
{
    // Paleta de cores vibrantes
    private readonly Color[] _palette = {
        Color.Red, Color.Lime, Color.Blue, Color.Yellow,
        Color.Cyan, Color.Magenta, Color.Orange, Color.Purple
    };

    public void SaveDebugFiles(string originalImagePath, string maskPath, string outputFolder)
    {
        using var img = Image.Load<Rgb24>(originalImagePath);
        using var mask = Image.Load<L8>(maskPath);

        using var coloredMask = new Image<Rgb24>(mask.Width, mask.Height);
        using var overlay = img.Clone();

        for (int y = 0; y < mask.Height; y++)
        {
            for (int x = 0; x < mask.Width; x++)
            {
                int classId = mask[x, y].PackedValue;
                if (classId > 0)
                {
                    // Obtemos a cor da paleta
                    Color color = _palette[(classId - 1) % _palette.Length];

                    // Convertemos a Color para Rgb24 para aceder aos bytes R, G, B
                    Rgb24 pixelColor = color.ToPixel<Rgb24>();

                    coloredMask[x, y] = pixelColor;

                    // Aplica transparência no overlay
                    Rgb24 originalPixel = overlay[x, y];
                    overlay[x, y] = new Rgb24(
                        (byte)((originalPixel.R + pixelColor.R) / 2),
                        (byte)((originalPixel.G + pixelColor.G) / 2),
                        (byte)((originalPixel.B + pixelColor.B) / 2)
                    );
                }
            }
        }

        string fileName = Path.GetFileNameWithoutExtension(originalImagePath);
        Directory.CreateDirectory(outputFolder); // Garante que a pasta existe

        coloredMask.SaveAsPng(Path.Combine(outputFolder, $"{fileName}_color.png"));
        overlay.SaveAsPng(Path.Combine(outputFolder, $"{fileName}_overlay.png"));
    }
}