using System.Net;
using System.Net.Http;
using System.Text;
using ATranslate.Domain;
using ATranslate.Infrastructure.Engines;

namespace ATranslate.IntegrationTests;

public class GoogleEngineTests
{
    [Fact]
    public async Task SendsAPostWithTheTextInTheBody()
    {
        var handler = new StubHandler(HttpStatusCode.OK, """["Chào buổi sáng"]""");

        var outcome = await Translate(handler, "Good\r\nmorning", "en");

        Assert.Equal("Chào buổi sáng", outcome.Text);
        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Equal("http://stub/t?client=dict-chrome-ex&sl=en&tl=vi", handler.Address);
        Assert.Equal("q=Good%0Amorning", handler.Body);
    }

    [Fact]
    public async Task ReadsADetectedLanguageAnswerAndKeepsLineBreaks()
    {
        var outcome = await Translate(new StubHandler(HttpStatusCode.OK, """[["một\nhai","fr"]]"""), "un\ndeux", "auto");

        Assert.Equal("một" + Environment.NewLine + "hai", outcome.Text);
    }

    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests, "", "text/plain", AppError.Refused)]
    [InlineData(HttpStatusCode.OK, "<html>sorry</html>", "text/html", AppError.Refused)]
    [InlineData(HttpStatusCode.InternalServerError, "", "text/plain", AppError.InvalidResponse)]
    [InlineData(HttpStatusCode.OK, "{}", "application/json", AppError.InvalidResponse)]
    [InlineData(HttpStatusCode.OK, "nonsense", "application/json", AppError.InvalidResponse)]
    public async Task FailuresAreTyped(HttpStatusCode status, string body, string type, AppError expected)
    {
        var outcome = await Translate(new StubHandler(status, body, type), "a", "en");

        Assert.Equal(expected, outcome.Error);
    }

    [Fact]
    public async Task NoNetworkIsUnreachable()
    {
        var outcome = await Translate(new StubHandler(new HttpRequestException("down")), "a", "en");

        Assert.Equal(AppError.ServiceUnreachable, outcome.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not an address")]
    [InlineData("ftp://host/t")]
    public async Task AnUnusableAddressIsUnreachable(string url)
    {
        using var http = new HttpClient();
        var engine = new GoogleTranslateEngine(http, url, "c");

        var outcome = await engine.TranslateAsync("a", LanguagePair.Default, CancellationToken.None);

        Assert.Equal(AppError.ServiceUnreachable, outcome.Error);
    }

    /// <summary>Calls Google. Runs only with ATRANSLATE_LIVE=1.</summary>
    [SkippableTheory]
    [InlineData("yue")]
    [InlineData("bo")]
    [InlineData("pt-PT")]
    [InlineData("iu-Latn")]
    [InlineData("bm-Nkoo")]
    public async Task LiveGoogleAcceptsTheNewerLanguageCodes(string target)
    {
        Skip.IfNot(Environment.GetEnvironmentVariable("ATRANSLATE_LIVE") == "1", "Live calls are off.");
        using var http = new HttpClient();
        var engine = new GoogleTranslateEngine(http, "https://clients5.google.com/translate_a/t", "dict-chrome-ex");

        var outcome = await engine.TranslateAsync("Good morning", new LanguagePair("en", target), CancellationToken.None);

        Assert.Null(outcome.Error);
        Assert.NotEqual("Good morning", outcome.Text);
    }

    private static Task<TranslationOutcome> Translate(HttpMessageHandler handler, string text, string source) =>
        new GoogleTranslateEngine(new HttpClient(handler), "http://stub/t", "dict-chrome-ex")
            .TranslateAsync(text, new LanguagePair(source, "vi"), CancellationToken.None);

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly Func<HttpResponseMessage> _respond;

        public StubHandler(HttpStatusCode status, string body, string type = "application/json") =>
            _respond = () => new HttpResponseMessage(status) { Content = new StringContent(body, Encoding.UTF8, type) };

        public StubHandler(Exception failure) => _respond = () => throw failure;

        public HttpMethod? Method { get; private set; }

        public string? Address { get; private set; }

        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Method = request.Method;
            Address = request.RequestUri!.ToString();
            Body = await request.Content!.ReadAsStringAsync(cancellationToken);
            return _respond();
        }
    }
}
