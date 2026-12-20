using System.IO;

namespace JARVIS;

public static class ClassifierService
{
    private static readonly HashSet<string> MediaExt = new(StringComparer.OrdinalIgnoreCase) { ".png", ".jpg", ".jpeg", ".gif", ".webp", ".svg", ".mp4", ".mov", ".avi", ".mp3", ".wav" };
    private static readonly HashSet<string> DocExt = new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".docx", ".doc", ".xlsx", ".xls", ".pptx", ".ppt", ".txt", ".md", ".csv" };
    private static readonly HashSet<string> CodeExt = new(StringComparer.OrdinalIgnoreCase) { ".cs", ".py", ".js", ".ts", ".json", ".html", ".css", ".xaml", ".sql", ".yml", ".yaml", ".xml", ".ps1" };
    private static readonly HashSet<string> ArchiveExt = new(StringComparer.OrdinalIgnoreCase) { ".zip", ".rar", ".7z", ".tar", ".gz" };
    private static readonly HashSet<string> InstallerExt = new(StringComparer.OrdinalIgnoreCase) { ".exe", ".msi", ".msix", ".appx" };

    public static string Classify(string fullPath)
    {
        var ext = Path.GetExtension(fullPath);
        var lower = fullPath.ToLowerInvariant();
        if (lower.Contains(".env") || lower.Contains("recovery-codes") || lower.Contains("password") || lower.Contains("secret"))
            return "Restricted Credentials";
        if (lower.Contains("backup")) return "Backups";
        if (lower.Contains("tender") || lower.Contains("rfp") || lower.Contains("pq_tq") || lower.Contains("eoi"))
            return "Tenders & PreSales";
        if (InstallerExt.Contains(ext)) return "Software & Installers";
        if (MediaExt.Contains(ext)) return "Media & Design";
        if (CodeExt.Contains(ext)) return "Code & Workflows";
        if (ArchiveExt.Contains(ext)) return "Archives";
        if (DocExt.Contains(ext)) return "Documents";
        return "General";
    }
}
