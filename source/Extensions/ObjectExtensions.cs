using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DotNetCore.Extensions;

public static class ObjectExtensions
{
    private static readonly JsonSerializerOptions SerializeOptions = new(JsonSerializerDefaults.Web) { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

    extension(object obj)
    {
        public byte[] Bytes() => JsonSerializer.SerializeToUtf8Bytes(obj);

        public Dictionary<string, object> Dictionary() => obj?.GetType().GetProperties().ToDictionary(property => property.Name, property => property.GetValue(obj));

        public IEnumerable<PropertyInfo> GetPropertiesWithAttribute<T>() where T : Attribute => obj.GetType().GetProperties().Where(property => Attribute.IsDefined(property, typeof(T)));

        public string Serialize() => JsonSerializer.Serialize(obj, SerializeOptions);

        public void SetProperty(string name, object value) => obj.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)?.SetValue(obj, value);
    }
}
