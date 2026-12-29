using System.Runtime.InteropServices.WindowsRuntime;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ATranslate.Application;
using ATranslate.Domain;
using global::Windows.Graphics.Imaging;
using global::Windows.Media.Ocr;

namespace ATranslate.Infrastructure.Ocr;

/// <summary>Windows OCR with the English recognizer. The picture stays in memory.</summary>
public sealed class WindowsOcr : IOcrEngine
{
    private const string RecognizerLanguage = "en-US";

    /// <summary>Small text is read badly, so small pictures are enlarged by this factor.</summary>
    private const double Enlargement = 3.0;

    /// <summary>A picture whose longer side is below this is enlarged.</summary>
    private const int EnlargeBelowPixels = 1200;

    private readonly Func<OcrEngine?> _create;

    public WindowsOcr()
        : this(Create)
    {
    }

    public WindowsOcr(Func<OcrEngine?> create) => _create = create;

    public static bool IsRecognizerInstalled => Create() is not null;

    /// <summary>The factor a picture is resized by before recognition.</summary>
    public static double ScaleFor(int width, int height, int maximum)
    {
        var longer = Math.Max(width, height);
        var scale = longer < EnlargeBelowPixels ? Enlargement : 1.0;
        return Math.Min(scale, (double)maximum / longer);
    }

    public async Task<TextCapture> RecognizeAsync(PixelImage picture, CancellationToken cancellationToken)
    {
        var engine = _create();
        if (engine is null)
        {
            return TextCapture.Failed(AppError.OcrRecognizerMissing);
        }

        using var bitmap = ToSoftwareBitmap(picture, (int)OcrEngine.MaxImageDimension);
        var result = await engine.RecognizeAsync(bitmap).AsTask(cancellationToken);
        var lines = result.Lines
            .Where(line => line.Words.Count > 0)
            .OrderBy(line => line.Words[0].BoundingRect.Y)
            .Select(line => line.Text);
        var text = string.Join(Environment.NewLine, lines);
        return string.IsNullOrWhiteSpace(text) ? TextCapture.Failed(AppError.NoTextRecognized) : TextCapture.Found(text);
    }

    private static OcrEngine? Create()
    {
        var language = new global::Windows.Globalization.Language(RecognizerLanguage);
        return OcrEngine.IsLanguageSupported(language) ? OcrEngine.TryCreateFromLanguage(language) : null;
    }

    private static SoftwareBitmap ToSoftwareBitmap(PixelImage image, int maximum)
    {
        const double dpi = 96; // One device-independent unit per pixel.
        var picture = BitmapSource.Create(
            image.Width, image.Height, dpi, dpi, PixelFormats.Bgr32, null, image.Pixels, image.Stride);
        var scale = ScaleFor(picture.PixelWidth, picture.PixelHeight, maximum);
        BitmapSource source = scale == 1.0 ? picture : new TransformedBitmap(picture, new ScaleTransform(scale, scale));
        source = new FormatConvertedBitmap(source, PixelFormats.Bgra32, null, 0);

        var width = Math.Min(source.PixelWidth, maximum);
        var height = Math.Min(source.PixelHeight, maximum);
        var pixels = new byte[width * height * PixelImage.BytesPerPixel];
        source.CopyPixels(new Int32Rect(0, 0, width, height), pixels, width * PixelImage.BytesPerPixel, 0);
        return SoftwareBitmap.CreateCopyFromBuffer(pixels.AsBuffer(), BitmapPixelFormat.Bgra8, width, height, BitmapAlphaMode.Ignore);
    }
}
