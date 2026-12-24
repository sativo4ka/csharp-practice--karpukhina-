using TextPlagiarism.Core.Services;

namespace TextPlagiarism.Core.Models;

public sealed record MatchedFragment(
    string SourceFileName,
    string TargetFileName,
    string Fragment,
    int ShingleSize);

public sealed record DocumentComparisonReport(
    string SourceFileName,
    string TargetFileName,
    SimilarityMetric Metric,
    double Score,
    double SimilarityPercent,
    IReadOnlyList<MatchedFragment> Fragments);

public sealed record PlagiarismReport(
    DateTimeOffset GeneratedAtUtc,
    IReadOnlyList<DocumentComparisonReport> Comparisons);
