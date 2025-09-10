namespace Sorter.Services.Abstractions;

public interface IDataReader : IDisposable
{
    ValueTask<string?> ReadLineAsync(CancellationToken cancellationToken);
}
