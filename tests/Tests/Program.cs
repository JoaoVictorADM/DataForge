using DataForge.Application;
using DataForge.Core.Models;
using DataForge.Core.Models.Settings;
using DataForge.Infrastructure.Services;
using System;

// 1. Configurações de teste
string caminhoEntrada = "C:\\Users\\joaov\\Desktop\\workspace\\Pasta Raiz - Teste DataForge";
string caminhoSaida = "C:\\Users\\joaov\\Desktop\\workspace\\Saida teste DataForge";

// 2. Definir as configurações de geração
var settings = new GenerationSettings
{
    Resize = true,
    ResizeWidth = 640,
    ResizeHeight = 640,
    StandardSave = true, // Cria as pastas /images e /masks automaticamente
    Augmentation = new AugmentationSettings
    {
        // Podemos deixar vazio para o teste inicial de estrutura
    }
};

// 3. Instanciar os serviços
var scanner = new DatasetScanner();
var manager = new DatasetManager();

Console.WriteLine("=== Iniciando Scan do Dataset ===");

// 4. Executar o Escaneamento
var report = scanner.Execute(caminhoEntrada);

if (report.HasErrors())
{
    Console.WriteLine("Erros encontrados no Scan:");
    foreach (var issue in report.XmlStructureIssues)
        Console.WriteLine($"- Erro no XML {issue.FilePath}: {string.Join(", ", issue.Messages)}");

    foreach (var missing in report.MissingImages)
        Console.WriteLine($"- Imagem faltando no disco: {missing}");

    // Você decide se para ou continua se houver erros
}

Console.WriteLine($"Dataset escaneado. Imagens encontradas: {report.TotalImagesFound}");
Console.WriteLine($"Classes detectadas: {string.Join(", ", report.DetectedClasses)}");

// 5. Executar o Processamento (Geração)
Console.WriteLine("\n=== Iniciando Processamento ===");

// Criamos um Progress para observar o que está acontecendo
var progress = new Progress<string>(msg => Console.WriteLine($"[LOG]: {msg}"));

try
{
    await manager.StartGenerationAsync(report, settings, caminhoSaida, progress);

    var inspector = new MaskInspector();

    // Pegue o caminho de uma máscara que você sabe que deveria ter algo
    string caminhoExemplo = Path.Combine(caminhoSaida, "masks", "1.png");

    inspector.Inspect(caminhoExemplo);
    Console.WriteLine("\n=== Sucesso: Dataset gerado com sucesso! ===");
}
catch (Exception ex)
{
    Console.Error.WriteLine($"\nErro crítico durante a geração: {ex.Message}");
}