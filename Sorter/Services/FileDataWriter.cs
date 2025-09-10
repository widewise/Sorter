using System.Text;
using Sorter.Services.Abstractions;

namespace Sorter.Services;

public class FileDataWriter : IDataWriter
{
    private readonly StreamWriter _writer;

    public FileDataWriter(string filePath)
    {
        this._writer = new StreamWriter(filePath, append: false, Encoding.UTF8, bufferSize: 65536);
    }

    private bool _disposed;

    public Task WriteLineAsync(string line, CancellationToken cancellationToken) => this._writer.WriteLineAsync(line);
    public Task FlushAsync(CancellationToken cancellationToken) => this._writer.FlushAsync(cancellationToken);
    
    ~FileDataWriter()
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
                this._writer.Dispose();
            }
            this._disposed = true;
        }
    }
}
