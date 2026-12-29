namespace ATranslate.Domain;

/// <summary>A language as the translation engines know it.</summary>
public sealed record Language(string Code, string Name)
{
    /// <summary>Source-only code that asks the engine to detect the language.</summary>
    public const string AutoCode = "auto";

    public const string DefaultSourceCode = "en";

    public const string DefaultTargetCode = "vi";
}

public sealed record LanguagePair(string Source, string Target)
{
    public static LanguagePair Default { get; } = new(Language.DefaultSourceCode, Language.DefaultTargetCode);
}
