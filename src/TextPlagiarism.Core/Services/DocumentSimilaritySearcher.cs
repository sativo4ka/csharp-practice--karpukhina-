namespace TextPlagiarism.Core.Services;

public enum SimilarityMetric
{
    Jaccard,
    Cosine
}

public sealed record DocumentMatch(string FilePath, double Score);

public sealed class DocumentSimilaritySearcher
{
    private readonly TextNormalizer _normalizer;
    private readonly SimilarityCalculator _similarityCalculator;

    public DocumentSimilaritySearcher(
        TextNormalizer? normalizer = null,
        SimilarityCalculator? similarityCalculator = null)
    {
        _normalizer = normalizer ?? new TextNormalizer();
        _similarityCalculator = similarityCalculator ?? new SimilarityCalculator();
    }

    public IReadOnlyList<DocumentMatch> Search(
        string folderPath,
        string queryText,
        SimilarityMetric metric = SimilarityMetric.Cosine,
        double threshold = 0.0,
        int? topK = null,
        string searchPattern = "*.txt")
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folderPath);
        ArgumentNullException.ThrowIfNull(queryText);

        if (!Directory.Exists(folderPath))
        {
            throw new DirectoryNotFoundException($"Directory not found: {folderPath}");
        }

        var queryTokens = Tokenize(queryText);
        var queryFreq = CountFrequencies(queryTokens);
        var matches = new List<DocumentMatch>();

        foreach (var filePath in Directory.EnumerateFiles(folderPath, searchPattern, SearchOption.TopDirectoryOnly))
        {
            var content = File.ReadAllText(filePath);
            var docTokens = Tokenize(content);

            var score = metric switch
            {
                SimilarityMetric.Jaccard => _similarityCalculator.Jaccard(queryTokens, docTokens),
                SimilarityMetric.Cosine => _similarityCalculator.Cosine(queryFreq, CountFrequencies(docTokens)),
                _ => throw new ArgumentOutOfRangeException(nameof(metric))
            };

            if (score >= threshold)
            {
                matches.Add(new DocumentMatch(filePath, score));
            }
        }

        var ordered = matches
            .OrderByDescending(m => m.Score)
            .ThenBy(m => m.FilePath, StringComparer.Ordinal);

        return topK is > 0
            ? ordered.Take(topK.Value).ToList()
            : ordered.ToList();
    }

    private IReadOnlyList<string> Tokenize(string text)
    {
        var normalized = _normalizer.Normalize(text);
        return normalized
            .Where(token => !string.IsNullOrWhiteSpace(token))
            .Select(token => token.Trim())
            .ToArray();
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
}
