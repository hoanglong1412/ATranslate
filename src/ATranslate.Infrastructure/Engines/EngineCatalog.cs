using System.Text.Json;
using ATranslate.Application;
using ATranslate.Domain;

namespace ATranslate.Infrastructure.Engines;

/// <summary>
/// The engines listed in engines.json. A class_handle is matched only against the factories given here,
/// so the file cannot make the app create any other type.
/// </summary>
public sealed class EngineCatalog : ITranslationEngineSource, ITranslationEngineList
{
    public const string FileName = "engines.json";

    private static readonly JsonSerializerOptions _options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly Dictionary<string, Func<EngineDefinition, ITranslationEngine>> _factories;
    private readonly Dictionary<string, ITranslationEngine> _created = [];
    private readonly SettingsSession _settings;

    public EngineCatalog(
        string path,
        IReadOnlyDictionary<string, Func<EngineDefinition, ITranslationEngine>> factories,
        SettingsSession settings)
    {
        _factories = new(factories);
        _settings = settings;
        Engines = Load(path)
            .Select(e => e with { Enabled = e.Enabled && _factories.ContainsKey(e.ClassHandle) })
            .ToList();
    }

    public IReadOnlyList<EngineDefinition> Engines { get; }

    /// <summary>The saved engine, or the first usable one when the saved id is unknown or disabled.</summary>
    public EngineDefinition? Selected =>
        Engines.FirstOrDefault(e => e.Enabled && e.Id == _settings.Current.EngineId)
        ?? Engines.FirstOrDefault(e => e.Enabled);

    public string? SelectedId => Selected?.Id;

    public IReadOnlyList<EngineInfo> List() => Engines.Select(e => new EngineInfo(e.Id, e.Name, e.Icon, e.Enabled)).ToList();

    public ITranslationEngine Current
    {
        get
        {
            var definition = Selected;
            if (definition is null)
            {
                return new UnavailableEngine();
            }

            if (!_created.TryGetValue(definition.Id, out var engine))
            {
                engine = _factories[definition.ClassHandle](definition);
                _created[definition.Id] = engine;
            }

            return engine;
        }
    }

    private static List<EngineDefinition> Load(string path)
    {
        try
        {
            return JsonSerializer.Deserialize<List<EngineDefinition>>(File.ReadAllText(path), _options) ?? [];
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException)
        {
            return [];
        }
    }

    private sealed class UnavailableEngine : ITranslationEngine
    {
        public Task<TranslationOutcome> TranslateAsync(string text, LanguagePair languages, CancellationToken cancellationToken) =>
            Task.FromResult(TranslationOutcome.Failure(AppError.ServiceUnreachable));
    }
}
