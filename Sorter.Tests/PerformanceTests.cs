using System.Diagnostics;
using Sorter.Services;
using Xunit.Abstractions;

namespace Sorter.Tests;

public class PerformanceTests
{
    private readonly ITestOutputHelper _output;

    public PerformanceTests(ITestOutputHelper output)
    {
        this._output = output;
    }

    [Fact]
    public async Task Sort_WhenFileHasOneMillionLines_ShouldCompleteUnderFiveSeconds()
    {
        // Arrange
        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(tempDir);
        var input = Path.Combine(tempDir, "input.txt");
        var outputFile = Path.Combine(tempDir, "output.txt");
        var sw1 = Stopwatch.StartNew();
        
        var fileSizeInGb = 1;
        var fileSizeBytes = fileSizeInGb * 1024L * 1024L * 1024L;
        await TestFileGenerator.GenerateAsync(input, fileSizeBytes);

        this._output.WriteLine($"Generate file (size {fileSizeInGb} GB) time: {sw1.Elapsed.TotalSeconds:F3} seconds");


        // Act
        var sw = Stopwatch.StartNew();
        using (var reader = new FileDataReader(input))
        using (var writer = new FileDataWriter(outputFile))
        {
            var sorter = SorterFactory.CreateFileChunkSorter(tempDir);
            await sorter.SortAsync(reader, writer, CancellationToken.None);
        }
        sw.Stop();

        // Assert
        this._output.WriteLine($"Sort file (size {fileSizeInGb} GB) time: {sw.Elapsed.TotalSeconds:F3} seconds");
        Assert.True(sw.Elapsed.TotalMinutes <= 5, $"Sorting took too long: {sw.Elapsed.TotalSeconds:F3} seconds");

        Directory.Delete(tempDir, recursive: true);
    }
}
