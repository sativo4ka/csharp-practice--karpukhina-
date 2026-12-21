using System.Text;
using TextPlagiarism.Core.Abstractions;

namespace TextPlagiarism.Core.Services;

public sealed class TextNormalizer : ITextNormalizer
{
    private static readonly HashSet<string> DefaultStopWords = new(StringComparer.Ordinal)
    {
        "и", "в", "во", "на", "с", "со", "к", "ко", "по", "из", "изо", "за", "от", "ото",
        "до", "для", "о", "об", "обо", "у", "при", "над", "под", "без", "через", "а", "но",
        "или", "да", "же", "ли", "бы", "что", "это", "как", "так", "не", "ни", "он", "она",
        "оно", "они", "мы", "вы", "я", "the", "a", "an", "and", "or", "to", "of", "in", "on"
    };

    private readonly HashSet<string> _stopWords;

    public TextNormalizer(IEnumerable<string>? stopWords = null)
    {
        var source = stopWords ?? DefaultStopWords;
        _stopWords = new HashSet<string>(
            source.Select(NormalizeToken).Where(w => w.Length > 0),
            StringComparer.Ordinal);
    }

    public IReadOnlyList<string> Normalize(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Array.Empty<string>();
        }

        var normalized = NormalizeToken(text);
        var tokens = normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        return tokens.Where(token => !_stopWords.Contains(token)).ToArray();
    }

    private static string NormalizeToken(string input)
    {
        var lower = input.ToLowerInvariant().Replace('ё', 'е');
        var sb = new StringBuilder(lower.Length);

        foreach (var ch in lower)
        {
            if (char.IsLetterOrDigit(ch) || ch is '-' or ' ')
            {
                sb.Append(ch);
            }
            else
            {
                sb.Append(' ');
            }
        }

        return sb.ToString();
    }
}
