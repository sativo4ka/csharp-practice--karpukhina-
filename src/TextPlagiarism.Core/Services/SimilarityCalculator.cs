namespace TextPlagiarism.Core.Services;

public sealed class SimilarityCalculator
{
    public double Jaccard(
        IEnumerable<string> left,
        IEnumerable<string> right,
        StringComparer? comparer = null)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        var activeComparer = comparer ?? StringComparer.OrdinalIgnoreCase;
        var setA = new HashSet<string>(
            left.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()),
            activeComparer);
        var setB = new HashSet<string>(
            right.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim()),
            activeComparer);

        if (setA.Count == 0 && setB.Count == 0)
        {
            return 1.0;
        }

        if (setA.Count == 0 || setB.Count == 0)
        {
            return 0.0;
        }

        var intersectionCount = 0;
        foreach (var item in setA)
        {
            if (setB.Contains(item))
            {
                intersectionCount++;
            }
        }

        var unionCount = setA.Count + setB.Count - intersectionCount;
        return unionCount == 0 ? 0.0 : (double)intersectionCount / unionCount;
    }

    public double Cosine(
        IReadOnlyDictionary<string, int> leftFrequency,
        IReadOnlyDictionary<string, int> rightFrequency)
    {
        ArgumentNullException.ThrowIfNull(leftFrequency);
        ArgumentNullException.ThrowIfNull(rightFrequency);

        if (leftFrequency.Count == 0 || rightFrequency.Count == 0)
        {
            return 0.0;
        }

        double dotProduct = 0;
        double normA = 0;
        double normB = 0;

        foreach (var (term, countA) in leftFrequency)
        {
            normA += (double)countA * countA;
            if (rightFrequency.TryGetValue(term, out var countB))
            {
                dotProduct += (double)countA * countB;
            }
        }

        foreach (var countB in rightFrequency.Values)
        {
            normB += (double)countB * countB;
        }

        if (normA == 0 || normB == 0)
        {
            return 0.0;
        }

        return dotProduct / (Math.Sqrt(normA) * Math.Sqrt(normB));
    }
}
