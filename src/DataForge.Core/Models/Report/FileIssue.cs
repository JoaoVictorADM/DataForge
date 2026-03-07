namespace DataForge.Core.Models.Report;

public class FileIssue
{
    public string FilePath { get; set; }
    public List<string> Messages { get; set; } = new();
    public FileIssue(string path, string? msg = null)
    {
        FilePath = path;
        if (msg != null) Messages.Add(msg);
    }
}