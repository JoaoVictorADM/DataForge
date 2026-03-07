using DataForge.Core.Models.Report;
using System.Xml.Linq;

namespace DataForge.Application;

public class DatasetScanner
{
    private readonly string[] _imgExts = { ".jpg", ".jpeg", ".png", ".bmp" };

    public DatasetScanReport Execute(string rootPath)
    {
        var report = new DatasetScanReport { RootPath = rootPath };
        var dirs = Directory.GetDirectories(rootPath, "*", SearchOption.AllDirectories).ToList();
        dirs.Add(rootPath); // Inclui a raiz

        foreach (var dir in dirs)
        {
            var xmlPath = Path.Combine(dir, "annotations.xml");
            var physicalImages = Directory.EnumerateFiles(dir, "*.*")
                .Where(f => _imgExts.Contains(Path.GetExtension(f).ToLower()))
                .Select(Path.GetFileName).ToHashSet();

            if (!File.Exists(xmlPath)) continue;

            try
            {
                var doc = XDocument.Load(xmlPath);
                report.DirectoriesWithXml.Add(dir);

                var labels = doc.Descendants("label").Select(l => l.Element("name")?.Value).Where(n => n != null);
                foreach (var l in labels) report.DetectedClasses.Add(l!);

                var xmlImageNames = doc.Descendants("image").Select(i => i.Attribute("name")?.Value).Where(n => n != null);
                foreach (var name in xmlImageNames)
                {
                    if (physicalImages.Contains(name!)) report.TotalImagesFound++;
                    else report.MissingImages.Add(Path.Combine(dir, name!));
                }
            }
            catch (Exception ex) { report.XmlStructureIssues.Add(new FileIssue(xmlPath, ex.Message)); }
        }
        return report;
    }
}