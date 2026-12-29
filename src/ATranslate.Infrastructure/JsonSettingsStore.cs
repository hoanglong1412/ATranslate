using System.Text.Json;
using System.Text.Json.Serialization;
using ATranslate.Application;
using ATranslate.Domain;

namespace ATranslate.Infrastructure;

/// <summary>Settings in settings.json inside the data folder.</summary>
public sealed class JsonSettingsStore(string directory) : ISettingsStore
{
    public const string FileName = "settings.json";

    private static readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        IgnoreReadOnlyProperties = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly string _path = Path.Combine(directory, FileName);

    public AppSettings Load()
    {
        try
        {
            var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(_path), _options);
            return settings is null || settings.Version != AppSettings.CurrentVersion ? new AppSettings() : Repair(settings);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or NotSupportedException)
        {
            return new AppSettings();
        }
    }

    public bool Save(AppSettings settings)
    {
        // Written beside the real file and then swapped in, so a crash cannot leave half a file.
        var temporary = _path + ".tmp";
        try
        {
            Directory.CreateDirectory(directory);
            File.WriteAllText(temporary, JsonSerializer.Serialize(settings, _options));
            File.Move(temporary, _path, overwrite: true);
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>A file edited by hand can hold missing or unusable values: each of those gets its default.</summary>
    private static AppSettings Repair(AppSettings settings)
    {
        var defaults = new AppSettings();
        foreach (var action in Enum.GetValues<HotkeyAction>())
        {
            if (settings.HotkeyFor(action) is not { IsValid: true })
            {
                settings = settings.WithHotkey(action, defaults.HotkeyFor(action));
            }
        }

        return settings with
        {
            EngineId = settings.EngineId ?? defaults.EngineId,
            SourceLanguage = settings.SourceLanguage ?? defaults.SourceLanguage,
            TargetLanguage = settings.TargetLanguage ?? defaults.TargetLanguage,
            Theme = Enum.IsDefined(settings.Theme) ? settings.Theme : defaults.Theme,
        };
    }
}
