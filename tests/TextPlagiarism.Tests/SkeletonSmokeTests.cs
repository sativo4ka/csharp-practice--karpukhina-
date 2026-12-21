using TextPlagiarism.Core.Models;
using Xunit;

namespace TextPlagiarism.Tests;

public class SkeletonSmokeTests
{
    [Fact]
    public void Document_StoresProvidedValues()
    {
        var doc = new Document("doc-1", "sample.txt", "hello world");

        Assert.Equal("doc-1", doc.Id);
        Assert.Equal("sample.txt", doc.FileName);
        Assert.Equal("hello world", doc.Content);
    }
}
