using TextPlagiarism.Core.Models;

namespace TextPlagiarism.Core.Abstractions;

public interface IReportSink
{
    void WriteReport(string outputPath, IReadOnlyList<Document> documents);
}
