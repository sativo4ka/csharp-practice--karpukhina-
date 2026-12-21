using TextPlagiarism.Core.Services;
using Xunit;

namespace TextPlagiarism.Tests.Unit;

public class TextNormalizerTests
{
    [Fact]
    public void Normalize_LowercasesReplacesYoAndRemovesStopWords()
    {
        var normalizer = new TextNormalizer();

        var result = normalizer.Normalize("Ёжик и Енот, на столе! Это — тест.");

        Assert.Equal(["ежик", "енот", "столе", "тест"], result);
    }

    [Fact]
    public void Normalize_SupportsCustomStopWordsAndEmptyInput()
    {
        var normalizer = new TextNormalizer(["spam", "ads"]);

        Assert.Empty(normalizer.Normalize("   "));
        Assert.Equal(["clean", "text"], normalizer.Normalize("Spam, CLEAN! ads text."));
    }
}
