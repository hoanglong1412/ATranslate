using System.IO;
using System.Net.Http;
using ATranslate.Application;
using ATranslate.Infrastructure;
using ATranslate.Infrastructure.Engines;
using ATranslate.Infrastructure.Ocr;
using ATranslate.Infrastructure.Windows;
using ATranslate.Services;
using ATranslate.ViewModels;
using ATranslate.Views;
using Microsoft.Extensions.DependencyInjection;

namespace ATranslate;

/// <summary>The one place where ports are connected to their implementations.</summary>
public static class Composition
{
    /// <summary>Settings live in this folder; engines.json is read from it when present, else from beside the exe.</summary>
    public static ServiceProvider Create(string dataDirectory)
    {
        var services = new ServiceCollection();

        services.AddSingleton<ISettingsStore>(_ => new JsonSettingsStore(dataDirectory));
        services.AddSingleton<SettingsSession>();

        // The coordinator owns the timeout.
        services.AddSingleton(_ => new HttpClient { Timeout = Timeout.InfiniteTimeSpan });
        services.AddSingleton(provider => new EngineCatalog(
            EnginesFile(dataDirectory),
            new Dictionary<string, Func<EngineDefinition, ITranslationEngine>>
            {
                [GoogleTranslateEngine.ClassHandle] = definition => new GoogleTranslateEngine(
                    provider.GetRequiredService<HttpClient>(),
                    definition.Options.GetValueOrDefault(GoogleTranslateEngine.UrlOption, ""),
                    definition.Options.GetValueOrDefault(GoogleTranslateEngine.ClientOption, "")),
            },
            provider.GetRequiredService<SettingsSession>()));
        services.AddSingleton<ITranslationEngineSource>(provider => provider.GetRequiredService<EngineCatalog>());
        services.AddSingleton<ITranslationEngineList>(provider => provider.GetRequiredService<EngineCatalog>());
        services.AddSingleton(provider => new TranslationCoordinator(
            provider.GetRequiredService<ITranslationEngineSource>(), TranslationCoordinator.DefaultTimeout));

        services.AddSingleton<IHotkeyService, GlobalHotkeyService>();
        services.AddSingleton<HotkeyController>();
        services.AddSingleton<IElevationDetector, ElevationDetector>();
        services.AddSingleton<ISelectionReader, SelectionReader>();
        services.AddSingleton<IOcrEngine, WindowsOcr>(_ => new WindowsOcr());
        services.AddSingleton<ScreenRegionReader>();
        services.AddSingleton<IScreenTextReader>(provider => provider.GetRequiredService<ScreenRegionReader>());
        services.AddSingleton<TranslateSelectionUseCase>();
        services.AddSingleton<TranslateRegionUseCase>();

        services.AddSingleton(_ => LanguageCatalog.Load());
        services.AddSingleton<PopupViewModel>();
        services.AddTransient<SettingsViewModel>();
        services.AddSingleton<PopupWindow>();
        services.AddTransient<SettingsWindow>();

        return services.BuildServiceProvider();
    }

    private static string EnginesFile(string dataDirectory)
    {
        var own = Path.Combine(dataDirectory, EngineCatalog.FileName);
        return File.Exists(own) ? own : Path.Combine(AppContext.BaseDirectory, EngineCatalog.FileName);
    }
}
