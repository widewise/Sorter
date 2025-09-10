using Sorter.Entities.Abstractions;

namespace Sorter.Services.Abstractions;

public interface IChunkFactory
{
    int ChunkSize { get; }

    void Initialize();

    Task<IChunk> CreateChunkAsync(int index, List<string> lines, CancellationToken cancellationToken);
}
