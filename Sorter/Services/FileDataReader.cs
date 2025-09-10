using System.Text;
using Sorter.Services.Abstractions;

namespace Sorter.Services;

public class FileDataReader : IDataReader
{
    private readonly StreamReader _reader;

    public FileDataReader(string filePath)
    {
        this._reader = new StreamReader(
            filePath,
            Encoding.UTF8,
            detectEncodingFromByteOrderMarks: true,
            bufferSize: 65536);
    }

    private bool _disposed;

    public ValueTask<string?> ReadLineAsync(CancellationToken cancellationToken) => this._reader.ReadLineAsync(cancellationToken);
    
    ~FileDataReader()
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
                this._reader.Dispose();
            }
            this._disposed = true;
        }
    }
}
