using Xunit;
using TextPlagiarism.Core.Services;

namespace TextPlagiarism.Tests;

public sealed class SimilarityCalculatorTests
{
    [Fact]
    public void Jaccard_IdenticalSets_ReturnsOne()
    {
        var calculator = new SimilarityCalculator();
        var a = new[] { "код", "тест" };
        var b = new[] { "КОД", " тест " };

        var result = calculator.Jaccard(a, b);

        Assert.Equal(1.0, result, 6);
    }

    [Fact]
    public void Jaccard_DisjointSets_ReturnsZero()
    {
        var calculator = new SimilarityCalculator();
        var a = new[] { "альфа", "бета" };
        var b = new[] { "гамма", "дельта" };

        var result = calculator.Jaccard(a, b);

        Assert.Equal(0.0, result, 6);
    }

    [Fact]
    public void Jaccard_BothEmpty_ReturnsOne_AndNullThrows()
    {
        var calculator = new SimilarityCalculator();

        Assert.Equal(1.0, calculator.Jaccard(Array.Empty<string>(), Array.Empty<string>()), 6);
        Assert.Throws<ArgumentNullException>(() => calculator.Jaccard(null!, Array.Empty<string>()));
    }

    [Fact]
    public void Cosine_MatchingVectors_ReturnsOne_AndEmptyReturnsZero()
    {
        var calculator = new SimilarityCalculator();
        var a = new Dictionary<string, int> { ["код"] = 2, ["тест"] = 1 };
        var b = new Dictionary<string, int> { ["код"] = 2, ["тест"] = 1 };

        Assert.Equal(1.0, calculator.Cosine(a, b), 6);
        Assert.Equal(0.0, calculator.Cosine(new Dictionary<string, int>(), b), 6);
        Assert.Throws<ArgumentNullException>(() => calculator.Cosine(null!, b));
    }
}
