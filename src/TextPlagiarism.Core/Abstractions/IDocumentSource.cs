using TextPlagiarism.Core.Models;

namespace TextPlagiarism.Core.Abstractions;

public interface IDocumentSource
{
    IReadOnlyList<Document> LoadFromDirectory(string directoryPath);
}
