namespace Sorter.Entities;

public sealed record FileChunkFactorySettings(
    string TempDirectory,
    int ChunkSize,
    string ChunkFilePrefix);
