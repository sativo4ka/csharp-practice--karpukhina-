namespace TextPlagiarism.Core.Abstractions;

public interface ISimilarityMetric
{
    double Calculate(IReadOnlyCollection<string> first, IReadOnlyCollection<string> second);
}
