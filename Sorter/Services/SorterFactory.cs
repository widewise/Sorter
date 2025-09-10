using Sorter.Entities;
using Sorter.Services.Abstractions;

namespace Sorter.Services;

public static class SorterFactory
{
    private const int DefaultChunkSize = 2_000_000;
    private const string DefaultChunkPrefix = "chunk";

    public static ISorter CreateFileChunkSorter(string tempDir)
    {
        var settings = new FileChunkFactorySettings(
            tempDir,
            DefaultChunkSize,
            DefaultChunkPrefix);
        var chunkCollectionFactory = new ChunkCollectionFactory(new FileChunkFactory(settings));
        return new ChunkSorter(chunkCollectionFactory);
    }
}
