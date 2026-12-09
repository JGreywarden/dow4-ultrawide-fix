namespace DoW4.SuperUltrawide.Core.Tests;

public class BlurPyramidTests
{
    // ilustración de las pantallas de carga, medida en el juego
    private static readonly Size KeyArt = new(3840f, 2400f);

    [Fact]
    public void KeyArtIsHalvedDownToTheCoarsestHeightAndThenSmoothed()
    {
        var sizes = BlurPyramid.Sizes(KeyArt);

        var expected = new[]
        {
            (1920f, 1200f), (960f, 600f), (480f, 300f), (240f, 150f),
            (480f, 300f), (960f, 600f),
        };
        Assert.Equal(expected, sizes.Select(size => (size.Width, size.Height)));
    }

    [Theory]
    [InlineData(3840f, 2160f)]
    [InlineData(3440f, 1440f)]
    [InlineData(5120f, 1440f)]
    [InlineData(1920f, 1080f)]
    public void SmallestSizeIsNoTallerThanTheCoarsestHeight(float width, float height)
    {
        var sizes = BlurPyramid.Sizes(new Size(width, height));

        Assert.InRange(sizes.Min(size => size.Height), 1f, BlurPyramid.CoarsestHeight);
    }

    [Theory]
    [InlineData(3840f, 2400f)]
    [InlineData(1921f, 1081f)]
    [InlineData(1f, 4000f)]
    [InlineData(4000f, 1f)]
    public void EverySizeHasWholePixelsAndAtLeastOnePerSide(float width, float height)
    {
        var sizes = BlurPyramid.Sizes(new Size(width, height));

        Assert.All(sizes, size =>
        {
            Assert.True(size.Width >= 1f && size.Height >= 1f);
            Assert.Equal(Math.Floor(size.Width), size.Width);
            Assert.Equal(Math.Floor(size.Height), size.Height);
        });
    }

    [Fact]
    public void ImageAlreadySmallIsOnlySmoothed()
    {
        var sizes = BlurPyramid.Sizes(new Size(64f, 40f));

        Assert.Equal(BlurPyramid.SmoothingSteps, sizes.Count);
        Assert.Equal(256f, sizes[^1].Width);
        Assert.Equal(160f, sizes[^1].Height);
    }

    [Theory]
    [InlineData(0f, 0f)]
    [InlineData(3840f, 0f)]
    [InlineData(-3840f, 2400f)]
    [InlineData(float.NaN, 2400f)]
    [InlineData(3840f, float.PositiveInfinity)]
    public void InvalidSizeGivesNoSizes(float width, float height)
    {
        Assert.Empty(BlurPyramid.Sizes(new Size(width, height)));
    }
}
