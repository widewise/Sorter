using BenchmarkDotNet.Attributes;
using Sorter.Services;

namespace Sorter.BenchmarkTests
{
    [MemoryDiagnoser]
    public class SorterBenchmarks
    {
        private string _inputFile;
        private string _outputFile;
        private string _tempDir;

        [Params(100_000, 1_000_000)] 
        public int LineCount { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            this._tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(this._tempDir);
            this._inputFile = Path.Combine(this._tempDir, "input.txt");
            this._outputFile = Path.Combine(this._tempDir, "output.txt");
            this.GenerateTestFile(this._inputFile, this.LineCount);
        }

        [GlobalCleanup]
        public void Cleanup()
        {
            try
            {
                if (Directory.Exists(this._tempDir))
                {
                    Directory.Delete(this._tempDir, recursive: true);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при очистке: {ex.Message}");
            }
        }

        [Benchmark]
        public async Task SortFile()
        {
            using (var reader = new FileDataReader(this._inputFile))
            using (var writer = new FileDataWriter(this._outputFile))
            {
                var sorter = SorterFactory.CreateFileChunkSorter(this._tempDir);
                await sorter.SortAsync(reader, writer, CancellationToken.None);
            }
        }

        private void GenerateTestFile(string path, int lines)
        {
            var rand = new Random(42);
            var strings = new[] { "Apple", "Banana", "Cherry", "Dog", "Elephant", "Fox", "Grape" };

            using var writer = new StreamWriter(path);
            for (var i = 0; i < lines; i++)
            {
                var number = rand.Next(1, 100_000_000);
                var str = strings[rand.Next(strings.Length)];
                writer.WriteLine($"{number}. {str}");
            }
        }
    }
}
