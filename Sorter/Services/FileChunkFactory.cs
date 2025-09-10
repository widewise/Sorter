using Sorter.Entities;
using Sorter.Entities.Abstractions;
using Sorter.Services.Abstractions;

namespace Sorter.Services;

public sealed class FileChunkFactory : IChunkFactory
{
    private readonly FileChunkFactorySettings _settings;

    public FileChunkFactory(FileChunkFactorySettings settings)
    {
        this._settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public int ChunkSize => this._settings.ChunkSize;

    public void Initialize()
    {
        if (!Directory.Exists(this._settings.TempDirectory))
        {
            Directory.CreateDirectory(this._settings.TempDirectory);
        }
    }

    public async Task<IChunk> CreateChunkAsync(int index, List<string> lines, CancellationToken cancellationToken)
    {
        var chunk = new FileChunk(this._settings, index);

        using (var writer = chunk.GetDataWriter())
        {
            lines.Sort((lineA, lineB) => new Record(lineA).CompareTo(new Record(lineB)));

            foreach (var line in lines)
            {
                await writer.WriteLineAsync(line, cancellationToken);
            }

            await writer.FlushAsync(cancellationToken);
        }

        return chunk;
    }
}
