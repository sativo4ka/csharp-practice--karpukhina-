using System.Text;
using Xunit;
using TextPlagiarism.Core.Services;

namespace TextPlagiarism.Tests;

public sealed class ScenarioTests_Day8
{
    [Fact]
    public void TS03_HighSimilarity_BothMetricsAboveThreshold()
    {
        var normalizer = new TextNormalizer();
        var calculator = new SimilarityCalculator();

        var tokensA = normalizer.Normalize("Анализ текста и поиск заимствований").ToArray();
        var tokensB = normalizer.Normalize("Анализ текста и поиск заимствований в отчёте").ToArray();

        var jaccard = calculator.Jaccard(tokensA, tokensB);
        var cosine = calculator.Cosine(CountFrequencies(tokensA), CountFrequencies(tokensB));

        Assert.True(jaccard >= 0.5);
        Assert.True(cosine >= 0.7);
    }

    [Fact]
    public void TS04_LowSimilarity_ScoresNearZero()
    {
        var calculator = new SimilarityCalculator();

        var a = new[] { "компилятор", "память", "поток" };
        var b = new[] { "рецепт", "духовка", "сахар" };

        Assert.Equal(0.0, calculator.Jaccard(a, b), 6);
        Assert.Equal(0.0, calculator.Cosine(CountFrequencies(a), CountFrequencies(b)), 6);
    }

    [Fact]
    public void TS05_FolderSearch_HandlesDifferentSizesAndLineEndings()
    {
        var dir = CreateTempDir();
        try
        {
            File.WriteAllText(Path.Combine(dir, "short.txt"), "отчёт\r\nпроверка", Encoding.UTF8);
            File.WriteAllText(Path.Combine(dir, "long.txt"), string.Join("\n", Enumerable.Repeat("отчёт проверка текст", 200)), Encoding.UTF8);

            var searcher = new DocumentSimilaritySearcher();
            var matches = searcher.Search(dir, "отчёт проверка", SimilarityMetric.Jaccard, threshold: 0.1);

            Assert.Equal(2, matches.Count);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void TS06_EdgeCases_EmptyFilesAndHighThreshold()
    {
        var dir = CreateTempDir();
        try
        {
            File.WriteAllText(Path.Combine(dir, "empty.txt"), string.Empty);
            File.WriteAllText(Path.Combine(dir, "other.txt"), "совсем другой набор слов");

            var searcher = new DocumentSimilaritySearcher();
            var matches = searcher.Search(dir, "уникальный запрос", SimilarityMetric.Cosine, threshold: 0.9);

            Assert.Empty(matches);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    private static Dictionary<string, int> CountFrequencies(IEnumerable<string> tokens)
    {
        var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var token in tokens)
        {
            result[token] = result.TryGetValue(token, out var count) ? count + 1 : 1;
        }
        return result;
    }

    private static string CreateTempDir()
    {
        var dir = Path.Combine(Path.GetTempPath(), "tp_ts_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }
}
