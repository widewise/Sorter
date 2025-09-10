using Sorter.Entities;
using Sorter.Entities.Abstractions;
using Sorter.Services.Abstractions;

namespace Sorter.Services;

public sealed class ChunkCollectionFactory : IChunkCollectionFactory
{
    private readonly IChunkFactory _chunkFactory;

    public ChunkCollectionFactory(IChunkFactory chunkFactory)
    {
        this._chunkFactory = chunkFactory;
    }

    public async Task<ChunkCollection> CreateAsync(IDataReader input, CancellationToken cancellationToken)
    {
        this._chunkFactory.Initialize();

        var lines = new List<string>(this._chunkFactory.ChunkSize);
        var index = 0;

        var chunkTasks = new List<Task<IChunk>>();
        var currentLineTask = input.ReadLineAsync(cancellationToken);
        
        while (await currentLineTask is { } line)
        {
            lines.Add(line);
            
            if (lines.Count >= this._chunkFactory.ChunkSize)
            {
                var chunkIndex = index;
                var chunkLines = new List<string>(lines);

                var createTask = Task.Run(async ()
                        => await this._chunkFactory.CreateChunkAsync(chunkIndex, chunkLines, cancellationToken),
                    cancellationToken);
                
                chunkTasks.Add(createTask);
                lines.Clear();
                index++;
            }
            
            currentLineTask = input.ReadLineAsync(cancellationToken);
        }

        if (lines.Count > 0)
        {
            var chunkIndex = index;
            var chunkLines = new List<string>(lines);

            var createTask = Task.Run(async ()
                    => await this._chunkFactory.CreateChunkAsync(chunkIndex, chunkLines, cancellationToken),
                cancellationToken);
            
            chunkTasks.Add(createTask);
            lines.Clear();
        }

        var createdChunks = await Task.WhenAll(chunkTasks);
        return new ChunkCollection(createdChunks);
    }
}
