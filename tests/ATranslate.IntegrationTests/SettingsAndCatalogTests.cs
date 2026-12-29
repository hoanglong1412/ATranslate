using ATranslate.Application;
using ATranslate.Domain;
using ATranslate.Infrastructure;
using ATranslate.Infrastructure.Engines;
using ATranslate.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace ATranslate.IntegrationTests;

public sealed class SettingsStoreTests : IDisposable
{
    private readonly string _folder = Support.TemporaryFolder();

    public void Dispose() => Directory.Delete(_folder, recursive: true);

    [Fact]
    public void SavedChoicesAreLoadedAgain()
    {
        var saved = new AppSettings
        {
            SelectionHotkey = new Hotkey(HotkeyModifiers.Control | HotkeyModifiers.Shift, 'T'),
            SourceLanguage = "fr",
            TargetLanguage = "de",
            Theme = AppTheme.Light,
            PopupPosition = new ScreenPoint(-100, 40),
        };

        Assert.True(new JsonSettingsStore(_folder).Save(saved));

        Assert.Equal(saved, new JsonSettingsStore(_folder).Load());
        Assert.Equal([JsonSettingsStore.FileName], Directory.GetFiles(_folder).Select(Path.GetFileName));
    }

    [Theory]
    [InlineData("")]
    [InlineData("{ not json")]
    [InlineData("null")]
    [InlineData("""{"version":99,"sourceLanguage":"fr"}""")]
    [InlineData("""{"theme":"Purple"}""")]
    public void ADamagedFileGivesTheDefaults(string content)
    {
        File.WriteAllText(Path.Combine(_folder, JsonSettingsStore.FileName), content);

        Assert.Equal(new AppSettings(), new JsonSettingsStore(_folder).Load());
    }

    [Fact]
    public void UnusableValuesAreReplaced()
    {
        File.WriteAllText(
            Path.Combine(_folder, JsonSettingsStore.FileName),
            """{"selectionHotkey":null,"sourceLanguage":null,"regionHotkey":{"modifiers":"Shift","key":68}}""");

        Assert.Equal(new AppSettings(), new JsonSettingsStore(_folder).Load());
    }
}

public class CatalogTests
{
    [Fact]
    public void TheBundledLanguageListLoads()
    {
        var languages = LanguageCatalog.Load();

        Assert.True(languages.Count > 240);
        Assert.Contains(languages, l => l.Code == Language.DefaultTargetCode);
        Assert.DoesNotContain(languages, l => l.Code == Language.AutoCode);
        Assert.Equal(languages.Count, languages.Select(l => l.Code).Distinct().Count());
    }

    [Fact]
    public void TheShippedEnginesFileOffersOnlyGoogle() => Support.OnUiThread(() =>
    {
        var folder = Support.TemporaryFolder();
        using var services = Composition.Create(folder);

        var engines = services.GetRequiredService<EngineCatalog>().Engines;

        Assert.Equal(["Google Translate", "GPT", "Local AI", "Gemini"], engines.Select(e => e.Name));
        Assert.Equal([true, false, false, false], engines.Select(e => e.Enabled));
        Assert.IsType<GoogleTranslateEngine>(services.GetRequiredService<ITranslationEngineSource>().Current);
    });

    [Fact]
    public void EveryServiceCanBeBuilt() => Support.OnUiThread(() =>
    {
        using var services = Composition.Create(Support.TemporaryFolder());

        Assert.NotNull(services.GetRequiredService<PopupViewModel>());
        Assert.NotNull(services.GetRequiredService<SettingsViewModel>());
        Assert.NotNull(services.GetRequiredService<Services.ScreenRegionReader>());
    });
}
