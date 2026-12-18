using Microsoft.Extensions.Localization;
using System.Globalization;
using System.Text.Json;

namespace DotNetCore.Services;

public class JsonStringLocalizer : IStringLocalizer
{
    private const string FileName = "AppStrings.json";

    private static readonly Lock Lock = new();

    private static (DateTime LastWrite, Dictionary<string, Dictionary<string, string>> Strings) _cache;

    private static Dictionary<string, Dictionary<string, string>> Strings
    {
        get
        {
            var lastWrite = File.GetLastWriteTimeUtc(FileName);

            lock (Lock)
            {
                if (_cache.Strings is null || _cache.LastWrite != lastWrite)
                {
                    _cache = (lastWrite, JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(File.ReadAllText(FileName)));
                }

                return _cache.Strings;
            }
        }
    }

    public LocalizedString this[string name] => Get(name);

    public LocalizedString this[string name, params object[] arguments] => Get(name, arguments);

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => Strings.Keys.Select(key => new LocalizedString(key, key));

    private static LocalizedString Get(string name, params object[] arguments) => string.IsNullOrWhiteSpace(name) || !Strings.TryGetValue(name, out var dictionary) || !dictionary.TryGetValue(CultureInfo.CurrentCulture.Name, out var value)
        ? new LocalizedString(name, name, true, nameof(JsonStringLocalizer))
        : new LocalizedString(name, string.Format(value, arguments), false, nameof(JsonStringLocalizer));
}
