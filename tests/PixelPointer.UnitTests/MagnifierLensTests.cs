using PixelPointer.Core.LiveZoom;

namespace PixelPointer.UnitTests;

public sealed class MagnifierLensTests
{
    [Fact]
    public void SourceView_KeepsThePointUnderTheCursorAtTheLensCenter()
    {
        var (left, top, width, height) = MagnifierLens.SourceView(300, 200, 0, 0, 1f, 2f, 1920, 1080);

        Assert.Equal(960f, width);
        Assert.Equal(540f, height);
        // Ponto sob o cursor: imagem (300, 200) aparece na janela em (300, 200).
        Assert.Equal(300f, ((300 - left) * 2f) + 0, 3);
        Assert.Equal(150f, left, 3);
        Assert.Equal(100f, top, 3);
    }

    [Fact]
    public void SourceView_RespectsTheCurrentViewOffsetAndScale()
    {
        // Vista em 1x deslocada (monitor secundário na captura) com densidade 2.
        var (left, top, width, _) = MagnifierLens.SourceView(400, 400, 1920, 0, 2f, 4f, 3840, 2160);

        Assert.Equal(3840f / 8f, width, 3);
        var imageX = 1920 + (400 / 2f);
        Assert.Equal(imageX - (400 / 8f), left, 3);
        Assert.Equal(200 - (400 / 8f), top, 3);
    }

    [Fact]
    public void SourceView_ClampsLevelToTheMinimum()
    {
        var (_, _, width, _) = MagnifierLens.SourceView(0, 0, 0, 0, 1f, 1f, 1000, 1000);

        Assert.Equal(1000f / MagnifierLens.MinLevel, width, 3);
    }

    [Fact]
    public void Radius_IsClampedBetweenMinimumAndHalfTheShortestSide()
    {
        Assert.Equal(180f, MagnifierLens.DefaultRadius(1920, 1080), 3);
        Assert.Equal(MagnifierLens.MinRadius, MagnifierLens.ClampRadius(1, 1920, 1080));
        Assert.Equal(540f, MagnifierLens.ClampRadius(10_000, 1920, 1080));
        Assert.Equal(540f, MagnifierLens.StepRadius(540f, 1, 1920, 1080));
        Assert.True(MagnifierLens.StepRadius(180f, -1, 1920, 1080) < 180f);
    }

    [Theory]
    [InlineData(2f, 1, 2.5f)]
    [InlineData(2f, -1, 1.6f)]
    [InlineData(16f, 1, 16f)]
    [InlineData(1.25f, -1, 1.25f)]
    public void StepLevel_StaysWithinLimits(float level, int direction, float expected) =>
        Assert.Equal(expected, MagnifierLens.StepLevel(level, direction), 3);
}
