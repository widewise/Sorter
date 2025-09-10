using Sorter.Entities.Abstractions;
using Sorter.Services.Abstractions;

namespace Sorter.Entities;

public sealed class ChunkCollection : IDisposable
{
    private readonly IReadOnlyCollection<IChunk> _chunks;

    public ChunkCollection(IReadOnlyCollection<IChunk> chunks)
    {
        this._chunks = chunks;
    }

    private bool _disposed;

    public async Task MergeAsync(IDataWriter output, CancellationToken cancellationToken)
    {
        var readers = new List<IDataReader>();

        try
        {
            foreach (var chunk in this._chunks)
            {
                readers.Add(chunk.GetDataReader());
            }

            var priorityQueue = new SortedSet<(string, int)>(Comparer<(string, int)>.Create((a, b) =>
            {
                var cmp = new Record(a.Item1).CompareTo(new Record(b.Item1));

                if (cmp != 0)
                {
                    return cmp;
                }

                return a.Item2.CompareTo(b.Item2);
            }));

            var buffer = new string?[readers.Count];

            for (var index = 0; index < readers.Count; index++)
            {
                buffer[index] = await readers[index].ReadLineAsync(cancellationToken);

                if (buffer[index] != null)
                {
                    priorityQueue.Add((buffer[index]!, index));
                }
            }

            while (priorityQueue.Count > 0)
            {
                var min = priorityQueue.Min;
                priorityQueue.Remove(min);
                await output.WriteLineAsync(min.Item1, cancellationToken);
                var index = min.Item2;
                buffer[index] = await readers[index].ReadLineAsync(cancellationToken);

                if (buffer[index] != null)
                {
                    priorityQueue.Add((buffer[index]!, index));
                }
            }

            await output.FlushAsync(cancellationToken);
        }
        finally
        {
            foreach (var r in readers)
            {
                r.Dispose();
            }
        }
    }

    ~ChunkCollection()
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
                foreach (var chunk in this._chunks)
                {
                    chunk.Dispose();
                }
            }
            this._disposed = true;
        }
    }
}
