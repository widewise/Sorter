using Sorter.Services.Abstractions;

namespace Sorter.Entities;

public class ChunkSorter : ISorter
{
    private readonly IChunkCollectionFactory _chunkCollectionFactory;

    public ChunkSorter(IChunkCollectionFactory chunkCollectionFactory)
    {
        this._chunkCollectionFactory = chunkCollectionFactory;
    }
    
    public async Task SortAsync(IDataReader input, IDataWriter output, CancellationToken cancellationToken)
    {
        using var chunkCollection = await this._chunkCollectionFactory.CreateAsync(input, cancellationToken);

        await chunkCollection.MergeAsync(output, cancellationToken);
    }
}
