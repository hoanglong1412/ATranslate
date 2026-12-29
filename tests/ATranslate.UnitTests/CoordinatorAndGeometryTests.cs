using ATranslate.Application;
using ATranslate.Domain;

namespace ATranslate.UnitTests;

public class CoordinatorTests
{
    [Fact]
    public async Task TextOverTheLimitIsNotSent()
    {
        var engine = new FakeEngine();
        var coordinator = new TranslationCoordinator(engine, TimeSpan.FromSeconds(10));

        var outcome = await coordinator.TranslateAsync(new string('a', TranslationCoordinator.MaximumLength + 1), LanguagePair.Default);

        Assert.Equal(AppError.TextTooLong, outcome!.Error);
        Assert.Empty(engine.Requests);
    }

    [Fact]
    public async Task TextAtTheLimitIsSent()
    {
        var engine = new FakeEngine();
        var coordinator = new TranslationCoordinator(engine, TimeSpan.FromSeconds(10));

        await coordinator.TranslateAsync(new string('a', TranslationCoordinator.MaximumLength), LanguagePair.Default);

        Assert.Single(engine.Requests);
    }

    [Fact]
    public async Task NoAnswerInTimeIsATimeout()
    {
        var engine = new FakeEngine { Reply = null };
        var coordinator = new TranslationCoordinator(engine, TimeSpan.FromMilliseconds(50));

        var outcome = await coordinator.TranslateAsync("a", LanguagePair.Default);

        Assert.Equal(AppError.Timeout, outcome!.Error);
    }

    [Fact]
    public void TheTimeoutIsTenSeconds() => Assert.Equal(TimeSpan.FromSeconds(10), TranslationCoordinator.DefaultTimeout);
}

public class GeometryTests
{
    private const int Margin = 12;

    [Fact]
    public void ASelectionOnAScreenWithNegativeOriginAndScalingIsMapped()
    {
        var left = new PixelRect(-2560, 0, 2560, 1440);
        var selection = PixelRect.FromCorners(-2410, 300, -2560, 150);

        Assert.Equal((0, 100, 100, 100), ScreenMapping.ToScreenUnits(selection, left, 144));
    }

    [Fact]
    public void ASelectionAcrossTwoScreensIsSplit()
    {
        var first = new PixelRect(0, 0, 1920, 1080);
        var second = new PixelRect(1920, 0, 1920, 1080);
        var selection = new PixelRect(1900, 10, 40, 40);

        Assert.Equal((1900, 10, 20, 40), ScreenMapping.ToScreenUnits(selection, first, 96));
        Assert.Equal((0, 10, 20, 40), ScreenMapping.ToScreenUnits(selection, second, 96));
    }

    [Fact]
    public void ASavedPositionOnAMissingScreenIsNotReachable()
    {
        var areas = new[] { new PixelRect(0, 0, 1920, 1040) };

        Assert.True(PopupPlacement.IsReachable(new ScreenPoint(100, 100), 420, areas));
        Assert.False(PopupPlacement.IsReachable(new ScreenPoint(2500, 100), 420, areas));
        Assert.False(PopupPlacement.IsReachable(new ScreenPoint(100, -200), 420, areas));
    }

    [Fact]
    public void TheDefaultPositionIsBottomRightOfTheWorkingArea() =>
        Assert.Equal(
            new ScreenPoint(1488, 488),
            PopupPlacement.BottomRight(new PixelRect(0, 0, 1920, 1040), 420, 540, Margin));
}
