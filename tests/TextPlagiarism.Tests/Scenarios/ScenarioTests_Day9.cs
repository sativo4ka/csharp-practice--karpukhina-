using System;
using System.IO;
using System.Text;
using TextPlagiarism.Core.Models;
using TextPlagiarism.Core.Reporting;
using TextPlagiarism.Core.Services;
using Xunit;

namespace TextPlagiarism.Tests.Scenarios;

public sealed class ScenarioTests_Day9
{
    [Fact]
    public void TS07_EndToEndReport_CalculatesPercentFragmentsAndWritesMarkdown()
    {
        var dir = Path.Combine(Path.GetTempPath(), "tp_ts07_" + Guid.NewGuid().ToString("N"));
        var reportPath = Path.Combine(dir, "report.md");

        try
        {
            Directory.CreateDirectory(dir);

            var docs = new[]
            {
                new Document("1", "doc1.txt", "Анализ текста и поиск заимствований в отчёте"),
                new Document("2", "doc2.txt", "Анализ текста и поиск заимствований в черновике")
            };

            var generator = new PlagiarismReportGenerator();
            var report = generator.BuildReport(docs, SimilarityMetric.Jaccard, shingleSize: 3);

            var comparison = Assert.Single(report.Comparisons);
            Assert.InRange(comparison.SimilarityPercent, 1, 100);
            Assert.NotEmpty(comparison.Fragments);

            var sink = new MarkdownReportSink(generator, SimilarityMetric.Jaccard, shingleSize: 3);
            sink.WriteReport(reportPath, docs);

            Assert.True(File.Exists(reportPath));
            var markdown = File.ReadAllText(reportPath, Encoding.UTF8);
            Assert.Contains("# Отчёт о проверке на заимствования", markdown);
            Assert.Contains("doc1.txt ↔ doc2.txt", markdown);
            Assert.Contains("%", markdown);
        }
        finally
        {
            if (Directory.Exists(dir))
            {
                Directory.Delete(dir, recursive: true);
            }
        }
    }
}
