using Sorter.Entities.Abstractions;
using Sorter.Services;
using Sorter.Services.Abstractions;

namespace Sorter.Entities;

public sealed class FileChunk : IChunk
{
    public FileChunk(FileChunkFactorySettings settings, int index)
    {
        this.FileName = Path.Combine(settings.TempDirectory, $"{settings.ChunkFilePrefix}_{index}.txt");
    }

    private string FileName { get; }
    private bool _disposed;

    public IDataReader GetDataReader() => new FileDataReader(this.FileName);

    public IDataWriter GetDataWriter() => new FileDataWriter(this.FileName);

    ~FileChunk()
    {
        this.Dispose(false);
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (!this._disposed)
        {
            if (disposing)
            {
                if (File.Exists(this.FileName))
                {
                    File.Delete(this.FileName);
                }
            }
            this._disposed = true;
        }
    }
}
