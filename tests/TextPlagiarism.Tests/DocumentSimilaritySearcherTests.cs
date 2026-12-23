using TextPlagiarism.Core.Services;

namespace TextPlagiarism.Tests;

public sealed class DocumentSimilaritySearcherTests
{
    [Fact]
    public void Search_OrdersByScoreDescending_AndRespectsTopKAndThreshold()
    {
        var dir = CreateTempDir();
        try
        {
            File.WriteAllText(Path.Combine(dir, "high.txt"), "код тест анализ документов");
            File.WriteAllText(Path.Combine(dir, "mid.txt"), "код проверка файлов");
            File.WriteAllText(Path.Combine(dir, "low.txt"), "погода осень прогулка");

            var searcher = new DocumentSimilaritySearcher();
            var results = searcher.Search(dir, "код тест анализ", SimilarityMetric.Cosine, threshold: 0.2, topK: 2);

            Assert.Equal(2, results.Count);
            Assert.EndsWith("high.txt", results[0].FilePath);
            Assert.True(results[0].Score >= results[1].Score);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void Search_EmptyFolder_ReturnsEmptyList()
    {
        var dir = CreateTempDir();
        try
        {
            var searcher = new DocumentSimilaritySearcher();
            var results = searcher.Search(dir, "любой текст");

            Assert.Empty(results);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void Search_MissingFolder_ThrowsDirectoryNotFoundException()
    {
        var searcher = new DocumentSimilaritySearcher();
        var missing = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

        Assert.Throws<DirectoryNotFoundException>(() => searcher.Search(missing, "текст"));
    }

    private static string CreateTempDir()
    {
        var dir = Path.Combine(Path.GetTempPath(), "tp_tests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }
}
