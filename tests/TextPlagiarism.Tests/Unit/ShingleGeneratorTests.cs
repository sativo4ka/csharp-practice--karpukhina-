using TextPlagiarism.Core.Services;
using Xunit;

namespace TextPlagiarism.Tests.Unit;

public class ShingleGeneratorTests
{
    [Fact]
    public void CreateShingles_ReturnsShingles_ForStandardSize()
    {
        var generator = new ShingleGenerator();

        var result = generator.CreateShingles(["один", "два", "три", "четыре"], size: 2);

        Assert.Equal(["один два", "два три", "три четыре"], result);
    }

    [Fact]
    public void CreateShingles_ReturnsEmpty_WhenTokensFewerThanSize()
    {
        var generator = new ShingleGenerator();

        var result = generator.CreateShingles(["один", "два"], size: 3);

        Assert.Empty(result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void CreateShingles_Throws_WhenSizeNotPositive(int size)
    {
        var generator = new ShingleGenerator();

        Assert.Throws<ArgumentOutOfRangeException>(() => generator.CreateShingles(["один"], size));
    }

    [Fact]
    public void CreateShingles_Throws_WhenTokensNull()
    {
        var generator = new ShingleGenerator();

        Assert.Throws<ArgumentNullException>(() => generator.CreateShingles(null!));
    }
}
