namespace MasterData.Application.Abstractions;

public sealed record StoredFile(long SizeBytes, string Checksum); // SHA-256, lowercase hex

// Files live outside the database (spec 4.8). Keys are made by Application, never from user input.
public interface IFileStorage
{
    // Measures and hashes the bytes it really wrote. Stops and throws above maxBytes.
    Task<StoredFile> SaveAsync(string key, Stream content, long maxBytes, CancellationToken ct);
    Task<Stream> OpenReadAsync(string key, CancellationToken ct);
    Task DeleteAsync(string key, CancellationToken ct); // no error when the file is already gone
}
