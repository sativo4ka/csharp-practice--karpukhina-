using System.Globalization;
using System.Text;
using TextPlagiarism.Core.Models;

namespace TextPlagiarism.Core.Services;

public sealed class PlagiarismReportGenerator
{
    private readonly TextNormalizer _normalizer;
    private readonly SimilarityCalculator _calculator;
    private readonly ShingleGenerator _shingleGenerator;

    public PlagiarismReportGenerator(
        TextNormalizer? normalizer = null,
        SimilarityCalculator? calculator = null,
        ShingleGenerator? shingleGenerator = null)
    {
        _normalizer = normalizer ?? new TextNormalizer();
        _calculator = calculator ?? new SimilarityCalculator();
        _shingleGenerator = shingleGenerator ?? new ShingleGenerator();
    }

    public PlagiarismReport BuildReport(
        IReadOnlyList<Document> documents,
        SimilarityMetric metric = SimilarityMetric.Jaccard,
        int shingleSize = 3)
    {
        ArgumentNullException.ThrowIfNull(documents);

        var comparisons = new List<DocumentComparisonReport>();

        for (var i = 0; i < documents.Count; i++)
        {
            for (var j = i + 1; j < documents.Count; j++)
            {
                var left = documents[i];
                var right = documents[j];

                var leftTokens = _normalizer.Normalize(left.Content).ToArray();
                var rightTokens = _normalizer.Normalize(right.Content).ToArray();

                var score = metric == SimilarityMetric.Cosine
                    ? _calculator.Cosine(CountFrequencies(leftTokens), CountFrequencies(rightTokens))
                    : _calculator.Jaccard(leftTokens, rightTokens);

                var percent = Math.Round(Math.Clamp(score * 100.0, 0.0, 100.0), 2);
                var fragments = FindFragments(left, leftTokens, right, rightTokens, shingleSize);

                comparisons.Add(new DocumentComparisonReport(
                    left.FileName,
                    right.FileName,
                    metric,
                    score,
                    percent,
                    fragments));
            }
        }

        return new PlagiarismReport(DateTimeOffset.UtcNow, comparisons);
    }

    public string FormatMarkdown(PlagiarismReport report)
    {
        ArgumentNullException.ThrowIfNull(report);

        var sb = new StringBuilder();
        sb.AppendLine("# Отчёт о проверке на заимствования");
        sb.AppendLine();
        sb.AppendLine(CultureInfo.InvariantCulture, $"Сформировано (UTC): {report.GeneratedAtUtc:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine();

        foreach (var item in report.Comparisons)
        {
            sb.AppendLine($"## {item.SourceFileName} ↔ {item.TargetFileName}");
            sb.AppendLine($"- Метрика: `{item.Metric}`");
            sb.AppendLine(CultureInfo.InvariantCulture, $"- Сходство: **{item.SimilarityPercent:0.##}%** ({item.Score:0.####})");
            sb.AppendLine($"- Совпадающих фрагментов: {item.Fragments.Count}");

            foreach (var fragment in item.Fragments)
            {
                sb.AppendLine($"  - `{fragment.Fragment}`");
            }

            sb.AppendLine();
        }

        return sb.ToString();
    }

    private IReadOnlyList<MatchedFragment> FindFragments(
        Document left,
        IReadOnlyList<string> leftTokens,
        Document right,
        IReadOnlyList<string> rightTokens,
        int shingleSize)
    {
        var leftShingles = _shingleGenerator
            .CreateShingles(leftTokens, shingleSize)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (leftShingles.Count == 0)
        {
            return Array.Empty<MatchedFragment>();
        }

        var rightShingles = _shingleGenerator.CreateShingles(rightTokens, shingleSize);

        return rightShingles
            .Where(leftShingles.Contains)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(fragment => new MatchedFragment(left.FileName, right.FileName, fragment, shingleSize))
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
