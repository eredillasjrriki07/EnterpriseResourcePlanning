using MasterData.Application.Abstractions;
using MasterData.Application.Common;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;

namespace MasterData.Infrastructure.Files;

// Keeps files in a folder on this machine. With more than one server, use a shared folder
// or replace this class with a cloud storage version of IFileStorage.
public sealed class LocalFileStorage(IOptions<FileStorageOptions> options) : IFileStorage
{
    private const int BufferSize = 81920;

    private readonly string _root = Path.GetFullPath(options.Value.RootPath);

    public async Task<StoredFile> SaveAsync(string key, Stream content, long maxBytes, CancellationToken ct)
    {
        var path = PathFor(key);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        // Written under a temporary name first, so a half-written file never has the real one
        var temporary = path + ".tmp";

        try
        {
            StoredFile stored;

            await using (var target = new FileStream(
                temporary, FileMode.Create, FileAccess.Write, FileShare.None, BufferSize, useAsync: true))
            {
                stored = await CopyAsync(content, target, maxBytes, ct);
            }

            File.Move(temporary, path);   // fails when the key already exists: a file is never replaced
            return stored;
        }
        catch
        {
            File.Delete(temporary);
            throw;
        }
    }

    public Task<Stream> OpenReadAsync(string key, CancellationToken ct) =>
        Task.FromResult<Stream>(new FileStream(
            PathFor(key), FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete, BufferSize, useAsync: true));

    public Task DeleteAsync(string key, CancellationToken ct)
    {
        var path = PathFor(key);

        if (File.Exists(path))
            File.Delete(path);

        return Task.CompletedTask;
    }

    private static async Task<StoredFile> CopyAsync(Stream source, Stream target, long maxBytes, CancellationToken ct)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var buffer = new byte[BufferSize];
        long size = 0;
        int read;

        while ((read = await source.ReadAsync(buffer, ct)) > 0)
        {
            size += read;

            if (size > maxBytes)
                throw ValidationException.ForField("file", $"The file must be at most {maxBytes} bytes.");

            hash.AppendData(buffer, 0, read);
            await target.WriteAsync(buffer.AsMemory(0, read), ct);
        }

        return new StoredFile(size, Convert.ToHexStringLower(hash.GetHashAndReset()));
    }

    // Keys are made by Application, but a wrong one must still never reach outside the root folder
    private string PathFor(string key)
    {
        var path = Path.GetFullPath(Path.Combine(_root, key));
        var root = Path.EndsInDirectorySeparator(_root) ? _root : _root + Path.DirectorySeparatorChar;

        return path.StartsWith(root, StringComparison.Ordinal)
            ? path
            : throw new InvalidOperationException($"The storage key '{key}' is outside the storage folder.");
    }
}
