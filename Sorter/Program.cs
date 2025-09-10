using Sorter.Services;

namespace Sorter;

internal class Program
{
    private static async Task Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "generate")
        {
            if (args.Length < 3)
            {
                Console.WriteLine("Usage: generate <outputFilePath> <fileSizeInGB>");
                return;
            }

            var path = args[1];

            if (!long.TryParse(args[2], out var gb) || gb <= 0)
            {
                Console.WriteLine("Invalid file size");
                return;
            }

            var bytes = gb * 1024L * 1024L * 1024L;
            Console.WriteLine($"Generating test file: {path}, size: {gb} GB ...");
            await TestFileGenerator.GenerateAsync(path, bytes);
            Console.WriteLine("Done.");
            return;
        }

        if (args.Length > 0 && args[0] == "sort")
        {
            if (args.Length < 4)
            {
                Console.WriteLine("Usage: sort <inputFilePath> <outputFilePath> <tempDir>");
                return;
            }

            var input = args[1];
            var output = args[2];
            var tempDir = args[3];
            Console.WriteLine($"Sorting file: {input} ...");

            using var reader = new FileDataReader(input);
            using var writer = new FileDataWriter(output);
            var sorter = SorterFactory.CreateFileChunkSorter(tempDir);
            await sorter.SortAsync(reader, writer, CancellationToken.None);

            Console.WriteLine("Done.");
            return;
        }

        Console.WriteLine("Sorter Utility");
        Console.WriteLine("Usage:");
        Console.WriteLine("  generate <outputFilePath> <fileSizeInGB>  - Generate test file");
        Console.WriteLine("  sort <inputFilePath> <outputFilePath> <tempDir> - Sort large file");
    }
}
