using System.Text.Json.Serialization;

namespace ATranslate.Infrastructure.Engines;

/// <summary>One entry of engines.json.</summary>
public sealed record EngineDefinition
{
    public string Id { get; init; } = "";

    public string Name { get; init; } = "";

    public string Icon { get; init; } = "";

    /// <summary>Name of the engine class that handles the entry. Only registered names work.</summary>
    [JsonPropertyName("class_handle")]
    public string ClassHandle { get; init; } = "";

    public bool Enabled { get; init; }

    public Dictionary<string, string> Options { get; init; } = [];
}
