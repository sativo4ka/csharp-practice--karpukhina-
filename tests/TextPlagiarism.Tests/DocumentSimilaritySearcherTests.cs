using System.Text;
using Xunit;
using TextPlagiarism.Core.Services;

namespace TextPlagiarism.Tests;

public sealed class DocumentSimilaritySearcherTests
{
    [Fact]
    public void Search_ReturnsRankedMatches_ByCosine()
    {
        var dir = CreateTempDir();
        try
        {
            File.WriteAllText(Path.Combine(dir, "high.txt"), "тест сходство документов текст", Encoding.UTF8);
            File.WriteAllText(Path.Combine(dir, "low.txt"), "совсем другая тема без совпадений", Encoding.UTF8);

            var searcher = new DocumentSimilaritySearcher();
            var matches = searcher.Search(dir, "тест сходство документов", SimilarityMetric.Cosine);

            Assert.NotEmpty(matches);
            Assert.EndsWith("high.txt", matches[0].FilePath, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void Search_RespectsThresholdAndTopK()
    {
        var dir = CreateTempDir();
        try
        {
            File.WriteAllText(Path.Combine(dir, "a.txt"), "альфа бета гамма", Encoding.UTF8);
            File.WriteAllText(Path.Combine(dir, "b.txt"), "альфа бета дельта", Encoding.UTF8);
            File.WriteAllText(Path.Combine(dir, "c.txt"), "омега", Encoding.UTF8);

            var searcher = new DocumentSimilaritySearcher();
            var matches = searcher.Search(dir, "альфа бета", SimilarityMetric.Jaccard, threshold: 0.3, topK: 1);

            Assert.Single(matches);
        }
        finally
        {
            Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public void Search_MissingFolder_ThrowsDirectoryNotFound()
    {
        var searcher = new DocumentSimilaritySearcher();
        var missing = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

        Assert.Throws<DirectoryNotFoundException>(() => searcher.Search(missing, "запрос"));
    }

    [Fact]
    public void Search_InvalidArguments_Throw()
    {
        var searcher = new DocumentSimilaritySearcher();

        Assert.Throws<ArgumentException>(() => searcher.Search(" ", "запрос"));
        Assert.Throws<ArgumentNullException>(() => searcher.Search(Path.GetTempPath(), null!));
    }

    private static string CreateTempDir()
    {
        var dir = Path.Combine(Path.GetTempPath(), "tp_search_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }
}
