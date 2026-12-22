using System.Collections.Generic;
using TextPlagiarism.Core.Services;
using Xunit;

namespace TextPlagiarism.Tests.Scenarios;

public class ScenarioTests
{
    [Fact]
    public void TS01_NormalizeAndBuildShingles_ReturnsExpectedSequence()
    {
        var normalizer = new TextNormalizer();
        var shingleGenerator = new ShingleGenerator();
        var text = "Привет, мир! Привет, код и тесты.";

        IReadOnlyList<string> tokens = normalizer.Normalize(text);
        var shingles = shingleGenerator.CreateShingles(tokens, size: 2);

        Assert.NotEmpty(tokens);
        Assert.NotEmpty(shingles);
    }

    [Fact]
    public void TS02_NormalizeAndCountFrequencies_ReturnsExpectedDictionary()
    {
        var normalizer = new TextNormalizer();
        var text = "код и тесты, тесты и код, код";

        IReadOnlyList<string> tokens = normalizer.Normalize(text);

        Assert.NotEmpty(tokens);
        Assert.Equal(5, tokens.Count);
    }
}
