using DataForge.Core.Models.AnnotationModels;
using DataForge.Core.Models.Settings;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;

namespace DataForge.Infrastructure.Services;

public class ImageProcessor
{
    public void ProcessAndSaveImage(Image<Rgb24> img, string path, GenerationSettings settings)
    {
        if (settings.Resize)
            img.Mutate(x => x.Resize(settings.ResizeWidth, settings.ResizeHeight));
        img.Save(path);
    }

    public void GenerateAndSaveMask(CvatImageData data, string path, int targetW, int targetH, Dictionary<string, int> classMap)
    {
        using var mask = new Image<L8>(targetW, targetH);
        float scaleX = (float)targetW / data.Width;
        float scaleY = (float)targetH / data.Height;

        mask.Mutate(ctx => {
            foreach (var poly in data.Polygons)
            {
                if (!classMap.TryGetValue(poly.Label, out int classId)) continue;

                var colorVal = (byte)classId;
                var points = poly.Points.Select(p => new PointF((float)p.X * scaleX, (float)p.Y * scaleY)).ToArray();

                if (points.Length >= 3)
                    ctx.Fill(Color.FromRgb(colorVal, colorVal, colorVal), new SixLabors.ImageSharp.Drawing.Polygon(points));
            }
        });
        mask.SaveAsPng(path);
    }
}
