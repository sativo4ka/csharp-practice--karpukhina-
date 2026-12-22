namespace TextPlagiarism.Core.Services;

public sealed class ShingleGenerator
{
    public IReadOnlyList<string> CreateShingles(IReadOnlyList<string> tokens, int size = 3)
    {
        ArgumentNullException.ThrowIfNull(tokens);

        if (size <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(size), "Размер шинглов должен быть больше нуля.");
        }

        if (tokens.Count < size)
        {
            return Array.Empty<string>();
        }

        var result = new List<string>(tokens.Count - size + 1);

        for (var i = 0; i <= tokens.Count - size; i++)
        {
            var shingle = string.Join(' ', tokens.Skip(i).Take(size));
            result.Add(shingle);
        }

        return result;
    }
}
