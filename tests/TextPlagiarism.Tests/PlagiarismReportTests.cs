using TextPlagiarism.Core.Models;
using TextPlagiarism.Core.Reporting;
using TextPlagiarism.Core.Services;
using Xunit;

namespace TextPlagiarism.Tests;

public sealed class PlagiarismReportTests
{
    [Fact]
    public void BuildReport_CalculatesPercentAndMatchedFragments()
    {
        var docs = new[]
        {
            new Document("1", "a.txt", "alpha beta gamma delta"),
            new Document("2", "b.txt", "alpha beta gamma omega")
        };

        var generator = new PlagiarismReportGenerator();
        var report = generator.BuildReport(docs, SimilarityMetric.Jaccard, shingleSize: 3);

        var comparison = Assert.Single(report.Comparisons);
        Assert.InRange(comparison.SimilarityPercent, 0, 100);
        Assert.Contains(comparison.Fragments, f => f.Fragment == "alpha beta gamma");
    }

    [Fact]
    public void WriteReport_WritesMarkdownFileInUtf8()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        var outputPath = Path.Combine(tempDir, "report.md");

        try
        {
            var docs = new[]
            {
                new Document("1", "first.txt", "one two three four"),
                new Document("2", "second.txt", "one two three five")
            };

            var sink = new MarkdownReportSink();
            sink.WriteReport(outputPath, docs);

            Assert.True(File.Exists(outputPath));
            var content = File.ReadAllText(outputPath);
            Assert.Contains("# Отчёт о проверке на заимствования", content);
            Assert.Contains("first.txt ↔ second.txt", content);
        }
        finally
        {
            if (Directory.Exists(tempDir))
            {
                Directory.Delete(tempDir, recursive: true);
            }
        }
    }
}
