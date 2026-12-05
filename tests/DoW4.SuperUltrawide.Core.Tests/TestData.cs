namespace DoW4.SuperUltrawide.Core.Tests;

internal static class TestData
{
    public const float Aspect4By3 = 4f / 3f;
    public const float Aspect16By9 = 16f / 9f;
    public const float Aspect21By9 = 21f / 9f;
    public const float Aspect32By9 = 32f / 9f;

    public static readonly Size FullHd = new(1920, 1080);
    public static readonly Size Uwqhd = new(3440, 1440);
    public static readonly Size Dqhd = new(5120, 1440);

    private const float PixelTolerance = 0.01f;

    public static void AssertFrame(Frame expected, Frame actual)
    {
        Assert.Equal(expected.X, actual.X, PixelTolerance);
        Assert.Equal(expected.Y, actual.Y, PixelTolerance);
        Assert.Equal(expected.Width, actual.Width, PixelTolerance);
        Assert.Equal(expected.Height, actual.Height, PixelTolerance);
    }
}
