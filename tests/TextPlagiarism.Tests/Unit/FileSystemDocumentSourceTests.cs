using TextPlagiarism.Core.Storage;
using Xunit;

namespace TextPlagiarism.Tests.Unit;

public class FileSystemDocumentSourceTests
{
    [Fact]
    public void LoadFromDirectory_LoadsTxtFilesSortedByName()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), "tpl-us01-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            File.WriteAllText(Path.Combine(tempDir, "b.txt"), "second");
            File.WriteAllText(Path.Combine(tempDir, "a.txt"), "first");
            File.WriteAllText(Path.Combine(tempDir, "ignored.md"), "skip");

            var source = new FileSystemDocumentSource();
            var docs = source.LoadFromDirectory(tempDir);

            Assert.Equal(2, docs.Count);
            Assert.Equal("a.txt", docs[0].FileName);
            Assert.Equal("first", docs[0].Content);
            Assert.Equal("b.txt", docs[1].FileName);
            Assert.Equal("second", docs[1].Content);
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public void LoadFromDirectory_ThrowsWhenDirectoryDoesNotExist()
    {
        var source = new FileSystemDocumentSource();
        var missingPath = Path.Combine(Path.GetTempPath(), "tpl-missing-" + Guid.NewGuid().ToString("N"));

        Assert.Throws<DirectoryNotFoundException>(() => source.LoadFromDirectory(missingPath));
    }
}
