using Sorter.Entities;

namespace Sorter.Services.Abstractions;

public interface IChunkCollectionFactory
{
    Task<ChunkCollection> CreateAsync(IDataReader input, CancellationToken cancellationToken);
}
