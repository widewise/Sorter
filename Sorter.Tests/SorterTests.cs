using Sorter.Services;

namespace Sorter.Tests;

public class SorterTests
{
    [Fact]
    public async Task Sort_WhenFileHasKnownLines_ShouldSortCorrectly()
    {
        // Arrange
        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDir);
        var input = Path.Combine(tempDir, "input.txt");
        var output = Path.Combine(tempDir, "output.txt");

        var lines = new List<string>
        {
            "415. Apple",
            "30432. Something something something",
            "1. Apple",
            "32. Cherry is the best",
            "2. Banana is yellow"
        };
        await File.WriteAllLinesAsync(input, lines);

        // Act
        using (var reader = new FileDataReader(input))
        using (var writer = new FileDataWriter(output))
        {
            var sorter = SorterFactory.CreateFileChunkSorter(tempDir);
            await sorter.SortAsync(reader, writer, CancellationToken.None);
        }
        var sorted = await File.ReadAllLinesAsync(output);

        // Assert
        var expected = new List<string>
        {
            "1. Apple",
            "415. Apple",
            "2. Banana is yellow",
            "32. Cherry is the best",
            "30432. Something something something"
        };
        Assert.Equal(expected, sorted);

        Directory.Delete(tempDir, recursive: true);
    }
}
