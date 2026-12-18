using System.ComponentModel;
using System.Reflection;

namespace DotNetCore.Extensions;

public static class EnumExtensions
{
    extension(Enum value)
    {
        public string GetDescription() => value?.GetType().GetField(value.ToString())?.GetCustomAttribute<DescriptionAttribute>(false)?.Description ?? value?.ToString();

        public string[] ToArray() => value?.ToString().Split(", ");
    }
}
