namespace TextPlagiarism.Core.Services;

public sealed class WordFrequencyCounter
{
    public IReadOnlyDictionary<string, int> Count(IEnumerable<string> tokens)
    {
        ArgumentNullException.ThrowIfNull(tokens);

        var counts = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var token in tokens)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                continue;
            }

            counts[token] = counts.TryGetValue(token, out var value) ? value + 1 : 1;
        }

        return counts;
    }
}
