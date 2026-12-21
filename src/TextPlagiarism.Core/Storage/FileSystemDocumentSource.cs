using System.Text;
using TextPlagiarism.Core.Abstractions;
using TextPlagiarism.Core.Models;

namespace TextPlagiarism.Core.Storage;

public sealed class FileSystemDocumentSource : IDocumentSource
{
    public IReadOnlyList<Document> LoadFromDirectory(string directoryPath)
    {
        if (string.IsNullOrWhiteSpace(directoryPath))
        {
            throw new ArgumentException("Directory path must not be empty.", nameof(directoryPath));
        }

        if (!Directory.Exists(directoryPath))
        {
            throw new DirectoryNotFoundException($"Directory not found: {directoryPath}");
        }

        var files = Directory
            .EnumerateFiles(directoryPath, "*.txt", SearchOption.TopDirectoryOnly)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var documents = new List<Document>(files.Length);

        foreach (var filePath in files)
        {
            var content = File.ReadAllText(filePath, Encoding.UTF8);
            var fileName = Path.GetFileName(filePath);
            var id = Path.GetFileNameWithoutExtension(filePath);
            documents.Add(new Document(id, fileName, content));
        }

        return documents;
    }
}
