using System.Globalization;

namespace DotNetCore.Services;

public class CsvService : ICsvService
{
    public async Task<List<T>> ReadAsync<T>(string path, char separator = ',') where T : new()
    {
        if (!File.Exists(path)) return [];

        var lines = await File.ReadAllLinesAsync(path).ConfigureAwait(false);

        if (lines.Length < 2) return [];

        var properties = lines[0].Split(separator).Select(header => typeof(T).GetProperty(header)).ToArray();

        var items = new List<T>(lines.Length - 1);

        foreach (var line in lines.Skip(1))
        {
            var values = line.Split(separator);

            var item = new T();

            for (var i = 0; i < properties.Length; i++)
            {
                var property = properties[i];

                if (property is null) continue;

                var type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

                var value = Convert.ChangeType(values[i], type, CultureInfo.InvariantCulture);

                property.SetValue(item, value);
            }

            items.Add(item);
        }

        return items;
    }

    public async Task WriteAsync<T>(IEnumerable<T> items, string path, char separator = ',')
    {
        await using var stream = await WriteAsync(items, separator).ConfigureAwait(false);

        await File.WriteAllBytesAsync(path, stream.ToArray()).ConfigureAwait(false);
    }

    public async Task<MemoryStream> WriteAsync<T>(IEnumerable<T> items, char separator = ',')
    {
        var memoryStream = new MemoryStream();

        var enumerable = items.ToList();

        if (enumerable is []) return memoryStream;

        var properties = typeof(T).GetProperties();

        await using (var streamWriter = new StreamWriter(memoryStream, leaveOpen: true))
        {
            await streamWriter.WriteLineAsync(string.Join(separator, properties.Select(property => property.Name))).ConfigureAwait(false);

            foreach (var item in enumerable)
            {
                await streamWriter.WriteLineAsync(string.Join(separator, properties.Select(property => property.GetValue(item)))).ConfigureAwait(false);
            }
        }

        memoryStream.Position = 0;

        return memoryStream;
    }
}
