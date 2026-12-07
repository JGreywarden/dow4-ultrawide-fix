using static DoW4.SuperUltrawide.Core.Tests.TestData;

namespace DoW4.SuperUltrawide.Core.Tests;

public class FramingCenteredExtentTests
{
    private const int Precision = 5;

    [Fact]
    public void SuperUltrawideScreenWith21By9TargetLeavesEqualMargins()
    {
        var extent = Framing.CenteredExtent(Dqhd, Aspect21By9);

        AssertExtent(880f / 5120f, 4240f / 5120f, extent);
    }

    [Fact]
    public void SuperUltrawideScreenWith16By9TargetUsesTheCentralHalf()
    {
        var extent = Framing.CenteredExtent(Dqhd, Aspect16By9);

        AssertExtent(0.25f, 0.75f, extent);
    }

    [Fact]
    public void UltrawideScreenSlightlyWiderThan21By9IsTrimmed()
    {
        var extent = Framing.CenteredExtent(Uwqhd, Aspect21By9);

        AssertExtent(40f / 3440f, 3400f / 3440f, extent);
    }

    [Theory]
    [InlineData(1920, 1080, Aspect21By9)]
    [InlineData(1920, 1080, Aspect16By9)]
    [InlineData(1280, 1024, Aspect16By9)]
    [InlineData(3440, 1440, Aspect32By9)]
    [InlineData(5120, 1440, Aspect32By9)]
    public void ScreenNotWiderThanTargetUsesItsFullWidth(float width, float height, float target)
    {
        var extent = Framing.CenteredExtent(new Size(width, height), target);

        AssertExtent(Extent.Full.Start, Extent.Full.End, extent);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-Aspect21By9)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void InvalidTargetUsesTheFullWidth(float target)
    {
        var extent = Framing.CenteredExtent(Dqhd, target);

        AssertExtent(Extent.Full.Start, Extent.Full.End, extent);
    }

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(5120f, 0f)]
    [InlineData(-5120f, 1440f)]
    [InlineData(float.NaN, 1440f)]
    [InlineData(float.PositiveInfinity, 1440f)]
    public void InvalidScreenUsesTheFullWidth(float width, float height)
    {
        var extent = Framing.CenteredExtent(new Size(width, height), Aspect21By9);

        AssertExtent(Extent.Full.Start, Extent.Full.End, extent);
    }

    [Fact]
    public void ExtentNarrowerThanTheScreenIsNotFull()
    {
        Assert.False(Framing.CenteredExtent(Dqhd, Aspect21By9).IsFull);
    }

    [Theory]
    [InlineData(1920, 1080)]
    [InlineData(0, 0)]
    public void ExtentOfAScreenThatIsNotTrimmedIsFull(float width, float height)
    {
        Assert.True(Framing.CenteredExtent(new Size(width, height), Aspect21By9).IsFull);
    }

    private static void AssertExtent(float start, float end, Extent actual)
    {
        Assert.Equal(start, actual.Start, Precision);
        Assert.Equal(end, actual.End, Precision);
    }
}
