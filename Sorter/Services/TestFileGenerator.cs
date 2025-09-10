using System.Text;
using Sorter.Entities;

namespace Sorter.Services;

public static class TestFileGenerator
{
    private static readonly string[] SampleStrings =
    [
        "Apple", "Banana is yellow", "Cherry is the best", "Something something something", "Dog", "Cat", "Elephant",
        "Fox", "Grape", "House", "Island", "Jungle", "Kite", "Lion", "Monkey", "Night", "Orange", "Peach", "Queen",
        "River", "Sun", "Tree", "Umbrella", "Violet", "Watermelon", "Xylophone", "Yacht", "Zebra"
    ];

    public static async Task GenerateAsync(string path, long targetFileSizeBytes, int repeatProbabilityPercent = 10)
    {
        var rand = new Random();
        long written = 0;
        var lineNumber = 1;

        await using var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, bufferSize: 4096,
            FileOptions.SequentialScan);

        await using var writer = new StreamWriter(fs, Encoding.UTF8, bufferSize: 4096);

        var prevStrings = new List<string>();

        while (written < targetFileSizeBytes)
        {
            string strPart;

            if (prevStrings.Count > 0 && rand.Next(100) < repeatProbabilityPercent)
            {
                strPart = prevStrings[rand.Next(prevStrings.Count)];
            }
            else
            {
                strPart = SampleStrings[rand.Next(SampleStrings.Length)];
                prevStrings.Add(strPart);

                if (prevStrings.Count > 1000)
                {
                    prevStrings.RemoveAt(0);
                }
            }

            var number = rand.Next(minValue: 1, maxValue: 100_000_000);
            var record = new Record(number, strPart);
            var line = record.ToString();
            await writer.WriteLineAsync(line);
            written += Encoding.UTF8.GetByteCount(line) + 2; // +2 for \r\n

            if (++lineNumber % 1_000_000 == 0)
            {
                await writer.FlushAsync();
            }
        }

        await writer.FlushAsync();
    }
}
