using System.Text;
using TextPlagiarism.Core.Services;

namespace TextPlagiarism.Tests;

public sealed class ScenarioTests_Day8
{
    [Fact]
    public void TS03_HighSimilarity_BothMetricsAboveThreshold()
    {
        var normalizer = new TextNormalizer();
        var counter = new FrequencyCounter();
        var calculator = new SimilarityCalculator();

        var tokensA = normalizer.Normalize("Анализ текста и поиск заимствований").Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var tokensB = normalizer.Normalize("Анализ текста и поиск заимствований в отчёте").Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var jaccard = calculator.Jaccard(tokensA, tokensB);
        var cosine = calculator.Cosine(counter.Count(tokensA), counter.Count(tokensB));

        Assert.True(jaccard >= 0.5);
        Assert.True(cosine >= 0.7);
    }

    [Fact]
    public void TS04_LowSimilarity_ScoresNearZero()
    {
        var counter = new FrequencyCounter();
        var calculator = new SimilarityCalculator();

        var a = new[] { "компилятор", "память", "поток" };
        var b = new[] { "рецепт", "духовка", "сахар" };

        Assert.Equal(0.0, calculator.Jaccard(a, b), 6);
        Assert.Equal(0.0, calculator.Cosine(counter.Count(a), counter.Count(b)), 6);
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

    private static string CreateTempDir()
    {
        var dir = Path.Combine(Path.GetTempPath(), "tp_ts_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }
}
