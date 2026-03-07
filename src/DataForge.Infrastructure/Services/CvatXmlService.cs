using DataForge.Core.Models.AnnotationModels;
using DataForge.Core.Models.Report;
using System.Xml.Linq;

namespace DataForge.Infrastructure.Services;

public class CvatXmlService
{
    public (CvatFullData? Data, FileIssue? Issue) ParseFull(string xmlPath)
    {
        try
        {
            if (!File.Exists(xmlPath)) return (null, new FileIssue(xmlPath, "Arquivo annotations.xml não encontrado."));

            var doc = XDocument.Load(xmlPath);
            var data = new CvatFullData();

            data.Labels = doc.Descendants("label")
                .Select(x => x.Element("name")?.Value ?? "")
                .Where(n => !string.IsNullOrEmpty(n)).ToList();

            foreach (var imgElement in doc.Descendants("image"))
            {
                var imgData = new CvatImageData
                {
                    Name = imgElement.Attribute("name")?.Value ?? "",
                    Width = int.Parse(imgElement.Attribute("width")?.Value ?? "0"),
                    Height = int.Parse(imgElement.Attribute("height")?.Value ?? "0")
                };

                foreach (var poly in imgElement.Elements("polygon"))
                {
                    imgData.Polygons.Add(new CvatPolygon
                    {
                        Label = poly.Attribute("label")?.Value ?? "",
                        Points = ParsePoints(poly.Attribute("points")?.Value ?? "")
                    });
                }
                data.Images.Add(imgData);
            }
            return (data, null);
        }
        catch (Exception ex) { return (null, new FileIssue(xmlPath, $"Erro no XML: {ex.Message}")); }
    }

    private List<PointD> ParsePoints(string pts)
    {
        return pts.Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Split(','))
            .Select(c => new PointD(
                double.Parse(c[0], System.Globalization.CultureInfo.InvariantCulture),
                double.Parse(c[1], System.Globalization.CultureInfo.InvariantCulture)))
            .ToList();
    }
}