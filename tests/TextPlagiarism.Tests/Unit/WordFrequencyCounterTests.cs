using TextPlagiarism.Core.Services;
using Xunit;

namespace TextPlagiarism.Tests.Unit;

public class WordFrequencyCounterTests
{
    [Fact]
    public void Count_ReturnsEmptyDictionary_ForEmptyOrWhitespaceTokens()
    {
        var counter = new WordFrequencyCounter();

        var result = counter.Count(["", "   "]);

        Assert.Empty(result);
    }

    [Fact]
    public void Count_CountsRepeatedTokens()
    {
        var counter = new WordFrequencyCounter();

        var result = counter.Count(["код", "тест", "код", "код"]);

        Assert.Equal(3, result["код"]);
        Assert.Equal(1, result["тест"]);
    }

    [Fact]
    public void Count_Throws_WhenTokensNull()
    {
        var counter = new WordFrequencyCounter();

        Assert.Throws<ArgumentNullException>(() => counter.Count(null!));
    }
}
