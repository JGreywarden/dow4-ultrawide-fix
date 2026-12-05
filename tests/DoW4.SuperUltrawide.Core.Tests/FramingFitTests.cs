using static DoW4.SuperUltrawide.Core.Tests.TestData;

namespace DoW4.SuperUltrawide.Core.Tests;

public class FramingFitTests
{
    [Fact]
    public void Video16By9OnSuperUltrawideScreenGetsSideBars()
    {
        var frame = Framing.Fit(FullHd, Dqhd);

        AssertFrame(new Frame(1280, 0, new Size(2560, 1440)), frame);
    }

    [Fact]
    public void Video16By9OnUltrawideScreenGetsSideBars()
    {
        var frame = Framing.Fit(FullHd, Uwqhd);

        AssertFrame(new Frame(440, 0, new Size(2560, 1440)), frame);
    }

    [Fact]
    public void Video16By9On16By9ScreenFillsIt()
    {
        var frame = Framing.Fit(new Size(3840, 2160), FullHd);

        AssertFrame(Frame.Covering(FullHd), frame);
    }

    [Fact]
    public void Video32By9OnSuperUltrawideScreenFillsIt()
    {
        var frame = Framing.Fit(new Size(3840, 1080), Dqhd);

        AssertFrame(Frame.Covering(Dqhd), frame);
    }

    [Fact]
    public void VideoWiderThanScreenGetsBarsAboveAndBelow()
    {
        var frame = Framing.Fit(new Size(2560, 1080), FullHd);

        AssertFrame(new Frame(0, 135, new Size(1920, 810)), frame);
    }

    [Fact]
    public void SmallVideoIsEnlargedToTheLargestSizeThatFits()
    {
        var frame = Framing.Fit(new Size(1280, 720), Dqhd);

        AssertFrame(new Frame(1280, 0, new Size(2560, 1440)), frame);
    }

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(1920f, 0f)]
    [InlineData(-1920f, 1080f)]
    [InlineData(float.NaN, 1080f)]
    [InlineData(1920f, float.PositiveInfinity)]
    public void InvalidContentReturnsTheWholeContainer(float width, float height)
    {
        var frame = Framing.Fit(new Size(width, height), Dqhd);

        AssertFrame(Frame.Covering(Dqhd), frame);
    }

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(5120f, -1440f)]
    [InlineData(float.NaN, 1440f)]
    public void InvalidContainerIsReturnedUntouched(float width, float height)
    {
        var frame = Framing.Fit(FullHd, new Size(width, height));

        Assert.Equal(0f, frame.X);
        Assert.Equal(0f, frame.Y);
        Assert.Equal(width, frame.Width);
        Assert.Equal(height, frame.Height);
    }
}
