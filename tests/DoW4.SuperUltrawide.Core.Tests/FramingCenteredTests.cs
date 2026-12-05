using static DoW4.SuperUltrawide.Core.Tests.TestData;

namespace DoW4.SuperUltrawide.Core.Tests;

public class FramingCenteredTests
{
    [Fact]
    public void SuperUltrawideScreenWith21By9TargetLeavesEqualMargins()
    {
        var frame = Framing.Centered(Dqhd, Aspect21By9);

        AssertFrame(new Frame(880, 0, new Size(3360, 1440)), frame);
    }

    [Fact]
    public void SuperUltrawideScreenWith16By9TargetUsesHalfTheWidth()
    {
        var frame = Framing.Centered(Dqhd, Aspect16By9);

        AssertFrame(new Frame(1280, 0, new Size(2560, 1440)), frame);
    }

    [Fact]
    public void UltrawideScreenSlightlyWiderThan21By9IsTrimmed()
    {
        var frame = Framing.Centered(Uwqhd, Aspect21By9);

        AssertFrame(new Frame(40, 0, new Size(3360, 1440)), frame);
    }

    [Theory]
    [InlineData(1920, 1080, Aspect21By9)]
    [InlineData(1280, 1024, Aspect16By9)]
    [InlineData(3440, 1440, Aspect32By9)]
    [InlineData(5120, 1440, Aspect32By9)]
    public void ScreenNotWiderThanTargetIsReturnedWhole(float width, float height, float target)
    {
        var screen = new Size(width, height);

        var frame = Framing.Centered(screen, target);

        AssertFrame(Frame.Covering(screen), frame);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(-Aspect21By9)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void InvalidTargetReturnsTheWholeScreen(float target)
    {
        var frame = Framing.Centered(Dqhd, target);

        AssertFrame(Frame.Covering(Dqhd), frame);
    }

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(5120f, 0f)]
    [InlineData(-5120f, 1440f)]
    [InlineData(float.NaN, 1440f)]
    [InlineData(float.PositiveInfinity, 1440f)]
    public void InvalidScreenIsReturnedUntouched(float width, float height)
    {
        var frame = Framing.Centered(new Size(width, height), Aspect21By9);

        Assert.Equal(0f, frame.X);
        Assert.Equal(0f, frame.Y);
        Assert.Equal(width, frame.Width);
        Assert.Equal(height, frame.Height);
    }
}
