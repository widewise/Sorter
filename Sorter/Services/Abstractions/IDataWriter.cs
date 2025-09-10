namespace Sorter.Services.Abstractions;

public interface IDataWriter : IDisposable
{
    Task WriteLineAsync(string line, CancellationToken cancellationToken);
    Task FlushAsync(CancellationToken cancellationToken);
}
