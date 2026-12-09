using static DoW4.SuperUltrawide.Core.Tests.TestData;

namespace DoW4.SuperUltrawide.Core.Tests;

public class ExtentReachingEdgesTests
{
    // área centrada de 21:9 en una pantalla de 32:9
    private static readonly Extent Area = Framing.CenteredExtent(Dqhd, Aspect21By9);

    [Fact]
    public void BackgroundOfPiecePinnedToTheLeftEdgeStartsAtTheScreenEdge()
    {
        var original = new Extent(0, 0);

        var background = original.Within(Area).ReachingEdgesOf(original);

        Assert.Equal(0f, background.Start);
        Assert.Equal(Area.Start, background.End);
    }

    [Fact]
    public void BackgroundOfPiecePinnedToTheRightEdgeEndsAtTheScreenEdge()
    {
        var original = new Extent(1, 1);

        var background = original.Within(Area).ReachingEdgesOf(original);

        Assert.Equal(Area.End, background.Start);
        Assert.Equal(1f, background.End);
    }

    [Fact]
    public void BackgroundOfStretchedPieceTakesTheWholeScreen()
    {
        var background = Extent.Full.Within(Area).ReachingEdgesOf(Extent.Full);

        Assert.True(background.IsFull);
    }

    [Fact]
    public void BackgroundOfCenteredPieceStaysWithIt()
    {
        var original = new Extent(0.5f, 0.5f);
        var placed = original.Within(Area);

        var background = placed.ReachingEdgesOf(original);

        Assert.Equal(placed.Start, background.Start);
        Assert.Equal(placed.End, background.End);
    }

    [Theory]
    [InlineData(Aspect16By9)]
    [InlineData(Aspect21By9)]
    [InlineData(Aspect32By9)]
    public void BackgroundNeverLeavesTheScreen(float targetAspect)
    {
        var area = Framing.CenteredExtent(Dqhd, targetAspect);

        var background = Extent.Full.Within(area).ReachingEdgesOf(Extent.Full);

        Assert.Equal(0f, background.Start);
        Assert.Equal(1f, background.End);
    }

    [Fact]
    public void InvalidOriginalLeavesThePieceExtentUnchanged()
    {
        var placed = new Extent(0.2f, 0.8f);

        var background = placed.ReachingEdgesOf(new Extent(float.NaN, float.NaN));

        Assert.Equal(placed.Start, background.Start);
        Assert.Equal(placed.End, background.End);
    }
}
