using System.Reflection;
using System.Text.Json;
using ATranslate.Domain;

namespace ATranslate.Infrastructure.Engines;

/// <summary>The languages Google Translate supports, bundled with the app so that they work offline.</summary>
public static class LanguageCatalog
{
    private const string ResourceName = "languages.json";

    private static readonly JsonSerializerOptions _options = new() { PropertyNameCaseInsensitive = true };

    public static IReadOnlyList<Language> Load()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException("The bundled language list is missing.");
        return JsonSerializer.Deserialize<List<Language>>(stream, _options) ?? [];
    }
}
