using System.Globalization;
using System.IO.Packaging;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ATranslate.Application;
using ATranslate.Domain;
using ATranslate.Infrastructure.Ocr;
using Xunit.Abstractions;

namespace ATranslate.IntegrationTests;

public class OcrTests(ITestOutputHelper output)
{
    [SkippableFact]
    public async Task ReadsLinesFromTopToBottom()
    {
        SkipWithoutRecognizer();

        var capture = await new WindowsOcr().RecognizeAsync(Render("The quick brown fox", "jumps over the dog"), CancellationToken.None);

        output.WriteLine(capture.Text ?? capture.Error.ToString());
        var lines = capture.Text!.Split(Environment.NewLine);
        Assert.Equal(["The quick brown fox", "jumps over the dog"], lines);
    }

    [SkippableFact]
    public async Task APictureWithoutTextSaysSo()
    {
        SkipWithoutRecognizer();

        var capture = await new WindowsOcr().RecognizeAsync(Render(), CancellationToken.None);

        Assert.Equal(AppError.NoTextRecognized, capture.Error);
    }

    [Fact]
    public async Task AMissingRecognizerIsReported()
    {
        var capture = await new WindowsOcr(() => null).RecognizeAsync(Render("a"), CancellationToken.None);

        Assert.Equal(AppError.OcrRecognizerMissing, capture.Error);
    }

    [Fact]
    public void HugePicturesAreScaledDownAndSmallOnesUp()
    {
        Assert.Equal(0.5, WindowsOcr.ScaleFor(20_000, 100, 10_000));
        Assert.Equal(3.0, WindowsOcr.ScaleFor(400, 100, 10_000));
        Assert.Equal(1.0, WindowsOcr.ScaleFor(2000, 1000, 10_000));
    }

    private static void SkipWithoutRecognizer() =>
        Skip.IfNot(WindowsOcr.IsRecognizerInstalled, "The English OCR recognizer is not installed on this machine.");

    private static PixelImage Render(params string[] lines)
    {
        PixelImage? picture = null;
        Support.OnUiThread(() =>
        {
            const int width = 600;
            const int height = 200;
            var visual = new DrawingVisual();
            using (var drawing = visual.RenderOpen())
            {
                drawing.DrawRectangle(Brushes.White, null, new Rect(0, 0, width, height));
                for (var i = 0; i < lines.Length; i++)
                {
                    var text = new FormattedText(
                        lines[i], CultureInfo.InvariantCulture, FlowDirection.LeftToRight,
                        new Typeface("Segoe UI"), 28, Brushes.Black, 1.0);
                    drawing.DrawText(text, new Point(30, 30 + (i * 60)));
                }
            }

            var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(visual);
            var source = new FormatConvertedBitmap(bitmap, PixelFormats.Bgr32, null, 0);
            var pixels = new byte[width * height * PixelImage.BytesPerPixel];
            source.CopyPixels(pixels, width * PixelImage.BytesPerPixel, 0);
            picture = new PixelImage(width, height, pixels);
        });
        return picture!;
    }
}

public class IconTests
{
    [Fact]
    public void EveryIconIsRenderedToOneSheet() => Support.OnUiThread(() =>
    {
        _ = PackUriHelper.UriSchemePack;
        var icons = (ResourceDictionary)System.Windows.Application.LoadComponent(
            new Uri("/ATranslate;component/Resources/Icons.xaml", UriKind.Relative));
        const int cell = 64;
        var keys = icons.Keys.Cast<string>().Order().ToList();
        Assert.Equal(15, keys.Count);

        var visual = new DrawingVisual();
        using (var drawing = visual.RenderOpen())
        {
            drawing.DrawRectangle(Brushes.White, null, new Rect(0, 0, cell * keys.Count, cell));
            for (var i = 0; i < keys.Count; i++)
            {
                drawing.PushTransform(new TranslateTransform((i * cell) + 8, 8));
                drawing.PushTransform(new ScaleTransform(2, 2));
                drawing.DrawGeometry(null, new Pen(Brushes.Black, 1.7), (Geometry)icons[keys[i]]!);  // 1.7: the stroke the Icon style uses
                drawing.Pop();
                drawing.Pop();
            }
        }

        var bitmap = new RenderTargetBitmap(cell * keys.Count, cell, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var file = File.Create(Path.Combine(Support.Pictures(), "icons.png"));
        encoder.Save(file);
    });
}
