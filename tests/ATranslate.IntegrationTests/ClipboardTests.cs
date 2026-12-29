using System.Collections.Specialized;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ATranslate.Infrastructure.Windows;

namespace ATranslate.IntegrationTests;

public class ClipboardTests
{
    private const int Size = 4;

    [Fact]
    public void TextComesBack() => RoundTrip(
        () => Clipboard.SetText("kept text"),
        () => Assert.Equal("kept text", Clipboard.GetText()));

    [Fact]
    public void FilesComeBack() => RoundTrip(
        () => Clipboard.SetFileDropList(new StringCollection { @"C:\Windows\notepad.exe" }),
        () => Assert.Equal(@"C:\Windows\notepad.exe", Clipboard.GetFileDropList()[0]));

    [Fact]
    public void AnImageComesBack() => RoundTrip(
        () => Clipboard.SetImage(BitmapSource.Create(
            Size, Size, 96, 96, PixelFormats.Bgr32, null, new byte[Size * Size * 4], Size * 4)),
        () => Assert.Equal(Size, Clipboard.GetImage().PixelWidth));

    private static void RoundTrip(Action fill, Action check) => Support.OnUiThread(() =>
    {
        using var window = new HwndSource(new HwndSourceParameters("test"));
        fill();
        var snapshot = ClipboardSnapshot.Take(window.Handle);
        Assert.NotNull(snapshot);
        Clipboard.SetText("something else");

        Assert.True(snapshot.Restore(window.Handle));

        check();
    });
}
