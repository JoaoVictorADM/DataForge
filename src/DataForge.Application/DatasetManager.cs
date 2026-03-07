using DataForge.Core.Models;
using DataForge.Core.Models.Report;
using DataForge.Core.Models.Settings;
using DataForge.Infrastructure.Services;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace DataForge.Application;

public class DatasetManager
{
    private readonly CvatXmlService _xmlService = new();
    private readonly ImageProcessor _processor = new();
    private readonly VisualizationService _visualizer = new();
    private readonly Dictionary<string, int> _classMap = new();
    private int _nextClassId = 1;
        
    public async Task StartGenerationAsync(DatasetScanReport report, GenerationSettings settings, string outputRoot, IProgress<string> progress)
    {
        // Garante estrutura de pastas conforme configuração
        string imgOut = settings.StandardSave ? Path.Combine(outputRoot, "images") : outputRoot;
        string maskOut = settings.StandardSave ? Path.Combine(outputRoot, "masks") : outputRoot;
        Directory.CreateDirectory(imgOut);
        Directory.CreateDirectory(maskOut);

        foreach (var dir in report.DirectoriesWithXml)
        {
            var (xmlData, issue) = _xmlService.ParseFull(Path.Combine(dir, "annotations.xml"));
            if (xmlData == null) continue;

            // Mapeia classes dinamicamente conforme são encontradas
            foreach (var label in xmlData.Labels.Where(l => !_classMap.ContainsKey(l)))
                _classMap[label] = _nextClassId++;

            foreach (var imgData in xmlData.Images)
            {
                string srcPath = Path.Combine(dir, imgData.Name);
                if (!File.Exists(srcPath)) continue;

                progress.Report($"Processando: {imgData.Name}");

                using var image = Image.Load<Rgb24>(srcPath);

                // 1. Salvar Imagem (com ou sem Resize)
                string finalImgPath = Path.Combine(imgOut, imgData.Name);
                _processor.ProcessAndSaveImage(image.Clone(), finalImgPath, settings);

                // 2. Gerar Máscara
                string finalMaskPath = Path.Combine(maskOut, Path.ChangeExtension(imgData.Name, ".png"));
                int targetW = settings.Resize ? settings.ResizeWidth : image.Width;
                int targetH = settings.Resize ? settings.ResizeHeight : image.Height;

                _processor.GenerateAndSaveMask(imgData, finalMaskPath, targetW, targetH, _classMap);

                string debugFolder = Path.Combine(outputRoot, "debug_validation");
                _visualizer.SaveDebugFiles(finalImgPath, finalMaskPath, debugFolder);
            }
        }
        progress.Report("Processamento finalizado.");
    }
}