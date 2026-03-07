using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace DataForge.Infrastructure.Services;

public class MaskInspector
{
    public void Inspect(string maskPath)
    {
        if (!File.Exists(maskPath))
        {
            Console.WriteLine($"[ERRO]: Arquivo não encontrado: {maskPath}");
            return;
        }

        using var mask = Image.Load<L8>(maskPath);
        var foundClasses = new HashSet<int>();

        // Percorre cada pixel da imagem
        for (int y = 0; y < mask.Height; y++)
        {
            for (int x = 0; x < mask.Width; x++)
            {
                int pixelValue = mask[x, y].PackedValue;
                //Console.WriteLine(pixelValue);
                if (pixelValue > 0)
                {
                    foundClasses.Add(pixelValue);
                }
            }
        }

        Console.WriteLine($"--- Inspeção de Máscara: {Path.GetFileName(maskPath)} ---");
        if (foundClasses.Count == 0)
        {
            Console.WriteLine("RESULTADO: A máscara está TOTALMENTE PRETA (apenas valor 0).");
        }
        else
        {
            Console.WriteLine($"RESULTADO: Foram encontrados pixels das classes: {string.Join(", ", foundClasses.OrderBy(c => c))}");
        }
        Console.WriteLine("---------------------------------------------------------");
    }
}