namespace Sorter.Services.Abstractions;

public interface ISorter
{
    Task SortAsync(IDataReader input, IDataWriter output, CancellationToken cancellationToken);
}
