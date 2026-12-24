using System.Text;
using TextPlagiarism.Core.Abstractions;
using TextPlagiarism.Core.Models;
using TextPlagiarism.Core.Services;

namespace TextPlagiarism.Core.Reporting;

public sealed class MarkdownReportSink : IReportSink
{
    private readonly PlagiarismReportGenerator _generator;
    private readonly SimilarityMetric _metric;
    private readonly int _shingleSize;

    public MarkdownReportSink(
        PlagiarismReportGenerator? generator = null,
        SimilarityMetric metric = SimilarityMetric.Jaccard,
        int shingleSize = 3)
    {
        _generator = generator ?? new PlagiarismReportGenerator();
        _metric = metric;
        _shingleSize = shingleSize;
    }

    public void WriteReport(string outputPath, IReadOnlyList<Document> documents)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);
        ArgumentNullException.ThrowIfNull(documents);

        var report = _generator.BuildReport(documents, _metric, _shingleSize);
        var markdown = _generator.FormatMarkdown(report);

        var directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllText(outputPath, markdown, Encoding.UTF8);
    }
}
