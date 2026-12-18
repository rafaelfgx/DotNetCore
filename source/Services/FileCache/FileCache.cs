using System.Text.Json;
using System.Text.Json.Serialization;

namespace DotNetCore.Services;

public sealed class FileCache : IFileCache
{
    private static readonly JsonSerializerOptions Options = new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

    private readonly Lock _lock = new();

    public void Clear(string file) => File.Delete(file);

    public T Set<T>(string file, TimeSpan expiration, T value)
    {
        lock (_lock)
        {
            File.WriteAllText(file, JsonSerializer.Serialize(new FileCacheContent<T>(value, DateTime.UtcNow.Add(expiration)), Options));

            return value;
        }
    }

    public bool TryGetValue<T>(string file, out T value)
    {
        lock (_lock)
        {
            value = default;

            if (!File.Exists(file)) return false;

            var content = JsonSerializer.Deserialize<FileCacheContent<T>>(File.ReadAllText(file));

            if (content is null) return false;

            if (DateTime.UtcNow >= content.Expiration)
            {
                File.Delete(file);

                return false;
            }

            value = content.Value;

            return true;
        }
    }
}
