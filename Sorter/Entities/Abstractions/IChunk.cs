using Sorter.Services.Abstractions;

namespace Sorter.Entities.Abstractions;

public interface IChunk : IDisposable
{
    IDataReader GetDataReader();
    IDataWriter GetDataWriter();
}
