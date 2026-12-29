using System.Net;
using System.Text.Json;
using ATranslate.Application;
using ATranslate.Domain;

namespace ATranslate.Infrastructure.Engines;

/// <summary>Google Translate through the endpoint that needs no API key. The endpoint is unofficial.</summary>
public sealed class GoogleTranslateEngine(HttpClient http, string url, string client) : ITranslationEngine
{
    public const string ClassHandle = nameof(GoogleTranslateEngine);

    public const string UrlOption = "url";

    public const string ClientOption = "client";

    public async Task<TranslationOutcome> TranslateAsync(string text, LanguagePair languages, CancellationToken cancellationToken)
    {
        var address = $"{url}?client={Uri.EscapeDataString(client)}" +
            $"&sl={Uri.EscapeDataString(languages.Source)}&tl={Uri.EscapeDataString(languages.Target)}";

        // The text goes in the body: in the address, a long text would be too long.
        using var content = new FormUrlEncodedContent(new Dictionary<string, string> { ["q"] = text.ReplaceLineEndings("\n") });
        try
        {
            using var response = await http.PostAsync(address, content, cancellationToken);
            if (response.StatusCode == HttpStatusCode.TooManyRequests || response.StatusCode == HttpStatusCode.Forbidden)
            {
                return TranslationOutcome.Failure(AppError.Refused);
            }

            if (response.Content.Headers.ContentType?.MediaType == "text/html")
            {
                return TranslationOutcome.Failure(AppError.Refused);
            }

            if (!response.IsSuccessStatusCode)
            {
                return TranslationOutcome.Failure(AppError.InvalidResponse);
            }

            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            var translation = Parse(body);
            return translation is null
                ? TranslationOutcome.Failure(AppError.InvalidResponse)
                : TranslationOutcome.Success(translation.ReplaceLineEndings(Environment.NewLine));
        }
        catch (HttpRequestException)
        {
            return TranslationOutcome.Failure(AppError.ServiceUnreachable);
        }
        catch (Exception e) when (e is InvalidOperationException or UriFormatException or NotSupportedException)
        {
            // The url in engines.json cannot be used.
            return TranslationOutcome.Failure(AppError.ServiceUnreachable);
        }
        catch (IOException)
        {
            return TranslationOutcome.Failure(AppError.ServiceUnreachable);
        }
    }

    /// <summary>The answer is ["text"], or [["text","detected language"]] when the source was detected.</summary>
    private static string? Parse(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() == 0)
            {
                return null;
            }

            var first = root[0];
            if (first.ValueKind == JsonValueKind.Array && first.GetArrayLength() > 0)
            {
                first = first[0];
            }

            return first.ValueKind == JsonValueKind.String ? first.GetString() : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
