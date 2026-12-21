namespace TextPlagiarism.Core.Abstractions;

public interface ITextNormalizer
{
    IReadOnlyList<string> Normalize(string text);
}
