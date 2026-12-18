using System.Net.Mail;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace DotNetCore.Extensions;

public static partial class StringExtensions
{
    private static readonly JsonSerializerOptions DeserializeOptions = new(JsonSerializerDefaults.Web)
    {
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        PropertyNameCaseInsensitive = true
    };

    private static readonly Encoding Cyrillic = CyrillicEncoding();

    extension(string value)
    {
        public T Deserialize<T>() where T : class => string.IsNullOrWhiteSpace(value) ? null : JsonSerializer.Deserialize<T>(value, DeserializeOptions);

        public string ExtractNumbers() => string.IsNullOrWhiteSpace(value) ? value : NonNumberRegex().Replace(value, string.Empty);

        public bool IsDate() => !string.IsNullOrWhiteSpace(value) && DateOnly.TryParseExact(value, "dd/MM/yyyy", out _);

        public bool IsEmail() => !string.IsNullOrWhiteSpace(value) && MailAddress.TryCreate(value, out _);

        public bool IsInteger() => !string.IsNullOrWhiteSpace(value) && BigInteger.TryParse(value, out _);

        public bool IsLogin() => !string.IsNullOrWhiteSpace(value) && LoginRegex().IsMatch(value);

        public bool IsNumber() => !string.IsNullOrWhiteSpace(value) && decimal.TryParse(value, out _);

        public bool IsPassword() => !string.IsNullOrWhiteSpace(value) && PasswordRegex().IsMatch(value);

        public bool IsTime() => !string.IsNullOrWhiteSpace(value) && TimeOnly.TryParseExact(value, "HH:mm:ss", out _);

        public bool IsUrl() => !string.IsNullOrWhiteSpace(value) && Uri.TryCreate(value, UriKind.RelativeOrAbsolute, out _);

        public string RemoveAccents() => string.IsNullOrWhiteSpace(value) ? value : Encoding.ASCII.GetString(Cyrillic.GetBytes(value));

        public string RemoveDuplicateSpaces() => string.IsNullOrWhiteSpace(value) ? value : DuplicateSpacesRegex().Replace(value, " ");

        public string RemoveSpecialCharacters() => string.IsNullOrWhiteSpace(value) ? value : SpecialCharactersRegex().Replace(value, string.Empty);

        public string Sanitize() => string.IsNullOrWhiteSpace(value) ? value : value.RemoveAccents().RemoveSpecialCharacters().RemoveDuplicateSpaces();
    }

    private static Encoding CyrillicEncoding()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

        return Encoding.GetEncoding("Cyrillic");
    }

    [GeneratedRegex(@"\s+")]
    private static partial Regex DuplicateSpacesRegex();

    [GeneratedRegex("^[a-z0-9._-]{10,50}$")]
    private static partial Regex LoginRegex();

    [GeneratedRegex("[^0-9]")]
    private static partial Regex NonNumberRegex();

    [GeneratedRegex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d\s]).{10,50}$")]
    private static partial Regex PasswordRegex();

    [GeneratedRegex("[^0-9a-zA-Z ]+")]
    private static partial Regex SpecialCharactersRegex();
}
